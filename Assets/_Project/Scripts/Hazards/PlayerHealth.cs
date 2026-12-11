using System;
using System.Collections;
using Se7en.Audio;
using Se7en.CameraSystem;
using Se7en.Player;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

namespace Se7en.Hazards
{
    /// <summary>
    /// Quản lý trạng thái sống/chết và hoàn thành nhiệm vụ của Char9 kèm VFX, SFX, rung camera
    /// và Death Feedback phong cách Little Nightmares II (slow-mo ngắn + đẩy Vignette/Desaturation + flash viền đỏ).
    /// </summary>
    public class PlayerHealth : MonoBehaviour
    {
        [SerializeField] private PlayerMovement playerMovement;
        [SerializeField] private PlayerAnimation playerAnimation;

        [Header("VFX")]
        [SerializeField] private GameObject deathVfxPrefab;
        [SerializeField] private GameObject winVfxPrefab;

        [Header("Death Feedback (Little Nightmares II)")]
        [Tooltip("Tốc độ slow-motion ngay khi chạm bẫy / rơi hố.")]
        [SerializeField, Range(0.1f, 1f)] private float deathSlowMoScale = 0.30f;

        [Tooltip("Thời lượng giữ slow-motion theo thời gian thực (giây).")]
        [SerializeField] private float deathSlowMoDuration = 0.30f;

        [Tooltip("Thời gian trễ ngắn thêm trước khi mở bảng Death (tổng với slow-mo <= 0.6s).")]
        [SerializeField] private float deathPanelDelayAfterSlowMo = 0.12f;

        [Tooltip("Cường độ Vignette đích trong khoảnh khắc chết (~0.24 -> 0.45).")]
        [SerializeField, Range(0f, 1f)] private float deathVignetteIntensity = 0.45f;

        [Tooltip("Mức giảm Saturation của ColorGrading trong khoảnh khắc chết (điểm).")]
        [SerializeField] private float deathSaturationDrop = 25f;

        [Tooltip("PostProcessVolume toàn cục (để trống sẽ tự tìm trong scene và clone profile runtime).")]
        [SerializeField] private PostProcessVolume postProcessVolume;

        private bool _isDead;
        private bool _hasWon;
        private Coroutine _deathRoutine;

        private PostProcessProfile _originalProfile;
        private PostProcessProfile _runtimeProfile;
        private Vignette _runtimeVignette;
        private ColorGrading _runtimeColorGrading;
        private float _baseVignetteIntensity = 0.24f;
        private float _baseSaturation;
        private float _baseContrast;
        private float _baseHueShift;
        private float _madnessExtraVignette;
        private float _proximityExtraVignette;

        public event Action OnDeathImpactStarted;
        public event Action OnDied;
        public event Action OnWon;

        public bool IsDead => _isDead;
        public bool HasWon => _hasWon;

        private void Awake()
        {
            if (playerMovement == null)
            {
                playerMovement = GetComponent<PlayerMovement>();
            }

            if (playerAnimation == null)
            {
                playerAnimation = GetComponent<PlayerAnimation>();
            }
        }

        private void Start()
        {
            SetupRuntimePostProcessClone();
        }

        private void SetupRuntimePostProcessClone()
        {
            if (postProcessVolume == null)
            {
                postProcessVolume = FindObjectOfType<PostProcessVolume>();
            }

            if (postProcessVolume == null) return;

            _originalProfile = postProcessVolume.sharedProfile != null
                ? postProcessVolume.sharedProfile
                : postProcessVolume.profile;

            if (_originalProfile == null) return;

            // Clone profile ở runtime để tuyệt đối không làm bẩn asset Se7enPostProfile.asset trên đĩa
            _runtimeProfile = Instantiate(_originalProfile);
            _runtimeProfile.name = _originalProfile.name + "_RuntimeClone";
            postProcessVolume.profile = _runtimeProfile;

            if (_runtimeProfile.TryGetSettings(out _runtimeVignette))
            {
                _baseVignetteIntensity = _runtimeVignette.intensity.value;
            }

            if (_runtimeProfile.TryGetSettings(out _runtimeColorGrading))
            {
                _baseSaturation = _runtimeColorGrading.saturation.value;
                _baseContrast = _runtimeColorGrading.contrast.value;
                _baseHueShift = _runtimeColorGrading.hueShift.value;
            }
        }

        public void Die()
        {
            if (_isDead || _hasWon)
            {
                return;
            }

            _isDead = true;

            if (playerMovement != null)
            {
                playerMovement.CanControl = false;
            }

            if (playerAnimation != null)
            {
                playerAnimation.TriggerDeath();
            }

            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayDeath();
            }

