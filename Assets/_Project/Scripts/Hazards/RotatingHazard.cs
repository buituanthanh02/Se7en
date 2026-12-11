using System.Collections.Generic;
using Se7en.Gameplay;
using UnityEngine;

namespace Se7en.Hazards
{
    /// <summary>
    /// Chướng ngại vật dạng trục xoay (cánh quạt laser quay tròn 360° quanh trụ tâm).
    /// Các cánh con gắn HazardZone + BoxCollider (isTrigger=true) + Rigidbody isKinematic để chạm là Death
    /// mà không đẩy kẹt CharacterController.
    /// </summary>
    public class RotatingHazard : MonoBehaviour
    {
        public static readonly List<RotatingHazard> ActiveRotors = new List<RotatingHazard>();

        [Header("Thông số trục xoay")]
        [Tooltip("Trục quay trong World Space (mặc định Vector3.up quay ngang trên mặt sàn).")]
        [SerializeField] private Vector3 rotationAxis = Vector3.up;

        [Tooltip("Tốc độ xoay ở Ngày 1 (độ/giây). Số âm = xoay ngược chiều kim đồng hồ.")]
        [SerializeField] private float degreesPerSecond = 62f;

        [Tooltip("Độ lệch pha khởi đầu (0 đến 1 cho nửa vòng 180° của thanh đôi). 0.5 = xoay lệch 90° so với rotor gốc.")]
        [Range(0f, 1f)]
        [SerializeField] private float phaseOffset = 0f;

        [Header("Cấu hình Ngày 2 (Hard Mode)")]
        [Tooltip("Nếu bật, trục xoay này chỉ xuất hiện trong Ngày 2.")]
        [SerializeField] private bool onlyInHardMode = false;

        [Tooltip("Hệ số tăng tốc độ xoay trong Ngày 2.")]
        [Range(1.0f, 2.5f)]
        [SerializeField] private float hardModeSpeedMultiplier = 1.38f;

        private Rigidbody _rb;
        private Vector3 _normalizedAxis;
        private float _currentAngle;

        public Vector3 CurrentWorldPosition => transform.position;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody>();
            if (_rb != null)
            {
                _rb.isKinematic = true;
                _rb.useGravity = false;
                _rb.interpolation = RigidbodyInterpolation.Interpolate;
            }

            _normalizedAxis = rotationAxis.sqrMagnitude > 0.0001f ? rotationAxis.normalized : Vector3.up;
            _currentAngle = phaseOffset * 180f;
            if (Mathf.Abs(_currentAngle) > 0.01f)
            {
                transform.rotation = Quaternion.AngleAxis(_currentAngle, _normalizedAxis);
            }

            if (onlyInHardMode && !GameModeController.IsHardMode)
            {
                gameObject.SetActive(false);
            }
        }

        private void OnEnable()
        {
            if (!ActiveRotors.Contains(this))
            {
                ActiveRotors.Add(this);
            }
        }

        private void OnDisable()
        {
            ActiveRotors.Remove(this);
        }

        private void FixedUpdate()
        {
            if (Time.timeScale <= 0.001f)
            {
                return;
            }

            float speedMult = GameModeController.IsHardMode ? hardModeSpeedMultiplier : 1f;
            _currentAngle += degreesPerSecond * speedMult * Time.fixedDeltaTime;
            Quaternion nextRot = Quaternion.AngleAxis(_currentAngle, _normalizedAxis);

            if (_rb != null)
            {
                _rb.MoveRotation(nextRot);
            }
            else
            {
                transform.rotation = nextRot;
            }
        }
    }
}
