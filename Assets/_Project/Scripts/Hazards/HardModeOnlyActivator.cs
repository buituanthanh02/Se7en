using Se7en.Gameplay;
using UnityEngine;

namespace Se7en.Hazards
{
    /// <summary>
    /// Ẩn toàn bộ vật thể trang trí/ray dẫn hướng dành riêng cho Ngày 2 khi đang chơi ở Ngày 1.
    /// </summary>
    public class HardModeOnlyActivator : MonoBehaviour
    {
        private void Awake()
        {
            if (!GameModeController.IsHardMode)
            {
                gameObject.SetActive(false);
            }
        }
    }
}
