using Se7en.CameraSystem;
using Se7en.Visuals;
using UnityEngine;

namespace Se7en.Interaction
{
    /// <summary>
    /// Nút bấm ở phòng 2. Khi Char9 đứng sát và bấm UI icon tương tác, nút thụt vào,
    /// chuyển màu đèn sang xanh lá, phát tia sáng VFX, rung nhẹ màn hình và mở các bậc platform thu gọn.
    /// </summary>
    public class PlatformButton : MonoBehaviour, IInteractable
    {
        [Tooltip("Nhãn hiển thị trên UI icon khi đứng gần nút bấm.")]
        [SerializeField] private string promptLabel = "Bấm nút";

        [Tooltip("Danh sách các bậc platform sẽ được mở ra khi bấm nút.")]
        [SerializeField] private RetractablePlatform[] targetPlatforms;

        [Tooltip("Độ thụt vào của nút khi được bấm (world space).")]
        [SerializeField] private Vector3 pressedWorldOffset = new Vector3(0f, 0f, -0.12f);

        [Tooltip("Prefab hiệu ứng tia sáng khi bấm nút thành công.")]
        [SerializeField] private GameObject sparkVfxPrefab;

        [Tooltip("Hiệu ứng phát sáng nhấp nháy của nút (tùy chọn).")]
        [SerializeField] private ButtonGlowPulse glowPulse;

        [Tooltip("Màu phát sáng sau khi nút đã được bấm (Xanh lá #2EE67B).")]
        [SerializeField] private Color activatedGlowColor = new Color(0.18f, 0.90f, 0.48f, 1f);

        private bool _isActivated;

        public string PromptLabel => promptLabel;
        public bool CanInteract => !_isActivated;

        public Vector3 InteractionPosition
        {
            get
            {
                Renderer rend = GetComponent<Renderer>();
                return rend != null ? rend.bounds.center : transform.position;
            }
        }

        public void Interact(GameObject interactor)
        {
            if (_isActivated)
            {
                return;
            }

            _isActivated = true;
            transform.position += pressedWorldOffset;

            if (glowPulse != null)
            {
                glowPulse.SetGlowState(activatedGlowColor, enablePulse: false);
            }

            ThirdPersonFreeCamera.RequestShake(0.35f, 0.12f);

            if (sparkVfxPrefab != null)
            {
                GameObject fx = Instantiate(sparkVfxPrefab, InteractionPosition, Quaternion.identity);
                Destroy(fx, 2.5f);
            }

            if (targetPlatforms == null)
            {
                return;
            }

            for (int i = 0; i < targetPlatforms.Length; i++)
            {
                if (targetPlatforms[i] != null)
                {
                    targetPlatforms[i].Extend();
                }
            }
        }
    }
}
