using UnityEngine;

namespace StudyUI
{
    public class LevelCollector : MonoBehaviour
    {
        public DungeonLab.Door door;
        public int crystalsToOpen = 3;
        public LevelUI ui;
        private int count;
        public bool Complete => count >= crystalsToOpen;

        void Start() => ui.ShowCount(count, crystalsToOpen);

        public void Collect()
        {
            count++;
            ui.ShowCount(count, crystalsToOpen);
            if (count == crystalsToOpen) door.Open();
        }
    }
}
