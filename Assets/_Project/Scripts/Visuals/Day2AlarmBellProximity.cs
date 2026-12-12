using Se7en.Audio;
using Se7en.Gameplay;
using Se7en.Hazards;
using UnityEngine;

namespace Se7en.Visuals
{
    /// <summary>
    /// Tiếng chuông báo thức xuyên suốt Màn 2 (chỉ chạy trong IsHardMode):
    /// bắt đầu nhỏ và xa ở Phòng 1, càng tiến gần về phía Cổng sáng cuối đường thì reo càng lớn và gấp gáp hơn,
    /// rồi ngắt sạch khi chạm GoalZone để nhường chỗ cho hồi chuông thức giấc trong AwakeningSequence.
    /// </summary>
    [RequireComponent(typeof(AudioSource))]
    public class Day2AlarmBellProximity : MonoBehaviour
    {
        [Header("Tham chiếu mục tiêu")]
        [Tooltip("Điểm đích Cổng sáng (nếu để trống sẽ tự tìm GoalZone trong scene).")]
        [SerializeField] private Transform finishGoalTarget;

        [Header("Đường cong âm lượng chuông báo thức theo tiến độ tuyến Màn 2")]
        [Tooltip("Tọa độ X phân tách Phòng 1 và Phòng 2.")]
        [SerializeField] private float room2BoundaryX = 17.5f;

        [Tooltip("Tọa độ Z của cửa Vent 2 bước vào hành lang về Cổng sáng.")]
        [SerializeField] private float vent2TunnelMinZ = 14.0f;

        [Tooltip("Âm lượng nhỏ nhất khi đứng ở đầu Phòng 1 Màn 2.")]
        [Range(0f, 0.4f)]
        [SerializeField] private float minVolume = 0.09f;

        [Tooltip("Âm lượng lớn nhất ngay trước Cổng sáng Màn 2.")]
        [Range(0.3f, 1f)]
        [SerializeField] private float maxVolume = 0.94f;

        [Tooltip("Độ dốc tăng âm lượng khi áp sát cổng (lớn hơn 1 = tăng mạnh dần ở đoạn cuối).")]
        [Range(1f, 3f)]
        [SerializeField] private float proximityExponent = 1.65f;

        [Tooltip("Tốc độ mượt khi đổi âm lượng.")]
        [Min(1f)]
        [SerializeField] private float volumeLerpSpeed = 5f;

        private AudioSource _alarmSource;
        private PlayerHealth _playerHealth;
        private Transform _playerTransform;

        private void Awake()
        {
            _alarmSource = GetComponent<AudioSource>();
            _alarmSource.playOnAwake = false;
            _alarmSource.loop = true;
            _alarmSource.spatialBlend = 0f;
            _alarmSource.volume = 0f;
        }

        private void Start()
        {
            if (!GameModeController.IsHardMode)
            {
                enabled = false;
                return;
            }

            _playerHealth = FindObjectOfType<PlayerHealth>();
            if (_playerHealth != null)
            {
                _playerTransform = _playerHealth.transform;
            }

            if (finishGoalTarget == null)
            {
                GoalZone goal = FindObjectOfType<GoalZone>();
                if (goal != null)
                {
                    finishGoalTarget = goal.transform;
                }
            }

            if (AudioManager.Instance != null && AudioManager.Instance.AlarmClockLoopClip != null)
            {
                _alarmSource.clip = AudioManager.Instance.AlarmClockLoopClip;
                _alarmSource.Play();
            }
        }

        private void Update()
        {
            if (_alarmSource == null || _alarmSource.clip == null)
            {
                return;
            }

            bool shouldSilence =
                !GameModeController.IsHardMode ||
                Time.timeScale <= 0.001f ||
                _playerTransform == null ||
                finishGoalTarget == null ||
                (_playerHealth != null && (_playerHealth.IsDead || _playerHealth.HasWon));

            if (shouldSilence)
            {
                _alarmSource.volume = Mathf.MoveTowards(_alarmSource.volume, 0f, Time.unscaledDeltaTime * 8f);
                if (_alarmSource.volume <= 0.001f && _alarmSource.isPlaying)
                {
                    _alarmSource.Pause();
                }
                return;
            }

            if (!_alarmSource.isPlaying)
            {
                _alarmSource.UnPause();
                if (!_alarmSource.isPlaying)
                {
                    _alarmSource.Play();
                }
            }

            float routeProgress = ComputeRouteProgress(_playerTransform.position, finishGoalTarget.position);
            float shaped = Mathf.Pow(Mathf.Clamp01(routeProgress), proximityExponent);

            float targetVolume = Mathf.Lerp(minVolume, maxVolume, shaped);
            _alarmSource.volume = Mathf.MoveTowards(_alarmSource.volume, targetVolume, Time.unscaledDeltaTime * volumeLerpSpeed);
            // Tăng nhẹ pitch khi áp sát cổng để tạo cảm giác tiếng báo thức càng lúc càng gấp gáp
            _alarmSource.pitch = Mathf.Lerp(0.95f, 1.07f, shaped);
        }

        /// <summary>
        /// Tính tiến độ 0..1 tăng đều theo đường chạy hình chữ U (Phòng 1 -> Phòng 2 -> Hành lang Vent 2 -> Cổng sáng)
        /// để âm lượng chuông luôn lớn dần liên tục thay vì bị ảnh hưởng bởi khoảng cách chim bay qua tường.
        /// </summary>
        private float ComputeRouteProgress(Vector3 playerPos, Vector3 goalPos)
        {
            // Giai đoạn 3: Đã chui qua Vent 2 về phía Cổng sáng (x < room2BoundaryX và z >= vent2TunnelMinZ) -> 0.58 .. 1.00
            if (playerPos.x < room2BoundaryX && playerPos.z >= vent2TunnelMinZ)
            {
                float tunnelT = Mathf.InverseLerp(room2BoundaryX, goalPos.x + 1.5f, playerPos.x);
                return Mathf.Lerp(0.58f, 1.00f, Mathf.Clamp01(tunnelT));
            }

            // Giai đoạn 2: Đang ở Phòng 2 chạy từ nút Cyan (z ~ -18) lên cửa Vent 2 (z ~ 14.3) -> 0.22 .. 0.58
            if (playerPos.x >= room2BoundaryX)
            {
                float room2T = Mathf.InverseLerp(-18.0f, 14.3f, playerPos.z);
                return Mathf.Lerp(0.22f, 0.58f, Mathf.Clamp01(room2T));
            }

            // Giai đoạn 1: Đang ở Phòng 1 từ tủ đồ spawn (z ~ 5.2) sang cửa Vent 1 (x ~ 12, z ~ -8.4) -> 0.00 .. 0.22
            float room1T = Mathf.InverseLerp(5.2f, -8.4f, playerPos.z);
            return Mathf.Lerp(0.00f, 0.22f, Mathf.Clamp01(room1T));
        }

        private void OnDisable()
        {
            if (_alarmSource != null && _alarmSource.isPlaying)
            {
                _alarmSource.Stop();
            }
        }
    }
}
