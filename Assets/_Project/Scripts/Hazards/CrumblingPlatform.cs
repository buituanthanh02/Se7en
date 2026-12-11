using System;
using System.Collections;
using Se7en.Audio;
using Se7en.Gameplay;
using Se7en.Interaction;
using UnityEngine;

namespace Se7en.Hazards
{
    /// <summary>
    /// Bậc sàn có thể rung cảnh báo và sập sau khi nhân vật đứng lên, sau đó tự hồi phục để tránh kẹt màn.
    /// Kiểm tra vị trí chân Char9 theo bounds Collider (không phụ thuộc OnCollisionEnter vốn không bắn với CharacterController).
    /// </summary>
    public class CrumblingPlatform : MonoBehaviour
    {
        private static readonly int BaseColorId = Shader.PropertyToID("_Color");
        private static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor");

        [Header("Cấu hình sập & hồi phục")]
        [Tooltip("Nếu bật, bậc này chỉ sập khi đang chơi Ngày 2 (Ngày 1 đứng vững bình thường).")]
        [SerializeField] private bool onlyInHardMode = false;

        [Tooltip("Thời gian rung cảnh báo trước khi sập ở Ngày 1 (giây).")]
        [Min(0.3f)]
        [SerializeField] private float crumbleDelayNormal = 1.15f;

        [Tooltip("Thời gian rung cảnh báo trước khi sập ở Ngày 2 (giây).")]
        [Min(0.3f)]
        [SerializeField] private float crumbleDelayHard = 0.72f;

        [Tooltip("Thời gian bậc biến mất trước khi hồi phục lại vị trí cũ (giây).")]
        [Min(0.8f)]
        [SerializeField] private float respawnDelay = 2.3f;

        [Tooltip("Biên độ rung lắc vị trí khi sắp sập (mét).")]
        [Range(0.01f, 0.15f)]
        [SerializeField] private float shakeAmount = 0.055f;

        [Tooltip("Màu cảnh báo vàng-cam khi bậc sắp sập.")]
        [SerializeField] private Color warningTint = new Color(1.0f, 0.56f, 0.12f, 1f);

        private Collider _collider;
        private Renderer _renderer;
        private RetractablePlatform _retractable;
        private MaterialPropertyBlock _mpb;
        private Transform _cachedPlayer;
        private Vector3 _restWorldPos;
        private bool _hasCapturedRestPos;
        private bool _isCrumbling;
        private Coroutine _crumbleRoutine;

        /// <summary>Bắn ngay thời điểm bậc sập biến mất kèm vị trí mặt bậc để nổ bụi sập.</summary>
        public event Action<Vector3> OnCrumbled;

        /// <summary>Bắn ngay thời điểm bậc hồi sinh trở lại kèm vị trí mặt bậc để nổ bụi hồi sinh.</summary>
        public event Action<Vector3> OnRespawned;

        private void Awake()
        {
            _collider = GetComponent<Collider>();
            _renderer = GetComponent<Renderer>();
            _retractable = GetComponent<RetractablePlatform>();
            _mpb = new MaterialPropertyBlock();
        }

        private void Start()
        {
            PlayerHealth health = FindObjectOfType<PlayerHealth>();
            if (health != null)
            {
                _cachedPlayer = health.transform;
            }
        }

        private void Update()
        {
            if (_isCrumbling || Time.timeScale <= 0.001f || _cachedPlayer == null || _collider == null || !_collider.enabled)
            {
                return;
            }

            if (onlyInHardMode && !GameModeController.IsHardMode)
            {
                return;
            }

            // Nếu gắn chung với RetractablePlatform, chỉ kích hoạt sập sau khi bậc đã trượt mở ra xong.
            if (_retractable != null && (!_retractable.IsExtended || !_retractable.IsFullySettled))
            {
                return;
            }

            if (!_hasCapturedRestPos)
            {
                _restWorldPos = transform.position;
                _hasCapturedRestPos = true;
            }

            if (IsPlayerStandingOnPlatform())
            {
                _crumbleRoutine = StartCoroutine(CrumbleAndRespawnRoutine());
            }
        }

        private bool IsPlayerStandingOnPlatform()
        {
            Bounds b = _collider.bounds;
            Vector3 p = _cachedPlayer.position;

            bool insideXZ = p.x >= b.min.x - 0.18f && p.x <= b.max.x + 0.18f &&
                            p.z >= b.min.z - 0.18f && p.z <= b.max.z + 0.18f;
            if (!insideXZ) return false;

            float footDeltaY = p.y - b.max.y;
            return footDeltaY >= -0.22f && footDeltaY <= 0.42f;
        }

        private IEnumerator CrumbleAndRespawnRoutine()
        {
            _isCrumbling = true;
            _restWorldPos = transform.position;

            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayCrumbleShake();
            }

            float delay = GameModeController.IsHardMode ? crumbleDelayHard : crumbleDelayNormal;
            float elapsed = 0f;
            while (elapsed < delay)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / delay);

                Vector3 jitter = new Vector3(
                    Mathf.Sin(elapsed * 52f) * shakeAmount,
                    Mathf.Cos(elapsed * 64f) * (shakeAmount * 0.45f),
                    Mathf.Sin(elapsed * 47f) * shakeAmount);
                transform.position = _restWorldPos + jitter;

                // Chớp vàng-đỏ tăng dần cường độ để báo hiệu rõ sắp rụng
                ApplyWarningEmission(Mathf.Lerp(0.6f, 2.2f, t) * (Mathf.Sin(elapsed * 26f) > 0f ? 1f : 0.35f));
                yield return null;
            }

            // Sập xuống & tắt collider + renderer
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayCrumbleBreak();
            }

            Vector3 breakCenter = _collider != null ? _collider.bounds.center : _restWorldPos;
            OnCrumbled?.Invoke(breakCenter);

            if (_collider != null) _collider.enabled = false;
            SetVisualsActive(false);
            transform.position = _restWorldPos + Vector3.down * 1.4f;

            yield return new WaitForSeconds(respawnDelay);

            // Hồi phục lại bậc sàn
            transform.position = _restWorldPos;
            ClearWarningEmission();
            SetVisualsActive(true);
            if (_collider != null) _collider.enabled = true;

            Vector3 respawnCenter = _collider != null ? _collider.bounds.center : _restWorldPos;
            OnRespawned?.Invoke(respawnCenter);

            _isCrumbling = false;
            _crumbleRoutine = null;
        }

        private void SetVisualsActive(bool active)
        {
            if (_renderer != null) _renderer.enabled = active;
            for (int i = 0; i < transform.childCount; i++)
            {
                transform.GetChild(i).gameObject.SetActive(active);
            }
        }

        private void ApplyWarningEmission(float intensity)
        {
            if (_renderer == null) return;
            _renderer.GetPropertyBlock(_mpb);
            _mpb.SetColor(BaseColorId, warningTint);
            _mpb.SetColor(EmissionColorId, warningTint * intensity);
            _renderer.SetPropertyBlock(_mpb);
        }

        private void ClearWarningEmission()
        {
            if (_renderer == null) return;
            _renderer.SetPropertyBlock(null);
        }

        private void OnDisable()
        {
            if (_crumbleRoutine != null)
            {
                StopCoroutine(_crumbleRoutine);
                _crumbleRoutine = null;
            }
            _isCrumbling = false;
        }
    }
}
