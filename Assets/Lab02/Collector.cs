using UnityEngine;

namespace DungeonLab
{
    public class Collector : MonoBehaviour
    {
        public Door door;
        public int crystalsToOpen = 3;
        private int crystals;
        public bool Complete => crystals >= crystalsToOpen;

        public void AddCrystal()
        {
            crystals++;
            Debug.Log($"Кристаллов собрано: {crystals}/{crystalsToOpen}");
            if (crystals == crystalsToOpen) door.Open();
        }
    }
}
