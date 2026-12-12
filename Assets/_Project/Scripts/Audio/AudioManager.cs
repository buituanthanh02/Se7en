using UnityEngine;

namespace Se7en.Audio
{
    /// <summary>
    /// Quản lý phát toàn bộ hiệu ứng âm thanh (SFX) với độ trễ 0ms và lưu Master Volume vào PlayerPrefs.
    /// </summary>
    [RequireComponent(typeof(AudioSource))]
    public class AudioManager : MonoBehaviour
    {
        private const string VolumePrefKey = "Se7en_MasterVolume";

        public static AudioManager Instance { get; private set; }

        [Header("Danh sách SFX (Roblox 3-Tier Audio)")]
        [SerializeField] private AudioClip promptPopClip;
        [SerializeField] private AudioClip footstepClip;
        [SerializeField] private AudioClip jumpClip;
        [SerializeField] private AudioClip interactClickClip;
        [SerializeField] private AudioClip doorOpenClip;
        [SerializeField] private AudioClip platformSlideClip;
        [SerializeField] private AudioClip deathClip;
        [SerializeField] private AudioClip winClip;
        [SerializeField] private AudioClip uiClickClip;

        private AudioSource _sfxSource;
        private float _masterVolume = 0.85f;
        private float _runtimeVolumeMultiplier = 1f;
        private AudioClip _alarmClockLoopClip;
        private AudioClip _alarmWakeBurstClip;

        public float MasterVolume => _masterVolume;
        public AudioClip AlarmClockLoopClip => _alarmClockLoopClip;

        private void Awake()
        {
            Instance = this;
            _sfxSource = GetComponent<AudioSource>();
            _sfxSource.playOnAwake = false;
            _sfxSource.spatialBlend = 0f;

            _masterVolume = PlayerPrefs.GetFloat(VolumePrefKey, 0.85f);
            AudioListener.volume = _masterVolume;

            _alarmClockLoopClip = BuildAlarmClockClip(durationSeconds: 1.20f, ringFraction: 0.62f, clipName: "Procedural_AlarmLoop");
            _alarmWakeBurstClip = BuildAlarmClockClip(durationSeconds: 1.45f, ringFraction: 0.86f, clipName: "Procedural_AlarmWakeBurst");
        }

        private void OnDestroy()
        {
            if (_alarmClockLoopClip != null) Destroy(_alarmClockLoopClip);
            if (_alarmWakeBurstClip != null) Destroy(_alarmWakeBurstClip);

            if (Instance == this)
            {
                Instance = null;
            }
        }

        public void SetMasterVolume(float volume)
        {
            _masterVolume = Mathf.Clamp01(volume);
            AudioListener.volume = _masterVolume * _runtimeVolumeMultiplier;
            PlayerPrefs.SetFloat(VolumePrefKey, _masterVolume);
        }

        /// <summary>
        /// Điều chỉnh hệ số âm lượng tạm thời cho DreamDissolveZone / AwakeningSequence mà không ghi đè PlayerPrefs.
        /// </summary>
        public void SetRuntimeVolumeMultiplier(float multiplier)
        {
            _runtimeVolumeMultiplier = Mathf.Clamp01(multiplier);
            AudioListener.volume = _masterVolume * _runtimeVolumeMultiplier;
        }

        /// <summary>Tiếng chuông báo thức reo dồn dập khi thức giấc cuối Màn 2 (tổng hợp procedural, không cần asset ngoài).</summary>
        public void PlayWakeBell()
        {
            if (_alarmWakeBurstClip != null)
            {
                PlayClip(_alarmWakeBurstClip, 1.0f, 1.0f);
            }
            else
            {
                PlayClip(winClip, 0.95f, 1.20f);
            }
        }

