using System;
using System.Collections;
using System.Collections.Generic;
using Se7en.Audio;
using Se7en.Hazards;
using Se7en.Player;
using UnityEngine;

namespace Se7en.Interaction
{
    /// <summary>
    /// Quét các vật thể IInteractable ở gần Char9 để bật World-Space Prompt tại vật thể.
    /// Hỗ trợ bấm phím [F] hoặc click chuột trái vào World-Space UI icon.
    /// Phát âm thanh và mở cửa/platform NGAY LẬP TỨC (0ms delay), đồng thời khóa di chuyển đến khi bấm xong.
    /// </summary>
    public class PlayerInteractor : MonoBehaviour
    {
        [Tooltip("Bán kính đứng cạnh vật thể để hiện World-Space Prompt (đơn vị Unity).")]
        [Min(0.5f)]
        [SerializeField] private float interactRadius = 3.4f;

        [Tooltip("Phím tắt tương tác nhanh trên bàn phím (mặc định F).")]
        [SerializeField] private KeyCode interactKey = KeyCode.F;

        [Tooltip("Thời gian khóa di chuyển trong lúc nhân vật thực hiện animation bấm nút / mở cửa (giây).")]
        [Min(0.1f)]
        [SerializeField] private float interactLockDuration = 0.85f;

        [SerializeField] private PlayerAnimation playerAnimation;
        [SerializeField] private PlayerMovement playerMovement;
        [SerializeField] private PlayerHealth playerHealth;

        private readonly List<IInteractable> _allInteractables = new List<IInteractable>();
        private IInteractable _currentTarget;
        private bool _isInteracting;
        private Coroutine _interactRoutine;

        public event Action<IInteractable> OnTargetChanged;

        public IInteractable CurrentTarget => _currentTarget;

        private void Awake()
        {
            if (playerAnimation == null) playerAnimation = GetComponent<PlayerAnimation>();
            if (playerMovement == null) playerMovement = GetComponent<PlayerMovement>();
            if (playerHealth == null) playerHealth = GetComponent<PlayerHealth>();
        }

        private void OnDisable()
        {
            if (_interactRoutine != null)
            {
                StopCoroutine(_interactRoutine);
                _interactRoutine = null;
                _isInteracting = false;
            }
        }

        private void Start()
        {
            MonoBehaviour[] behaviours = FindObjectsOfType<MonoBehaviour>(true);
            for (int i = 0; i < behaviours.Length; i++)
            {
                if (behaviours[i] is IInteractable interactable)
                {
                    _allInteractables.Add(interactable);
                }
            }
        }

        private void Update()
        {
            if (Time.timeScale <= 0.001f)
            {
                return;
            }

            IInteractable nearest = FindNearestInteractable();
            if (nearest != _currentTarget)
            {
                bool appeared = nearest != null && _currentTarget == null;
                _currentTarget = nearest;
                OnTargetChanged?.Invoke(_currentTarget);

                // Tier 1 Roblox Audio: phát tiếng pop nhẹ ngay khi biển [F] hiện lên.
                if (appeared && AudioManager.Instance != null)
                {
                    AudioManager.Instance.PlayPromptPop();
                }
            }

            if (_currentTarget != null && Input.GetKeyDown(interactKey))
            {
                InteractWithCurrent();
            }
        }

        /// <summary>Gọi khi người chơi bấm phím F hoặc click chuột trái vào World-Space icon.</summary>
        public void InteractWithCurrent()
        {
            if (_isInteracting || _currentTarget == null || !_currentTarget.CanInteract)
            {
                return;
            }

            if (playerMovement != null && !playerMovement.CanControl)
            {
                return;
            }

            IInteractable targetToUse = _currentTarget;
            _interactRoutine = StartCoroutine(PerformInteractRoutine(targetToUse));
        }

        private IEnumerator PerformInteractRoutine(IInteractable target)
        {
            _isInteracting = true;

            if (playerMovement != null)
            {
                playerMovement.CanControl = false;
            }

            Vector3 lookDir = target.InteractionPosition - transform.position;
            lookDir.y = 0f;
            if (lookDir.sqrMagnitude > 0.001f)
            {
                transform.rotation = Quaternion.LookRotation(lookDir.normalized, Vector3.up);
            }

            // Tier 2 + Tier 3 Roblox Audio: phản hồi NGAY LẬP TỨC (0ms delay), không chờ animation.
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayInteractClick();
            }

            if (playerAnimation != null)
            {
                playerAnimation.TriggerInteract();
            }

            _currentTarget = null;
            OnTargetChanged?.Invoke(null);

            if (target != null && target.CanInteract)
            {
                target.Interact(gameObject);
            }

            // Giữ khóa di chuyển cho tới khi động tác bấm nút/mở cửa chạy xong.
            yield return new WaitForSeconds(interactLockDuration);

            _isInteracting = false;
            _interactRoutine = null;

            bool canResume = playerHealth == null || (!playerHealth.IsDead && !playerHealth.HasWon);
            if (canResume && playerMovement != null)
            {
                playerMovement.CanControl = true;
            }
        }

        private IInteractable FindNearestInteractable()
        {
            if (_isInteracting || (playerMovement != null && !playerMovement.CanControl))
            {
                return null;
            }

            Vector3 origin = transform.position + Vector3.up * 0.9f;
            float bestSqrDist = interactRadius * interactRadius;
            IInteractable best = null;

            for (int i = 0; i < _allInteractables.Count; i++)
            {
                IInteractable candidate = _allInteractables[i];
                if (candidate == null || !candidate.CanInteract)
                {
                    continue;
                }

                float sqrDist = (candidate.InteractionPosition - origin).sqrMagnitude;
                if (sqrDist <= bestSqrDist)
                {
                    bestSqrDist = sqrDist;
                    best = candidate;
                }
            }

            return best;
        }
    }
}
