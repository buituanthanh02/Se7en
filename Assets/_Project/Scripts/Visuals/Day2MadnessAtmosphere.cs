using Se7en.Audio;
using Se7en.CameraSystem;
using Se7en.Gameplay;
using Se7en.Hazards;
using UnityEngine;

namespace Se7en.Visuals
{
    /// <summary>
    /// Bầu không khí hỗn mang tâm lý cho Ngày 2: góc camera nghiêng Dutch-angle chao đảo nhẹ,
    /// FOV phập phồng, ánh sáng + sương mù u ám tím-đỏ, méo sắc độ (Hue Shift) trên bản clone runtime
    /// và tiếng thì thầm/kẽo kẹt thoảng qua ngẫu nhiên. Khôi phục sạch RenderSettings trong OnDestroy().
    /// </summary>
    public class Day2MadnessAtmosphere : MonoBehaviour
    {
        [Header("Méo góc nhìn Camera (Ngày 2)")]
        [Tooltip("Biên độ nghiêng góc Dutch-angle (độ). Giữ nhẹ (~2.8°) để tạo cảm giác bất ổn mà không chóng mặt.")]
        [Range(0f, 8f)]
        [SerializeField] private float rollAmplitude = 2.8f;

        [Tooltip("Biên độ phập phồng FOV (độ).")]
        [Range(0f, 8f)]
        [SerializeField] private float fovBreathingAmplitude = 2.6f;

        [Header("Méo màu & Ánh sáng u ám")]
        [Tooltip("Biên độ trượt Hue Shift chậm trên ColorGrading runtime (độ).")]
        [Range(0f, 45f)]
        [SerializeField] private float hueDriftAmplitude = 12f;

        [Tooltip("Giảm độ bão hòa màu trong Ngày 2.")]
        [SerializeField] private float saturationDrop = -12f;

        [Tooltip("Tăng độ tương phản gắt trong Ngày 2.")]
        [SerializeField] private float contrastBoost = 12f;

        [Tooltip("Đẩy thêm Vignette nền trong Ngày 2.")]
        [Range(0f, 0.25f)]
        [SerializeField] private float extraVignette = 0.06f;

        [Header("Âm thanh bất an thoảng qua")]
        [Tooltip("Khoảng thời gian nhỏ nhất giữa 2 tiếng kẽo kẹt/thì thầm (giây).")]
        [SerializeField] private float minWhisperInterval = 8f;

        [Tooltip("Khoảng thời gian lớn nhất giữa 2 tiếng kẽo kẹt/thì thầm (giây).")]
        [SerializeField] private float maxWhisperInterval = 14f;

        private PlayerHealth _playerHealth;
        private Light _directionalLight;

        // Lưu thông số gốc để trả sạch khi thoát Play Mode / chuyển scene
        private Color _origDirColor;
        private float _origDirIntensity;
        private Color _origFogColor;
        private float _origFogDensity;
        private Color _origAmbientSky;
        private Color _origAmbientEq;
        private Color _origAmbientGround;
        private bool _appliedRuntimeLook;
        private float _nextWhisperTime;

        private void Start()
        {
            if (!GameModeController.IsHardMode)
            {
                enabled = false;
                return;
            }

            _playerHealth = FindObjectOfType<PlayerHealth>();
            GameObject dirGo = GameObject.Find("Directional Light");
            if (dirGo != null)
            {
                _directionalLight = dirGo.GetComponent<Light>();
            }

            ApplyMadnessLightingAndFog();
            _nextWhisperTime = Time.time + Random.Range(4.5f, 8.5f);
        }

        private void ApplyMadnessLightingAndFog()
        {
            _origFogColor = RenderSettings.fogColor;
            _origFogDensity = RenderSettings.fogDensity;
            _origAmbientSky = RenderSettings.ambientSkyColor;
            _origAmbientEq = RenderSettings.ambientEquatorColor;
            _origAmbientGround = RenderSettings.ambientGroundColor;

            // Khí quyển u ám tím-đỏ đặc trưng cơn ác mộng nhưng giữ đủ fill/ambient để sàn, hazard & chữ tường luôn đọc rõ
            RenderSettings.fog = true;
            RenderSettings.fogColor = new Color(0.20f, 0.10f, 0.17f, 1f);
            RenderSettings.fogDensity = 0.0068f;
            RenderSettings.ambientSkyColor = new Color(0.54f, 0.40f, 0.50f);
            RenderSettings.ambientEquatorColor = new Color(0.36f, 0.25f, 0.34f);
            RenderSettings.ambientGroundColor = new Color(0.18f, 0.12f, 0.17f);

            if (_directionalLight != null)
            {
                _origDirColor = _directionalLight.color;
                _origDirIntensity = _directionalLight.intensity;
                _directionalLight.color = new Color(0.90f, 0.64f, 0.62f);
                _directionalLight.intensity = 0.96f;
            }

            _appliedRuntimeLook = true;
        }

        private void Update()
        {
            if (!GameModeController.IsHardMode || Time.timeScale <= 0.001f)
            {
                return;
            }

            if (_playerHealth != null && (_playerHealth.IsDead || _playerHealth.HasWon))
            {
                return;
            }

            float t = Time.time;
            // Sóng nghiêng Dutch-angle bất đối xứng + phập phồng FOV
            float roll = Mathf.Sin(t * 0.72f) * rollAmplitude + Mathf.Sin(t * 1.93f) * (rollAmplitude * 0.28f);
            float fovOffset = Mathf.Sin(t * 0.95f) * fovBreathingAmplitude;
            ThirdPersonFreeCamera.RequestMadnessVisuals(roll, fovOffset);

            if (_playerHealth != null)
            {
                float hue = Mathf.Sin(t * 0.42f) * hueDriftAmplitude;
                _playerHealth.SetMadnessPostEffects(hue, saturationDrop, contrastBoost, extraVignette);
            }

            // Thỉnh thoảng phát tiếng kẽo kẹt trầm méo + rung camera siêu nhẹ như ảo thanh
            if (t >= _nextWhisperTime)
            {
                _nextWhisperTime = t + Random.Range(minWhisperInterval, maxWhisperInterval);
                if (AudioManager.Instance != null)
                {
                    AudioManager.Instance.PlayMadnessWhisper();
                }
                ThirdPersonFreeCamera.RequestShake(0.18f, 0.055f);
            }
        }

        private void OnDestroy()
        {
            ThirdPersonFreeCamera.RequestMadnessVisuals(0f, 0f);

            if (!_appliedRuntimeLook)
            {
                return;
            }

            RenderSettings.fogColor = _origFogColor;
            RenderSettings.fogDensity = _origFogDensity;
            RenderSettings.ambientSkyColor = _origAmbientSky;
            RenderSettings.ambientEquatorColor = _origAmbientEq;
            RenderSettings.ambientGroundColor = _origAmbientGround;

            if (_directionalLight != null)
            {
                _directionalLight.color = _origDirColor;
                _directionalLight.intensity = _origDirIntensity;
            }
        }
    }
}
