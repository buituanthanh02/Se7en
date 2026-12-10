using UnityEngine;

namespace Se7en.Hazards
{
    /// <summary>
    /// Vùng đích đặt ở cuối ống thông gió phòng 2. Khi Char9 đi vào sẽ báo hoàn thành nhiệm vụ.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public class GoalZone : MonoBehaviour
    {
        private void Awake()
        {
            Collider col = GetComponent<Collider>();
            if (col != null)
            {
                col.isTrigger = true;
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            PlayerHealth health = other.GetComponentInParent<PlayerHealth>();
            if (health != null)
            {
                health.Win();
            }
        }
    }
}
