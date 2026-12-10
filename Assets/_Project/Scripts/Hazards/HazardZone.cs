using UnityEngine;

namespace Se7en.Hazards
{
    /// <summary>
    /// Vùng nguy hiểm (Bẫy hoặc Vực phòng 2): khi Char9 đi vào Trigger sẽ lập tức kích hoạt Death.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public class HazardZone : MonoBehaviour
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
                health.Die();
            }
        }
    }
}
