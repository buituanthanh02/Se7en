using UnityEngine;
using UnityEngine.EventSystems;

namespace Se7en.CameraSystem
{
    /// <summary>
    /// Free Camera góc nhìn thứ 3 kiểu Roblox / game 3D chuẩn:
    /// - Mặc định: khóa & ẩn chuột (CursorLockMode.Locked) để xoay camera 360° thoải mái không vướng mép màn hình.
    /// - Tự động mở khóa & hiện chuột khi mở Pause (Esc), Death/Win, giữ Left Alt, hoặc bật chế độ Hold chuột trái (đề gốc).
    /// </summary>
    public class ThirdPersonFreeCamera : MonoBehaviour
    {
        private const string SensitivityPrefKey = "Se7en_MouseSensitivity";
        private const string HoldLeftPrefKey = "Se7en_HoldLeftToRotate";

        public static ThirdPersonFreeCamera ActiveInstance { get; private set; }

        [Tooltip("Điểm tâm trên nhân vật mà camera bám theo (CameraTarget ngang vai/đầu).")]
        [SerializeField] private Transform target;

        [Tooltip("Cấu hình góc nhìn thứ 3.")]
        [SerializeField] private CameraConfig config;

        [Tooltip("false = khóa chuột xoay 360° thoải mái; true = hiện chuột & giữ chuột trái để xoay (theo đề gốc).")]
        [SerializeField] private bool requireHoldLeftMouse = false;

        private float _yaw;
        private float _pitch;
        private Vector3 _currentTargetPos;
        private Vector3 _followVelocity;
        private bool _isDraggingCamera;
        private bool _uiCursorRequested;

        private float _sensitivityMultiplier = 1f;
        private float _shakeTimer;
        private float _shakeDuration;
        private float _shakeMagnitude;

        public float SensitivityMultiplier => _sensitivityMultiplier;
        public bool RequireHoldLeftMouse => requireHoldLeftMouse;

        private void Awake()
        {
            ActiveInstance = this;
            _sensitivityMultiplier = PlayerPrefs.GetFloat(SensitivityPrefKey, 1f);
            requireHoldLeftMouse = PlayerPrefs.GetInt(HoldLeftPrefKey, requireHoldLeftMouse ? 1 : 0) == 1;
        }

