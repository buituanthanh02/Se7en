using System.Collections;
using Se7en.Audio;
using Se7en.CameraSystem;
using Se7en.Gameplay;
using Se7en.Hazards;
using Se7en.Player;
using UnityEngine;
using UnityEngine.UI;

namespace Se7en.Visuals
{
    /// <summary>
    /// Chuỗi White-out thức giấc khi chạm GoalZone ở Ngày 2 (CHỈ chạy trong IsHardMode; Win Ngày 1 giữ nguyên 100%).
    /// Hook trực tiếp sau sự kiện PlayerHealth.OnWon, chỉ dùng Time.unscaledDeltaTime (không đụng Time.timeScale),
    /// khôi phục sạch âm lượng và dừng coroutine an toàn khi Reset/OnDestroy.
    /// </summary>
    public class AwakeningSequence : MonoBehaviour
    {
        [Header("Tham chiếu gameplay & UI")]
        [SerializeField] private PlayerHealth playerHealth;
        [SerializeField] private PlayerMovement playerMovement;
        [SerializeField] private Transform finishGateTarget;
        [SerializeField] private GameObject statusPanel;
        [SerializeField] private Image whiteoutOverlay;
        [SerializeField] private Text line1Text;
        [SerializeField] private Text line2Text;
        [SerializeField] private Text line3Text;
        [SerializeField] private Text line4Text;
        [SerializeField] private Text line5Text;

        [Header("Màu chữ trên nền trắng (tương phản cao, không xám nhạt)")]
        [SerializeField] private Color primaryInkColor = new Color(0.149f, 0.196f, 0.220f, 0.98f); // #263238
        [SerializeField] private Color emphasisInkColor = new Color(0.102f, 0.141f, 0.165f, 1.0f); // đậm nhất cho "Mình đã tỉnh dậy."
        [SerializeField] private Color epilogueInkColor = new Color(0.204f, 0.251f, 0.278f, 0.94f); // #344047

        [Header("Thông số nhịp Awakening (tổng <= 7.5s, dùng unscaled time)")]
        [Tooltip("Thời lượng Char9 tự tiến 2 bước về cổng khi vừa chạm GoalZone Ngày 2 (giây).")]
        [Min(0.2f)]
        [SerializeField] private float autoWalkDuration = 0.60f;

        [Tooltip("Tốc độ bước tiến nhẹ về cổng trong 0.6s đầu (m/s).")]
        [Min(0.5f)]
        [SerializeField] private float autoWalkSpeed = 2.1f;

        [Tooltip("Thời lượng fade trắng #FFFFFF từ 0 lên 1 (giây).")]
        [Min(0.5f)]
        [SerializeField] private float whiteoutFadeDuration = 1.50f;

        [Tooltip("Thời điểm phát chuông báo thức thức giấc trong đoạn fade trắng (giây).")]
        [Min(0.5f)]
        [SerializeField] private float bellTriggerTime = 1.25f;

        [Tooltip("Thời gian giữ màn trắng im lặng tuyệt đối sau khi trắng hoàn toàn (giây).")]
        [Min(0.4f)]
        [SerializeField] private float silenceHoldDuration = 0.85f;

        [Tooltip("Khoảng cách nhịp giữa các dòng kết để người chơi đọc rõ không cần pause (giây).")]
        [Min(0.4f)]
        [SerializeField] private float lineStaggerInterval = 0.85f;

        [Tooltip("Thời gian giữ đọc sau khi dòng cuối hiện lên trước khi mở panel Win (giây).")]
        [Min(0.5f)]
        [SerializeField] private float finalLineHoldDuration = 1.45f;

        [Tooltip("Độ mờ alpha của lớp trắng giữ lại phía sau bảng Win Ngày 2 (không chặn nút).")]
        [Range(0.1f, 0.6f)]
        [SerializeField] private float settledWhiteAlpha = 0.35f;

        private Coroutine _sequenceRoutine;
        private bool _isPlaying;

        private Text[] _lineTexts;
        private float[] _lineStartAlphas;

        public bool IsPlaying => _isPlaying;
        public float LastCompletedDuration { get; private set; }

        private void Awake()
        {
            _lineTexts = new[] { line1Text, line2Text, line3Text, line4Text, line5Text };
            _lineStartAlphas = new float[_lineTexts.Length];
            HideVisualsImmediate();
        }

        private void OnEnable()
        {
            if (playerHealth != null)
            {
                playerHealth.OnWon += HandlePlayerWon;
            }
        }

        private void OnDisable()
        {
            if (playerHealth != null)
            {
                playerHealth.OnWon -= HandlePlayerWon;
            }

            CleanupRoutineAndAudio();
        }

        private void OnDestroy()
        {
            CleanupRoutineAndAudio();
        }

