using Se7en.Audio;
using UnityEngine;

namespace Se7en.Interaction
{
    /// <summary>
    /// Bậc platform ở phòng 2 bắt đầu ở trạng thái thu gọn vào tường,
    /// khi nút bấm được kích hoạt sẽ trượt mở ra kèm hiệu ứng bụi rơi và âm thanh cơ khí.
    /// </summary>
    public class RetractablePlatform : MonoBehaviour
    {
        [Tooltip("Độ lệch vị trí (world space) khi platform thu gọn so với vị trí mở sẵn trong map.")]
        [SerializeField] private Vector3 retractedWorldOffset = new Vector3(0f, 0f, -1.75f);

        [Tooltip("Độ trễ trước khi bậc này bắt đầu trượt ra (giây).")]
        [Min(0f)]
        [SerializeField] private float extendDelay = 0f;

        [Tooltip("Thời gian trượt mở ra hoàn toàn (giây).")]
        [Min(0.05f)]
        [SerializeField] private float extendDuration = 0.65f;

        [Tooltip("Prefab hiệu ứng bụi rơi khi platform trượt ra khỏi tường.")]
        [SerializeField] private GameObject dustFallVfxPrefab;

        [Tooltip("Viền phát sáng Cyan hiện lên khi platform trượt ra (tùy chọn).")]
        [SerializeField] private GameObject cyanGlowTrim;

        private Vector3 _extendedWorldPos;
        private Vector3 _retractedWorldPos;
        private Collider _platformCollider;
        private bool _isExtended;
        private bool _isMoving;
        private bool _hasStartedSlide;
        private float _timer;

        public bool IsExtended => _isExtended;
        public bool IsFullySettled => _isExtended && !_isMoving;

        private void Awake()
        {
            _extendedWorldPos = transform.position;
            _retractedWorldPos = _extendedWorldPos + retractedWorldOffset;
            _platformCollider = GetComponent<Collider>();

            transform.position = _retractedWorldPos;
            if (_platformCollider != null)
            {
                _platformCollider.enabled = false;
            }

            if (cyanGlowTrim != null)
            {
                cyanGlowTrim.SetActive(false);
            }
        }

        public void Extend()
        {
            if (_isExtended)
            {
                return;
            }

            _isExtended = true;
            _isMoving = true;
            _hasStartedSlide = false;
            _timer = -extendDelay;

            if (_platformCollider != null)
            {
                _platformCollider.enabled = true;
            }

            if (cyanGlowTrim != null)
            {
                cyanGlowTrim.SetActive(true);
            }
        }

        private void Update()
        {
            if (!_isMoving)
            {
                return;
            }

            _timer += Time.deltaTime;
            if (_timer < 0f)
            {
                return;
            }

            if (!_hasStartedSlide)
            {
                _hasStartedSlide = true;
                if (AudioManager.Instance != null)
                {
                    AudioManager.Instance.PlayPlatformSlide();
                }

                if (dustFallVfxPrefab != null)
                {
                    Renderer rend = GetComponent<Renderer>();
                    Vector3 vfxPos = rend != null ? rend.bounds.center : _extendedWorldPos;
                    GameObject fx = Instantiate(dustFallVfxPrefab, vfxPos, Quaternion.identity);
                    Destroy(fx, 3.0f);
                }
            }

            float t = Mathf.Clamp01(_timer / extendDuration);
            float smoothT = t * t * (3f - 2f * t);
            transform.position = Vector3.Lerp(_retractedWorldPos, _extendedWorldPos, smoothT);

            if (t >= 1f)
            {
                _isMoving = false;
            }
        }
    }
}
