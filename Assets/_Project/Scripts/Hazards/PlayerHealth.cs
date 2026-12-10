using System;
using Se7en.Audio;
using Se7en.CameraSystem;
using Se7en.Player;
using UnityEngine;

namespace Se7en.Hazards
{
    /// <summary>
    /// Quản lý trạng thái sống/chết và hoàn thành nhiệm vụ của Char9 kèm VFX, SFX và rung camera.
    /// </summary>
    public class PlayerHealth : MonoBehaviour
    {
        [SerializeField] private PlayerMovement playerMovement;
        [SerializeField] private PlayerAnimation playerAnimation;

        [Header("VFX")]
        [SerializeField] private GameObject deathVfxPrefab;
        [SerializeField] private GameObject winVfxPrefab;

        private bool _isDead;
        private bool _hasWon;

        public event Action OnDied;
        public event Action OnWon;

        public bool IsDead => _isDead;
        public bool HasWon => _hasWon;

        private void Awake()
        {
            if (playerMovement == null)
            {
                playerMovement = GetComponent<PlayerMovement>();
            }

            if (playerAnimation == null)
            {
                playerAnimation = GetComponent<PlayerAnimation>();
            }
        }

        public void Die()
        {
            if (_isDead || _hasWon)
            {
                return;
            }

            _isDead = true;

            if (playerMovement != null)
            {
                playerMovement.CanControl = false;
            }

            if (playerAnimation != null)
            {
                playerAnimation.TriggerDeath();
            }

            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayDeath();
            }

            ThirdPersonFreeCamera.RequestShake(0.42f, 0.22f);

            if (deathVfxPrefab != null)
            {
                GameObject fx = Instantiate(deathVfxPrefab, transform.position + Vector3.up * 0.9f, Quaternion.identity);
                Destroy(fx, 3.0f);
            }

            OnDied?.Invoke();
        }

        public void Win()
        {
            if (_isDead || _hasWon)
            {
                return;
            }

            _hasWon = true;

            if (playerMovement != null)
            {
                playerMovement.CanControl = false;
            }

            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayWin();
            }

            if (winVfxPrefab != null)
            {
                GameObject fx = Instantiate(winVfxPrefab, transform.position + Vector3.up * 1.6f, Quaternion.identity);
                Destroy(fx, 5.0f);
            }

            OnWon?.Invoke();
        }
    }
}
