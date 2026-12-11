using Se7en.Hazards;
using UnityEngine;

namespace Se7en.Visuals
{
    /// <summary>
    /// Vòng bóng tròn dưới chân Char9 (Drop Shadow Ring) giúp canh vị trí đáp khi nhảy platform/bẫy.
    /// Dùng SpriteRenderer (không Collider, không lỗi thiếu vertex color trên D3D11);
    /// co nhỏ & mờ dần theo độ cao so với mặt sàn phía dưới; ẩn hoàn toàn khi chết.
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
        [SerializeField] private float surfaceOffset = 0.03f;

        [Tooltip("Độ cao gốc bắn tia tính từ chân nhân vật (m).")]
        [SerializeField] private float rayOriginHeight = 0.45f;

        [Tooltip("Layer sàn có thể hứng bóng.")]
        [SerializeField] private LayerMask groundMask = ~0;

        [Tooltip("Màu bóng gốc (tối trung tính).")]
        [SerializeField] private Color shadowTint = new Color(0.02f, 0.04f, 0.08f, 1f);

        private PlayerHealth _playerHealth;
        private GameObject _shadowObj;
        private SpriteRenderer _spriteRenderer;
        private Texture2D _runtimeTexture;
        private Sprite _runtimeSprite;
        private readonly RaycastHit[] _hitBuffer = new RaycastHit[16];

        private void Awake()
        {
            _playerHealth = GetComponent<PlayerHealth>();
            CreateShadowVisual();
        }

        private void CreateShadowVisual()
        {
            const int texSize = 64;
            _runtimeTexture = GenerateSoftRingTexture(texSize);
            _runtimeSprite = Sprite.Create(
                _runtimeTexture,
                new Rect(0f, 0f, texSize, texSize),
                new Vector2(0.5f, 0.5f),
                texSize);

            _shadowObj = new GameObject("Char9_DropShadowRing");
            _shadowObj.hideFlags = HideFlags.DontSave;

            _spriteRenderer = _shadowObj.AddComponent<SpriteRenderer>();
            _spriteRenderer.sprite = _runtimeSprite;
            _spriteRenderer.color = new Color(shadowTint.r, shadowTint.g, shadowTint.b, groundedAlpha);
            _spriteRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            _spriteRenderer.receiveShadows = false;
            _spriteRenderer.sortingOrder = 2;
        }

        private void LateUpdate()
        {
            if (_shadowObj == null || _spriteRenderer == null)
            {
                return;
            }

            if (_playerHealth != null && _playerHealth.IsDead)
            {
                if (_shadowObj.activeSelf)
                {
                    _shadowObj.SetActive(false);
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
                if (_shadowObj.activeSelf)
                {
                    _shadowObj.SetActive(false);
                }
                return;
            }

            if (!_shadowObj.activeSelf)
            {
                _shadowObj.SetActive(true);
            }

            float heightAboveGround = Mathf.Max(0f, transform.position.y - bestHit.point.y);
            float t = Mathf.Clamp01(heightAboveGround / Mathf.Max(0.05f, maxHeightForScale));

            float radius = Mathf.Lerp(groundedRadius, airRadius, t);
            float alpha = Mathf.Lerp(groundedAlpha, airAlpha, t);
            float diameter = radius * 2f;

            _shadowObj.transform.position = bestHit.point + bestHit.normal * surfaceOffset;
            _shadowObj.transform.rotation = Quaternion.FromToRotation(Vector3.up, bestHit.normal) * Quaternion.Euler(90f, 0f, 0f);
            _shadowObj.transform.localScale = new Vector3(diameter, diameter, 1f);

            Color c = shadowTint;
            c.a = alpha;
            _spriteRenderer.color = c;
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

                    // Tâm tối mềm + viền vòng định vị rõ mép đáp
                    float core = (1f - SmoothRange(0.18f, 0.92f, r)) * 0.80f;
                    float ring = Mathf.Exp(-Mathf.Pow((r - 0.84f) / 0.075f, 2f)) * 0.90f;
                    float edgeFade = 1f - SmoothRange(0.92f, 1.0f, r);
                    float a = Mathf.Clamp01((core + ring) * edgeFade);

                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
                }
            }

            tex.Apply();
            return tex;
        }

        private static float SmoothRange(float edge0, float edge1, float x)
        {
            float t = Mathf.InverseLerp(edge0, edge1, x);
            return Mathf.SmoothStep(0f, 1f, t);
        }

        private void OnDestroy()
        {
            if (_shadowObj != null) Destroy(_shadowObj);
            if (_runtimeSprite != null) Destroy(_runtimeSprite);
            if (_runtimeTexture != null) Destroy(_runtimeTexture);
        }
    }
}