        /// <summary>
        /// Tạo âm thanh đồng hồ báo thức chuông đôi kinh điển (reng-reng-reng dồn dập bằng búa gõ 20Hz + hòa âm kim loại).
        /// </summary>
        private static AudioClip BuildAlarmClockClip(float durationSeconds, float ringFraction, string clipName)
        {
            const int sampleRate = 44100;
            int totalSamples = Mathf.Max(1, Mathf.RoundToInt(durationSeconds * sampleRate));
            int ringSamples = Mathf.Clamp(Mathf.RoundToInt(totalSamples * ringFraction), 1, totalSamples);
            float[] data = new float[totalSamples];

            for (int i = 0; i < totalSamples; i++)
            {
                float t = (float)i / sampleRate;
                if (i >= ringSamples)
                {
                    // Đuôi ngân kim loại tắt nhanh trong khoảng nghỉ giữa các hồi chuông
                    float tailT = (float)(i - ringSamples) / sampleRate;
                    float tailEnv = Mathf.Exp(-tailT * 26f) * 0.25f;
                    data[i] = Mathf.Sin(2f * Mathf.PI * 2380f * t) * tailEnv;
                    continue;
                }

                // Nhịp búa gõ chuông báo thức (~20 nhịp/giây), tạo cảm giác "reng-reng-reng" rất rõ
                float hammerPhase = (t * 20f) % 1f;
                float strikeEnv = Mathf.Exp(-hammerPhase * 6.5f);
                float overallFadeIn = Mathf.Clamp01(t / 0.015f);
                float overallFadeOut = Mathf.Clamp01((ringSamples - i) / (sampleRate * 0.03f));

                // Các hòa âm đặc trưng của chuông đồng hồ báo thức kim loại
                float bell =
                    Mathf.Sin(2f * Mathf.PI * 2380f * t) * 0.48f +
                    Mathf.Sin(2f * Mathf.PI * 3560f * t) * 0.28f +
                    Mathf.Sin(2f * Mathf.PI * 4890f * t) * 0.16f +
                    Mathf.Sin(2f * Mathf.PI * 1190f * t) * 0.08f;

                data[i] = Mathf.Clamp(bell * (0.28f + 0.72f * strikeEnv) * overallFadeIn * overallFadeOut * 0.62f, -0.95f, 0.95f);
            }

            AudioClip clip = AudioClip.Create(clipName, totalSamples, 1, sampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        public void PlayPromptPop() => PlayClip(promptPopClip, 0.45f, Random.Range(0.97f, 1.05f));
        public void PlayFootstep() => PlayClip(footstepClip, 0.45f, Random.Range(0.92f, 1.08f));
        public void PlayJump() => PlayClip(jumpClip, 0.7f, Random.Range(0.95f, 1.05f));
        public void PlayInteractClick() => PlayClip(interactClickClip, 0.85f, 1f);
        public void PlayDoorOpen() => PlayClip(doorOpenClip, 0.92f, 1f);
        public void PlayPlatformSlide() => PlayClip(platformSlideClip, 0.78f, Random.Range(0.96f, 1.04f));
        public void PlayDeath() => PlayClip(deathClip, 0.95f, 1f);
        public void PlayWin() => PlayClip(winClip, 0.95f, 1f);
        public void PlayUiClick() => PlayClip(uiClickClip, 0.65f, 1f);

        /// <summary>Âm thanh rợn thắt cổ họng lúc Fake-Win hù (tái dùng clip có sẵn, hạ pitch trầm).</summary>
        public void PlayFakeWinScare()
        {
            // Dùng chung 1 pitch thấp trên _sfxSource để hai lớp âm trầm hòa nhịp (tránh ghi đè pitch giữa 2 PlayOneShot).
            PlayClip(deathClip, 0.90f, 0.54f);
            PlayClip(doorOpenClip, 0.50f, 0.54f);
        }

        /// <summary>Âm thanh cảnh báo nhẹ trước lượt quét của hazard động hoặc laser nhấp nháy.</summary>
        public void PlayHazardWarning()
        {
            PlayClip(interactClickClip != null ? interactClickClip : promptPopClip, 0.34f, 1.38f);
        }

        /// <summary>Âm thanh rung rạn nứt khi bậc sập chuẩn bị rơi.</summary>
        public void PlayCrumbleShake()
        {
            PlayClip(platformSlideClip != null ? platformSlideClip : interactClickClip, 0.60f, 1.32f);
        }

        /// <summary>Âm thanh sập đổ khi bậc rơi mất.</summary>
        public void PlayCrumbleBreak()
        {
            PlayClip(doorOpenClip != null ? doorOpenClip : deathClip, 0.72f, 0.72f);
        }

        /// <summary>Tiếng rít/rợn cao độ méo trong cao trào hù sang Ngày 2.</summary>
        public void PlayHorrorStinger()
        {
            PlayClip(deathClip, 0.95f, 0.42f);
            PlayClip(platformSlideClip, 0.65f, 0.42f);
        }

        /// <summary>Âm thanh méo mó thoáng qua ngẫu nhiên trong không khí hỗn mang Ngày 2.</summary>
        public void PlayMadnessWhisper()
        {
            AudioClip clip = Random.value > 0.5f ? doorOpenClip : platformSlideClip;
            PlayClip(clip, 0.24f, Random.Range(0.42f, 0.64f));
        }

        private void PlayClip(AudioClip clip, float volumeScale, float pitch)
        {
            if (clip == null || _sfxSource == null)
            {
                return;
            }

            _sfxSource.pitch = pitch;
            _sfxSource.PlayOneShot(clip, volumeScale);
        }
    }
}
