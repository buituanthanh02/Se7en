using Se7en.Audio;
using Se7en.CameraSystem;
using Se7en.Hazards;
using Se7en.Interaction;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Se7en.UI
{
    /// <summary>
    /// Quản lý giao diện HUD phong cách Roblox (tối giản góc màn hình, gắn WorldInteractPrompt 3D,
    /// nút Reset, bảng Death/Win và Pause/Settings Panel bấm Esc).
    /// </summary>
    public class HudController : MonoBehaviour
    {
        [Header("Tham chiếu gameplay")]
        [SerializeField] private PlayerInteractor playerInteractor;
        [SerializeField] private PlayerHealth playerHealth;
        [SerializeField] private ThirdPersonFreeCamera freeCamera;
        [SerializeField] private WorldInteractPrompt worldInteractPrompt;

        [Header("Thanh công cụ góc trên phải")]
        [SerializeField] private Button resetButton;
        [SerializeField] private Button pauseButton;

        [Header("Bảng trạng thái (Death / Win)")]
        [SerializeField] private GameObject statusPanel;
        [SerializeField] private Text statusTitleText;
        [SerializeField] private Button statusResetButton;

        [Header("Pause & Cài đặt (Esc)")]
        [SerializeField] private GameObject pausePanel;
        [SerializeField] private Slider volumeSlider;
        [SerializeField] private Text volumeValueText;
        [SerializeField] private Slider sensitivitySlider;
        [SerializeField] private Text sensitivityValueText;
        [SerializeField] private Toggle holdLeftMouseToggle;
        [SerializeField] private Button resumeButton;
        [SerializeField] private Button pauseResetButton;

        private bool _isPaused;

        private void OnEnable()
        {
            if (resetButton != null) resetButton.onClick.AddListener(HandleResetClicked);
            if (pauseButton != null) pauseButton.onClick.AddListener(TogglePause);
            if (statusResetButton != null) statusResetButton.onClick.AddListener(HandleResetClicked);
            if (resumeButton != null) resumeButton.onClick.AddListener(ResumeGame);
            if (pauseResetButton != null) pauseResetButton.onClick.AddListener(HandleResetClicked);

            if (volumeSlider != null) volumeSlider.onValueChanged.AddListener(HandleVolumeChanged);
            if (sensitivitySlider != null) sensitivitySlider.onValueChanged.AddListener(HandleSensitivityChanged);
            if (holdLeftMouseToggle != null) holdLeftMouseToggle.onValueChanged.AddListener(HandleCameraModeChanged);

            if (playerHealth != null)
            {
                playerHealth.OnDied += HandlePlayerDied;
                playerHealth.OnWon += HandlePlayerWon;
            }
        }

        private void OnDisable()
        {
            if (resetButton != null) resetButton.onClick.RemoveListener(HandleResetClicked);
            if (pauseButton != null) pauseButton.onClick.RemoveListener(TogglePause);
            if (statusResetButton != null) statusResetButton.onClick.RemoveListener(HandleResetClicked);
            if (resumeButton != null) resumeButton.onClick.RemoveListener(ResumeGame);
            if (pauseResetButton != null) pauseResetButton.onClick.RemoveListener(HandleResetClicked);

            if (volumeSlider != null) volumeSlider.onValueChanged.RemoveListener(HandleVolumeChanged);
            if (sensitivitySlider != null) sensitivitySlider.onValueChanged.RemoveListener(HandleSensitivityChanged);
            if (holdLeftMouseToggle != null) holdLeftMouseToggle.onValueChanged.RemoveListener(HandleCameraModeChanged);

            if (playerHealth != null)
            {
                playerHealth.OnDied -= HandlePlayerDied;
                playerHealth.OnWon -= HandlePlayerWon;
            }
        }

        private void Start()
        {
            Time.timeScale = 1f;
            _isPaused = false;

            if (freeCamera == null) freeCamera = FindObjectOfType<ThirdPersonFreeCamera>();
            if (worldInteractPrompt == null) worldInteractPrompt = FindObjectOfType<WorldInteractPrompt>(true);

            if (worldInteractPrompt != null && playerInteractor != null)
            {
                worldInteractPrompt.BindInteractor(playerInteractor);
            }

            if (statusPanel != null) statusPanel.SetActive(false);
            if (pausePanel != null) pausePanel.SetActive(false);

            if (freeCamera != null)
            {
                freeCamera.SetUiCursorMode(false);
            }

            SyncSettingsControls();
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                if (playerHealth != null && (playerHealth.IsDead || playerHealth.HasWon))
                {
                    return;
                }

                TogglePause();
            }
        }

        private void SyncSettingsControls()
        {
            float vol = AudioManager.Instance != null ? AudioManager.Instance.MasterVolume : AudioListener.volume;
            if (volumeSlider != null) volumeSlider.SetValueWithoutNotify(vol);
            UpdateVolumeText(vol);

            float sens = freeCamera != null ? freeCamera.SensitivityMultiplier : 1f;
            if (sensitivitySlider != null) sensitivitySlider.SetValueWithoutNotify(sens);
            UpdateSensitivityText(sens);

            if (holdLeftMouseToggle != null && freeCamera != null)
            {
                holdLeftMouseToggle.SetIsOnWithoutNotify(freeCamera.RequireHoldLeftMouse);
            }
        }

        private void TogglePause()
        {
            PlayUiClick();
            if (_isPaused)
            {
                ResumeGame();
            }
            else
            {
                _isPaused = true;
                Time.timeScale = 0f;
                SyncSettingsControls();
                if (pausePanel != null) pausePanel.SetActive(true);
                if (freeCamera != null) freeCamera.SetUiCursorMode(true);
            }
        }

        private void ResumeGame()
        {
            PlayUiClick();
            _isPaused = false;
            Time.timeScale = 1f;
            if (pausePanel != null) pausePanel.SetActive(false);
            if (freeCamera != null) freeCamera.SetUiCursorMode(false);
        }

        private void HandleVolumeChanged(float val)
        {
            if (AudioManager.Instance != null) AudioManager.Instance.SetMasterVolume(val);
            else AudioListener.volume = val;
            UpdateVolumeText(val);
        }

        private void HandleSensitivityChanged(float val)
        {
            if (freeCamera != null) freeCamera.SetSensitivityMultiplier(val);
            UpdateSensitivityText(val);
        }

        private void HandleCameraModeChanged(bool requireHold)
        {
            PlayUiClick();
            if (freeCamera != null) freeCamera.SetRequireHoldLeftMouse(requireHold);
        }

        private void UpdateVolumeText(float val)
        {
            if (volumeValueText != null) volumeValueText.text = Mathf.RoundToInt(val * 100f) + "%";
        }

        private void UpdateSensitivityText(float val)
        {
            if (sensitivityValueText != null) sensitivityValueText.text = val.ToString("F2") + "x";
        }

        private void HandlePlayerDied()
        {
            if (pausePanel != null) pausePanel.SetActive(false);
            if (statusPanel != null) statusPanel.SetActive(true);
            if (statusTitleText != null) statusTitleText.text = "BẠN ĐÃ THUA!\nChạm bẫy hoặc rơi xuống vực";
            if (freeCamera != null) freeCamera.SetUiCursorMode(true);
        }

        private void HandlePlayerWon()
        {
            if (pausePanel != null) pausePanel.SetActive(false);
            if (statusPanel != null) statusPanel.SetActive(true);
            if (statusTitleText != null) statusTitleText.text = "CHIẾN THẮNG!\nĐã vượt qua toàn bộ 2 phòng";
            if (freeCamera != null) freeCamera.SetUiCursorMode(true);
        }

        private void HandleResetClicked()
        {
            PlayUiClick();
            Time.timeScale = 1f;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            Scene current = SceneManager.GetActiveScene();
            SceneManager.LoadScene(current.buildIndex);
        }

        private void PlayUiClick()
        {
            if (AudioManager.Instance != null) AudioManager.Instance.PlayUiClick();
        }
    }
}
