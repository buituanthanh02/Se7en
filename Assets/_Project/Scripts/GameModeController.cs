using UnityEngine;

namespace Se7en.Gameplay
{
    /// <summary>
    /// Quản lý trạng thái Ngày 1 (thường) và Ngày 2 (Hard Mode) xuyên qua 1 lần load scene.
    /// Dùng cờ 1-lần để bảo đảm nút Reset luôn trả về Ngày 1 (IsHardMode = false) và không bao giờ rò rỉ static.
    /// </summary>
    [DefaultExecutionOrder(-500)]
    public class GameModeController : MonoBehaviour
    {
        private static bool _isHardMode;
        private static bool _nextLoadHardMode;
        private static bool _skipMainMenuNextLoad;
        private static float _stageElapsedSeconds;

        /// <summary>True khi người chơi đang ở vòng lặp Màn 2 (chế độ hỗn mang / độ khó cao).</summary>
        public static bool IsHardMode => _isHardMode;

        /// <summary>True khi lần mở scene này cần hiện Main Menu (lần đầu mở game hoặc bấm Menu chính).</summary>
        public static bool ShouldShowMainMenu => !_skipMainMenuNextLoad && !_isHardMode;

        /// <summary>Tổng thời gian tích lũy để hoàn thành màn hiện tại (không reset khi chết, chỉ reset khi xong màn hoặc đổi màn).</summary>
        public static float StageElapsedSeconds => _stageElapsedSeconds;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStaticsOnPlayStart()
        {
            // Xóa sạch trạng thái static khi bắt đầu phiên Play mới (kể cả khi tắt Domain Reload).
            _isHardMode = false;
            _nextLoadHardMode = false;
            _skipMainMenuNextLoad = false;
            _stageElapsedSeconds = 0f;
        }

        public static void SaveStageElapsedSeconds(float seconds)
        {
            _stageElapsedSeconds = Mathf.Max(0f, seconds);
        }

        public static void ResetStageTimer()
        {
            _stageElapsedSeconds = 0f;
        }

        /// <summary>Đánh dấu lần load scene kế tiếp sẽ vào Ngày 2 (bỏ qua Main Menu).</summary>
        public static void RequestHardModeForNextLoad()
        {
            _nextLoadHardMode = true;
            _skipMainMenuNextLoad = true;
        }

        /// <summary>Đánh dấu lần load scene kế tiếp về Ngày 1 (Reset = vào thẳng gameplay, Menu chính = hiện Main Menu).</summary>
        public static void RequestNormalModeForNextLoad(bool showMainMenu = false)
        {
            _nextLoadHardMode = false;
            _skipMainMenuNextLoad = !showMainMenu;
        }

        private void Awake()
        {
            // Tiêu thụ cờ 1-lần ngay khi scene khởi chạy (chạy trước các MonoBehaviour khác nhờ ExecutionOrder -500).
            _isHardMode = _nextLoadHardMode;
            _nextLoadHardMode = false;
        }
    }
}
