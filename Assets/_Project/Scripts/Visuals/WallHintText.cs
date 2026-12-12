using Se7en.Gameplay;
using Se7en.Hazards;
using UnityEngine;
using UnityEngine.UI;

namespace Se7en.Visuals
{
    /// <summary>
    /// Quản lý 1 dòng chữ phấn viết tay dính sát tường (billboard TẮT):
    /// - Ngày 1: chữ phấn mờ dịu fade-in khi người chơi lại gần bán kính 3m.
    /// - Ngày 2 (IsHardMode): đổi sang chữ đỏ #FF3B30 + méo chữ (skew ~8°) + viền đỏ đậm.
    /// Dùng World-Space Canvas + UnityEngine.UI.Text (font LegacyRuntime) để giữ 100% dấu tiếng Việt sắc nét.
    /// </summary>
    public class WallHintText : MonoBehaviour
    {
        [Header("Tham chiếu UI trên tường")]
        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField] private Text hintText;
        [SerializeField] private Outline textOutline;
        [SerializeField] private Shadow textShadow;
        [SerializeField] private Image chalkPatchImage;
        [SerializeField] private TextSkewEffect skewEffect;

        [Header("Nội dung & màu Ngày 1 (Giấc mơ)")]
        [TextArea(1, 3)]
        [SerializeField] private string day1Message = "";
        [SerializeField] private Color day1Color = new Color(1.0f, 0.957f, 0.878f, 0.92f);
        [Range(0.15f, 0.45f)]
        [SerializeField] private float day1PatchAlpha = 0.28f;

        [Header("Nội dung & màu Ngày 2 (Ác mộng)")]
        [TextArea(1, 3)]
        [SerializeField] private string day2Message = "";
        [SerializeField] private Color day2Color = new Color(1.0f, 0.231f, 0.188f, 0.98f);
        [SerializeField] private Color day2OutlineColor = new Color(0.0f, 0.0f, 0.0f, 0.98f);
        [Range(0.15f, 0.45f)]
        [SerializeField] private float day2PatchAlpha = 0.30f;
        [SerializeField] private float day2SkewDegrees = 8f;

        [Header("Fade-in theo khoảng cách")]
        [Tooltip("Khoảng cách từ người chơi để dòng chữ bắt đầu hiện rõ (mét).")]
        [Min(1f)]
        [SerializeField] private float revealRadius = 4.5f;

        [Tooltip("Thời gian giữ chữ hiện tối thiểu sau khi người chơi bước vào bán kính (giây).")]
        [Min(0f)]
        [SerializeField] private float minVisibleHoldDuration = 1.6f;

        [Tooltip("Tốc độ mượt khi fade-in / fade-out.")]
        [Min(0.5f)]
        [SerializeField] private float fadeSpeed = 4.5f;

        private Transform _playerTransform;
        private float _currentAlpha;
        private float _targetMaxAlpha = 1f;
        private float _holdTimer;
        private Texture2D _patchTexture;
        private Sprite _patchSprite;

        private void Awake()
        {
            if (canvasGroup == null) canvasGroup = GetComponent<CanvasGroup>();
            if (hintText == null) hintText = GetComponentInChildren<Text>(true);
            if (textOutline == null && hintText != null) textOutline = hintText.GetComponent<Outline>();
            if (textShadow == null && hintText != null) textShadow = hintText.GetComponent<Shadow>();
            if (skewEffect == null && hintText != null) skewEffect = hintText.GetComponent<TextSkewEffect>();
            if (chalkPatchImage == null)
            {
                Transform patchT = transform.Find("ChalkPatch");
                if (patchT != null) chalkPatchImage = patchT.GetComponent<Image>();
            }

            InitChalkPatchSprite();
        }

        private void OnDestroy()
        {
            if (_patchSprite != null) Destroy(_patchSprite);
            if (_patchTexture != null) Destroy(_patchTexture);
        }

        private void Start()
        {
            PlayerHealth health = FindObjectOfType<PlayerHealth>();
            if (health != null)
            {
                _playerTransform = health.transform;
            }

            ApplyModeStyle(GameModeController.IsHardMode);

            // Kiểm tra khoảng cách ban đầu để chữ vùng spawn hiện mượt ngay khi vào game
            bool inside = IsPlayerInsideRevealRadius();
            if (inside)
            {
                _holdTimer = minVisibleHoldDuration;
            }

            _currentAlpha = inside ? _targetMaxAlpha : 0f;
            if (canvasGroup != null)
            {
                canvasGroup.alpha = _currentAlpha;
            }
        }