        private void HandlePlayerWon()
        {
            // Tuyệt đối không ảnh hưởng tới Win Ngày 1 + Fake-Win 3 nhịp!
            if (!GameModeController.IsHardMode)
            {
                return;
            }

            if (_sequenceRoutine != null)
            {
                StopCoroutine(_sequenceRoutine);
            }

            _sequenceRoutine = StartCoroutine(AwakeningRoutine());
        }

        private IEnumerator AwakeningRoutine()
        {
            _isPlaying = true;
            float startUnscaled = Time.unscaledTime;

            // Khóa input di chuyển chắc chắn (PlayerHealth.Win đã khóa, giữ đồng bộ)
            if (playerMovement != null)
            {
                playerMovement.CanControl = false;
            }

            // Đưa overlay trắng lên trên cùng suốt quá trình white-out (che tạm StatusPanel cho tới sau dòng 3)
            if (whiteoutOverlay != null)
            {
                whiteoutOverlay.gameObject.SetActive(true);
                whiteoutOverlay.transform.SetAsLastSibling();
                whiteoutOverlay.raycastTarget = true;
                whiteoutOverlay.color = new Color(1f, 1f, 1f, 0f);
            }

            SetTextContentAndColor(line1Text, "…Tiếng chuông báo thức reo dồn dập.", primaryInkColor, 0f);
            SetTextContentAndColor(line2Text, "Mình giật mình mở mắt trên bàn làm việc.", primaryInkColor, 0f);
            SetTextContentAndColor(line3Text, "Mình đã tỉnh dậy.", emphasisInkColor, 0f);
            SetTextContentAndColor(line4Text, "Màn hình vẫn đang sáng — bài phải nộp vẫn còn dang dở.", epilogueInkColor, 0f);
            SetTextContentAndColor(line5Text, "Còn kịp. Bắt tay vào làm nốt bài nộp thôi!", epilogueInkColor, 0f);

            // Hướng tiến 2 bước về phía cổng FINISH
            Vector3 walkDir = Vector3.left;
            if (playerMovement != null && finishGateTarget != null)
            {
                Vector3 toGate = finishGateTarget.position - playerMovement.transform.position;
                toGate.y = 0f;
                if (toGate.sqrMagnitude > 0.01f)
                {
                    walkDir = toGate.normalized;
                }
            }

            // Giai đoạn 1 (0 -> fadeDur): 0.6s Char9 tự tiến 2 bước + fade trắng + giảm volume + phát chuông
            float elapsed = 0f;
            bool bellPlayed = false;
            float fadeDur = Mathf.Max(0.4f, whiteoutFadeDuration);
            float bellTime = Mathf.Clamp(bellTriggerTime, 0.2f, fadeDur);

            while (elapsed < fadeDur)
            {
                float dt = Time.unscaledDeltaTime;
                elapsed += dt;

                if (elapsed <= autoWalkDuration && playerMovement != null)
                {
                    playerMovement.AddExternalPlatformMotion(walkDir * (autoWalkSpeed * dt), groundedSupport: true);
                }

                float whiteT = Mathf.Clamp01(elapsed / fadeDur);
                if (whiteoutOverlay != null)
                {
                    whiteoutOverlay.color = new Color(1f, 1f, 1f, Mathf.SmoothStep(0f, 1f, whiteT));
                }

                if (!bellPlayed)
                {
                    float volT = Mathf.Clamp01(elapsed / bellTime);
                    if (AudioManager.Instance != null)
                    {
                        AudioManager.Instance.SetRuntimeVolumeMultiplier(Mathf.Lerp(1f, 0.30f, volT));
                    }

                    if (elapsed >= bellTime)
                    {
                        bellPlayed = true;
                        if (AudioManager.Instance != null)
                        {
                            AudioManager.Instance.SetRuntimeVolumeMultiplier(0.95f);
                            AudioManager.Instance.PlayWakeBell();
                        }
                    }
                }

                yield return null;
            }

            if (whiteoutOverlay != null)
            {
                whiteoutOverlay.color = Color.white;
            }

            // Giai đoạn 2: Giữ màn trắng im lặng tuyệt đối trước khi 5 dòng kết hiện lên
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.SetRuntimeVolumeMultiplier(0f);
            }
            yield return WaitUnscaled(silenceHoldDuration);

            // Giai đoạn 3: 3 nhịp chữ rõ mạch trên nền trắng (giữ hiện tích lũy để người chơi đọc trọn mạch không cần pause)
            // Nhịp 1 — Tiếng chuông: "…Tiếng chuông reo."
            StartCoroutine(FadeInToAlphaRoutine(line1Text, primaryInkColor.a, 0.22f));
            yield return WaitUnscaled(lineStaggerInterval);

            // Nhịp 2 — Ngủ quên -> Khai trường -> Tỉnh dậy
            StartCoroutine(FadeInToAlphaRoutine(line2Text, primaryInkColor.a, 0.22f));
            yield return WaitUnscaled(lineStaggerInterval);

