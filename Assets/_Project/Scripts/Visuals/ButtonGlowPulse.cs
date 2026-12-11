using UnityEngine;

namespace Se7en.Visuals
{
    /// <summary>
    /// Hiệu ứng nhấp nháy phát sáng (emissive sine pulse) dùng MaterialPropertyBlock
    /// để không sinh bản sao Material lúc chạy (không rò bộ nhớ, giữ nguyên batching).
    /// </summary>
    [RequireComponent(typeof(Renderer))]
    public class ButtonGlowPulse : MonoBehaviour
    {
        private static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor");
        private static readonly int BaseColorId = Shader.PropertyToID("_Color");

        [Tooltip("Màu phát sáng chính (mặc định Cyan #38E8FF cho vật tương tác).")]
        [SerializeField] private Color glowColor = new Color(0.22f, 0.91f, 1.0f, 1f);

        [Tooltip("Chu kỳ nhấp nháy trọn một vòng sóng sine (giây).")]
        [Min(0.1f)]
        [SerializeField] private float cyclePeriod = 1.2f;

        [Tooltip("Cường độ phát sáng thấp nhất trong chu kỳ.")]
        [Range(0f, 4f)]
        [SerializeField] private float minIntensity = 0.6f;

        [Tooltip("Cường độ phát sáng cao nhất trong chu kỳ.")]
        [Range(0f, 4f)]
        [SerializeField] private float maxIntensity = 1.0f;

        [Tooltip("Nhân thêm độ sáng HDR để kích nhẹ Bloom khi bật Post-Processing.")]
        [Range(0.5f, 3f)]
        [SerializeField] private float hdrMultiplier = 1.6f;

        private Renderer _renderer;
        private MaterialPropertyBlock _mpb;
        private bool _pulseEnabled = true;

        private void Awake()
        {
            _renderer = GetComponent<Renderer>();
            _mpb = new MaterialPropertyBlock();
            ApplyEmission(maxIntensity);
        }

        private void Update()
        {
            if (!_pulseEnabled || _renderer == null)
            {
                return;
            }

            float phase = (Mathf.Sin(Time.time * (Mathf.PI * 2f / cyclePeriod)) + 1f) * 0.5f;
            float intensity = Mathf.Lerp(minIntensity, maxIntensity, phase);
            ApplyEmission(intensity);
        }

        /// <summary>Đổi màu phát sáng (ví dụ chuyển Cyan -> Xanh lá #2EE67B sau khi bấm nút).</summary>
        public void SetGlowState(Color newColor, bool enablePulse)
        {
            glowColor = newColor;
            _pulseEnabled = enablePulse;
            ApplyEmission(maxIntensity);
        }

        private void ApplyEmission(float intensity)
        {
            if (_renderer == null)
            {
                return;
            }

            if (_mpb == null)
            {
                _mpb = new MaterialPropertyBlock();
            }

            _renderer.GetPropertyBlock(_mpb);
            _mpb.SetColor(BaseColorId, glowColor);
            _mpb.SetColor(EmissionColorId, glowColor * (intensity * hdrMultiplier));
            _renderer.SetPropertyBlock(_mpb);
        }
    }
}
