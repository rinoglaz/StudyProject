using UnityEngine;

using StudyUI;

namespace VaultFX
{
    public class VaultGoal : MonoBehaviour
    {
        void OnTriggerEnter(Collider other)
        {
            if (other.TryGetComponent(out VaultCollector collector) && collector.Complete)
                collector.ui.Finish();
        }
    }
}
