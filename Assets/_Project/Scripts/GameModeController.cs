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

        /// <summary>True khi người chơi đang ở vòng lặp Ngày 2 (độ khó cao hơn ở cả 2 phòng).</summary>
        public static bool IsHardMode => _isHardMode;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStaticsOnPlayStart()
        {
            // Xóa sạch trạng thái static khi bắt đầu phiên Play mới (kể cả khi tắt Domain Reload).
            _isHardMode = false;
            _nextLoadHardMode = false;
        }

        /// <summary>Đánh dấu lần load scene kế tiếp sẽ vào Ngày 2 (chỉ gọi từ nút Vào/Thử lại Ngày 2).</summary>
        public static void RequestHardModeForNextLoad()
        {
            _nextLoadHardMode = true;
        }

        /// <summary>Đánh dấu lần load scene kế tiếp về lại Ngày 1 bình thường (gọi từ mọi nút Reset).</summary>
        public static void RequestNormalModeForNextLoad()
        {
            _nextLoadHardMode = false;
        }

        private void Awake()
        {
            // Tiêu thụ cờ 1-lần ngay khi scene khởi chạy (chạy trước các MonoBehaviour khác nhờ ExecutionOrder -500).
            _isHardMode = _nextLoadHardMode;
            _nextLoadHardMode = false;
        }
    }
}
