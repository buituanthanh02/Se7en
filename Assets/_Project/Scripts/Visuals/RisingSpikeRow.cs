using System.Collections.Generic;
using Se7en.Audio;
using Se7en.Gameplay;
using Se7en.Hazards;
using UnityEngine;

namespace Se7en.Visuals
{
    /// <summary>
    /// Hazard nhịp thứ ba (nhấp nhô trục Y): hàng cột nhọn nhô lên từ mặt sàn rồi rụt xuống theo chu kỳ cố định.
    /// Chu kỳ mặc định 4.0s (1.0s tắt hoàn toàn -> 1.0s nhô lên 0.6m -> 1.2s giữ -> 0.8s rụt xuống),
    /// dùng đúng pattern kinematic Rigidbody + Collider isTrigger + HazardZone để không bao giờ kẹt player.
    /// </summary>
    public class RisingSpikeRow : MonoBehaviour
    {
        public static readonly List<RisingSpikeRow> ActiveRows = new List<RisingSpikeRow>();

        [Header("Tham chiếu cụm cột nhọn di chuyển")]
        [Tooltip("Transform chứa các cột nhọn (cần gắn Rigidbody isKinematic + Collider isTrigger + HazardZone).")]
        [SerializeField] private Transform spikesMover;

        [Tooltip("Collider isTrigger gây sát thương (tắt hoàn toàn trong pha nghỉ 1s để người chơi đi qua an toàn).")]
        [SerializeField] private Collider hazardTriggerCollider;

        [Header("Nhịp nhấp nhô trục Y (Tổng chu kỳ = 4.0s ở Ngày 1)")]
        [Tooltip("Độ cao nhô tối đa theo trục Y (mét).")]
        [Min(0.15f)]
        [SerializeField] private float riseHeight = 0.60f;

        [Tooltip("Thời gian tắt hoàn toàn nằm dưới sàn trong mỗi chu kỳ ở Ngày 1 (giây).")]
        [Min(0.4f)]
        [SerializeField] private float offDuration = 1.0f;

        [Tooltip("Thời gian nhô từ mặt sàn lên đỉnh ở Ngày 1 (giây).")]
        [Min(0.2f)]
        [SerializeField] private float riseDuration = 1.0f;

        [Tooltip("Thời gian giữ ở đỉnh trước khi rụt xuống ở Ngày 1 (giây).")]
        [Min(0.2f)]
        [SerializeField] private float holdDuration = 1.2f;

        [Tooltip("Thời gian rụt xuống về mặt sàn ở Ngày 1 (giây).")]
        [Min(0.2f)]
        [SerializeField] private float retractDuration = 0.8f;

        [Tooltip("Độ lệch pha khởi đầu (0..1).")]
        [Range(0f, 1f)]
        [SerializeField] private float phaseOffset = 0f;

        [Header("Cấu hình Ngày 2 (Hard Mode)")]
        [Tooltip("Nếu bật, hazard chỉ xuất hiện trong Ngày 2 (mặc định tắt để bật cả Ngày 1 & Ngày 2).")]
        [SerializeField] private bool onlyInHardMode = false;

        [Tooltip("Hệ số tăng tốc độ chu kỳ trong Ngày 2 (mặc định 1.3x theo phiếu 005).")]
        [Range(1.0f, 2.5f)]
        [SerializeField] private float hardModeSpeedMultiplier = 1.3f;

        [Header("Âm thanh cảnh báo trước khi nhô")]
        [Tooltip("Phát SFX cảnh báo nhẹ ngay lúc cột bắt đầu nhô lên khi người chơi ở gần.")]
        [SerializeField] private bool enableWarningSfx = true;

        [Tooltip("Bán kính nghe cảnh báo (mét).")]
        [Min(1f)]
        [SerializeField] private float warningHearRange = 9.0f;

        private Rigidbody _moverRb;
        private Vector3 _retractedWorldPos;
        private float _elapsed;
        private int _lastRiseCycleIndex = -1;
        private Transform _cachedPlayer;

        public Vector3 CurrentWorldPosition => transform.position;
        public bool IsDangerousNow { get; private set; }
        public float CyclePeriod => offDuration + riseDuration + holdDuration + retractDuration;

