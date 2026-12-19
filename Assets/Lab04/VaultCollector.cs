using UnityEngine;

using StudyUI;

namespace VaultFX
{
    public class VaultCollector : MonoBehaviour
    {
        public DungeonLab.Door door;
        public int crystalsToOpen = 3;
        public VaultUI ui;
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
