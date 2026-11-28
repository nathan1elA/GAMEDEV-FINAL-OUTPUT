using UnityEngine;
using UnityEngine.UI;

namespace GravityShift
{
    // Pause menu and game-over screen. Layout lives in Resources/UI/PauseUI.prefab; this connects its buttons.
    public class PauseManager : MonoBehaviour
    {
        public GameObject pausePanel, gameOverPanel;
        public Button resumeButton, settingsButton, restartButton, mainMenuButton, exitButton;
        public Button respawnButton, gameOverMenuButton;
        public SettingsPanel settings;
        public ConfirmModal exitModal;

        bool bound;

        void Awake() { Bind(); }

        public void Bind()
        {
            if (bound || resumeButton == null || exitModal == null) return;
            bound = true;
            resumeButton.onClick.AddListener(() => GameManager.Instance.SetPaused(false));
            settingsButton.onClick.AddListener(settings.Show);
            restartButton.onClick.AddListener(() => { GameSession.RestartLevel(); SceneUtil.LoadLevel(GameSession.CurrentLevel); });
            mainMenuButton.onClick.AddListener(() => SceneUtil.Load(SceneUtil.MainMenu));
            exitButton.onClick.AddListener(exitModal.Show);
            respawnButton.onClick.AddListener(() => GameManager.Instance.RespawnFromCheckpoint());
            gameOverMenuButton.onClick.AddListener(() => SceneUtil.Load(SceneUtil.MainMenu));
            exitModal.Confirmed += SceneUtil.Quit;
        }

        public void SetPaused(bool paused)
        {
            pausePanel.SetActive(paused);
            if (!paused) { settings.Hide(); exitModal.Hide(); }
        }

        public void ShowGameOver(bool show) { gameOverPanel.SetActive(show); }

        public static PauseManager Create(Transform parent)
        {
            var pause = UIPrefabs.Load<PauseManager>("PauseUI", parent);
            return pause != null ? pause : Build(parent, true);
        }

        // code-built version, used by the baker and as the fallback when no prefab exists
        public static PauseManager Build(Transform parent, bool runtime)
        {
            Canvas canvas = UIFactory.CreateCanvas("PauseUI", 10, runtime);
            if (parent != null) canvas.transform.SetParent(parent, false);
            Transform c = canvas.transform;
            var pause = canvas.gameObject.AddComponent<PauseManager>();

            pause.pausePanel = UIFactory.FullScreen(c, "PausePanel", new Color(0, 0, 0, 0.7f)).gameObject;
            var box = UIFactory.Panel(pause.pausePanel.transform, "Box", new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(600, 720), UIFactory.Dark);
            UIFactory.Label(box.transform, "PAUSED", 56, new Vector2(0.5f, 1), new Vector2(0, -30), new Vector2(500, 80), TextAnchor.MiddleCenter, UIFactory.Cyan, FontStyle.Bold);
            float y = -170f;
            pause.resumeButton = PauseButton(box.transform, "RESUME", ref y);
            pause.settingsButton = PauseButton(box.transform, "SETTINGS", ref y);
            pause.restartButton = PauseButton(box.transform, "RESTART", ref y);
            pause.mainMenuButton = PauseButton(box.transform, "MAIN MENU", ref y);
            pause.exitButton = PauseButton(box.transform, "EXIT", ref y);
            pause.pausePanel.SetActive(false);

            pause.gameOverPanel = UIFactory.FullScreen(c, "GameOverPanel", new Color(0.2f, 0f, 0f, 0.8f)).gameObject;
            var obox = UIFactory.Panel(pause.gameOverPanel.transform, "Box", new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(700, 480), UIFactory.Dark);
            UIFactory.Label(obox.transform, "YOU FAILED", 64, new Vector2(0.5f, 1), new Vector2(0, -40), new Vector2(600, 90), TextAnchor.MiddleCenter, Color.red, FontStyle.Bold);
            pause.respawnButton = UIFactory.MakeButton(obox.transform, "RESTART CHECKPOINT", new Vector2(0.5f, 1), new Vector2(0, -190), new Vector2(520, 80), null);
            pause.gameOverMenuButton = UIFactory.MakeButton(obox.transform, "MAIN MENU", new Vector2(0.5f, 1), new Vector2(0, -300), new Vector2(520, 80), null);
            pause.gameOverPanel.SetActive(false);

            pause.settings = SettingsPanel.Build(c, runtime);
            pause.exitModal = ConfirmModal.Build(c, "Are you sure you want to quit?", runtime);
            if (runtime) pause.Bind();
            return pause;
        }

        static Button PauseButton(Transform box, string label, ref float y)
        {
            var b = UIFactory.MakeButton(box, label, new Vector2(0.5f, 1), new Vector2(0, y), new Vector2(380, 80), null);
            y -= 100;
            return b;
        }
    }
}
