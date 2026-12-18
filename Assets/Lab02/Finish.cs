using UnityEngine;

namespace DungeonLab
{
    public class Finish : MonoBehaviour
    {
        private bool finished;
        void OnTriggerEnter(Collider other)
        {
            if (finished || !other.TryGetComponent(out Collector collector) || !collector.Complete) return;
            finished = true;
            Debug.Log($"Финиш! Время прохождения уровня: {Time.timeSinceLevelLoad:F2} с");
        }
    }
}
