using Se7en.Gameplay;
using Se7en.Hazards;
using UnityEngine;

namespace Se7en.Visuals
{
    /// <summary>
    /// Gắn và điều khiển VFX (ParticleSystem / TrailRenderer) theo từng loại hazard, Madness prop và cổng FINISH
    /// thông qua tham chiếu Inspector (tuyệt đối không gọi Find* và không Instantiate trong Update).
    /// Mọi ParticleSystem chỉ điều khiển bằng Play()/Stop()/Emit() và giới hạn maxParticles <= 60.
    /// </summary>
    public class HazardVfxBinder : MonoBehaviour
    {
        public enum BindMode
        {
            RotatingHazard,
            MovingHazardSweeper,
            CrumblingPlatform,
            Day2MadnessProp,
            FinishGateWinStream
        }

        [Header("Chế độ liên kết")]
        [Tooltip("Loại khoảnh khắc mà Binder này chịu trách nhiệm kích hoạt VFX.")]
        [SerializeField] private BindMode bindMode = BindMode.RotatingHazard;

        [Header("Nguồn sự kiện (gán trực tiếp qua Inspector)")]
        [Tooltip("Tham chiếu RotatingHazard khi dùng chế độ RotatingHazard.")]
        [SerializeField] private RotatingHazard rotatingHazard;

        [Tooltip("Tham chiếu MovingHazard khi dùng chế độ MovingHazardSweeper.")]
        [SerializeField] private MovingHazard movingHazard;

        [Tooltip("Tham chiếu CrumblingPlatform khi dùng chế độ CrumblingPlatform.")]
        [SerializeField] private CrumblingPlatform crumblingPlatform;

        [Tooltip("Tham chiếu Day2MadnessProp khi dùng chế độ Day2MadnessProp.")]
        [SerializeField] private Day2MadnessProp madnessProp;

        [Tooltip("Tham chiếu PlayerHealth để kích hoạt luồng confetti từ cổng FINISH khi Win.")]
        [SerializeField] private PlayerHealth playerHealth;

        [Header("VFX có sẵn (dùng Play()/Stop(), không Instantiate)")]
        [Tooltip("ParticleSystem chính (vòng dust ring rotor / gợn sàn sweeper / bụi sập crumble / bụi tím Madness / luồng confetti FINISH).")]
        [SerializeField] private ParticleSystem primaryParticles;

        [Tooltip("ParticleSystem phụ (ví dụ bụi hồi sinh của CrumblingPlatform hoặc luồng confetti cánh thứ hai).")]
        [SerializeField] private ParticleSystem secondaryParticles;

        [Tooltip("Các TrailRenderer gắn ở đầu cánh laser của RotatingHazard.")]
        [SerializeField] private TrailRenderer[] rotorTrails;

        [Header("Thông số cảm giác & giới hạn hạt")]
        [Tooltip("Số hạt phát ra mỗi lần burst cho sweeper gợn sàn hoặc crumble (luôn giới hạn <= 60).")]
        [Range(4, 60)]
        [SerializeField] private int burstParticleCount = 24;

        [Tooltip("Thời lượng duy trì burst gợn sàn của sweeper (giây) đồng bộ với tiếng warning.")]
        [Min(0.1f)]
        [SerializeField] private float sweeperBurstDuration = 0.30f;

        [Tooltip("Hệ số tăng độ sáng/số hạt cho luồng confetti cổng FINISH khi chiến thắng Ngày 2.")]
        [Range(1.0f, 1.8f)]
        [SerializeField] private float hardModeConfettiBrightness = 1.35f;

        [Tooltip("Độ lệch vị trí Y khi đặt gợn sàn dưới sweeper (mét).")]
        [SerializeField] private float floorOffsetY = -0.14f;

        private float _sweeperStopTimer;

        private void OnEnable()
        {
            if (bindMode == BindMode.MovingHazardSweeper && movingHazard != null)
            {
                movingHazard.OnSweepHalfCycle += HandleSweepHalfCycle;
            }

            if (bindMode == BindMode.CrumblingPlatform && crumblingPlatform != null)
            {
                crumblingPlatform.OnCrumbled += HandlePlatformCrumbled;
                crumblingPlatform.OnRespawned += HandlePlatformRespawned;
            }

            if (bindMode == BindMode.FinishGateWinStream && playerHealth != null)
            {
                playerHealth.OnWon += HandlePlayerWon;
            }
        }

        private void OnDisable()
        {
            if (movingHazard != null)
            {
                movingHazard.OnSweepHalfCycle -= HandleSweepHalfCycle;
            }

            if (crumblingPlatform != null)
            {
                crumblingPlatform.OnCrumbled -= HandlePlatformCrumbled;
                crumblingPlatform.OnRespawned -= HandlePlatformRespawned;
            }

            if (playerHealth != null)
            {
                playerHealth.OnWon -= HandlePlayerWon;
            }
        }