        private void Awake()
        {
            if (spikesMover == null)
            {
                spikesMover = transform;
            }

            _moverRb = spikesMover.GetComponent<Rigidbody>();
            if (_moverRb != null)
            {
                _moverRb.isKinematic = true;
                _moverRb.useGravity = false;
                _moverRb.interpolation = RigidbodyInterpolation.Interpolate;
            }

            if (hazardTriggerCollider == null)
            {
                hazardTriggerCollider = spikesMover.GetComponent<Collider>();
            }

            if (hazardTriggerCollider != null)
            {
                hazardTriggerCollider.isTrigger = true;
            }

            _retractedWorldPos = spikesMover.position;

            if (onlyInHardMode && !GameModeController.IsHardMode)
            {
                gameObject.SetActive(false);
            }
        }

        private void OnEnable()
        {
            if (!ActiveRows.Contains(this))
            {
                ActiveRows.Add(this);
            }
        }

        private void OnDisable()
        {
            ActiveRows.Remove(this);
            IsDangerousNow = false;
        }

        private void Start()
        {
            PlayerHealth health = FindObjectOfType<PlayerHealth>();
            if (health != null)
            {
                _cachedPlayer = health.transform;
            }
        }

        private void FixedUpdate()
        {
            if (Time.timeScale <= 0.001f)
            {
                return;
            }

            float basePeriod = Mathf.Max(0.8f, CyclePeriod);
            float speedMult = GameModeController.IsHardMode ? hardModeSpeedMultiplier : 1f;
            float effectivePeriod = Mathf.Max(0.6f, basePeriod / Mathf.Max(0.5f, speedMult));

            _elapsed += Time.fixedDeltaTime;
            float totalCycles = (_elapsed / effectivePeriod) + phaseOffset;
            float cycleFrac = totalCycles - Mathf.Floor(totalCycles);
            float localTime = cycleFrac * basePeriod;

            float heightRatio;
            bool isRisingPhase = false;

            if (localTime < offDuration)
            {
                heightRatio = 0f;
            }
            else if (localTime < offDuration + riseDuration)
            {
                isRisingPhase = true;
                float t = (localTime - offDuration) / Mathf.Max(0.05f, riseDuration);
                heightRatio = Mathf.SmoothStep(0f, 1f, t);
            }
            else if (localTime < offDuration + riseDuration + holdDuration)
            {
                heightRatio = 1f;
            }
            else
            {
                float t = (localTime - (offDuration + riseDuration + holdDuration)) / Mathf.Max(0.05f, retractDuration);
                heightRatio = 1f - Mathf.SmoothStep(0f, 1f, t);
            }

            Vector3 nextPos = _retractedWorldPos + Vector3.up * (heightRatio * riseHeight);
            if (_moverRb != null)
            {
                _moverRb.MovePosition(nextPos);
            }
            else
            {
                spikesMover.position = nextPos;
            }

            // Chỉ bật sát thương khi cột đã nhô rõ (> 22%), tắt hoàn toàn suốt pha nghỉ 1s
            bool danger = heightRatio > 0.22f;
            IsDangerousNow = danger;
            if (hazardTriggerCollider != null && hazardTriggerCollider.enabled != danger)
            {
                hazardTriggerCollider.enabled = danger;
            }

            if (isRisingPhase)
            {
                int cycleIdx = Mathf.FloorToInt(totalCycles);
                if (cycleIdx != _lastRiseCycleIndex)
                {
                    _lastRiseCycleIndex = cycleIdx;
                    TryPlayRiseWarning();
                }
            }
        }

        private void TryPlayRiseWarning()
        {
            if (!enableWarningSfx || AudioManager.Instance == null || _cachedPlayer == null)
            {
                return;
            }

            float distSq = (_cachedPlayer.position - transform.position).sqrMagnitude;
            if (distSq <= warningHearRange * warningHearRange)
            {
                AudioManager.Instance.PlayHazardWarning();
            }
        }

        private void OnDrawGizmosSelected()
        {
            Vector3 origin = Application.isPlaying && spikesMover != null ? _retractedWorldPos : transform.position;
            Gizmos.color = new Color(1f, 0.23f, 0.19f, 0.85f);
            Gizmos.DrawWireCube(origin + Vector3.up * (riseHeight * 0.5f), new Vector3(0.45f, riseHeight, 2.2f));
        }
    }
}
