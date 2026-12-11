using System;
using Se7en.Audio;
using UnityEngine;

namespace Se7en.Player
{
    /// <summary>
    /// Điều khiển di chuyển tự do (WASD) và nhảy (Space) cho Char9 bằng CharacterController.
    /// Di chuyển theo hướng nhìn ngang của Camera và phát SFX bước chân / nhảy.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public class PlayerMovement : MonoBehaviour
    {
        [Tooltip("Cấu hình thông số di chuyển và nhảy.")]
        [SerializeField] private PlayerConfig config;

        [Tooltip("Transform của camera dùng làm hệ quy chiếu cho WASD (tự lấy Camera.main nếu để trống).")]
        [SerializeField] private Transform cameraTransform;

        [Tooltip("Khoảng thời gian giữa 2 tiếng bước chân khi đang chạy (giây).")]
        [Min(0.1f)]
        [SerializeField] private float footstepInterval = 0.34f;

        private CharacterController _controller;
        private Vector3 _horizontalVelocity;
        private float _verticalVelocity;
        private float _coyoteTimer;
        private float _footstepTimer;
        private bool _canControl = true;
        private bool _isGroundedThisFrame;
        private Vector3 _externalPlatformDisplacement;
        private bool _externalGroundedSupport;
        private float _externalPlatformUpSpeed;
        private bool _justJumpedThisFrame;

        /// <summary>Sự kiện bắn ra mỗi khi nhân vật thực hiện bước nhảy thành công.</summary>
        public event Action OnJumped;

        public bool IsGrounded => _isGroundedThisFrame || (_controller != null && _controller.isGrounded);

        /// <summary>
        /// Cho phép các khối di chuyển (BobbingColumnBlock, RollingBeamHazard) gửi độ dời và trạng thái bám sàn
        /// vào cùng 1 lệnh CharacterController.Move duy nhất mỗi frame, tránh mất isGrounded khi khối đi lên.
        /// </summary>
        public void AddExternalPlatformMotion(Vector3 displacement, bool groundedSupport, float platformUpSpeed = 0f)
        {
            _externalPlatformDisplacement += displacement;
            if (groundedSupport)
            {
                _externalGroundedSupport = true;
                if (platformUpSpeed > _externalPlatformUpSpeed)
                {
                    _externalPlatformUpSpeed = platformUpSpeed;
                }
            }
        }

        public float NormalizedSpeed
        {
            get
            {
                if (config == null || config.moveSpeed <= 0.001f)
                {
                    return 0f;
                }

                return Mathf.Clamp01(_horizontalVelocity.magnitude / config.moveSpeed);
            }
        }

        /// <summary>Bật/tắt quyền nhận input di chuyển (khóa khi Death, Win hoặc đang chạy animation Interact).</summary>
        public bool CanControl
        {
            get => _canControl;
            set
            {
                _canControl = value;
                if (!_canControl)
                {
                    _horizontalVelocity = Vector3.zero;
                }
            }
        }

        private void Awake()
        {
            _controller = GetComponent<CharacterController>();
        }

        private void Start()
        {
            if (cameraTransform == null && Camera.main != null)
            {
                cameraTransform = Camera.main.transform;
            }
        }

        private void Update()
        {
            if (config == null || Time.timeScale <= 0.001f)
            {
                ResetExternalPlatformMotion();
                return;
            }

            _justJumpedThisFrame = false;
            UpdateGroundedState();
            UpdateHorizontalMovement();
            UpdateJumpAndGravity();
            UpdateFootstepSfx();

            Vector3 frameMove = _horizontalVelocity * Time.deltaTime;
            frameMove.x += _externalPlatformDisplacement.x;
            frameMove.z += _externalPlatformDisplacement.z;

            if (_justJumpedThisFrame)
            {
                // Khi vừa nhảy từ khối đang đi lên, nâng qua mặt khối trước để không bao giờ bị kẹt chân.
                frameMove.y = _verticalVelocity * Time.deltaTime + Mathf.Max(0f, _externalPlatformDisplacement.y);
            }
            else if (_externalGroundedSupport && _verticalVelocity <= 0f)
            {
                // Bám mượt theo khối đi lên hoặc đi xuống mà không để groundedStickVelocity kéo chìm vào khối đang đi lên.
                frameMove.y = _externalPlatformDisplacement.y >= 0f
                    ? _externalPlatformDisplacement.y + 0.004f
                    : _externalPlatformDisplacement.y + config.groundedStickVelocity * Time.deltaTime;
            }
            else
            {
                frameMove.y = _verticalVelocity * Time.deltaTime + _externalPlatformDisplacement.y;
            }

            _controller.Move(frameMove);
            ResetExternalPlatformMotion();
        }

        private void ResetExternalPlatformMotion()
        {
            _externalPlatformDisplacement = Vector3.zero;
            _externalGroundedSupport = false;
            _externalPlatformUpSpeed = 0f;
        }

        private void UpdateGroundedState()
        {
            // Hỗ trợ ground check từ khối di động khi nhân vật không đang bay lên do vừa nhảy
            _isGroundedThisFrame = _controller.isGrounded || (_externalGroundedSupport && _verticalVelocity <= 0.5f);

            if (_isGroundedThisFrame)
            {
                _coyoteTimer = config.coyoteTime;
                if (_verticalVelocity < 0f)
                {
                    _verticalVelocity = config.groundedStickVelocity;
                }
            }
            else
            {
                _coyoteTimer -= Time.deltaTime;
            }
        }

        private void UpdateHorizontalMovement()
        {
            Vector3 desiredDir = Vector3.zero;

            if (_canControl)
            {
                float inputX = Input.GetAxisRaw("Horizontal");
                float inputZ = Input.GetAxisRaw("Vertical");

                if (Mathf.Abs(inputX) > 0.01f || Mathf.Abs(inputZ) > 0.01f)
                {
                    Vector3 camForward = cameraTransform != null ? cameraTransform.forward : Vector3.forward;
                    Vector3 camRight = cameraTransform != null ? cameraTransform.right : Vector3.right;

                    camForward.y = 0f;
                    camRight.y = 0f;
                    camForward.Normalize();
                    camRight.Normalize();

                    desiredDir = (camForward * inputZ + camRight * inputX).normalized;
                }
            }

            Vector3 targetVelocity = desiredDir * config.moveSpeed;
            if (_isGroundedThisFrame)
            {
                _horizontalVelocity = targetVelocity;
            }
            else
            {
                float lerpFactor = Mathf.Clamp01(config.airControlFactor * 10f * Time.deltaTime);
                _horizontalVelocity = Vector3.Lerp(_horizontalVelocity, targetVelocity, lerpFactor);
            }

            if (desiredDir.sqrMagnitude > 0.001f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(desiredDir, Vector3.up);
                transform.rotation = Quaternion.RotateTowards(
                    transform.rotation,
                    targetRotation,
                    config.rotationSpeed * Time.deltaTime);
            }
        }

        private void UpdateJumpAndGravity()
        {
            if (_canControl && _coyoteTimer > 0f && Input.GetKeyDown(KeyCode.Space))
            {
                float baseJump = Mathf.Sqrt(-2f * config.gravity * config.jumpHeight);
                _verticalVelocity = baseJump + Mathf.Max(0f, _externalPlatformUpSpeed);
                _coyoteTimer = 0f;
                _isGroundedThisFrame = false;
                _justJumpedThisFrame = true;
                if (AudioManager.Instance != null)
                {
                    AudioManager.Instance.PlayJump();
                }

                OnJumped?.Invoke();
            }

            _verticalVelocity += config.gravity * Time.deltaTime;
        }

        private void UpdateFootstepSfx()
        {
            if (_isGroundedThisFrame && _horizontalVelocity.sqrMagnitude > 0.5f)
            {
                _footstepTimer -= Time.deltaTime;
                if (_footstepTimer <= 0f)
                {
                    _footstepTimer = footstepInterval;
                    if (AudioManager.Instance != null)
                    {
                        AudioManager.Instance.PlayFootstep();
                    }
                }
            }
            else
            {
                _footstepTimer = 0.08f;
            }
        }
    }
}
