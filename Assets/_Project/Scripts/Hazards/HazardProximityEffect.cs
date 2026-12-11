using UnityEngine;

namespace Se7en.Hazards
{
    /// <summary>
    /// Hiệu ứng P2: đẩy nhẹ Vignette khi một MovingHazard hoặc PulsingHazard đang bật quét sát người chơi.
    /// Tái sử dụng bản clone PostProcessProfile runtime bên trong PlayerHealth (không sửa asset gốc, không Find* mỗi frame).
    /// </summary>
    [RequireComponent(typeof(PlayerHealth))]
    public class HazardProximityEffect : MonoBehaviour
    {
        [Tooltip("Khoảng cách tối đa bắt đầu đẩy nhẹ Vignette cảnh báo cận kề (mét).")]
        [Min(1f)]
        [SerializeField] private float detectRadius = 4.5f;

        [Tooltip("Khoảng cách gần nhất đạt mức đẩy Vignette tối đa (mét).")]
        [Min(0.2f)]
        [SerializeField] private float closeRadius = 1.2f;

        [Tooltip("Độ tăng cường độ Vignette tối đa khi hazard quét sát người chơi.")]
        [Range(0f, 0.35f)]
        [SerializeField] private float maxExtraVignette = 0.14f;

        [Tooltip("Tốc độ chuyển mượt Vignette khi hazard tiến lại / rời xa.")]
        [Min(1f)]
        [SerializeField] private float smoothSpeed = 6.0f;

        private PlayerHealth _playerHealth;
        private float _currentBoost;

        private void Awake()
        {
            _playerHealth = GetComponent<PlayerHealth>();
        }

        private void Update()
        {
            if (_playerHealth == null || _playerHealth.IsDead || _playerHealth.HasWon)
            {
                return;
            }

            Vector3 pos = transform.position;
            float minDistSq = detectRadius * detectRadius;
            bool foundClose = false;

            var moving = MovingHazard.ActiveHazards;
            for (int i = 0; i < moving.Count; i++)
            {
                MovingHazard h = moving[i];
                if (h == null || !h.isActiveAndEnabled) continue;

                float dSq = (h.CurrentWorldPosition - pos).sqrMagnitude;
                if (dSq < minDistSq)
                {
                    minDistSq = dSq;
                    foundClose = true;
                }
            }

            var pulsing = PulsingHazard.ActiveHazards;
            for (int i = 0; i < pulsing.Count; i++)
            {
                PulsingHazard p = pulsing[i];
                if (p == null || !p.isActiveAndEnabled || !p.IsDangerousNow) continue;

                float dSq = (p.CurrentWorldPosition - pos).sqrMagnitude;
                if (dSq < minDistSq)
                {
                    minDistSq = dSq;
                    foundClose = true;
                }
            }

            var rotors = RotatingHazard.ActiveRotors;
            for (int i = 0; i < rotors.Count; i++)
            {
                RotatingHazard r = rotors[i];
                if (r == null || !r.isActiveAndEnabled) continue;

                float dSq = (r.CurrentWorldPosition - pos).sqrMagnitude;
                if (dSq < minDistSq)
                {
                    minDistSq = dSq;
                    foundClose = true;
                }
            }

            float targetBoost = 0f;
            if (foundClose)
            {
                float dist = Mathf.Sqrt(minDistSq);
                float proximity = 1f - Mathf.InverseLerp(closeRadius, detectRadius, dist);
                targetBoost = Mathf.SmoothStep(0f, 1f, proximity) * maxExtraVignette;
            }

            _currentBoost = Mathf.Lerp(_currentBoost, targetBoost, Time.deltaTime * smoothSpeed);
            _playerHealth.SetProximityVignetteBoost(_currentBoost);
        }

        private void OnDisable()
        {
            _currentBoost = 0f;
            if (_playerHealth != null)
            {
                _playerHealth.SetProximityVignetteBoost(0f);
            }
        }
    }
}
