using UnityEngine;

namespace Se7en.Player
{
    /// <summary>
    /// Đồng bộ trạng thái hành động của Char9 (Idle, Run, Jump, Interact, Death) sang Animator.
    /// </summary>
    public class PlayerAnimation : MonoBehaviour
    {
        private static readonly int SpeedHash = Animator.StringToHash("Speed");
        private static readonly int IsGroundedHash = Animator.StringToHash("IsGrounded");
        private static readonly int JumpHash = Animator.StringToHash("Jump");
        private static readonly int InteractHash = Animator.StringToHash("Interact");
        private static readonly int DeathHash = Animator.StringToHash("Death");

        [Tooltip("Animator gắn trên model Char9 (tự tìm trong con nếu để trống).")]
        [SerializeField] private Animator animator;

        [Tooltip("Component di chuyển của nhân vật.")]
        [SerializeField] private PlayerMovement playerMovement;

        private bool _isDead;

        private void Awake()
        {
            if (playerMovement == null)
            {
                playerMovement = GetComponent<PlayerMovement>();
            }

            if (animator == null)
            {
                animator = GetComponentInChildren<Animator>();
            }
        }

        private void OnEnable()
        {
            if (playerMovement != null)
            {
                playerMovement.OnJumped += HandleJumped;
            }
        }

        private void OnDisable()
        {
            if (playerMovement != null)
            {
                playerMovement.OnJumped -= HandleJumped;
            }
        }

        private void Update()
        {
            if (animator == null || playerMovement == null || _isDead)
            {
                return;
            }

            animator.SetFloat(SpeedHash, playerMovement.NormalizedSpeed);
            animator.SetBool(IsGroundedHash, playerMovement.IsGrounded);
        }

        private void HandleJumped()
        {
            if (animator == null || _isDead)
            {
                return;
            }

            animator.SetTrigger(JumpHash);
        }

        /// <summary>Kích hoạt animation tương tác (mở cửa, bấm nút).</summary>
        public void TriggerInteract()
        {
            if (animator == null || _isDead)
            {
                return;
            }

            animator.SetTrigger(InteractHash);
        }

        /// <summary>Kích hoạt animation chết và khóa các cập nhật animation khác.</summary>
        public void TriggerDeath()
        {
            if (animator == null || _isDead)
            {
                return;
            }

            _isDead = true;
            animator.SetFloat(SpeedHash, 0f);
            animator.SetTrigger(DeathHash);
        }
    }
}
