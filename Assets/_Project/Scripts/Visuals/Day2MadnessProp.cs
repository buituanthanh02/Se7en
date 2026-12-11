using Se7en.Gameplay;
using UnityEngine;

namespace Se7en.Visuals
{
    /// <summary>
    /// Hiệu ứng hỗn mang tâm lý Ngày 2: làm các đồ vật trang trí (bàn ghế giữa lớp, đồng hồ, thùng rác,
    /// bút chì khổng lồ...) bay lơ lửng, trôi dạt, xoay méo và giật nhẹ bất thường như ảo giác.
    /// Chỉ kích hoạt khi GameModeController.IsHardMode = true (Ngày 1 giữ nguyên 100%).
    /// </summary>
    public class Day2MadnessProp : MonoBehaviour
    {
        [Tooltip("Độ cao bay lên trung bình trong Ngày 2 (mét). Đặt 0 cho vật gắn tường như bảng/đồng hồ.")]
        [SerializeField] private float floatLiftHeight = 1.1f;

        [Tooltip("Biên độ lắc trôi theo 3 trục (mét).")]
        [SerializeField] private Vector3 driftAmplitude = new Vector3(0.35f, 0.45f, 0.35f);

        [Tooltip("Tốc độ trôi bồng bềnh.")]
        [Min(0.1f)]
        [SerializeField] private float driftSpeed = 0.85f;

        [Tooltip("Tốc độ xoay hỗn loạn theo từng trục (độ/giây).")]
        [SerializeField] private Vector3 spinDegreesPerSecond = new Vector3(14f, 22f, -12f);

        [Tooltip("Bật chế độ giật nhẹ ngẫu nhiên (twitch) tạo cảm giác bất ổn tâm lý.")]
        [SerializeField] private bool enableHallucinationTwitch = true;

        [Tooltip("Tắt Collider khi vật bay lơ lửng để không bao giờ chặn/kẹt tuyến leo của người chơi.")]
        [SerializeField] private bool disableColliderInHardMode = true;

        private Vector3 _originPos;
        private Quaternion _originRot;
        private float _seed;
        private float _nextTwitchTime;
        private Vector3 _twitchOffset;
        private Quaternion _twitchRot = Quaternion.identity;
        private bool _activeMadness;

        private void Awake()
        {
            _originPos = transform.position;
            _originRot = transform.rotation;
            _seed = Mathf.Abs(transform.position.x * 13.7f + transform.position.z * 7.3f + transform.GetSiblingIndex() * 3.1f) % 100f;
        }

        private void Start()
        {
            _activeMadness = GameModeController.IsHardMode;
            if (!_activeMadness)
            {
                enabled = false;
                return;
            }

            if (disableColliderInHardMode)
            {
                Collider[] cols = GetComponentsInChildren<Collider>();
                for (int i = 0; i < cols.Length; i++)
                {
                    cols[i].enabled = false;
                }
            }

            _nextTwitchTime = Time.time + Random.Range(1.8f, 5.2f);
        }

        private void Update()
        {
            if (!_activeMadness || Time.timeScale <= 0.001f)
            {
                return;
            }

            float t = Time.time * driftSpeed + _seed;
            float nx = (Mathf.PerlinNoise(t, _seed * 0.17f) - 0.5f) * 2f;
            float ny = Mathf.Sin(t * 1.35f) * 0.65f + (Mathf.PerlinNoise(_seed * 0.23f, t * 0.8f) - 0.5f) * 0.7f;
            float nz = (Mathf.PerlinNoise(t * 0.9f, _seed * 0.31f) - 0.5f) * 2f;

            Vector3 drift = new Vector3(nx * driftAmplitude.x, floatLiftHeight + ny * driftAmplitude.y, nz * driftAmplitude.z);

            if (enableHallucinationTwitch && Time.time >= _nextTwitchTime)
            {
                _nextTwitchTime = Time.time + Random.Range(2.4f, 6.5f);
                _twitchOffset = Random.insideUnitSphere * 0.16f;
                _twitchRot = Quaternion.Euler(Random.Range(-12f, 12f), Random.Range(-16f, 16f), Random.Range(-12f, 12f));
            }
            else
            {
                _twitchOffset = Vector3.Lerp(_twitchOffset, Vector3.zero, Time.deltaTime * 9f);
                _twitchRot = Quaternion.Slerp(_twitchRot, Quaternion.identity, Time.deltaTime * 9f);
            }

            transform.position = _originPos + drift + _twitchOffset;

            Quaternion spin = Quaternion.Euler(
                spinDegreesPerSecond.x * Time.time,
                spinDegreesPerSecond.y * Time.time,
                spinDegreesPerSecond.z * Time.time);
            transform.rotation = spin * _originRot * _twitchRot;
        }
    }
}
