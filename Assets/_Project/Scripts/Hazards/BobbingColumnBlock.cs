using Se7en.Gameplay;
using Se7en.Player;
using UnityEngine;

namespace Se7en.Hazards
{
    /// <summary>
    /// Làm một khối/cột nhấp nhô lên xuống theo trục Y (và có thể xoay quanh tâm thật ở Ngày 2 cho cột trang trí).
    /// Chạy trước PlayerMovement để gửi độ dời Y và trạng thái bám sàn vào cùng 1 lệnh CharacterController.Move,
    /// đảm bảo nhân vật luôn nhảy (Space) nhạy 100% kể cả khi khối đang đi lên nhanh.
    /// </summary>
    [DefaultExecutionOrder(-20)]
    public class BobbingColumnBlock : MonoBehaviour
    {
        [Header("Chế độ kích hoạt")]
        [Tooltip("Nếu bật, khối chỉ nhấp nhô (và xoay) khi chơi Ngày 2; Ngày 1 đứng yên hoàn toàn.")]
        [SerializeField] private bool onlyInHardMode = false;

        [Tooltip("Nếu bật, sẽ di chuyển CharacterController cùng chiều Y khi người chơi đứng trên mặt khối.")]
        [SerializeField] private bool carryPlayerOnTop = true;

        [Header("Thông số nhấp nhô trục Y")]
        [Tooltip("Biên độ nhấp nhô về mỗi phía (mét) ở Ngày 1.")]
        [Min(0f)]
        [SerializeField] private float amplitudeNormal = 0.85f;

        [Tooltip("Biên độ nhấp nhô về mỗi phía (mét) ở Ngày 2.")]
        [Min(0f)]
        [SerializeField] private float amplitudeHard = 1.15f;

        [Tooltip("Chu kỳ trọn một nhịp lên-xuống (giây) ở Ngày 1.")]
        [Min(0.6f)]
        [SerializeField] private float cyclePeriodNormal = 3.6f;

        [Tooltip("Chu kỳ trọn một nhịp lên-xuống (giây) ở Ngày 2 (nhỏ hơn = nhanh và dồn dập hơn).")]
        [Min(0.5f)]
        [SerializeField] private float cyclePeriodHard = 2.4f;

        [Tooltip("Độ lệch pha khởi đầu (0..1) để các cột nhấp nhô tạo sóng lệch nhịp nhau.")]
        [Range(0f, 1f)]
        [SerializeField] private float phaseOffset = 0f;

        [Header("Hiệu ứng xoay ám ảnh Ngày 2 (dành cho cột nền/xung quanh)")]
        [Tooltip("Cho phép khối tự xoay chậm quanh tâm hình học của nó trong Ngày 2 (tắt cho cột tuyến đi chính).")]
        [SerializeField] private bool hauntedSpinInHardMode = false;

        [Tooltip("Tốc độ xoay ám ảnh theo 3 trục (độ/giây) trong Ngày 2.")]
        [SerializeField] private Vector3 hauntedSpinSpeed = new Vector3(0f, 22f, 0f);

        private Vector3 _originPosition;
        private Vector3 _initialBoundsCenter;
        private Collider _collider;
        private Renderer _renderer;
        private CharacterController _playerCc;
        private PlayerMovement _playerMovement;
        private float _elapsed;
        private float _lastOffsetY;
        private bool _isActiveMode;

        private void Awake()
        {
            _originPosition = transform.position;
            _collider = GetComponent<Collider>();
            _renderer = GetComponent<Renderer>();
            _initialBoundsCenter = _renderer != null
                ? _renderer.bounds.center
                : (_collider != null ? _collider.bounds.center : transform.position);
        }

        private void Start()
        {
            bool isHard = GameModeController.IsHardMode;
            _isActiveMode = !onlyInHardMode || isHard;
            if (!_isActiveMode)
            {
                enabled = false;
                return;
            }

            if (carryPlayerOnTop)
            {
                PlayerHealth health = FindObjectOfType<PlayerHealth>();
                if (health != null)
                {
                    _playerCc = health.GetComponent<CharacterController>();
                    _playerMovement = health.GetComponent<PlayerMovement>();
                }
            }

            // Đồng bộ vị trí khởi đầu theo phaseOffset để không bị nhảy bước ở frame đầu
            float amp = isHard ? amplitudeHard : amplitudeNormal;
            _lastOffsetY = Mathf.Sin(phaseOffset * Mathf.PI * 2f) * amp;
            transform.position = _originPosition + Vector3.up * _lastOffsetY;
        }

        private void Update()
        {
            if (!_isActiveMode || Time.timeScale <= 0.001f)
            {
                return;
            }

            bool isHard = GameModeController.IsHardMode;
            float amp = isHard ? amplitudeHard : amplitudeNormal;
            float period = Mathf.Max(0.4f, isHard ? cyclePeriodHard : cyclePeriodNormal);

            bool playerWasOnTop = carryPlayerOnTop && IsPlayerStandingOnTop();

            _elapsed += Time.deltaTime;
            float phase = (_elapsed / period) + phaseOffset;
            float newOffsetY = Mathf.Sin(phase * Mathf.PI * 2f) * amp;
            float deltaY = newOffsetY - _lastOffsetY;
            _lastOffsetY = newOffsetY;

            transform.position += Vector3.up * deltaY;

            if (playerWasOnTop && _playerCc != null && _playerCc.enabled)
            {
                if (_playerMovement != null)
                {
                    float upSpeed = Time.deltaTime > 0.0001f ? (deltaY / Time.deltaTime) : 0f;
                    _playerMovement.AddExternalPlatformMotion(new Vector3(0f, deltaY, 0f), groundedSupport: true, platformUpSpeed: upSpeed);
                }
                else if (Mathf.Abs(deltaY) > 0.00001f)
                {
                    _playerCc.Move(new Vector3(0f, deltaY, 0f));
                }
            }

            if (isHard && hauntedSpinInHardMode)
            {
                Vector3 currentCenter = _initialBoundsCenter + Vector3.up * newOffsetY;
                if (Mathf.Abs(hauntedSpinSpeed.y) > 0.01f)
                {
                    transform.RotateAround(currentCenter, Vector3.up, hauntedSpinSpeed.y * Time.deltaTime);
                }
                if (Mathf.Abs(hauntedSpinSpeed.x) > 0.01f)
                {
                    transform.RotateAround(currentCenter, Vector3.right, hauntedSpinSpeed.x * Time.deltaTime);
                }
                if (Mathf.Abs(hauntedSpinSpeed.z) > 0.01f)
                {
                    transform.RotateAround(currentCenter, Vector3.forward, hauntedSpinSpeed.z * Time.deltaTime);
                }
            }
        }

        private bool IsPlayerStandingOnTop()
        {
            if (_playerCc == null || _collider == null || !_collider.enabled)
            {
                return false;
            }

            Bounds b = _collider.bounds;
            Vector3 p = _playerCc.transform.position;

            bool insideXZ = p.x >= b.min.x - 0.22f && p.x <= b.max.x + 0.22f &&
                            p.z >= b.min.z - 0.22f && p.z <= b.max.z + 0.22f;
            if (!insideXZ)
            {
                return false;
            }

            float footDeltaY = p.y - b.max.y;
            return footDeltaY >= -0.38f && footDeltaY <= 0.48f;
        }
    }
}
