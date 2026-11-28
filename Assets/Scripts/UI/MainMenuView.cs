using UnityEngine;
using UnityEngine.UI;

namespace GravityShift
{
    // The main menu screen. Layout lives in Resources/UI/MainMenuUI.prefab; this connects its buttons.
    public class MainMenuView : MonoBehaviour
    {
        public Text highScoreText;
        public Button playButton, settingsButton, exitButton;
        public SettingsPanel settings;
        public ConfirmModal exitModal;

        bool bound;

        void Awake() { Bind(); }

        public void Bind()
        {
            if (bound || playButton == null || exitModal == null) return;
            bound = true;
            highScoreText.text = "HIGH SCORE: " + GameSession.HighScore + "     BEST STARS: " + GameSession.BestStars + " / " + (GameSession.LevelCount * 3);
            playButton.onClick.AddListener(() => { GameSession.Reset(); SceneUtil.LoadLevel(1); });
            settingsButton.onClick.AddListener(settings.Show);
            exitButton.onClick.AddListener(exitModal.Show);
            exitModal.Confirmed += SceneUtil.Quit;
        }

        public static MainMenuView Load()
        {
            var view = UIPrefabs.Load<MainMenuView>("MainMenuUI", null);
            return view != null ? view : Build(true);
        }

        // code-built version, used by the baker and as the fallback when no prefab exists
        public static MainMenuView Build(bool runtime)
        {
            Canvas canvas = UIFactory.CreateCanvas("MainMenuUI", 0, runtime);
            Transform c = canvas.transform;
            var view = canvas.gameObject.AddComponent<MainMenuView>();

            UIFactory.FullScreen(c, "Background", new Color(0.03f, 0.05f, 0.09f, 1f)).raycastTarget = false;
            UIFactory.Label(c, "GRAVITY SHIFT", 120, new Vector2(0.5f, 1), new Vector2(0, -150), new Vector2(1500, 160), TextAnchor.MiddleCenter, UIFactory.Cyan, FontStyle.Bold);
            UIFactory.Label(c, "Escape the facility. Make every surface your floor.", 34, new Vector2(0.5f, 1), new Vector2(0, -290), new Vector2(1200, 50), TextAnchor.MiddleCenter, new Color(1, 1, 1, 0.75f));

            view.playButton = UIFactory.MakeButton(c, "PLAY", new Vector2(0.5f, 0.5f), new Vector2(0, 40), new Vector2(420, 90), null);
            view.settingsButton = UIFactory.MakeButton(c, "SETTINGS", new Vector2(0.5f, 0.5f), new Vector2(0, -70), new Vector2(420, 90), null);
            view.exitButton = UIFactory.MakeButton(c, "EXIT", new Vector2(0.5f, 0.5f), new Vector2(0, -180), new Vector2(420, 90), null);

            view.highScoreText = UIFactory.Label(c, "HIGH SCORE", 34, new Vector2(0.5f, 0), new Vector2(0, 150), new Vector2(800, 50), TextAnchor.MiddleCenter, new Color(1f, 0.85f, 0.2f), FontStyle.Bold);
            UIFactory.Label(c, "WASD move  |  Mouse look  |  Space jump  |  Q / E rotate gravity  |  1-4 pick direction  |  R reset  |  F interact  |  V camera  |  Esc pause",
                22, new Vector2(0.5f, 0), new Vector2(0, 60), new Vector2(1700, 40), TextAnchor.MiddleCenter, new Color(1, 1, 1, 0.6f));

            view.settings = SettingsPanel.Build(c, runtime);
            view.exitModal = ConfirmModal.Build(c, "Are you sure you want to quit?", runtime);
            if (runtime) view.Bind();
            return view;
        }
    }
}
