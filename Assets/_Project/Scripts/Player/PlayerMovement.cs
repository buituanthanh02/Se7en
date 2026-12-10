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

        /// <summary>Sự kiện bắn ra mỗi khi nhân vật thực hiện bước nhảy thành công.</summary>
        public event Action OnJumped;

        public bool IsGrounded => _controller != null && _controller.isGrounded;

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
                return;
            }

            UpdateGroundedState();
            UpdateHorizontalMovement();
            UpdateJumpAndGravity();
            UpdateFootstepSfx();

            Vector3 finalVelocity = _horizontalVelocity;
            finalVelocity.y = _verticalVelocity;
            _controller.Move(finalVelocity * Time.deltaTime);
        }

        private void UpdateGroundedState()
        {
            if (_controller.isGrounded)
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
            if (_controller.isGrounded)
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
                _verticalVelocity = Mathf.Sqrt(-2f * config.gravity * config.jumpHeight);
                _coyoteTimer = 0f;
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
            if (_controller.isGrounded && _horizontalVelocity.sqrMagnitude > 0.5f)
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