        private void InitChalkPatchSprite()
        {
            if (chalkPatchImage == null) return;
            chalkPatchImage.raycastTarget = false;
            if (chalkPatchImage.sprite != null) return;

            // Tạo nền phấn tối mờ mép mềm (soft feathered patch) để chữ đọc rõ trên cả tường sáng lẫn nền tím Ngày 2
            const int w = 64;
            const int h = 32;
            _patchTexture = new Texture2D(w, h, TextureFormat.RGBA32, false)
            {
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear
            };

            for (int y = 0; y < h; y++)
            {
                float ny = (y + 0.5f) / h * 2f - 1f;
                float edgeY = 1f - Mathf.SmoothStep(0.55f, 1.0f, Mathf.Abs(ny));
                for (int x = 0; x < w; x++)
                {
                    float nx = (x + 0.5f) / w * 2f - 1f;
                    float edgeX = 1f - Mathf.SmoothStep(0.68f, 1.0f, Mathf.Abs(nx));
                    float alpha = Mathf.Clamp01(edgeX * edgeY);
                    _patchTexture.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
                }
            }

            _patchTexture.Apply();
            _patchSprite = Sprite.Create(
                _patchTexture,
                new Rect(0, 0, w, h),
                new Vector2(0.5f, 0.5f));
            chalkPatchImage.sprite = _patchSprite;
        }

        private void ApplyModeStyle(bool isHardMode)
        {
            if (hintText == null) return;

            if (isHardMode)
            {
                hintText.text = day2Message;
                hintText.color = new Color(day2Color.r, day2Color.g, day2Color.b, 1f);
                hintText.fontStyle = FontStyle.Bold;
                _targetMaxAlpha = Mathf.Clamp(day2Color.a, 0.90f, 1f);

                if (textOutline != null)
                {
                    textOutline.enabled = true;
                    textOutline.effectColor = day2OutlineColor;
                    textOutline.effectDistance = new Vector2(1.9f, -1.9f);
                }

                if (textShadow != null)
                {
                    textShadow.enabled = true;
                    textShadow.effectColor = new Color(0f, 0f, 0f, 0.85f);
                    textShadow.effectDistance = new Vector2(2.4f, -2.4f);
                }

                if (chalkPatchImage != null)
                {
                    chalkPatchImage.color = new Color(0.03f, 0.02f, 0.05f, day2PatchAlpha);
                }

                if (skewEffect != null)
                {
                    skewEffect.enabled = true;
                    skewEffect.skewDegrees = day2SkewDegrees;
                }
            }
            else
            {
                hintText.text = day1Message;
                hintText.color = new Color(day1Color.r, day1Color.g, day1Color.b, 1f);
                hintText.fontStyle = FontStyle.BoldAndItalic;
                _targetMaxAlpha = Mathf.Clamp(day1Color.a, 0.85f, 1f);

                if (textOutline != null)
                {
                    textOutline.enabled = true;
                    textOutline.effectColor = new Color(0.04f, 0.05f, 0.08f, 0.82f);
                    textOutline.effectDistance = new Vector2(1.4f, -1.4f);
                }

                if (textShadow != null)
                {
                    textShadow.enabled = true;
                    textShadow.effectColor = new Color(0f, 0f, 0f, 0.78f);
                    textShadow.effectDistance = new Vector2(2.2f, -2.2f);
                }

                if (chalkPatchImage != null)
                {
                    chalkPatchImage.color = new Color(0.05f, 0.07f, 0.11f, day1PatchAlpha);
                }

                if (skewEffect != null)
                {
                    skewEffect.enabled = false;
                }
            }
        }

        private void LateUpdate()
        {
            if (canvasGroup == null || _playerTransform == null)
            {
                return;
            }

            bool inside = IsPlayerInsideRevealRadius();
            if (inside)
            {
                _holdTimer = minVisibleHoldDuration;
            }
            else if (_holdTimer > 0f)
            {
                _holdTimer = Mathf.Max(0f, _holdTimer - Time.unscaledDeltaTime);
            }

            float target = (inside || _holdTimer > 0f) ? _targetMaxAlpha : 0f;
            _currentAlpha = Mathf.MoveTowards(_currentAlpha, target, Time.unscaledDeltaTime * fadeSpeed);
            canvasGroup.alpha = _currentAlpha;
        }

        private bool IsPlayerInsideRevealRadius()
        {
            if (_playerTransform == null) return false;
            float distSq = (_playerTransform.position - transform.position).sqrMagnitude;
            return distSq <= revealRadius * revealRadius;
        }
    }
}
