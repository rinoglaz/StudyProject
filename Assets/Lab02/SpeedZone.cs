using UnityEngine;

namespace DungeonLab
{
    public class SpeedZone : MonoBehaviour
    {
        private DungeonPlayer player;

        void OnTriggerEnter(Collider other)
        {
            if (!other.TryGetComponent(out DungeonPlayer controller)) return;
            player = controller;
            player.SetSpeedMultiplier(2f);
        }

        void OnTriggerExit(Collider other)
        {
            if (player && other.gameObject == player.gameObject) ResetSpeed();
        }

        void OnDisable() => ResetSpeed();

        void ResetSpeed()
        {
            if (player) player.SetSpeedMultiplier(1f);
            player = null;
        }
    }
}
