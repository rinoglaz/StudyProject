using UnityEngine;

namespace DungeonLab
{
    public class Crystal : MonoBehaviour
    {
        private bool collected;
        void OnTriggerEnter(Collider other)
        {
            if (collected || !other.TryGetComponent(out Collector collector)) return;
            collected = true;
            collector.AddCrystal();
            Destroy(gameObject);
        }
    }
}
