using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.InputSystem;

namespace LabFive
{
    public class IntroDirector : MonoBehaviour
    {
        public PlayableDirector director;
        public Camera shot, gameplay;
        public DungeonLab.DungeonPlayer player;
        public QuestUI ui;
        public GameObject title;
        public Transform gem;
        Vector3 home;
        bool running;

        void Start()
        {
            running = true;
            home = gem.localPosition;
            ui.BeginIntro();
            player.enabled = false;
            gameplay.enabled = false;
            shot.enabled = true;
            director.stopped += End;
            director.Play();
        }

        void Update()
        {
            if (running && Keyboard.current != null && Keyboard.current.enterKey.wasPressedThisFrame)
                director.Stop();
        }

        void End(PlayableDirector d)
        {
            running = false;
            d.stopped -= End;
            title.SetActive(false);
            gem.localPosition = home;
            shot.enabled = false;
            gameplay.enabled = true;
            player.enabled = true;
            ui.EndIntro();
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        void OnDestroy()
        {
            if (director) director.stopped -= End;
        }
    }
}
