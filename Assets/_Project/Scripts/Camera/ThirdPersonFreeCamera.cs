using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Se7en.CameraSystem
{
    /// <summary>
    /// Free Camera góc nhìn thứ 3:
    /// - Mặc định (đúng đề PDF): Hold & kéo chuột trái để xoay cam; nhả ra con trỏ tự do để click UI icon / Pause / Reset.
    /// - Chế độ phụ (nhấn phím Tab hoặc đổi trong Pause Panel): khóa chuột xoay 360° + bấm F.
    /// </summary>
    public class ThirdPersonFreeCamera : MonoBehaviour
    {
        private const string SensitivityPrefKey = "Se7en_MouseSensitivity";
        private const string HoldLeftPrefKey = "Se7en_HoldLeftToRotate_v2";

        public static ThirdPersonFreeCamera ActiveInstance { get; private set; }
        public static event Action<bool> OnCameraModeChanged;

        [Tooltip("Điểm tâm trên nhân vật mà camera bám theo (CameraTarget ngang vai/đầu).")]
        [SerializeField] private Transform target;

        [Tooltip("Cấu hình góc nhìn thứ 3.")]
        [SerializeField] private CameraConfig config;

        [Tooltip("true (mặc định đúng đề PDF) = giữ chuột trái xoay cam + hiện chuột; false = khóa chuột xoay 360°.")]
        [SerializeField] private bool requireHoldLeftMouse = true;

        [Tooltip("Phím chuyển nhanh giữa chế độ Hold chuột trái (đề gốc) và Khóa chuột 360°.")]
        [SerializeField] private KeyCode modeToggleKey = KeyCode.Tab;

        private float _yaw;
        private float _pitch;
        private Vector3 _currentTargetPos;
        private Vector3 _followVelocity;
        private bool _isDraggingCamera;
        private bool _uiCursorRequested;
        private float _currentDistance;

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
            requireHoldLeftMouse = PlayerPrefs.GetInt(HoldLeftPrefKey, 1) == 1;
        }

        private void OnDestroy()
        {
            if (ActiveInstance == this)
            {
                ActiveInstance = null;
            }

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        private void Start()
        {
            if (config != null)
            {
                _pitch = Mathf.Clamp(config.initialPitch, config.minPitch, config.maxPitch);
                _currentDistance = config.distance;
            }
            else
            {
                _pitch = 20f;
                _currentDistance = 5f;
            }

            if (target != null)
            {
                _yaw = target.eulerAngles.y;
                _currentTargetPos = target.position;
                UpdateCameraTransform(immediate: true);
            }

            ApplyCursorState();
            OnCameraModeChanged?.Invoke(requireHoldLeftMouse);
        }

        private void LateUpdate()
        {
            if (target == null || config == null)
            {
                return;
            }

            if (Time.timeScale > 0.001f && !_uiCursorRequested && Input.GetKeyDown(modeToggleKey))
            {
                SetRequireHoldLeftMouse(!requireHoldLeftMouse);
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
                if (Cursor.lockState != CursorLockMode.None) Cursor.lockState = CursorLockMode.None;
                if (!Cursor.visible) Cursor.visible = true;
            }
            else
            {
                if (Cursor.lockState != CursorLockMode.Locked) Cursor.lockState = CursorLockMode.Locked;
                if (Cursor.visible) Cursor.visible = false;
            }
        }

        private void HandleMouseRotationInput()
        {
            bool holdingAlt = Input.GetKey(KeyCode.LeftAlt) || Input.GetKey(KeyCode.RightAlt);
            if (!requireHoldLeftMouse && holdingAlt)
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

            // Lùi camera ~10% khi vào Phòng 2 để khoe tỷ lệ khổng lồ (có thể tắt bằng đặt multiplier = 1.0).
            bool inRoom2 = target.position.x > config.room2BoundaryX;
            float desiredDist = inRoom2 ? config.distance * config.room2DistanceMultiplier : config.distance;
            _currentDistance = immediate
                ? desiredDist
                : Mathf.Lerp(_currentDistance, desiredDist, Time.unscaledDeltaTime * config.distanceTransitionSpeed);

            Quaternion rotation = Quaternion.Euler(_pitch, _yaw, 0f);
            Vector3 desiredDirection = rotation * Vector3.back;
            float actualDistance = ResolveWallCollision(_currentTargetPos, desiredDirection, _currentDistance);

            Vector3 shakeOffset = ComputeShakeOffset();
            transform.position = _currentTargetPos + desiredDirection * actualDistance + shakeOffset;
            transform.rotation = rotation;
        }

        private Vector3 ComputeShakeOffset()
        {
            if (_shakeTimer <= 0f) return Vector3.zero;

            _shakeTimer -= Time.unscaledDeltaTime;
            float decay = Mathf.Clamp01(_shakeTimer / Mathf.Max(0.001f, _shakeDuration));
            return UnityEngine.Random.insideUnitSphere * (_shakeMagnitude * decay);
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
            if (ActiveInstance != null) ActiveInstance.Shake(duration, magnitude);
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
            OnCameraModeChanged?.Invoke(requireHoldLeftMouse);
        }

        public void SetTarget(Transform newTarget)
        {
            target = newTarget;
            if (target != null) _currentTargetPos = target.position;
        }
    }
}
