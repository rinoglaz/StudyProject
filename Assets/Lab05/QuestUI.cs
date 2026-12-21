using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

using StudyUI;

using VaultFX;
namespace LabFive
{
    public class QuestUI : MonoBehaviour
    {
        public bool mainMenu;
        public DungeonLab.DungeonPlayer player;
        private GameObject hud, pausePanel, finishPanel;
        private ScreenLayout.Label counter, timer, result;
        private bool paused, finished, loading;
        private int lastSecond = -1;

        public static int ResumeFrame { get; private set; } = -1;
        bool intro;
        float startTime;
        public void BeginIntro()
        {
            intro = true;
            hud.SetActive(false);
        }
        public void EndIntro()
        {
            intro = false;
            startTime = Time.timeSinceLevelLoad;
            hud.SetActive(true);
        }

        void Awake()
        {
            Time.timeScale = 1f;
            var layout = new ScreenLayout();
            if (mainMenu)
            {
                SetCursor(true);
                layout.BuildMenu(() => Load("Lab05"), Quit);
                return;
            }
            hud = layout.BuildHud(out counter, out timer);
            pausePanel = layout.BuildPause(Resume, Restart, BackToMenu);
            finishPanel = layout.BuildFinish(Restart, BackToMenu, out result);
        }

        public void ShowCount(int current, int total)
        {
            counter.Set($"Кристаллы: {current} / {total}");
        }

        // После Update контроллера, чтобы Esc при возобновлении не освобождал мышь.
        void LateUpdate()
        {
            if (intro || mainMenu || finished || loading) return;
            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            {
                if (paused) Resume();
                else
                {
                    paused = true;
                    pausePanel.SetActive(true);
                    Freeze();
                }
            }
            int seconds = Mathf.FloorToInt((Time.timeSinceLevelLoad - startTime));
            if (seconds == lastSecond) return;
            lastSecond = seconds;
            timer.Set($"{seconds / 60:00}:{seconds % 60:00}");
        }

        static void SetCursor(bool visible)
        {
            Cursor.lockState = visible ? CursorLockMode.None : CursorLockMode.Locked;
            Cursor.visible = visible;
        }

        void Freeze()
        {
            Time.timeScale = 0f;
            player.enabled = false;
            SetCursor(true);
        }

        public void Resume()
        {
            if (finished || loading || !paused) return;
            ResumeFrame = Time.frameCount;
            paused = false;
            pausePanel.SetActive(false);
            Time.timeScale = 1f;
            player.enabled = true;
            SetCursor(false);
        }

        public void Finish()
        {
            if (finished || loading) return;
            finished = true;
            float seconds = (Time.timeSinceLevelLoad - startTime);
            result.Set($"Время прохождения: {seconds:0.00} с");
            hud.SetActive(false);
            pausePanel.SetActive(false);
            finishPanel.SetActive(true);
            Freeze();
        }

        public void Restart() => Load(SceneManager.GetActiveScene().name);
        public void BackToMenu() => Load("MainMenu05");

        void Load(string scene)
        {
            if (loading) return;
            loading = true;
            Time.timeScale = 1f;
            SceneManager.LoadScene(scene);
        }

        public void Quit()
        {
            Debug.Log("Нажата кнопка «Выход»");
            Application.Quit();
        }

        void OnDestroy()
        {
            Time.timeScale = 1f;
            SetCursor(true);
        }
    }
}
