using Se7en.Audio;
using Se7en.CameraSystem;
using UnityEngine;

namespace Se7en.Interaction
{
    /// <summary>
    /// Cửa ống thông gió ở trạng thái đóng mặc định. Khi tương tác sẽ trượt mở mượt,
    /// sinh hiệu ứng bụi/đất cát rơi xuống, rung camera và phát SFX mở cửa.
    /// </summary>
    public class VentDoor : MonoBehaviour, IInteractable
    {
        [Tooltip("Nhãn hiển thị trên UI icon khi đứng gần cửa.")]
        [SerializeField] private string promptLabel = "Mở cửa";

        [Tooltip("Hướng và khoảng dịch chuyển (world space) khi cửa trượt mở — tránh lệch trục do xoay FBX Blender.")]
        [SerializeField] private Vector3 openWorldOffset = new Vector3(0f, 2.7f, 0f);

        [Tooltip("Thời gian mở cửa (giây).")]
        [Min(0.05f)]
        [SerializeField] private float openDuration = 0.65f;

        [Tooltip("Collider chặn nhân vật khi cửa đóng.")]
        [SerializeField] private Collider blockingCollider;

        [Header("VFX & Rung màn hình")]
        [Tooltip("Prefab hiệu ứng đất cát / bụi rơi xuống khi mở cửa.")]
        [SerializeField] private GameObject dustFallVfxPrefab;

        [Tooltip("Thời lượng rung màn hình khi mở cửa (giây).")]
        [SerializeField] private float shakeDuration = 0.45f;

        [Tooltip("Biên độ rung màn hình khi mở cửa.")]
        [SerializeField] private float shakeMagnitude = 0.16f;

        private Vector3 _closedWorldPos;
        private Vector3 _openWorldPos;
        private bool _isOpen;
        private bool _isMoving;
        private float _moveTimer;

        public string PromptLabel => promptLabel;
        public bool CanInteract => !_isOpen;

        public Vector3 InteractionPosition
        {
            get
            {
                Renderer rend = GetComponent<Renderer>();
                return rend != null ? rend.bounds.center : transform.position;
            }
        }

        private void Awake()
        {
            _closedWorldPos = transform.position;
            _openWorldPos = _closedWorldPos + openWorldOffset;

            if (blockingCollider == null)
            {
                blockingCollider = GetComponent<Collider>();
            }
        }

        public void Interact(GameObject interactor)
        {
            if (_isOpen)
            {
                return;
            }

            _isOpen = true;
            _isMoving = true;
            _moveTimer = 0f;

            if (blockingCollider != null)
            {
                blockingCollider.enabled = false;
            }

            // Phát SFX + Rung màn hình + Sinh bụi/đất cát rơi từ mép trên cửa ống thông gió.
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayDoorOpen();
            }

            ThirdPersonFreeCamera.RequestShake(shakeDuration, shakeMagnitude);

            if (dustFallVfxPrefab != null)
            {
                Vector3 vfxPos = InteractionPosition + Vector3.up * 1.1f;
                GameObject fx = Instantiate(dustFallVfxPrefab, vfxPos, Quaternion.identity);
                Destroy(fx, 3.0f);
            }
        }

        private void Update()
        {
            if (!_isMoving)
            {
                return;
            }

            _moveTimer += Time.deltaTime;
            float t = Mathf.Clamp01(_moveTimer / openDuration);
            float smoothT = t * t * (3f - 2f * t);
            transform.position = Vector3.Lerp(_closedWorldPos, _openWorldPos, smoothT);

            if (t >= 1f)
            {
                _isMoving = false;
            }
        }
    }
}
