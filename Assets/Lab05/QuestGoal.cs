using UnityEngine;

using StudyUI;

using VaultFX;
namespace LabFive
{
    public class QuestGoal : MonoBehaviour
    {
        void OnTriggerEnter(Collider other)
        {
            if (other.TryGetComponent(out QuestCollector collector) && collector.Complete)
                collector.ui.Finish();
        }
    }
}
