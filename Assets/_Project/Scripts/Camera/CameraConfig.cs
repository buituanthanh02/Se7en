using UnityEngine;

namespace Se7en.CameraSystem
{
    /// <summary>
    /// Chứa các thông số góc nhìn thứ 3 (Free Camera) để tinh chỉnh cảm giác xoay và follow.
    /// </summary>
    [CreateAssetMenu(fileName = "CameraConfig", menuName = "Se7en/Camera Config")]
    public class CameraConfig : ScriptableObject
    {
        [Header("Khoảng cách & Theo dõi")]
        [Tooltip("Khoảng cách mặc định từ tâm nhân vật đến camera.")]
        [Min(0.5f)]
        public float distance = 5.0f;

        [Tooltip("Khoảng cách tối thiểu khi camera bị tường ép lại.")]
        [Min(0.2f)]
        public float minDistance = 0.8f;

        [Tooltip("Độ mượt khi bám theo vị trí tâm nhân vật (nhỏ = bám sát hơn).")]
        [Range(0f, 0.5f)]
        public float followSmoothTime = 0.06f;

        [Header("Phòng 2 (Tỷ lệ toy-size)")]
        [Tooltip("Hệ số lùi camera khi vào Phòng 2 để khoe không gian khổng lồ (1.0 = tắt, 1.1 = lùi 10%).")]
        [Range(1.0f, 1.35f)]
        public float room2DistanceMultiplier = 1.10f;

        [Tooltip("Tọa độ X ranh giới bước sang Phòng 2.")]
        public float room2BoundaryX = 17.5f;

        [Tooltip("Tốc độ chuyển mượt khoảng cách camera giữa Phòng 1 và Phòng 2.")]
        [Min(0.5f)]
        public float distanceTransitionSpeed = 3.0f;

        [Header("Xoay chuột trái")]
        [Tooltip("Độ nhạy xoay ngang (Yaw) khi giữ và kéo chuột trái.")]
        [Min(0.1f)]
        public float yawSensitivity = 4.0f;

        [Tooltip("Độ nhạy xoay dọc (Pitch) khi giữ và kéo chuột trái.")]
        [Min(0.1f)]
        public float pitchSensitivity = 3.0f;

        [Tooltip("Góc nhìn ngước xuống thấp nhất (độ).")]
        [Range(-80f, 0f)]
        public float minPitch = -25f;

        [Tooltip("Góc nhìn từ trên xuống cao nhất (độ).")]
        [Range(5f, 85f)]
        public float maxPitch = 70f;

        [Tooltip("Góc Pitch khởi đầu khi mới vào màn.")]
        public float initialPitch = 20f;

        [Header("Tránh xuyên tường")]
        [Tooltip("Bán kính SphereCast kiểm tra vật cản phía sau camera.")]
        [Min(0.05f)]
        public float collisionRadius = 0.25f;

        [Tooltip("Khoảng đệm đẩy camera vào trong trước mặt tường.")]
        [Min(0f)]
        public float collisionOffset = 0.15f;

        [Tooltip("Layer vật cản camera (mặc định Default).")]
        public LayerMask collisionMask = 1;

        private void OnValidate()
        {
            if (minDistance > distance)
            {
                minDistance = distance;
            }

            if (minPitch > maxPitch)
            {
                minPitch = maxPitch - 5f;
            }
        }
    }
}
