using System.Collections.Generic;
using Se7en.Audio;
using Se7en.Gameplay;
using UnityEngine;

namespace Se7en.Hazards
{
    /// <summary>
    /// Sàn tia laser nhấp nháy theo chu kỳ (Tắt → Cảnh báo chớp vàng → Bật đỏ nguy hiểm) dùng lại HazardZone có sẵn.
    /// Thiết kế cho Ngày 2 (Hard Mode), dùng MaterialPropertyBlock để không tạo bản sao Material runtime.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    [RequireComponent(typeof(Rigidbody))]
    [RequireComponent(typeof(HazardZone))]
    [RequireComponent(typeof(Renderer))]
    public class PulsingHazard : MonoBehaviour
    {
        private static readonly int BaseColorId = Shader.PropertyToID("_Color");
        private static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor");

        public static readonly List<PulsingHazard> ActiveHazards = new List<PulsingHazard>();

        [Header("Chu kỳ bật/tắt tia nguy hiểm")]
        [Tooltip("Thời gian tia đỏ đang bật và gây chết (giây).")]
        [Min(0.3f)]
        [SerializeField] private float activeDuration = 1.6f;

        [Tooltip("Thời gian tắt an toàn để người chơi băng qua (giây).")]
        [Min(0.3f)]
        [SerializeField] private float inactiveDuration = 1.6f;

        [Tooltip("Thời gian chớp cảnh báo trước khi tia bật (chưa gây chết, có SFX cảnh báo).")]
        [Min(0.2f)]
        [SerializeField] private float warningDuration = 0.65f;

        [Tooltip("Độ lệch pha ban đầu (0 đến 1).")]
        [Range(0f, 1f)]
        [SerializeField] private float phaseOffset = 0f;

        [Header("Cấu hình Ngày 2")]
        [Tooltip("Nếu bật, sàn tia này chỉ xuất hiện trong Ngày 2.")]
        [SerializeField] private bool onlyInHardMode = true;

        [Header("Màu trạng thái & Cảnh báo")]
        [Tooltip("Màu đỏ khi tia đang bật nguy hiểm (#FF3B30).")]
        [SerializeField] private Color activeColor = new Color(1.0f, 0.23f, 0.19f, 1f);

        [Tooltip("Màu vàng-cam chớp cảnh báo trước khi bật tia.")]
        [SerializeField] private Color warningColor = new Color(1.0f, 0.72f, 0.18f, 1f);

        [Tooltip("Màu tối xám-đỏ khi tia đang tắt an toàn.")]
        [SerializeField] private Color inactiveColor = new Color(0.18f, 0.12f, 0.14f, 1f);

        [Tooltip("Khoảng cách tối đa để phát âm thanh cảnh báo trước khi tia bật (mét).")]
        [Min(1f)]
        [SerializeField] private float warningHearRange = 9.5f;

        private Collider _collider;
        private Renderer _renderer;
        private MaterialPropertyBlock _mpb;
        private Transform _cachedPlayer;
        private float _elapsed;
        private int _lastState = -1; // 0 = off, 1 = warning, 2 = active
        private bool _isDangerousNow;

        public bool IsDangerousNow => _isDangerousNow;
        public Vector3 CurrentWorldPosition => transform.position;

        private void Awake()
        {
            _collider = GetComponent<Collider>();
            if (_collider != null)
            {
                _collider.isTrigger = true;
            }

            Rigidbody rb = GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.isKinematic = true;
                rb.useGravity = false;
            }

            _renderer = GetComponent<Renderer>();
            _mpb = new MaterialPropertyBlock();

            if (onlyInHardMode && !GameModeController.IsHardMode)
            {
                gameObject.SetActive(false);
            }
        }

        private void OnEnable()
        {
            if (!ActiveHazards.Contains(this))
            {
                ActiveHazards.Add(this);
            }
        }

        private void OnDisable()
        {
            ActiveHazards.Remove(this);
        }

        private void Start()
        {
            PlayerHealth health = FindObjectOfType<PlayerHealth>();
            if (health != null)
            {
                _cachedPlayer = health.transform;
            }

            float totalCycle = Mathf.Max(0.8f, inactiveDuration + warningDuration + activeDuration);
            _elapsed = phaseOffset * totalCycle;
            UpdatePulseState();
        }

        private void Update()
        {
            if (Time.timeScale <= 0.001f)
            {
                return;
            }

            _elapsed += Time.deltaTime;
            UpdatePulseState();
        }

        private void UpdatePulseState()
        {
            float totalCycle = Mathf.Max(0.8f, inactiveDuration + warningDuration + activeDuration);
            float t = Mathf.Repeat(_elapsed, totalCycle);

            int state;
            if (t < inactiveDuration)
            {
                state = 0; // Tắt an toàn
            }
            else if (t < inactiveDuration + warningDuration)
            {
                state = 1; // Cảnh báo sắp bật
            }
            else
            {
                state = 2; // Bật đỏ nguy hiểm
            }

            bool stateChanged = state != _lastState;
            _lastState = state;

            _isDangerousNow = state == 2;
            if (_collider != null && _collider.enabled != _isDangerousNow)
            {
                _collider.enabled = _isDangerousNow;
            }

            if (stateChanged && state == 1 && AudioManager.Instance != null && _cachedPlayer != null)
            {
                float distSq = (_cachedPlayer.position - transform.position).sqrMagnitude;
                if (distSq <= warningHearRange * warningHearRange)
                {
                    AudioManager.Instance.PlayHazardWarning();
                }
            }

            ApplyVisual(state, t);
        }

        private void ApplyVisual(int state, float cycleTime)
        {
            if (_renderer == null) return;
            if (_mpb == null) _mpb = new MaterialPropertyBlock();

            _renderer.GetPropertyBlock(_mpb);
            if (state == 0)
            {
                _mpb.SetColor(BaseColorId, inactiveColor);
                _mpb.SetColor(EmissionColorId, Color.black);
            }
            else if (state == 1)
            {
                // Chớp nhanh rõ ràng báo sắp bật tia
                bool blinkHigh = Mathf.Sin(cycleTime * 28f) > 0f;
                Color c = blinkHigh ? warningColor : inactiveColor;
                _mpb.SetColor(BaseColorId, c);
                _mpb.SetColor(EmissionColorId, blinkHigh ? warningColor * 1.85f : warningColor * 0.25f);
            }
            else
            {
                float shimmer = 1.9f + 0.4f * Mathf.Sin(cycleTime * 16f);
                _mpb.SetColor(BaseColorId, activeColor);
                _mpb.SetColor(EmissionColorId, activeColor * shimmer);
            }

            _renderer.SetPropertyBlock(_mpb);
        }
    }
}
