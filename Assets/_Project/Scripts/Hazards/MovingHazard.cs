using System;
using System.Collections.Generic;
using Se7en.Audio;
using Se7en.Gameplay;
using UnityEngine;

namespace Se7en.Hazards
{
    /// <summary>
    /// Chướng ngại vật nguy hiểm chuyển động qua lại theo chu kỳ PingPong/Sin mượt.
    /// Bắt buộc dùng Rigidbody isKinematic + Collider isTrigger + HazardZone để PhysX luôn bắn
    /// OnTriggerEnter ngay cả khi CharacterController đứng yên và không đẩy/kẹt nhân vật.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    [RequireComponent(typeof(Rigidbody))]
    [RequireComponent(typeof(HazardZone))]
    public class MovingHazard : MonoBehaviour
    {
        public static readonly List<MovingHazard> ActiveHazards = new List<MovingHazard>();

        [Header("Quỹ đạo chuyển động")]
        [Tooltip("Hướng dịch chuyển trong World Space (sẽ tự chuẩn hóa khi chạy).")]
        [SerializeField] private Vector3 moveAxis = Vector3.forward;

        [Tooltip("Biên độ dịch chuyển về mỗi phía tính từ tâm ban đầu (mét). Tổng quãng đường = 2 * amplitude.")]
        [Min(0.1f)]
        [SerializeField] private float amplitude = 1.25f;

        [Tooltip("Chu kỳ trọn một lượt đi và về ở Ngày 1 (giây). Giá trị lớn hơn = di chuyển chậm và dễ đọc hơn.")]
        [Min(0.5f)]
        [SerializeField] private float cyclePeriod = 3.4f;

        [Tooltip("Độ lệch pha khởi đầu (0 đến 1) để các bẫy không quét trùng nhịp.")]
        [Range(0f, 1f)]
        [SerializeField] private float phaseOffset = 0f;

        [Tooltip("Dùng đường cong Sine mượt (chậm ở 2 đầu biên giúp người chơi đọc nhịp dễ hơn) thay vì PingPong tuyến tính.")]
        [SerializeField] private bool useSmoothSine = true;

        [Header("Cấu hình Ngày 2 (Hard Mode)")]
        [Tooltip("Nếu bật, bẫy này chỉ xuất hiện trong Ngày 2 (tắt hoàn toàn ở Ngày 1).")]
        [SerializeField] private bool onlyInHardMode = false;

        [Tooltip("Hệ số tăng tốc độ quét trong Ngày 2 (mặc định 1.3x theo phiếu 004).")]
        [Range(1.0f, 2.5f)]
        [SerializeField] private float hardModeSpeedMultiplier = 1.3f;

        [Header("Âm thanh cảnh báo trước lượt quét (P2)")]
        [Tooltip("Phát SFX cảnh báo nhẹ khi bẫy chuẩn bị đảo chiều quét qua khu vực gần người chơi.")]
        [SerializeField] private bool enableWarningSfx = true;

        [Tooltip("Khoảng cách tối đa từ người chơi để nghe tiếng cảnh báo lượt quét (mét).")]
        [Min(1f)]
        [SerializeField] private float warningHearRange = 9.0f;

        private Rigidbody _rb;
        private Vector3 _originWorldPos;
        private Vector3 _normalizedAxis;
        private float _elapsed;
        private int _lastHalfCycleIndex = -1;
        private Transform _cachedPlayer;

        public Vector3 CurrentWorldPosition => transform.position;

        /// <summary>
        /// Bắn đúng đầu mỗi nửa chu kỳ quét (đồng bộ với cảnh báo âm thanh) để VFX gợn sàn kích hoạt mà không poll trong Update.
        /// </summary>
        public event Action<Vector3> OnSweepHalfCycle;

        private void Awake()
        {
            Collider col = GetComponent<Collider>();
            if (col != null)
            {
                col.isTrigger = true;
            }

            _rb = GetComponent<Rigidbody>();
            if (_rb != null)
            {
                _rb.isKinematic = true;
                _rb.useGravity = false;
                _rb.interpolation = RigidbodyInterpolation.Interpolate;
            }

            _originWorldPos = transform.position;
            _normalizedAxis = moveAxis.sqrMagnitude > 0.0001f ? moveAxis.normalized : Vector3.forward;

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
        }

        private void FixedUpdate()
        {
            if (Time.timeScale <= 0.001f)
            {
                return;
            }

            float speedMult = GameModeController.IsHardMode ? hardModeSpeedMultiplier : 1f;
            float effectivePeriod = Mathf.Max(0.4f, cyclePeriod / Mathf.Max(0.5f, speedMult));

            _elapsed += Time.fixedDeltaTime;
            float cycleProgress = (_elapsed / effectivePeriod) + phaseOffset;

            float signedOffset;
            if (useSmoothSine)
            {
                signedOffset = Mathf.Sin(cycleProgress * Mathf.PI * 2f) * amplitude;
            }
            else
            {
                float ping = Mathf.PingPong(cycleProgress * 2f, 1f);
                signedOffset = (ping * 2f - 1f) * amplitude;
            }

            Vector3 nextPos = _originWorldPos + _normalizedAxis * signedOffset;
            if (_rb != null)
            {
                _rb.MovePosition(nextPos);
            }
            else
            {
                transform.position = nextPos;
            }

            CheckWarningTelegraph(cycleProgress);
        }

        private void CheckWarningTelegraph(float cycleProgress)
        {
            // Báo hiệu nhẹ ngay đầu mỗi nửa chu kỳ quét khi người chơi đứng trong tầm quan sát.
            int halfCycleIndex = Mathf.FloorToInt((cycleProgress + 0.25f) * 2f);
            if (halfCycleIndex == _lastHalfCycleIndex)
            {
                return;
            }

            bool isFirstSample = _lastHalfCycleIndex < 0;
            _lastHalfCycleIndex = halfCycleIndex;
            if (isFirstSample)
            {
                return;
            }

            OnSweepHalfCycle?.Invoke(transform.position);

            if (!enableWarningSfx || AudioManager.Instance == null || _cachedPlayer == null)
            {
                return;
            }

            float distSq = (_cachedPlayer.position - transform.position).sqrMagnitude;
            if (distSq <= warningHearRange * warningHearRange)
            {
                AudioManager.Instance.PlayHazardWarning();
            }
        }

        private void OnDrawGizmosSelected()
        {
            Vector3 center = Application.isPlaying ? _originWorldPos : transform.position;
            Vector3 axis = moveAxis.sqrMagnitude > 0.0001f ? moveAxis.normalized : Vector3.forward;
            Gizmos.color = onlyInHardMode ? Color.yellow : Color.red;
            Vector3 a = center - axis * amplitude;
            Vector3 b = center + axis * amplitude;
            Gizmos.DrawLine(a, b);
            Gizmos.DrawWireSphere(a, 0.16f);
            Gizmos.DrawWireSphere(b, 0.16f);
        }
    }
}
