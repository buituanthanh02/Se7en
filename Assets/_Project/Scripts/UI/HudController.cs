using System.Collections;
using Se7en.Audio;
using Se7en.CameraSystem;
using Se7en.Gameplay;
using Se7en.Hazards;
using Se7en.Interaction;
using Se7en.Player;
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
        [SerializeField] private Text statusResetButtonLabel;

        [Header("Harder Loop (Fake-Win & Ngày 2)")]
        [Tooltip("Nút to nổi bật 'Vào Ngày 2 →' (cũng dùng làm 'Thử lại Ngày 2' khi đang ở Ngày 2).")]
        [SerializeField] private Button statusDay2Button;

        [Tooltip("Text nhãn của nút Ngày 2.")]
        [SerializeField] private Text statusDay2ButtonLabel;

        [Tooltip("Thanh nhấn màu bên trái Objective Tracker (đổi sang màu vàng khi vào Ngày 2).")]
        [SerializeField] private Image objectiveAccentBar;

        [Tooltip("Icon chữ ký bóng ma nhỏ hiện trong Objective Tracker khi sang Ngày 2.")]
        [SerializeField] private Image objectiveGhostIcon;

        [Tooltip("Thời lượng rung camera khi chạy hiệu ứng hù (giây).")]
        [Min(0.1f)]
        [SerializeField] private float scareShakeDuration = 0.65f;

        [Tooltip("Cường độ rung camera khi chạy hiệu ứng hù.")]
        [Range(0.05f, 0.8f)]
        [SerializeField] private float scareShakeMagnitude = 0.26f;

        [Tooltip("Danh sách đèn nhấp nháy ngắn lúc hù (không nhấp nháy trong lúc chơi Ngày 2).")]
        [SerializeField] private Light[] scareFlickerLights;

        [Tooltip("Màu vàng nổi bật của Objective Tracker khi đang ở Ngày 2.")]
        [SerializeField] private Color hardModeObjectiveColor = new Color(1.0f, 0.85f, 0.28f, 1f);

        [Header("Main Menu & Màn hình hù (V2)")]
        [Tooltip("Panel Main Menu hiện khi mới mở game hoặc bấm Menu chính từ Pause.")]
        [SerializeField] private GameObject mainMenuPanel;

        [SerializeField] private Button mainMenuPlayButton;
        [SerializeField] private Button mainMenuSettingsButton;
        [SerializeField] private Button mainMenuQuitButton;

        [Tooltip("Nút quay về Main Menu đặt trong bảng Pause.")]
        [SerializeField] private Button pauseMainMenuButton;

        [Tooltip("Các cụm HUD gameplay sẽ ẩn tạm khi đang đứng ở Main Menu.")]
        [SerializeField] private GameObject[] gameplayHudGroups;

        [Tooltip("Tấm phủ toàn màn hình cho phân đoạn hù tâm lý khi bấm Tiếp tục sau khi thắng Ngày 1.")]
        [SerializeField] private Image horrorScareOverlay;

        [Tooltip("Dòng chữ glitch kinh dị chạy giữa màn hình trong lúc hù.")]
        [SerializeField] private Text horrorScareText;

        [Tooltip("Tổng thời lượng chuỗi hù đa nhịp trước khi hiện lời mời vào Ngày 2 (giây thực).")]
        [Min(1.2f)]
        [SerializeField] private float horrorSequenceDuration = 2.35f;

        [Header("Pause & Cài đặt (Esc)")]
        [SerializeField] private GameObject pausePanel;
        [SerializeField] private Slider volumeSlider;
        [SerializeField] private Text volumeValueText;
        [SerializeField] private Slider sensitivitySlider;
        [SerializeField] private Text sensitivityValueText;
        [SerializeField] private Toggle holdLeftMouseToggle;
        [SerializeField] private Button resumeButton;
        [SerializeField] private Button pauseResetButton;

        [Header("Death Feedback (Viền đỏ Flash)")]
        [Tooltip("Lớp phủ viền đỏ khi nhân vật chạm bẫy (raycastTarget = false).")]
        [SerializeField] private Image deathFlashOverlay;

        [Tooltip("Màu flash đỏ viền màn hình (#FF3B30).")]
        [SerializeField] private Color deathFlashColor = new Color(1.0f, 0.231f, 0.188f, 0.72f);

        [Tooltip("Thời lượng flash viền đỏ khi chết (giây thực).")]
        [SerializeField] private float deathFlashDuration = 0.22f;

        [Header("P2 Polish: Fade, Objective Tracker & Speedrun Timer")]
        [Tooltip("Tấm phủ đen toàn màn hình để fade-in lúc bắt đầu và fade-out lúc bấm Reset.")]
        [SerializeField] private Image screenFadeOverlay;

        [Tooltip("Thời lượng fade-in từ đen sang sáng lúc bắt đầu scene (giây).")]
        [SerializeField] private float fadeInDuration = 0.40f;

        [Tooltip("Thời lượng fade-out sang đen trước khi load lại scene lúc Reset (giây).")]
        [SerializeField] private float fadeOutDuration = 0.25f;

        [Tooltip("Text hiển thị 1 dòng mục tiêu hiện tại ở góc trên-trái.")]
        [SerializeField] private Text objectiveText;

        [Tooltip("Text hiển thị đồng hồ Speedrun dạng 00:00.0 ở góc trên-phải.")]
        [SerializeField] private Text speedrunTimerText;

        [Tooltip("Nút bấm mở platform ở Phòng 2 để cập nhật trạng thái Objective Tracker.")]
        [SerializeField] private PlatformButton room2PlatformButton;

        [Tooltip("Mốc tọa độ X phân tách Phòng 1 và Phòng 2 cho Objective Tracker.")]
        [SerializeField] private float room2BoundaryX = 17.5f;

        private bool _isPaused;
        private bool _isInMainMenu;
        private bool _settingsOpenedFromMainMenu;
        private bool _isResetting;
        private bool _awaitingHorrorTrigger;
        private float _elapsedRunSeconds;
        private int _lastObjectiveStage = -1;
        private PlayerMovement _playerMovement;
        private Coroutine _deathFlashRoutine;
        private Coroutine _fadeRoutine;
        private Coroutine _fakeWinRoutine;
        private Texture2D _edgeVignetteTexture;
        private Sprite _edgeVignetteSprite;

        private void OnEnable()
        {
            if (resetButton != null) resetButton.onClick.AddListener(HandleResetClicked);
            if (pauseButton != null) pauseButton.onClick.AddListener(TogglePause);
            if (statusResetButton != null) statusResetButton.onClick.AddListener(HandleResetClicked);
            if (statusDay2Button != null) statusDay2Button.onClick.AddListener(HandleDay2OrContinueClicked);
            if (resumeButton != null) resumeButton.onClick.AddListener(ResumeGame);
            if (pauseResetButton != null) pauseResetButton.onClick.AddListener(HandleResetClicked);
            if (pauseMainMenuButton != null) pauseMainMenuButton.onClick.AddListener(HandleReturnToMainMenuClicked);
            if (mainMenuPlayButton != null) mainMenuPlayButton.onClick.AddListener(HandleMainMenuPlayClicked);
            if (mainMenuSettingsButton != null) mainMenuSettingsButton.onClick.AddListener(HandleMainMenuSettingsClicked);
            if (mainMenuQuitButton != null) mainMenuQuitButton.onClick.AddListener(HandleMainMenuQuitClicked);

            if (volumeSlider != null) volumeSlider.onValueChanged.AddListener(HandleVolumeChanged);
            if (sensitivitySlider != null) sensitivitySlider.onValueChanged.AddListener(HandleSensitivityChanged);
            if (holdLeftMouseToggle != null) holdLeftMouseToggle.onValueChanged.AddListener(HandleCameraModeChanged);

            if (playerHealth != null)
            {
                playerHealth.OnDeathImpactStarted += HandleDeathImpactStarted;
                playerHealth.OnDied += HandlePlayerDied;
                playerHealth.OnWon += HandlePlayerWon;
            }

            ThirdPersonFreeCamera.OnCameraModeChanged += HandleExternalCameraModeChanged;
        }

        private void OnDisable()
        {
            if (resetButton != null) resetButton.onClick.RemoveListener(HandleResetClicked);
            if (pauseButton != null) pauseButton.onClick.RemoveListener(TogglePause);
            if (statusResetButton != null) statusResetButton.onClick.RemoveListener(HandleResetClicked);
            if (statusDay2Button != null) statusDay2Button.onClick.RemoveListener(HandleDay2OrContinueClicked);
            if (resumeButton != null) resumeButton.onClick.RemoveListener(ResumeGame);
            if (pauseResetButton != null) pauseResetButton.onClick.RemoveListener(HandleResetClicked);
            if (pauseMainMenuButton != null) pauseMainMenuButton.onClick.RemoveListener(HandleReturnToMainMenuClicked);
            if (mainMenuPlayButton != null) mainMenuPlayButton.onClick.RemoveListener(HandleMainMenuPlayClicked);
            if (mainMenuSettingsButton != null) mainMenuSettingsButton.onClick.RemoveListener(HandleMainMenuSettingsClicked);
            if (mainMenuQuitButton != null) mainMenuQuitButton.onClick.RemoveListener(HandleMainMenuQuitClicked);

            if (volumeSlider != null) volumeSlider.onValueChanged.RemoveListener(HandleVolumeChanged);
            if (sensitivitySlider != null) sensitivitySlider.onValueChanged.RemoveListener(HandleSensitivityChanged);
            if (holdLeftMouseToggle != null) holdLeftMouseToggle.onValueChanged.RemoveListener(HandleCameraModeChanged);

            if (playerHealth != null)
            {
                playerHealth.OnDeathImpactStarted -= HandleDeathImpactStarted;
                playerHealth.OnDied -= HandlePlayerDied;
                playerHealth.OnWon -= HandlePlayerWon;
            }

            ThirdPersonFreeCamera.OnCameraModeChanged -= HandleExternalCameraModeChanged;
        }

        private void Start()
        {
            Time.timeScale = 1f;
            _isPaused = false;
            _isResetting = false;
            _awaitingHorrorTrigger = false;
            _settingsOpenedFromMainMenu = false;
            _elapsedRunSeconds = GameModeController.StageElapsedSeconds;
            _lastObjectiveStage = -1;

            if (freeCamera == null) freeCamera = FindObjectOfType<ThirdPersonFreeCamera>();
            if (worldInteractPrompt == null) worldInteractPrompt = FindObjectOfType<WorldInteractPrompt>(true);
            if (room2PlatformButton == null) room2PlatformButton = FindObjectOfType<PlatformButton>();
            if (playerHealth != null) _playerMovement = playerHealth.GetComponent<PlayerMovement>();
            if (_playerMovement == null) _playerMovement = FindObjectOfType<PlayerMovement>();

            if (worldInteractPrompt != null && playerInteractor != null)
            {
                worldInteractPrompt.BindInteractor(playerInteractor);
            }

            if (statusPanel != null) statusPanel.SetActive(false);
            if (pausePanel != null) pausePanel.SetActive(false);
            if (horrorScareOverlay != null) horrorScareOverlay.gameObject.SetActive(false);

            InitDeathFlashOverlay();
            StartFadeIn();
            UpdateSpeedrunTimerDisplay();
            UpdateObjectiveTracker();
            SyncSettingsControls();

            bool showMenu = mainMenuPanel != null && GameModeController.ShouldShowMainMenu;
            SetMainMenuState(showMenu);
        }

        private void SetMainMenuState(bool showMenu)
        {
            _isInMainMenu = showMenu;
            if (mainMenuPanel != null) mainMenuPanel.SetActive(showMenu);

            if (gameplayHudGroups != null)
            {
                for (int i = 0; i < gameplayHudGroups.Length; i++)
                {
                    if (gameplayHudGroups[i] != null)
                    {
                        gameplayHudGroups[i].SetActive(!showMenu);
                    }
                }
            }

            if (_playerMovement != null)
            {
                _playerMovement.CanControl = !showMenu;
            }

            if (freeCamera != null)
            {
                freeCamera.SetMenuOrbitMode(showMenu);
                freeCamera.SetUiCursorMode(showMenu);
            }
        }

        private void HandleMainMenuPlayClicked()
        {
            PlayUiClick();
            GameModeController.ResetStageTimer();
            _elapsedRunSeconds = 0f;
            UpdateSpeedrunTimerDisplay();
            SetMainMenuState(false);
        }

        private void HandleMainMenuSettingsClicked()
        {
            PlayUiClick();
            _settingsOpenedFromMainMenu = true;
            if (mainMenuPanel != null) mainMenuPanel.SetActive(false);
            SyncSettingsControls();
            if (pausePanel != null) pausePanel.SetActive(true);
        }

        private void HandleMainMenuQuitClicked()
        {
            PlayUiClick();
            Application.Quit();
        }

        private void HandleReturnToMainMenuClicked()
        {
            GameModeController.ResetStageTimer();
            GameModeController.RequestNormalModeForNextLoad(showMainMenu: true);
            ReloadCurrentScene();
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                if (_isInMainMenu)
                {
                    if (_settingsOpenedFromMainMenu) ResumeGame();
                    return;
                }

                if (!_isResetting && _fakeWinRoutine == null && (playerHealth == null || (!playerHealth.IsDead && !playerHealth.HasWon)))
                {
                    TogglePause();
                }
            }

            bool isRunning = !_isInMainMenu && !_isPaused && !_isResetting && (playerHealth == null || (!playerHealth.IsDead && !playerHealth.HasWon));
            if (isRunning)
            {
                _elapsedRunSeconds += Time.deltaTime;
                UpdateSpeedrunTimerDisplay();
            }

            UpdateObjectiveTracker();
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
            if (_settingsOpenedFromMainMenu)
            {
                _settingsOpenedFromMainMenu = false;
                if (pausePanel != null) pausePanel.SetActive(false);
                if (mainMenuPanel != null) mainMenuPanel.SetActive(true);
                return;
            }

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
            if (_fakeWinRoutine != null)
            {
                StopCoroutine(_fakeWinRoutine);
                _fakeWinRoutine = null;
            }

            if (pausePanel != null) pausePanel.SetActive(false);
            if (statusPanel != null) statusPanel.SetActive(true);

            if (GameModeController.IsHardMode)
            {
                if (statusTitleText != null)
                {
                    statusTitleText.text = "CHƯA TỈNH ĐƯỢC! (Màn 2)\nChạm bẫy hoặc rơi xuống vực";
                }
                ConfigureStatusButtons(showDay2Button: true, day2Label: "Thử lại Màn 2", resetLabel: "Về Màn 1 (Reset)");
            }
            else
            {
                if (statusTitleText != null)
                {
                    statusTitleText.text = "BẠN ĐÃ THUA!\nChạm bẫy hoặc rơi xuống vực";
                }
                ConfigureStatusButtons(showDay2Button: false, day2Label: "Vào Màn 2 →", resetLabel: "Thử lại (Reset)");
            }

            if (freeCamera != null) freeCamera.SetUiCursorMode(true);
        }

        private void HandlePlayerWon()
        {
            UpdateSpeedrunTimerDisplay();
            UpdateObjectiveTracker();
            if (pausePanel != null) pausePanel.SetActive(false);
            if (statusPanel != null) statusPanel.SetActive(true);
            if (freeCamera != null) freeCamera.SetUiCursorMode(true);

            if (GameModeController.IsHardMode)
            {
                _awaitingHorrorTrigger = false;
                if (statusTitleText != null)
                {
                    statusTitleText.text = "ĐÃ TỈNH DẬY KỊP GIỜ!\nChuông báo thức đã gọi bạn dậy!\nTổng thời gian Màn 2: " + FormatRunTime(_elapsedRunSeconds);
                }
                ConfigureStatusButtons(showDay2Button: true, day2Label: "Chạy lại Màn 2", resetLabel: "Chơi lại từ đầu");
                return;
            }

            // Hiện bảng Win Màn 1 kèm 2 nút rõ ràng; bấm "Tiếp tục →" kích hoạt phân đoạn gọi tỉnh dậy sang Màn 2.
            _awaitingHorrorTrigger = true;
            if (statusTitleText != null)
            {
                statusTitleText.text = "HOÀN THÀNH MÀN 1!\nĐã vượt qua 2 căn phòng\nTổng thời gian Màn 1: " + FormatRunTime(_elapsedRunSeconds);
            }
            ConfigureStatusButtons(showDay2Button: true, day2Label: "Tiếp tục →", resetLabel: "Chơi lại (Reset)");
        }

        private void HandleDay2OrContinueClicked()
        {
            if (_awaitingHorrorTrigger && !GameModeController.IsHardMode)
            {
                _awaitingHorrorTrigger = false;
                PlayUiClick();
                if (_fakeWinRoutine != null) StopCoroutine(_fakeWinRoutine);
                _fakeWinRoutine = StartCoroutine(PsychologicalHorrorRevealRoutine());
                return;
            }

            // Chỉ giữ đồng hồ cộng dồn khi đang ở Màn 2 và chưa thắng (thử lại sau khi chết);
            // khi mới bước từ Màn 1 sang Màn 2 hoặc chơi lại sau khi thắng thì reset đồng hồ về 00:00.0.
            bool keepStageTimer = GameModeController.IsHardMode && (playerHealth == null || !playerHealth.HasWon);
            if (keepStageTimer)
            {
                GameModeController.SaveStageElapsedSeconds(_elapsedRunSeconds);
            }
            else
            {
                GameModeController.ResetStageTimer();
            }

            GameModeController.RequestHardModeForNextLoad();
            ReloadCurrentScene();
        }

        private IEnumerator PsychologicalHorrorRevealRoutine()
        {
            // Ẩn tạm bảng Win để toàn màn hình tập trung vào phân đoạn hù 3 nhịp
            if (statusPanel != null) statusPanel.SetActive(false);

            float[] originalIntensities = null;
            if (scareFlickerLights != null && scareFlickerLights.Length > 0)
            {
                originalIntensities = new float[scareFlickerLights.Length];
                for (int i = 0; i < scareFlickerLights.Length; i++)
                {
                    originalIntensities[i] = scareFlickerLights[i] != null ? scareFlickerLights[i].intensity : 0f;
                }
            }

            if (horrorScareOverlay != null)
            {
                horrorScareOverlay.gameObject.SetActive(true);
                horrorScareOverlay.color = new Color(0.02f, 0.0f, 0.01f, 0.96f);
            }
            if (horrorScareText != null)
            {
                horrorScareText.text = "";
            }

            RectTransform scareTextRect = horrorScareText != null ? horrorScareText.GetComponent<RectTransform>() : null;

            // --- NHỊP 1: Cúp điện đột ngột + tiếng dập trầm + bẻ nghiêng camera + giật FOV ---
            if (AudioManager.Instance != null) AudioManager.Instance.PlayFakeWinScare();
            ThirdPersonFreeCamera.RequestShake(Mathf.Max(0.65f, scareShakeDuration), Mathf.Max(0.28f, scareShakeMagnitude));
            ThirdPersonFreeCamera.RequestMadnessVisuals(10.5f, -12f);
            HandleDeathImpactStarted();

            float total = Mathf.Max(1.6f, horrorSequenceDuration);
            float beat1End = total * 0.28f;
            float beat2End = total * 0.68f;
            bool beat2AudioPlayed = false;
            bool beat3AudioPlayed = false;

            float elapsed = 0f;
            while (elapsed < total && !_isResetting)
            {
                elapsed += Time.unscaledDeltaTime;

                if (elapsed < beat1End)
                {
                    // Tối sầm & đèn tắt gần hết
                    SetLightsScale(originalIntensities, 0.05f);
                    if (horrorScareOverlay != null)
                    {
                        float pulse = Mathf.Sin(elapsed * 24f) > 0f ? 0.94f : 0.72f;
                        horrorScareOverlay.color = new Color(0.04f, 0.0f, 0.02f, pulse);
                    }
                    if (horrorScareText != null)
                    {
                        horrorScareText.text = "...CHƯA TỈNH ĐƯỢC ĐÂU...";
                        horrorScareText.color = new Color(0.95f, 0.92f, 0.90f, 0.95f);
                    }
                }
                else if (elapsed < beat2End)
                {
                    // --- NHỊP 2: Chớp đỏ-đen hỗn loạn + rung chữ gọi tỉnh dậy ---
                    if (!beat2AudioPlayed)
                    {
                        beat2AudioPlayed = true;
                        if (AudioManager.Instance != null) AudioManager.Instance.PlayHorrorStinger();
                        ThirdPersonFreeCamera.RequestShake(0.85f, 0.38f);
                    }

                    bool strobeRed = Mathf.Sin(elapsed * 34f) > 0.15f;
                    SetLightsScale(originalIntensities, strobeRed ? 1.45f : 0.06f);

                    float tilt = strobeRed ? -9.5f : 8.0f;
                    ThirdPersonFreeCamera.RequestMadnessVisuals(tilt, strobeRed ? 10f : -10f);

                    if (playerHealth != null)
                    {
                        playerHealth.SetMadnessPostEffects(strobeRed ? 35f : -30f, -35f, 35f, 0.22f);
                    }

                    if (horrorScareOverlay != null)
                    {
                        horrorScareOverlay.color = strobeRed
                            ? new Color(0.52f, 0.02f, 0.04f, 0.68f)
                            : new Color(0.02f, 0.0f, 0.02f, 0.92f);
                    }

                    if (horrorScareText != null)
                    {
                        horrorScareText.text = strobeRed ? "DẬY ĐI!" : "SẮP TRỄ DEADLINE RỒI!";
                        horrorScareText.color = strobeRed
                            ? new Color(1.0f, 0.22f, 0.18f, 1f)
                            : new Color(0.96f, 0.92f, 0.85f, 0.95f);
                    }
                }
                else
                {
                    // --- NHỊP 3: Khóa câu gọi tỉnh dậy MÀN 2 ---
                    if (!beat3AudioPlayed)
                    {
                        beat3AudioPlayed = true;
                        if (AudioManager.Instance != null) AudioManager.Instance.PlayFakeWinScare();
                        ThirdPersonFreeCamera.RequestShake(0.45f, 0.22f);
                    }

                    SetLightsScale(originalIntensities, 0.28f);
                    ThirdPersonFreeCamera.RequestMadnessVisuals(-5.5f, 5f);

                    if (horrorScareOverlay != null)
                    {
                        horrorScareOverlay.color = new Color(0.08f, 0.01f, 0.04f, 0.86f);
                    }
                    if (horrorScareText != null)
                    {
                        horrorScareText.text = "MÀN 2 — TỈNH DẬY NGAY!";
                        horrorScareText.color = new Color(1.0f, 0.78f, 0.24f, 1f);
                    }
                }

                if (scareTextRect != null)
                {
                    scareTextRect.anchoredPosition = new Vector2(
                        Random.Range(-14f, 14f),
                        Random.Range(-9f, 9f));
                }

                yield return null;
            }

            if (scareTextRect != null) scareTextRect.anchoredPosition = Vector2.zero;
            if (horrorScareOverlay != null) horrorScareOverlay.gameObject.SetActive(false);

            // Trả góc nghiêng nhẹ u ám & đèn dịu rồi mở bảng mời vào Ngày 2
            SetLightsScale(originalIntensities, 0.45f);
            ThirdPersonFreeCamera.RequestMadnessVisuals(-2.5f, 0f);

            if (_isResetting)
            {
                _fakeWinRoutine = null;
                yield break;
            }

            if (statusPanel != null) statusPanel.SetActive(true);
            if (statusTitleText != null)
            {
                statusTitleText.text = "BẠN VẪN ĐANG NGỦ QUÊN!\nCả thế giới đang gọi bạn dậy... (Màn 1: " + FormatRunTime(_elapsedRunSeconds) + ")";
            }
            ConfigureStatusButtons(showDay2Button: true, day2Label: "Chạy để tỉnh dậy →", resetLabel: "Về Màn 1 (Reset)");
            _fakeWinRoutine = null;
        }

        private void SetLightsScale(float[] originalIntensities, float scale)
        {
            if (scareFlickerLights == null || originalIntensities == null) return;
            for (int i = 0; i < scareFlickerLights.Length && i < originalIntensities.Length; i++)
            {
                if (scareFlickerLights[i] != null)
                {
                    scareFlickerLights[i].intensity = originalIntensities[i] * scale;
                }
            }
        }

        private void ConfigureStatusButtons(bool showDay2Button, string day2Label, string resetLabel)
        {
            if (statusResetButtonLabel != null)
            {
                statusResetButtonLabel.text = resetLabel;
            }

            if (statusDay2ButtonLabel != null)
            {
                statusDay2ButtonLabel.text = day2Label;
            }

            if (statusDay2Button != null)
            {
                statusDay2Button.gameObject.SetActive(showDay2Button);
            }

            if (statusResetButton != null)
            {
                RectTransform resetRect = statusResetButton.GetComponent<RectTransform>();
                if (resetRect != null)
                {
                    // Khi hiện cả 2 nút: Reset nằm trái, nút to Ngày 2 nằm phải; khi chỉ 1 nút: Reset căn giữa.
                    resetRect.anchoredPosition = showDay2Button ? new Vector2(-155f, 54f) : new Vector2(0f, 54f);
                }
            }
        }

        private void HandleResetClicked()
        {
            // Nếu đang ở Màn 1 và chưa hoàn thành màn (chết hoặc bấm Reset thử lại cùng màn) thì giữ nguyên tổng thời gian Màn 1;
            // nếu đã hoàn thành màn hoặc đang đổi từ Màn 2 về Màn 1 thì reset đồng hồ về 00:00.0.
            bool keepStageTimer = !GameModeController.IsHardMode && (playerHealth == null || !playerHealth.HasWon);
            if (keepStageTimer)
            {
                GameModeController.SaveStageElapsedSeconds(_elapsedRunSeconds);
            }
            else
            {
                GameModeController.ResetStageTimer();
            }

            // Mọi nút Reset luôn đưa thẳng về Màn 1 bình thường đúng đề PDF (không bắt qua Main Menu).
            GameModeController.RequestNormalModeForNextLoad(showMainMenu: false);
            ReloadCurrentScene();
        }

        private void ReloadCurrentScene()
        {
            if (_isResetting) return;
            _isResetting = true;

            if (_fakeWinRoutine != null)
            {
                StopCoroutine(_fakeWinRoutine);
                _fakeWinRoutine = null;
            }

            PlayUiClick();
            Time.timeScale = 1f;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            if (screenFadeOverlay != null && fadeOutDuration > 0.01f)
            {
                if (_fadeRoutine != null) StopCoroutine(_fadeRoutine);
                _fadeRoutine = StartCoroutine(FadeOutAndReloadRoutine());
            }
            else
            {
                Scene current = SceneManager.GetActiveScene();
                SceneManager.LoadScene(current.buildIndex);
            }
        }

        private void StartFadeIn()
        {
            if (screenFadeOverlay == null) return;
            if (_fadeRoutine != null) StopCoroutine(_fadeRoutine);
            _fadeRoutine = StartCoroutine(FadeInRoutine());
        }

        private IEnumerator FadeInRoutine()
        {
            float duration = Mathf.Max(0.05f, fadeInDuration);
            screenFadeOverlay.enabled = true;
            screenFadeOverlay.raycastTarget = false;
            Color c = new Color(0.02f, 0.03f, 0.05f, 1f);
            screenFadeOverlay.color = c;

            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                c.a = Mathf.Lerp(1f, 0f, t);
                screenFadeOverlay.color = c;
                yield return null;
            }

            c.a = 0f;
            screenFadeOverlay.color = c;
            screenFadeOverlay.enabled = false;
            _fadeRoutine = null;
        }

        private IEnumerator FadeOutAndReloadRoutine()
        {
            float duration = Mathf.Max(0.05f, fadeOutDuration);
            screenFadeOverlay.enabled = true;
            screenFadeOverlay.raycastTarget = true;
            Color c = new Color(0.02f, 0.03f, 0.05f, 0f);
            screenFadeOverlay.color = c;

            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                c.a = Mathf.Lerp(0f, 1f, t);
                screenFadeOverlay.color = c;
                yield return null;
            }

            c.a = 1f;
            screenFadeOverlay.color = c;

            Scene current = SceneManager.GetActiveScene();
            SceneManager.LoadScene(current.buildIndex);
        }

        private void UpdateSpeedrunTimerDisplay()
        {
            if (speedrunTimerText == null) return;
            speedrunTimerText.text = FormatRunTime(_elapsedRunSeconds);
        }

        private static string FormatRunTime(float seconds)
        {
            float clamped = Mathf.Max(0f, seconds);
            int mins = Mathf.FloorToInt(clamped / 60f);
            float secs = clamped - mins * 60f;
            return string.Format("{0:00}:{1:00.0}", mins, secs);
        }

        private void UpdateObjectiveTracker()
        {
            if (objectiveText == null) return;

            int stage;
            if (playerHealth != null && playerHealth.HasWon)
            {
                stage = 3;
            }
            else if (room2PlatformButton != null && !room2PlatformButton.CanInteract)
            {
                stage = 2;
            }
            else if (playerHealth != null && playerHealth.transform.position.x >= room2BoundaryX)
            {
                stage = 1;
            }
            else
            {
                stage = 0;
            }

            if (stage == _lastObjectiveStage) return;
            _lastObjectiveStage = stage;

            bool isHard = GameModeController.IsHardMode;
            if (objectiveAccentBar != null && isHard)
            {
                objectiveAccentBar.color = hardModeObjectiveColor;
            }
            if (objectiveGhostIcon != null)
            {
                objectiveGhostIcon.gameObject.SetActive(isHard);
            }

            switch (stage)
            {
                case 0:
                    objectiveText.text = isHard
                        ? "[Màn 2] Mở ống gió Phòng 1"
                        : "Mở ống gió Phòng 1";
                    objectiveText.color = isHard ? hardModeObjectiveColor : new Color(0.92f, 0.96f, 1.0f, 1f);
                    break;
                case 1:
                    objectiveText.text = isHard
                        ? "[Màn 2] Bấm nút Cyan mở cầu P2"
                        : "Bấm nút Cyan mở cầu Phòng 2";
                    objectiveText.color = isHard ? hardModeObjectiveColor : new Color(0.22f, 0.91f, 1.0f, 1f);
                    break;
                case 2:
                    objectiveText.text = isHard
                        ? "[Màn 2] Chạy về phía tiếng chuông"
                        : "Tới Cổng sáng cuối đường";
                    objectiveText.color = isHard ? hardModeObjectiveColor : new Color(1.0f, 0.85f, 0.45f, 1f);
                    break;
                default:
                    objectiveText.text = isHard
                        ? "[Màn 2] Đã tỉnh dậy kịp giờ!"
                        : "Hoàn thành Màn 1!";
                    objectiveText.color = new Color(0.18f, 0.90f, 0.48f, 1f);
                    break;
            }
        }

        private void HandleExternalCameraModeChanged(bool requireHold)
        {
            if (holdLeftMouseToggle != null)
            {
                holdLeftMouseToggle.SetIsOnWithoutNotify(requireHold);
            }
        }

        private void InitDeathFlashOverlay()
        {
            if (deathFlashOverlay == null) return;

            deathFlashOverlay.raycastTarget = false;
            if (deathFlashOverlay.sprite == null)
            {
                _edgeVignetteTexture = BuildRedEdgeVignetteTexture(128);
                _edgeVignetteSprite = Sprite.Create(
                    _edgeVignetteTexture,
                    new Rect(0, 0, _edgeVignetteTexture.width, _edgeVignetteTexture.height),
                    new Vector2(0.5f, 0.5f));
                deathFlashOverlay.sprite = _edgeVignetteSprite;
            }

            Color clear = deathFlashColor;
            clear.a = 0f;
            deathFlashOverlay.color = clear;
            deathFlashOverlay.enabled = false;
        }

        private void HandleDeathImpactStarted()
        {
            if (deathFlashOverlay == null) return;

            if (_deathFlashRoutine != null)
            {
                StopCoroutine(_deathFlashRoutine);
            }
            _deathFlashRoutine = StartCoroutine(DeathFlashRoutine());
        }

        private IEnumerator DeathFlashRoutine()
        {
            float duration = Mathf.Max(0.05f, deathFlashDuration);
            deathFlashOverlay.enabled = true;
            deathFlashOverlay.color = deathFlashColor;

            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                Color c = deathFlashColor;
                c.a = Mathf.Lerp(deathFlashColor.a, 0f, t * t);
                deathFlashOverlay.color = c;
                yield return null;
            }

            Color done = deathFlashColor;
            done.a = 0f;
            deathFlashOverlay.color = done;
            deathFlashOverlay.enabled = false;
            _deathFlashRoutine = null;
        }

        private static Texture2D BuildRedEdgeVignetteTexture(int size)
        {
            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear
            };

            float half = (size - 1) * 0.5f;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = (x - half) / half;
                    float dy = (y - half) / half;
                    float radial = Mathf.Sqrt(dx * dx + dy * dy);
                    // Giữa màn hình trong suốt, viền ngoài đỏ rõ (#FF3B30)
                    float edge = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.55f, 1.22f, radial));
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, edge));
                }
            }

            tex.Apply();
            return tex;
        }

        private void PlayUiClick()
        {
            if (AudioManager.Instance != null) AudioManager.Instance.PlayUiClick();
        }

        private void OnDestroy()
        {
            if (_edgeVignetteSprite != null) Destroy(_edgeVignetteSprite);
            if (_edgeVignetteTexture != null) Destroy(_edgeVignetteTexture);
        }
    }
}
