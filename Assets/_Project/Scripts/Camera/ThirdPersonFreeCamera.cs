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
        private const string HoldLeftPrefKey = "Se7en_HoldLeftToRotate_v3";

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

        private Camera _camera;
        private float _baseFov = 60f;
        private float _madnessRollDegrees;
        private float _madnessFovOffset;
        private bool _inMainMenu;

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
            _camera = GetComponent<Camera>();
            if (_camera != null)
            {
                _baseFov = _camera.fieldOfView;
                // Giảm nearClipPlane xuống 0.06f để tránh mép trước camera đâm xuyên tường mỏng 1 mặt của FBX.
                _camera.nearClipPlane = 0.06f;
            }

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

            if (_inMainMenu)
            {
                // Ở Main Menu: tự xoay nhẹ điện ảnh quanh lớp học, không nhận chuột xoay cam.
                _yaw += Time.unscaledDeltaTime * 8.5f;
                _pitch = 16f;
                ApplyCursorState();
                UpdateCameraTransform(immediate: false);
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
            bool shouldShowCursor = _inMainMenu || requireHoldLeftMouse || _uiCursorRequested || Time.timeScale <= 0.001f || holdingAlt;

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

            Quaternion baseRotation = Quaternion.Euler(_pitch, _yaw, 0f);
            Vector3 desiredDirection = baseRotation * Vector3.back;
            float actualDistance = ResolveWallCollision(_currentTargetPos, desiredDirection, _currentDistance);

            Vector3 shakeOffset = ComputeShakeOffset();
            transform.position = _currentTargetPos + desiredDirection * actualDistance + shakeOffset;
            // Áp góc nghiêng Dutch-angle (Roll) cho hiệu ứng hù & chế độ hỗn mang Ngày 2
            transform.rotation = Quaternion.Euler(_pitch, _yaw, _madnessRollDegrees);

            if (_camera != null)
            {
                float desiredFov = Mathf.Clamp(_baseFov + _madnessFovOffset, 42f, 78f);
                if (!Mathf.Approximately(_camera.fieldOfView, desiredFov))
                {
                    _camera.fieldOfView = desiredFov;
                }
            }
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
            float closest = maxDist;
            float safeRadius = Mathf.Max(0.28f, config.collisionRadius);
            float safeOffset = Mathf.Max(0.24f, config.collisionOffset);

            // Kiểm tra đồng thời SphereCast và Raycast để không lọt khe tường 1 mặt của FBX
            if (Physics.SphereCast(
                    pivot,
                    safeRadius,
                    direction,
                    out RaycastHit sphereHit,
                    maxDist,
                    config.collisionMask,
                    QueryTriggerInteraction.Ignore))
            {
                closest = Mathf.Min(closest, sphereHit.distance - safeOffset);
            }

            if (Physics.Raycast(
                    pivot,
                    direction,
                    out RaycastHit rayHit,
                    maxDist,
                    config.collisionMask,
                    QueryTriggerInteraction.Ignore))
            {
                closest = Mathf.Min(closest, rayHit.distance - safeOffset);
            }

            // Không ép lên minDistance (0.8m) khi tường sát hơn 0.8m — tránh đẩy camera xuyên qua lưng tường!
            return Mathf.Clamp(closest, 0.16f, maxDist);
        }

        public void SetMenuOrbitMode(bool inMenu)
        {
            _inMainMenu = inMenu;
            if (!inMenu && target != null)
            {
                _yaw = target.eulerAngles.y;
                _pitch = config != null ? Mathf.Clamp(config.initialPitch, config.minPitch, config.maxPitch) : 20f;
            }
            ApplyCursorState();
        }

        public void SetMadnessVisuals(float rollDegrees, float fovOffset)
        {
            _madnessRollDegrees = rollDegrees;
            _madnessFovOffset = fovOffset;
        }

        public static void RequestMadnessVisuals(float rollDegrees, float fovOffset)
        {
            if (ActiveInstance != null) ActiveInstance.SetMadnessVisuals(rollDegrees, fovOffset);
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
