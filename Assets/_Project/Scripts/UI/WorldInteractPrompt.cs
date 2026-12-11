using Se7en.CameraSystem;
using Se7en.Interaction;
using UnityEngine;
using UnityEngine.UI;

namespace Se7en.UI
{
    /// <summary>
    /// Biển nhắc tương tác World-Space kiểu Roblox ProximityPrompt:
    /// tự động đổi ký hiệu phím theo chế độ camera đang bật ("Click" khi ở chế độ Hold chuột trái mặc định,
    /// hoặc "F" khi ở chế độ khóa chuột 360°), luôn hỗ trợ cả click chuột trái lẫn bấm phím F.
    /// </summary>
    public class WorldInteractPrompt : MonoBehaviour
    {
        [SerializeField] private Canvas worldCanvas;
        [SerializeField] private RectTransform visualRoot;
        [SerializeField] private Button clickButton;
        [SerializeField] private Text keycapLabel;
        [SerializeField] private Text actionLabel;

        [Tooltip("Độ nâng nhẹ theo trục Y trên vật thể tương tác.")]
        [SerializeField] private Vector3 worldOffset = new Vector3(0f, 0.35f, 0f);

        [Tooltip("Độ lệch đẩy nhẹ biển nhắc về phía Camera để không bị lún vào mặt cửa/tường.")]
        [SerializeField] private float towardCameraOffset = 0.65f;

        [Tooltip("Tốc độ bung/thu animation (lớn = nhạy hơn).")]
        [SerializeField] private float popSpeed = 14f;

        private PlayerInteractor _interactor;
        private IInteractable _boundTarget;
        private Camera _mainCamera;
        private float _currentScale;
        private bool _isVisible;

        private void Awake()
        {
            _mainCamera = Camera.main;
            if (worldCanvas != null && _mainCamera != null)
            {
                worldCanvas.worldCamera = _mainCamera;
            }

            if (visualRoot != null)
            {
                visualRoot.localScale = Vector3.zero;
            }

            if (keycapLabel == null && visualRoot != null)
            {
                Transform keyTxt = visualRoot.Find("KeycapBadge/KeyText");
                if (keyTxt != null) keycapLabel = keyTxt.GetComponent<Text>();
            }

            gameObject.SetActive(false);
        }

        private void OnEnable()
        {
            if (clickButton != null) clickButton.onClick.AddListener(HandleWorldIconClicked);
            ThirdPersonFreeCamera.OnCameraModeChanged += UpdateKeycapMode;
            SyncKeycapMode();
        }

        private void OnDisable()
        {
            if (clickButton != null) clickButton.onClick.RemoveListener(HandleWorldIconClicked);
            ThirdPersonFreeCamera.OnCameraModeChanged -= UpdateKeycapMode;
        }

        public void BindInteractor(PlayerInteractor interactor)
        {
            if (_interactor != null) _interactor.OnTargetChanged -= HandleTargetChanged;
            _interactor = interactor;
            if (_interactor != null)
            {
                _interactor.OnTargetChanged += HandleTargetChanged;
                HandleTargetChanged(_interactor.CurrentTarget);
            }
        }

        private void OnDestroy()
        {
            if (_interactor != null) _interactor.OnTargetChanged -= HandleTargetChanged;
        }

        private void SyncKeycapMode()
        {
            bool holdLeft = ThirdPersonFreeCamera.ActiveInstance == null || ThirdPersonFreeCamera.ActiveInstance.RequireHoldLeftMouse;
            UpdateKeycapMode(holdLeft);
        }

        private void UpdateKeycapMode(bool requireHoldLeftMouse)
        {
            if (keycapLabel == null) return;

            // Khi đang ở chế độ mặc định (Hold chuột trái + hiện chuột), nhắc rõ bấm chuột (vẫn dùng F được).
            if (requireHoldLeftMouse)
            {
                keycapLabel.text = "Click";
                keycapLabel.fontSize = 18;
            }
            else
            {
                keycapLabel.text = "F";
                keycapLabel.fontSize = 30;
            }
        }

        private void HandleTargetChanged(IInteractable target)
        {
            _boundTarget = target;
            _isVisible = target != null && target.CanInteract;

            if (_isVisible)
            {
                if (actionLabel != null) actionLabel.text = target.PromptLabel;
                SyncKeycapMode();
                gameObject.SetActive(true);
                UpdateWorldPose();
            }
            else if (!gameObject.activeSelf)
            {
                _currentScale = 0f;
            }
        }

        private void HandleWorldIconClicked()
        {
            if (_interactor != null) _interactor.InteractWithCurrent();
        }

        private void LateUpdate()
        {
            if (_mainCamera == null)
            {
                _mainCamera = Camera.main;
                if (worldCanvas != null && _mainCamera != null) worldCanvas.worldCamera = _mainCamera;
            }

            float targetScale = _isVisible ? 1f : 0f;
            _currentScale = Mathf.Lerp(_currentScale, targetScale, Time.unscaledDeltaTime * popSpeed);

            if (!_isVisible && _currentScale < 0.03f)
            {
                _currentScale = 0f;
                if (visualRoot != null) visualRoot.localScale = Vector3.zero;
                gameObject.SetActive(false);
                return;
            }

            if (visualRoot != null)
            {
                float pulse = _isVisible ? (1f + Mathf.Sin(Time.unscaledTime * 5f) * 0.035f) : 1f;
                visualRoot.localScale = Vector3.one * (_currentScale * pulse);
            }

            UpdateWorldPose();
        }

        private void UpdateWorldPose()
        {
            if (_boundTarget == null || _mainCamera == null) return;

            Vector3 anchor = _boundTarget.InteractionPosition + worldOffset;
            Vector3 toCam = (_mainCamera.transform.position - anchor).normalized;
            transform.position = anchor + toCam * towardCameraOffset;
            transform.rotation = _mainCamera.transform.rotation;
        }
    }
}