        private void OnDestroy()
        {
            if (ActiveInstance == this)
            {
                ActiveInstance = null;
            }

            // Luôn nhả khóa chuột khi thoát Play Mode hoặc load lại scene.
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        private void Start()
        {
            if (config != null)
            {
                _pitch = Mathf.Clamp(config.initialPitch, config.minPitch, config.maxPitch);
            }
            else
            {
                _pitch = 20f;
            }

            if (target != null)
            {
                _yaw = target.eulerAngles.y;
                _currentTargetPos = target.position;
                UpdateCameraTransform(immediate: true);
            }

            ApplyCursorState();
        }

        private void LateUpdate()
        {
            if (target == null || config == null)
            {
                return;
            }

            ApplyCursorState();

            if (Time.timeScale > 0.001f && !_uiCursorRequested)
            {
                HandleMouseRotationInput();
            }

            UpdateCameraTransform(immediate: false);
        }

        private void ApplyCursorState()
        {
            bool holdingAlt = Input.GetKey(KeyCode.LeftAlt) || Input.GetKey(KeyCode.RightAlt);
            bool shouldShowCursor = requireHoldLeftMouse || _uiCursorRequested || Time.timeScale <= 0.001f || holdingAlt;

            if (shouldShowCursor)
            {
                if (Cursor.lockState != CursorLockMode.None)
                {
                    Cursor.lockState = CursorLockMode.None;
                }

                if (!Cursor.visible)
                {
                    Cursor.visible = true;
                }
            }
            else
            {
                if (Cursor.lockState != CursorLockMode.Locked)
                {
                    Cursor.lockState = CursorLockMode.Locked;
                }

                if (Cursor.visible)
                {
                    Cursor.visible = false;
                }
            }
        }

        private void HandleMouseRotationInput()
        {
            bool holdingAlt = Input.GetKey(KeyCode.LeftAlt) || Input.GetKey(KeyCode.RightAlt);
            if (holdingAlt)
            {
                return;
            }

            if (requireHoldLeftMouse)
            {
                bool overUi = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
                if (Input.GetMouseButtonDown(0))
                {
                    _isDraggingCamera = !overUi;
                }
                else if (Input.GetMouseButtonUp(0))
                {
                    _isDraggingCamera = false;
                }

                if (!_isDraggingCamera || !Input.GetMouseButton(0))
                {
                    return;
                }
            }

            float mouseX = Input.GetAxis("Mouse X");
            float mouseY = Input.GetAxis("Mouse Y");

            _yaw += mouseX * config.yawSensitivity * _sensitivityMultiplier;
            _pitch -= mouseY * config.pitchSensitivity * _sensitivityMultiplier;
            _pitch = Mathf.Clamp(_pitch, config.minPitch, config.maxPitch);
        }

        private void UpdateCameraTransform(bool immediate)
        {
            if (immediate || config.followSmoothTime <= 0.0001f)
            {
                _currentTargetPos = target.position;
            }
            else
            {
                _currentTargetPos = Vector3.SmoothDamp(
                    _currentTargetPos,
                    target.position,
                    ref _followVelocity,
                    config.followSmoothTime);
            }

            Quaternion rotation = Quaternion.Euler(_pitch, _yaw, 0f);
            Vector3 desiredDirection = rotation * Vector3.back;
            float actualDistance = ResolveWallCollision(_currentTargetPos, desiredDirection, config.distance);

            Vector3 shakeOffset = ComputeShakeOffset();
            transform.position = _currentTargetPos + desiredDirection * actualDistance + shakeOffset;
            transform.rotation = rotation;
        }

        private Vector3 ComputeShakeOffset()
        {
            if (_shakeTimer <= 0f)
            {
                return Vector3.zero;
            }

            _shakeTimer -= Time.unscaledDeltaTime;
            float decay = Mathf.Clamp01(_shakeTimer / Mathf.Max(0.001f, _shakeDuration));
            return Random.insideUnitSphere * (_shakeMagnitude * decay);
        }

        private float ResolveWallCollision(Vector3 pivot, Vector3 direction, float maxDist)
        {
            if (Physics.SphereCast(
                    pivot,
                    config.collisionRadius,
                    direction,
                    out RaycastHit hit,
                    maxDist,
                    config.collisionMask,
                    QueryTriggerInteraction.Ignore))
            {
                return Mathf.Clamp(hit.distance - config.collisionOffset, config.minDistance, maxDist);
            }

            return maxDist;
        }

        /// <summary>Cho phép HUD yêu cầu mở khóa chuột (khi Pause / Death / Win).</summary>
        public void SetUiCursorMode(bool showCursor)
        {
            _uiCursorRequested = showCursor;
            ApplyCursorState();
        }

        public void Shake(float duration, float magnitude)
        {
            _shakeDuration = Mathf.Max(duration, 0.05f);
            _shakeTimer = Mathf.Max(_shakeTimer, _shakeDuration);
            _shakeMagnitude = Mathf.Max(_shakeMagnitude, magnitude);
        }

        public static void RequestShake(float duration, float magnitude)
        {
            if (ActiveInstance != null)
            {
                ActiveInstance.Shake(duration, magnitude);
            }
        }

        public void SetSensitivityMultiplier(float value)
        {
            _sensitivityMultiplier = Mathf.Clamp(value, 0.25f, 2.5f);
            PlayerPrefs.SetFloat(SensitivityPrefKey, _sensitivityMultiplier);
        }

        public void SetRequireHoldLeftMouse(bool requireHold)
        {
            requireHoldLeftMouse = requireHold;
            PlayerPrefs.SetInt(HoldLeftPrefKey, requireHold ? 1 : 0);
            ApplyCursorState();
        }

        public void SetTarget(Transform newTarget)
        {
            target = newTarget;
            if (target != null)
            {
                _currentTargetPos = target.position;
            }
        }
    }
}
