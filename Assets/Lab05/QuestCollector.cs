using UnityEngine;

using StudyUI;

using VaultFX;
namespace LabFive
{
    public class QuestCollector : MonoBehaviour
    {
        public DungeonLab.Door door;
        public int crystalsToOpen = 3;
        public QuestUI ui;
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
