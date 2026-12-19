using UnityEngine;

namespace StudyUI
{
    public class LevelGoal : MonoBehaviour
    {
        void OnTriggerEnter(Collider other)
        {
            if (other.TryGetComponent(out LevelCollector collector) && collector.Complete)
                collector.ui.Finish();
        }
    }
}