        private void Start()
        {
            switch (bindMode)
            {
                case BindMode.RotatingHazard:
                    bool rotorActive = rotatingHazard == null || rotatingHazard.gameObject.activeInHierarchy;
                    SetRotorVisualsActive(rotorActive);
                    break;

                case BindMode.MovingHazardSweeper:
                    StopParticleSafe(primaryParticles, clear: true);
                    break;

                case BindMode.CrumblingPlatform:
                    StopParticleSafe(primaryParticles, clear: true);
                    StopParticleSafe(secondaryParticles, clear: true);
                    break;

                case BindMode.Day2MadnessProp:
                    bool isHard = GameModeController.IsHardMode;
                    if (primaryParticles != null)
                    {
                        if (isHard && (madnessProp == null || madnessProp.gameObject.activeInHierarchy))
                        {
                            primaryParticles.Play();
                        }
                        else
                        {
                            primaryParticles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
                        }
                    }
                    break;

                case BindMode.FinishGateWinStream:
                    StopParticleSafe(primaryParticles, clear: true);
                    StopParticleSafe(secondaryParticles, clear: true);
                    break;
            }
        }

        private void Update()
        {
            if (bindMode == BindMode.MovingHazardSweeper && _sweeperStopTimer > 0f)
            {
                _sweeperStopTimer -= Time.deltaTime;
                if (_sweeperStopTimer <= 0f)
                {
                    StopParticleSafe(primaryParticles, clear: false);
                }
            }
        }

        private void SetRotorVisualsActive(bool active)
        {
            if (primaryParticles != null)
            {
                if (active) primaryParticles.Play();
                else primaryParticles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            }

            if (rotorTrails != null)
            {
                for (int i = 0; i < rotorTrails.Length; i++)
                {
                    if (rotorTrails[i] != null)
                    {
                        rotorTrails[i].emitting = active;
                        if (!active) rotorTrails[i].Clear();
                    }
                }
            }
        }

        private void HandleSweepHalfCycle(Vector3 worldPos)
        {
            if (primaryParticles == null) return;

            primaryParticles.transform.position = worldPos + new Vector3(0f, floorOffsetY, 0f);
            primaryParticles.Stop(true, ParticleSystemStopBehavior.StopEmitting);
            primaryParticles.Play();
            primaryParticles.Emit(Mathf.Clamp(burstParticleCount, 4, 60));
            _sweeperStopTimer = Mathf.Max(0.1f, sweeperBurstDuration);
        }

        private void HandlePlatformCrumbled(Vector3 breakCenter)
        {
            if (primaryParticles == null) return;

            primaryParticles.transform.position = breakCenter;
            primaryParticles.Stop(true, ParticleSystemStopBehavior.StopEmitting);
            primaryParticles.Play();
            primaryParticles.Emit(Mathf.Clamp(burstParticleCount, 4, 60));
        }

        private void HandlePlatformRespawned(Vector3 respawnCenter)
        {
            if (secondaryParticles == null) return;

            secondaryParticles.transform.position = respawnCenter;
            secondaryParticles.Stop(true, ParticleSystemStopBehavior.StopEmitting);
            secondaryParticles.Play();
            secondaryParticles.Emit(Mathf.Clamp(burstParticleCount, 4, 60));
        }

        private void HandlePlayerWon()
        {
            bool isHard = GameModeController.IsHardMode;
            TriggerConfettiStream(primaryParticles, isHard);
            TriggerConfettiStream(secondaryParticles, isHard);
        }

        private void TriggerConfettiStream(ParticleSystem ps, bool isHardMode)
        {
            if (ps == null) return;

            if (isHardMode)
            {
                var main = ps.main;
                main.startSpeedMultiplier *= Mathf.Lerp(1f, hardModeConfettiBrightness, 0.55f);
                main.startSizeMultiplier *= Mathf.Lerp(1f, hardModeConfettiBrightness, 0.35f);
                Color baseCol = main.startColor.color;
                Color brighter = new Color(
                    Mathf.Clamp01(baseCol.r * hardModeConfettiBrightness),
                    Mathf.Clamp01(baseCol.g * hardModeConfettiBrightness),
                    Mathf.Clamp01(baseCol.b * hardModeConfettiBrightness),
                    1f);
                if (main.startColor.mode == ParticleSystemGradientMode.Color)
                {
                    main.startColor = brighter;
                }
            }

            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            ps.Play();
            int count = isHardMode ? Mathf.Min(60, Mathf.RoundToInt(burstParticleCount * 1.25f)) : Mathf.Clamp(burstParticleCount, 12, 50);
            ps.Emit(count);
        }

        private static void StopParticleSafe(ParticleSystem ps, bool clear)
        {
            if (ps == null) return;
            ps.Stop(true, clear ? ParticleSystemStopBehavior.StopEmittingAndClear : ParticleSystemStopBehavior.StopEmitting);
        }
    }
}