            ThirdPersonFreeCamera.RequestShake(0.42f, 0.22f);

            if (deathVfxPrefab != null)
            {
                GameObject fx = Instantiate(deathVfxPrefab, transform.position + Vector3.up * 0.9f, Quaternion.identity);
                Destroy(fx, 3.0f);
            }

            OnDeathImpactStarted?.Invoke();

            if (_deathRoutine != null)
            {
                StopCoroutine(_deathRoutine);
            }
            _deathRoutine = StartCoroutine(DeathFeedbackRoutine());
        }

        private IEnumerator DeathFeedbackRoutine()
        {
            float slowDuration = Mathf.Max(0.05f, deathSlowMoDuration);
            float postDelay = Mathf.Max(0f, deathPanelDelayAfterSlowMo);

            Time.timeScale = Mathf.Clamp(deathSlowMoScale, 0.1f, 1f);

            float elapsed = 0f;
            while (elapsed < slowDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / slowDuration);
                ApplyDeathPostEffects(t);
                yield return null;
            }

            ApplyDeathPostEffects(1f);
            Time.timeScale = 1f;

            if (postDelay > 0f)
            {
                yield return new WaitForSecondsRealtime(postDelay);
            }

            _deathRoutine = null;
            OnDied?.Invoke();
        }

        private void ApplyDeathPostEffects(float blend)
        {
            if (_runtimeVignette != null)
            {
                _runtimeVignette.intensity.Override(Mathf.Lerp(_baseVignetteIntensity, deathVignetteIntensity, blend));
            }

            if (_runtimeColorGrading != null)
            {
                float targetSat = Mathf.Clamp(_baseSaturation - deathSaturationDrop, -100f, 100f);
                _runtimeColorGrading.saturation.Override(Mathf.Lerp(_baseSaturation, targetSat, blend));
            }
        }

        /// <summary>
        /// Đẩy nhẹ Vignette trên bản clone runtime khi hazard động quét sát người chơi (chỉ hoạt động khi đang sống).
        /// </summary>
        public void SetProximityVignetteBoost(float extraIntensity)
        {
            _proximityExtraVignette = Mathf.Max(0f, extraIntensity);
            if (_isDead || _hasWon || _runtimeVignette == null)
            {
                return;
            }

            float target = Mathf.Clamp01(_baseVignetteIntensity + _madnessExtraVignette + _proximityExtraVignette);
            _runtimeVignette.intensity.Override(target);
        }

        /// <summary>
        /// Áp hiệu ứng méo màu tâm lý (Hue shift / Contrast / Saturation / Vignette) trên bản clone runtime cho Ngày 2 & cảnh hù.
        /// </summary>
        public void SetMadnessPostEffects(float hueShiftDelta, float saturationDelta, float contrastDelta, float extraVignette)
        {
            _madnessExtraVignette = Mathf.Max(0f, extraVignette);
            if (_isDead)
            {
                return;
            }

            if (_runtimeVignette != null)
            {
                _runtimeVignette.intensity.Override(Mathf.Clamp01(_baseVignetteIntensity + _madnessExtraVignette + _proximityExtraVignette));
            }

            if (_runtimeColorGrading != null)
            {
                _runtimeColorGrading.hueShift.Override(Mathf.Clamp(_baseHueShift + hueShiftDelta, -180f, 180f));
                _runtimeColorGrading.saturation.Override(Mathf.Clamp(_baseSaturation + saturationDelta, -100f, 100f));
                _runtimeColorGrading.contrast.Override(Mathf.Clamp(_baseContrast + contrastDelta, -100f, 100f));
            }
        }

        public void Win()
        {
            if (_isDead || _hasWon)
            {
                return;
            }

            _hasWon = true;

            if (playerMovement != null)
            {
                playerMovement.CanControl = false;
            }

            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayWin();
            }

            if (winVfxPrefab != null)
            {
                GameObject fx = Instantiate(winVfxPrefab, transform.position + Vector3.up * 1.6f, Quaternion.identity);
                Destroy(fx, 5.0f);
            }

            OnWon?.Invoke();
        }

        private void OnDestroy()
        {
            Time.timeScale = 1f;

            if (postProcessVolume != null && _originalProfile != null)
            {
                postProcessVolume.sharedProfile = _originalProfile;
            }

            if (_runtimeProfile != null)
            {
                Destroy(_runtimeProfile);
                _runtimeProfile = null;
            }
        }
    }
}
