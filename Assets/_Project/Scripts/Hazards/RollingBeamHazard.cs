using Se7en.Gameplay;
using Se7en.Player;
using UnityEngine;

namespace Se7en.Hazards
{
    /// <summary>
    /// Thanh dầm/trụ xoay quanh trục dọc đi qua tâm hình học thật của mesh (hỗ trợ cả mesh FBX có pivot ở (0,0,0)).
    /// Chạy trước PlayerMovement để gửi lực trượt ngang + trạng thái bám sàn vào cùng 1 lệnh Move,
    /// giúp người chơi trượt thật mà vẫn nhảy (Space) nhạy không bị mất isGrounded.
    /// </summary>
    [DefaultExecutionOrder(-20)]
    public class RollingBeamHazard : MonoBehaviour
    {
        [Header("Thông số xoay quanh tâm thật")]
        [Tooltip("Trục xoay trong World Space dọc theo chiều dài thanh (mặc định trục X cho 2 thanh cầu trước Tea Table).")]
        [SerializeField] private Vector3 spinAxis = Vector3.right;

        [Tooltip("Tốc độ xoay ở Ngày 1 (độ/giây). Đổi dấu để đảo chiều lăn giữa 2 thanh song song.")]
        [SerializeField] private float degreesPerSecond = 58f;

        [Tooltip("Hệ số tăng tốc độ xoay và lực trượt trong Ngày 2.")]
        [Range(1.0f, 2.5f)]
        [SerializeField] private float hardModeMultiplier = 1.45f;

        [Header("Lực trượt đẩy người chơi ra mép")]
        [Tooltip("Tốc độ trượt tiếp tuyến cơ bản khi đứng trên thanh ở Ngày 1 (m/s).")]
        [Min(0f)]
        [SerializeField] private float tangentialSlideSpeed = 2.05f;

        [Tooltip("Lực trượt bổ sung khi nhân vật đứng lệch về phía mép thanh (m/s) giúp cảm giác trơn trượt thật hơn.")]
        [Min(0f)]
        [SerializeField] private float edgeSlipBonus = 1.15f;

        [Tooltip("Độ rộng vùng bắt chân theo trục trượt (mét) tính từ tâm thanh.")]
        [Min(0.2f)]
        [SerializeField] private float halfBeamWidth = 0.56f;

        private Vector3 _worldPivot;
        private Vector3 _normalizedAxis;
        private Vector3 _tangentDir;
        private Collider _collider;
        private Renderer _renderer;
        private CharacterController _playerCc;
        private PlayerMovement _playerMovement;

        public Vector3 WorldPivot => _worldPivot;

        private void Awake()
        {
            _collider = GetComponent<Collider>();
            _renderer = GetComponent<Renderer>();
            _worldPivot = _renderer != null
                ? _renderer.bounds.center
                : (_collider != null ? _collider.bounds.center : transform.position);

            _normalizedAxis = spinAxis.sqrMagnitude > 0.0001f ? spinAxis.normalized : Vector3.right;
            // Quy tắc bàn tay trái Unity: bề mặt phía trên (+Up) di chuyển theo Cross(axis, Up) khi quay góc dương
            _tangentDir = Vector3.Cross(_normalizedAxis, Vector3.up).normalized;
        }

        private void Start()
        {
            PlayerHealth health = FindObjectOfType<PlayerHealth>();
            if (health != null)
            {
                _playerCc = health.GetComponent<CharacterController>();
                _playerMovement = health.GetComponent<PlayerMovement>();
            }
        }

        private void Update()
        {
            if (Time.timeScale <= 0.001f)
            {
                return;
            }

            float mult = GameModeController.IsHardMode ? hardModeMultiplier : 1f;
            float speedDeg = degreesPerSecond * mult;

            // Xoay quanh tâm hình học thật của thanh (không xoay quanh gốc (0,0,0) của FBX!)
            transform.RotateAround(_worldPivot, _normalizedAxis, speedDeg * Time.deltaTime);

            ApplyRollingSlideToPlayer(speedDeg, mult);
        }

        private void ApplyRollingSlideToPlayer(float currentDegPerSec, float modeMultiplier)
        {
            if (_playerCc == null || !_playerCc.enabled || _collider == null || !_collider.enabled)
            {
                return;
            }

            Bounds b = _collider.bounds;
            Vector3 p = _playerCc.transform.position;

            bool insideXZ = p.x >= b.min.x - 0.18f && p.x <= b.max.x + 0.18f &&
                            p.z >= b.min.z - 0.18f && p.z <= b.max.z + 0.18f;
            if (!insideXZ)
            {
                return;
            }

            float footDeltaY = p.y - b.max.y;
            if (footDeltaY < -0.30f || footDeltaY > 0.48f)
            {
                return;
            }

            float sign = currentDegPerSec >= 0f ? 1f : -1f;
            Vector3 rollDir = _tangentDir * sign;

            // Độ lệch từ tâm thanh dọc theo hướng trượt: càng sát mép càng trượt mạnh ra ngoài
            Vector3 fromPivot = p - _worldPivot;
            float lateralOffset = Vector3.Dot(fromPivot, _tangentDir);
            float edgeRatio = Mathf.Clamp(lateralOffset / Mathf.Max(0.25f, halfBeamWidth), -1f, 1f);

            float baseSlide = tangentialSlideSpeed * modeMultiplier;
            float extraEdgeSlide = edgeSlipBonus * modeMultiplier * edgeRatio;

            Vector3 slideVel = rollDir * baseSlide + _tangentDir * extraEdgeSlide;
            if (_playerMovement != null)
            {
                _playerMovement.AddExternalPlatformMotion(slideVel * Time.deltaTime, groundedSupport: true, platformUpSpeed: 0f);
            }
            else
            {
                _playerCc.Move(slideVel * Time.deltaTime);
            }
        }
    }
}
