using UnityEngine;

namespace Se7en.Player
{
    /// <summary>
    /// Chứa các thông số điều khiển nhân vật để dễ cân chỉnh trong Inspector mà không cần sửa code.
    /// </summary>
    [CreateAssetMenu(fileName = "PlayerConfig", menuName = "Se7en/Player Config")]
    public class PlayerConfig : ScriptableObject
    {
        [Header("Di chuyển")]
        [Tooltip("Tốc độ chạy ngang của nhân vật (m/s).")]
        [Min(0.1f)]
        public float moveSpeed = 5.5f;

        [Tooltip("Tốc độ xoay thân nhân vật theo hướng di chuyển (độ/giây).")]
        [Min(60f)]
        public float rotationSpeed = 720f;

        [Tooltip("Hệ số điều khiển khi đang ở trên không (0 = không lái được, 1 = như dưới đất).")]
        [Range(0f, 1f)]
        public float airControlFactor = 0.85f;

        [Header("Nhảy & Trọng lực")]
        [Tooltip("Độ cao nhảy tối đa (đơn vị Unity).")]
        [Min(0.1f)]
        public float jumpHeight = 2.4f;

        [Tooltip("Gia tốc trọng lực (giá trị âm).")]
        public float gravity = -24f;

        [Tooltip("Thời gian ân hạn sau khi rời mép vẫn cho phép bấm nhảy (giây).")]
        [Range(0f, 0.3f)]
        public float coyoteTime = 0.12f;

        [Tooltip("Lực đẩy nhẹ xuống đất để CharacterController bám sàn ổn định.")]
        public float groundedStickVelocity = -2f;

        private void OnValidate()
        {
            if (gravity > -1f)
            {
                gravity = -1f;
            }
        }
    }
}
