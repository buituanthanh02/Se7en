using Se7en.Interaction;
using UnityEngine;
using UnityEngine.UI;

namespace Se7en.UI
{
    /// <summary>
    /// Biển nhắc tương tác World-Space kiểu Roblox ProximityPrompt:
    /// nổi trực tiếp tại vị trí Cửa / Nút bấm trong không gian 3D, luôn quay mặt về phía Camera,
    /// có hiệu ứng bung nảy khi tiến lại gần và hỗ trợ cả bấm phím [F] lẫn click chuột trái trực tiếp.
    /// </summary>
    public class WorldInteractPrompt : MonoBehaviour
    {
        [Tooltip("Canvas World-Space chứa biển nhắc.")]
        [SerializeField] private Canvas worldCanvas;

        [Tooltip("Container để làm hiệu ứng phóng to / thu nhỏ mượt kiểu Roblox.")]
        [SerializeField] private RectTransform visualRoot;

        [Tooltip("Nút bấm trên World-Space UI để vẫn hỗ trợ click chuột trái trực tiếp.")]
        [SerializeField] private Button clickButton;

        [Tooltip("Nhãn hành động (ví dụ: Mở cửa, Bấm nút).")]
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

            gameObject.SetActive(false);
        }

        private void OnEnable()
        {
            if (clickButton != null)
            {
                clickButton.onClick.AddListener(HandleWorldIconClicked);
            }
        }

        private void OnDisable()
        {
            if (clickButton != null)
            {
                clickButton.onClick.RemoveListener(HandleWorldIconClicked);
            }
        }

        /// <summary>Gắn nguồn sự kiện từ PlayerInteractor.</summary>
        public void BindInteractor(PlayerInteractor interactor)
        {
            if (_interactor != null)
            {
                _interactor.OnTargetChanged -= HandleTargetChanged;
            }

            _interactor = interactor;

            if (_interactor != null)
            {
                _interactor.OnTargetChanged += HandleTargetChanged;
                HandleTargetChanged(_interactor.CurrentTarget);
            }
        }

        private void OnDestroy()
        {
            if (_interactor != null)
            {
                _interactor.OnTargetChanged -= HandleTargetChanged;
            }
        }

        private void HandleTargetChanged(IInteractable target)
        {
            _boundTarget = target;
            _isVisible = target != null && target.CanInteract;

            if (_isVisible)
            {
                if (actionLabel != null)
                {
                    actionLabel.text = target.PromptLabel;
                }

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
            if (_interactor != null)
            {
                _interactor.InteractWithCurrent();
            }
        }

        private void LateUpdate()
        {
            if (_mainCamera == null)
            {
                _mainCamera = Camera.main;
                if (worldCanvas != null && _mainCamera != null)
                {
                    worldCanvas.worldCamera = _mainCamera;
                }
            }

            float targetScale = _isVisible ? 1f : 0f;
            _currentScale = Mathf.Lerp(_currentScale, targetScale, Time.unscaledDeltaTime * popSpeed);

            if (!_isVisible && _currentScale < 0.03f)
            {
                _currentScale = 0f;
                if (visualRoot != null)
                {
                    visualRoot.localScale = Vector3.zero;
                }

                gameObject.SetActive(false);
                return;
            }

            if (visualRoot != null)
            {
                // Nhịp nhấp nhẹ tạo cảm giác sống động kiểu Roblox ProximityPrompt.
                float pulse = _isVisible ? (1f + Mathf.Sin(Time.unscaledTime * 5f) * 0.035f) : 1f;
                visualRoot.localScale = Vector3.one * (_currentScale * pulse);
            }

            UpdateWorldPose();
        }

        private void UpdateWorldPose()
        {
            if (_boundTarget == null || _mainCamera == null)
            {
                return;
            }

            Vector3 anchor = _boundTarget.InteractionPosition + worldOffset;
            Vector3 toCam = (_mainCamera.transform.position - anchor).normalized;
            transform.position = anchor + toCam * towardCameraOffset;

            // Billboard luôn quay thẳng về mặt Camera.
            transform.rotation = _mainCamera.transform.rotation;
        }
    }
}
