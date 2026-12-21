using UnityEngine;

using StudyUI;

using VaultFX;
namespace LabFive
{
    public class QuestGem : MonoBehaviour
    {
        public HallEffects effects;
        private bool taken;
        void OnTriggerEnter(Collider other)
        {
            if (taken || !other.TryGetComponent(out QuestCollector collector)) return;
            taken = true;
            collector.Collect();
            effects.CollectAt(transform.position);
            Destroy(gameObject);
        }
    }
}
