using Se7en.Audio;
using Se7en.Gameplay;
using Se7en.Hazards;
using UnityEngine;

namespace Se7en.Visuals
{
    /// <summary>
    /// Vùng "tan vào sáng" trước cổng FINISH Ngày 2 (P1 — công thức Journey/LN2):
    /// Khi Char9 tiến gần cổng trong Ngày 2, fog lerp dần về trắng ấm #FFF4E0 + tăng mật độ ~30% trong 4s
    /// và giảm âm lượng môi trường về 50% trong 3s. Khôi phục sạch RenderSettings và volume khi Reset/OnDestroy.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public class DreamDissolveZone : MonoBehaviour
    {
        [Header("Hiệu ứng tan vào sáng (chỉ Ngày 2)")]
        [Tooltip("Màu sương trắng ấm đích (#FFF4E0) khi tiến sát cổng thức giấc.")]
        [SerializeField] private Color targetFogColor = new Color(1.0f, 0.957f, 0.878f, 1f);

        [Tooltip("Hệ số nhân mật độ sương mù khi tan vào sáng (~1.3x = tăng 30%).")]
        [Range(1.0f, 2.0f)]
        [SerializeField] private float fogDensityMultiplier = 1.30f;

        [Tooltip("Thời gian chuyển mượt màu & mật độ sương mù (giây).")]
        [Min(0.5f)]
        [SerializeField] private float fogLerpDuration = 4.0f;

        [Tooltip("Tỷ lệ âm lượng còn lại trong vùng tan sáng (0.5 = giảm 50%).")]
        [Range(0.2f, 1.0f)]
        [SerializeField] private float targetVolumeMultiplier = 0.50f;

        [Tooltip("Thời gian giảm dần âm lượng khi bước vào vùng tan sáng (giây).")]
        [Min(0.5f)]
        [SerializeField] private float volumeLerpDuration = 3.0f;

        private bool _origFogEnabled;
        private Color _origFogColor;
        private float _origFogDensity;
        private bool _capturedOriginals;

        private bool _hasEntered;
        private PlayerHealth _playerHealth;
        private Color _entryFogColor;
        private float _entryFogDensity;
        private float _dissolveElapsed;

        private void Awake()
        {
            Collider col = GetComponent<Collider>();
            if (col != null)
            {
                col.isTrigger = true;
            }

            // Lưu thông số gốc của scene trước khi Day2MadnessAtmosphere.Start() ghi đè
            _origFogEnabled = RenderSettings.fog;
            _origFogColor = RenderSettings.fogColor;
            _origFogDensity = RenderSettings.fogDensity;
            _capturedOriginals = true;
        }

        private void Start()
        {
            if (!GameModeController.IsHardMode)
            {
                enabled = false;
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (_hasEntered || !GameModeController.IsHardMode)
            {
                return;
            }

            PlayerHealth health = other.GetComponentInParent<PlayerHealth>();
            if (health == null)
            {
                return;
            }

            _playerHealth = health;
            _hasEntered = true;
            _dissolveElapsed = 0f;
            _entryFogColor = RenderSettings.fogColor;
            _entryFogDensity = Mathf.Max(0.004f, RenderSettings.fogDensity);
            RenderSettings.fog = true;
        }

        private void Update()
        {
            if (!_hasEntered || !GameModeController.IsHardMode)
            {
                return;
            }

            _dissolveElapsed += Time.unscaledDeltaTime;

            float fogT = Mathf.Clamp01(_dissolveElapsed / Mathf.Max(0.2f, fogLerpDuration));
            float smoothFogT = Mathf.SmoothStep(0f, 1f, fogT);
            RenderSettings.fogColor = Color.Lerp(_entryFogColor, targetFogColor, smoothFogT);
            RenderSettings.fogDensity = Mathf.Lerp(_entryFogDensity, _entryFogDensity * fogDensityMultiplier, smoothFogT);

            if (AudioManager.Instance != null && (_playerHealth == null || !_playerHealth.HasWon))
            {
                float volT = Mathf.Clamp01(_dissolveElapsed / Mathf.Max(0.2f, volumeLerpDuration));
                AudioManager.Instance.SetRuntimeVolumeMultiplier(Mathf.Lerp(1f, targetVolumeMultiplier, volT));
            }
        }

        private void OnDestroy()
        {
            if (_hasEntered && _capturedOriginals)
            {
                RenderSettings.fog = _origFogEnabled;
                RenderSettings.fogColor = _origFogColor;
                RenderSettings.fogDensity = _origFogDensity;
            }

            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.SetRuntimeVolumeMultiplier(1f);
            }
        }
    }
}
