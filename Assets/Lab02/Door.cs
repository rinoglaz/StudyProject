using UnityEngine;

namespace DungeonLab
{
    public class Door : MonoBehaviour
    {
        public float openHeight = 3.5f, speed = 2f;
        private Vector3 target;
        private bool opening;

        public void Open()
        {
            target = transform.position + Vector3.up * openHeight;
            opening = true;
            Debug.Log("Дверь открывается");
        }

        void Update()
        {
            if (!opening) return;
            transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);
            if (transform.position == target) opening = false;
        }
    }
}
