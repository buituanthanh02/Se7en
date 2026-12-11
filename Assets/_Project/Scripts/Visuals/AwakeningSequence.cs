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

        [Header("Thông số nhịp Awakening (tổng <= 7.5s, dùng unscaled time)")]
        [Tooltip("Thời lượng Char9 tự tiến 2 bước về cổng khi vừa chạm GoalZone Ngày 2 (giây).")]
        [Min(0.2f)]
        [SerializeField] private float autoWalkDuration = 0.60f;

        [Tooltip("Tốc độ bước tiến nhẹ về cổng trong 0.6s đầu (m/s).")]
        [Min(0.5f)]
        [SerializeField] private float autoWalkSpeed = 2.1f;

        [Tooltip("Thời lượng fade trắng #FFFFFF từ 0 lên 1 (giây).")]
        [Min(0.5f)]
        [SerializeField] private float whiteoutFadeDuration = 1.80f;

        [Tooltip("Thời điểm giảm volume về 30% và vang tiếng chuông trường (giây).")]
        [Min(0.5f)]
        [SerializeField] private float bellTriggerTime = 1.50f;

        [Tooltip("Thời gian giữ màn trắng im lặng tuyệt đối sau khi trắng hoàn toàn (giây).")]
        [Min(0.4f)]
        [SerializeField] private float silenceHoldDuration = 1.20f;

        [Tooltip("Khoảng cách thời gian xuất hiện giữa từng dòng kết (giây).")]
        [Min(0.4f)]
        [SerializeField] private float lineStaggerInterval = 1.20f;

        [Tooltip("Thời gian giữ đọc sau khi dòng 3 hiện lên trước khi mở panel Win (giây).")]
        [Min(0.5f)]
        [SerializeField] private float finalLineHoldDuration = 1.20f;

        [Tooltip("Độ mờ alpha của lớp trắng giữ lại phía sau bảng Win Ngày 2 (không chặn nút).")]
        [Range(0.1f, 0.6f)]
        [SerializeField] private float settledWhiteAlpha = 0.35f;

        private Coroutine _sequenceRoutine;
        private bool _isPlaying;

        public bool IsPlaying => _isPlaying;
        public float LastCompletedDuration { get; private set; }

        private void Awake()
        {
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

            SetTextContentAndAlpha(line1Text, "…Tiếng chuông reo.", 0f);
            SetTextContentAndAlpha(line2Text, "Sáng hôm sau. Lớp học của em.", 0f);
            SetTextContentAndAlpha(
                line3Text,
                "Char9 vẫn đội mũ cao bồi khi bước vào lớp.\nPS: Hạn nộp bài là ngày mai — nhớ thức dậy đúng giờ.",
                0f);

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

            // Giai đoạn 1 (0 -> 1.8s): 0.6s Char9 tự tiến 2 bước + fade trắng 0 -> 1 + giảm volume về 30% trong 1.5s + phát chuông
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

            // Giai đoạn 2 (1.8s -> 3.0s): Giữ màn trắng 1.2s im lặng tuyệt đối
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.SetRuntimeVolumeMultiplier(0.05f);
            }
            yield return WaitUnscaled(silenceHoldDuration);

            // Giai đoạn 3 (3.0s -> ~6.9s): 3 dòng kết fade-in cách nhau 1.2s trên nền trắng
            // Dòng 1 bắt đầu tại t = 3.0s
            StartCoroutine(FadeTextRoutine(line1Text, 0.35f, lineStaggerInterval + 0.6f, 0.35f));
            yield return WaitUnscaled(lineStaggerInterval);

            // Dòng 2 bắt đầu tại t = 4.2s
            StartCoroutine(FadeTextRoutine(line2Text, 0.35f, lineStaggerInterval + 0.6f, 0.35f));
            yield return WaitUnscaled(lineStaggerInterval);

            // Dòng 3 bắt đầu tại t = 5.4s (giữ 1.45s rồi chìm)
            yield return FadeTextRoutine(line3Text, 0.38f, finalLineHoldDuration, 0.25f);

            // Đảm bảo cả 3 dòng đã tắt hẳn
            SetTextAlpha(line1Text, 0f);
            SetTextAlpha(line2Text, 0f);
            SetTextAlpha(line3Text, 0f);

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

        private static IEnumerator FadeTextRoutine(Text txt, float fadeIn, float hold, float fadeOut)
        {
            if (txt == null) yield break;

            float t = 0f;
            while (t < fadeIn)
            {
                t += Time.unscaledDeltaTime;
                SetTextAlpha(txt, Mathf.Clamp01(t / Mathf.Max(0.05f, fadeIn)));
                yield return null;
            }

            SetTextAlpha(txt, 1f);
            yield return WaitUnscaled(hold);

            t = 0f;
            while (t < fadeOut)
            {
                t += Time.unscaledDeltaTime;
                SetTextAlpha(txt, 1f - Mathf.Clamp01(t / Mathf.Max(0.05f, fadeOut)));
                yield return null;
            }

            SetTextAlpha(txt, 0f);
        }

        private void HideVisualsImmediate()
        {
            if (whiteoutOverlay != null)
            {
                whiteoutOverlay.raycastTarget = false;
                whiteoutOverlay.color = new Color(1f, 1f, 1f, 0f);
                whiteoutOverlay.gameObject.SetActive(false);
            }

            SetTextAlpha(line1Text, 0f);
            SetTextAlpha(line2Text, 0f);
            SetTextAlpha(line3Text, 0f);
        }

        private static void SetTextContentAndAlpha(Text txt, string content, float alpha)
        {
            if (txt == null) return;
            txt.text = content;
            SetTextAlpha(txt, alpha);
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
