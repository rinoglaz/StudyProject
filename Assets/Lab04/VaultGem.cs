using UnityEngine;

using StudyUI;

namespace VaultFX
{
    public class VaultGem : MonoBehaviour
    {
        public HallEffects effects;
        private bool taken;
        void OnTriggerEnter(Collider other)
        {
            if (taken || !other.TryGetComponent(out VaultCollector collector)) return;
            taken = true;
            collector.Collect();
            effects.CollectAt(transform.position);
            Destroy(gameObject);
        }
    }
}
