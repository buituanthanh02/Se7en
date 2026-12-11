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

        public float MasterVolume => _masterVolume;

        private void Awake()
        {
            Instance = this;
            _sfxSource = GetComponent<AudioSource>();
            _sfxSource.playOnAwake = false;
            _sfxSource.spatialBlend = 0f;

            _masterVolume = PlayerPrefs.GetFloat(VolumePrefKey, 0.85f);
            AudioListener.volume = _masterVolume;
        }

        private void OnDestroy()
        {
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

        /// <summary>Tiếng chuông trường thức giấc (tái dùng winClip ở pitch 1.2, không thêm asset mới).</summary>
        public void PlayWakeBell()
        {
            PlayClip(winClip, 0.95f, 1.20f);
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
