using UnityEngine;

namespace StudyUI
{
    public class GemPickup : MonoBehaviour
    {
        private bool taken;
        void OnTriggerEnter(Collider other)
        {
            if (taken || !other.TryGetComponent(out LevelCollector collector)) return;
            taken = true;
            collector.Collect();
            Destroy(gameObject);
        }
    }
}
