using Se7en.Hazards;
using UnityEngine;

namespace Se7en.Visuals
{
    /// <summary>
    /// Vòng bóng tròn dưới chân Char9 (Drop Shadow Ring) giúp canh vị trí đáp khi nhảy platform/bẫy.
    /// Không có Collider; co nhỏ & mờ dần theo độ cao so với mặt sàn phía dưới; ẩn hoàn toàn khi chết.
    /// </summary>
    public class DropShadowRing : MonoBehaviour
    {
        [Header("Cấu hình bóng (đo theo bán kính mét)")]
        [Tooltip("Bán kính bóng khi đứng sát sàn (m).")]
        [SerializeField] private float groundedRadius = 0.50f;

        [Tooltip("Bán kính bóng khi nhảy cao hơn ngưỡng độ cao (m).")]
        [SerializeField] private float airRadius = 0.30f;

        [Tooltip("Độ đậm alpha khi đứng sát sàn.")]
        [SerializeField, Range(0f, 1f)] private float groundedAlpha = 0.50f;

        [Tooltip("Độ đậm alpha khi đang ở trên cao.")]
        [SerializeField, Range(0f, 1f)] private float airAlpha = 0.30f;

        [Tooltip("Độ cao (m) mà tại đó bóng thu nhỏ tối đa về airRadius & airAlpha.")]
        [SerializeField] private float maxHeightForScale = 1.50f;

        [Tooltip("Khoảng cách raycast tối đa xuống mặt sàn (m).")]
        [SerializeField] private float maxRayDistance = 12.0f;

        [Tooltip("Độ nâng nhỏ khỏi bề mặt sàn để tránh z-fighting (m).")]
        [SerializeField] private float surfaceOffset = 0.025f;

        [Tooltip("Độ cao gốc bắn tia tính từ chân nhân vật (m).")]
        [SerializeField] private float rayOriginHeight = 0.45f;

        [Tooltip("Layer sàn có thể hứng bóng.")]
        [SerializeField] private LayerMask groundMask = ~0;

        [Tooltip("Màu bóng gốc (nên giữ tối trung tính).")]
        [SerializeField] private Color shadowTint = new Color(0.03f, 0.05f, 0.08f, 1f);

        private PlayerHealth _playerHealth;
        private GameObject _shadowQuad;
        private Renderer _quadRenderer;
        private Material _runtimeMaterial;
        private Texture2D _runtimeTexture;
        private readonly RaycastHit[] _hitBuffer = new RaycastHit[16];

        private void Awake()
        {
            _playerHealth = GetComponent<PlayerHealth>();
            CreateShadowVisual();
        }

        private void CreateShadowVisual()
        {
            _runtimeTexture = GenerateSoftRingTexture(64);

            Shader shader = Shader.Find("Sprites/Default");
            if (shader == null)
            {
                shader = Shader.Find("Unlit/Transparent");
            }

            _runtimeMaterial = new Material(shader)
            {
                mainTexture = _runtimeTexture,
                color = new Color(shadowTint.r, shadowTint.g, shadowTint.b, groundedAlpha)
            };

            _shadowQuad = GameObject.CreatePrimitive(PrimitiveType.Quad);
            _shadowQuad.name = "Char9_DropShadowRing";
            _shadowQuad.hideFlags = HideFlags.DontSave;

            // Đảm bảo tuyệt đối không có Collider
            Collider col = _shadowQuad.GetComponent<Collider>();
            if (col != null)
            {
                Destroy(col);
            }

            _quadRenderer = _shadowQuad.GetComponent<Renderer>();
            if (_quadRenderer != null)
            {
                _quadRenderer.sharedMaterial = _runtimeMaterial;
                _quadRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                _quadRenderer.receiveShadows = false;
            }
        }

        private void LateUpdate()
        {
            if (_shadowQuad == null || _runtimeMaterial == null)
            {
                return;
            }

            if (_playerHealth != null && _playerHealth.IsDead)
            {
                if (_shadowQuad.activeSelf)
                {
                    _shadowQuad.SetActive(false);
                }
                return;
            }

            Vector3 origin = transform.position + Vector3.up * rayOriginHeight;
            int hitCount = Physics.RaycastNonAlloc(
                origin,
                Vector3.down,
                _hitBuffer,
                maxRayDistance + rayOriginHeight,
                groundMask,
                QueryTriggerInteraction.Ignore);

            bool foundGround = false;
            float bestDist = float.MaxValue;
            RaycastHit bestHit = default;

            for (int i = 0; i < hitCount; i++)
            {
                RaycastHit hit = _hitBuffer[i];
                if (hit.collider == null) continue;
                if (hit.transform == transform || hit.transform.IsChildOf(transform)) continue;

                if (hit.distance < bestDist)
                {
                    bestDist = hit.distance;
                    bestHit = hit;
                    foundGround = true;
                }
            }

            if (!foundGround)
            {
                if (_shadowQuad.activeSelf)
                {
                    _shadowQuad.SetActive(false);
                }
                return;
            }

            if (!_shadowQuad.activeSelf)
            {
                _shadowQuad.SetActive(true);
            }

            float heightAboveGround = Mathf.Max(0f, transform.position.y - bestHit.point.y);
            float t = Mathf.Clamp01(heightAboveGround / Mathf.Max(0.05f, maxHeightForScale));

            float radius = Mathf.Lerp(groundedRadius, airRadius, t);
            float alpha = Mathf.Lerp(groundedAlpha, airAlpha, t);
            float diameter = radius * 2f;

            _shadowQuad.transform.position = bestHit.point + bestHit.normal * surfaceOffset;
            _shadowQuad.transform.rotation = Quaternion.FromToRotation(Vector3.up, bestHit.normal) * Quaternion.Euler(90f, 0f, 0f);
            _shadowQuad.transform.localScale = new Vector3(diameter, diameter, 1f);

            Color c = shadowTint;
            c.a = alpha;
            _runtimeMaterial.color = c;
        }

        private static Texture2D GenerateSoftRingTexture(int size)
        {
            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear
            };

            float half = (size - 1) * 0.5f;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = (x - half) / half;
                    float dy = (y - half) / half;
                    float r = Mathf.Sqrt(dx * dx + dy * dy);

                    // Tâm tối mềm + viền vòng định vị mảnh rõ mép đáp
                    float core = Mathf.Clamp01(1f - Mathf.SmoothStep(0.15f, 0.96f, r)) * 0.82f;
                    float ring = Mathf.Exp(-Mathf.Pow((r - 0.84f) / 0.08f, 2f)) * 0.65f;
                    float edgeFade = 1f - Mathf.SmoothStep(0.92f, 1.0f, r);
                    float a = Mathf.Clamp01((core + ring) * edgeFade);

                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
                }
            }

            tex.Apply();
            return tex;
        }

        private void OnDestroy()
        {
            if (_shadowQuad != null) Destroy(_shadowQuad);
            if (_runtimeMaterial != null) Destroy(_runtimeMaterial);
            if (_runtimeTexture != null) Destroy(_runtimeTexture);
        }
    }
}