            StartCoroutine(FadeInToAlphaRoutine(line3Text, emphasisInkColor.a, 0.22f));
            yield return WaitUnscaled(lineStaggerInterval * 0.90f);

            // Nhịp 3 — Dư âm mũ cao bồi -> Meta deadline
            StartCoroutine(FadeInToAlphaRoutine(line4Text, epilogueInkColor.a, 0.22f));
            yield return WaitUnscaled(lineStaggerInterval * 0.85f);

            StartCoroutine(FadeInToAlphaRoutine(line5Text, epilogueInkColor.a, 0.22f));
            yield return WaitUnscaled(finalLineHoldDuration);

            // Fade-out đồng loạt 5 dòng trước khi mở bảng Win Ngày 2
            yield return FadeOutAllLinesRoutine(0.24f);

            // Đảm bảo cả 5 dòng đã tắt hẳn
            SetAllLinesAlpha(0f);

            // Giai đoạn 4: Lùi overlay trắng xuống ngay dưới StatusPanel với alpha 0.35 (không chặn nút!)
            if (whiteoutOverlay != null)
            {
                if (statusPanel != null && whiteoutOverlay.transform.parent == statusPanel.transform.parent)
                {
                    int statusIdx = statusPanel.transform.GetSiblingIndex();
                    whiteoutOverlay.transform.SetSiblingIndex(Mathf.Max(0, statusIdx));
                }

                whiteoutOverlay.raycastTarget = false;
                whiteoutOverlay.color = new Color(1f, 1f, 1f, settledWhiteAlpha);
            }

            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.SetRuntimeVolumeMultiplier(1f);
            }

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            if (ThirdPersonFreeCamera.ActiveInstance != null)
            {
                ThirdPersonFreeCamera.ActiveInstance.SetUiCursorMode(true);
            }

            LastCompletedDuration = Time.unscaledTime - startUnscaled;
            _isPlaying = false;
            _sequenceRoutine = null;
        }

        private static IEnumerator WaitUnscaled(float seconds)
        {
            float t = 0f;
            while (t < seconds)
            {
                t += Time.unscaledDeltaTime;
                yield return null;
            }
        }

        private static IEnumerator FadeInToAlphaRoutine(Text txt, float targetAlpha, float fadeIn)
        {
            if (txt == null) yield break;

            float duration = Mathf.Max(0.05f, fadeIn);
            float t = 0f;
            while (t < duration)
            {
                t += Time.unscaledDeltaTime;
                SetTextAlpha(txt, Mathf.Lerp(0f, targetAlpha, Mathf.Clamp01(t / duration)));
                yield return null;
            }

            SetTextAlpha(txt, targetAlpha);
        }

        private IEnumerator FadeOutAllLinesRoutine(float fadeOut)
        {
            for (int i = 0; i < _lineTexts.Length; i++)
            {
                _lineStartAlphas[i] = _lineTexts[i] != null ? _lineTexts[i].color.a : 0f;
            }

            float duration = Mathf.Max(0.05f, fadeOut);
            float t = 0f;
            while (t < duration)
            {
                t += Time.unscaledDeltaTime;
                float k = 1f - Mathf.Clamp01(t / duration);
                for (int i = 0; i < _lineTexts.Length; i++)
                {
                    if (_lineTexts[i] != null) SetTextAlpha(_lineTexts[i], _lineStartAlphas[i] * k);
                }
                yield return null;
            }

            SetAllLinesAlpha(0f);
        }

        private void HideVisualsImmediate()
        {
            if (whiteoutOverlay != null)
            {
                whiteoutOverlay.raycastTarget = false;
                whiteoutOverlay.color = new Color(1f, 1f, 1f, 0f);
                whiteoutOverlay.gameObject.SetActive(false);
            }

            SetAllLinesAlpha(0f);
        }

        private void SetAllLinesAlpha(float alpha)
        {
            SetTextAlpha(line1Text, alpha);
            SetTextAlpha(line2Text, alpha);
            SetTextAlpha(line3Text, alpha);
            SetTextAlpha(line4Text, alpha);
            SetTextAlpha(line5Text, alpha);
        }

        private static void SetTextContentAndColor(Text txt, string content, Color baseColor, float alpha)
        {
            if (txt == null) return;
            txt.text = content;
            txt.color = new Color(baseColor.r, baseColor.g, baseColor.b, Mathf.Clamp01(alpha));
        }

        private static void SetTextAlpha(Text txt, float alpha)
        {
            if (txt == null) return;
            Color c = txt.color;
            c.a = Mathf.Clamp01(alpha);
            txt.color = c;
        }

        private void CleanupRoutineAndAudio()
        {
            StopAllCoroutines();
            _sequenceRoutine = null;
            _isPlaying = false;

            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.SetRuntimeVolumeMultiplier(1f);
            }
        }
    }
}
