using UnityEngine;
using UnityEngine.UI;

namespace GravityShift
{
    // Settings screen. The layout lives in a prefab; this component only connects the controls to SettingsManager.
    public class SettingsPanel : MonoBehaviour
    {
        public Slider masterSlider, musicSlider, sfxSlider, sensitivitySlider;
        public Button fullscreenButton, qualityButton, difficultyButton, backButton;

        bool bound;
        public GameObject Root { get { return gameObject; } }

        void Awake() { Bind(); }
        void OnEnable() { Refresh(); }

        public void Bind()
        {
            if (bound || masterSlider == null || backButton == null) return;
            bound = true;
            masterSlider.onValueChanged.AddListener(v => SettingsManager.Master = v);
            musicSlider.onValueChanged.AddListener(v => SettingsManager.Music = v);
            sfxSlider.onValueChanged.AddListener(v => SettingsManager.Sfx = v);
            sensitivitySlider.onValueChanged.AddListener(v => SettingsManager.Sensitivity = v);
            fullscreenButton.onClick.AddListener(() => { SettingsManager.Fullscreen = !SettingsManager.Fullscreen; Refresh(); });
            qualityButton.onClick.AddListener(() => { SettingsManager.Quality = (SettingsManager.Quality + 1) % SettingsManager.QualityNames.Length; Refresh(); });
            difficultyButton.onClick.AddListener(() => { SettingsManager.Difficulty = (SettingsManager.Difficulty + 1) % SettingsManager.DifficultyNames.Length; Refresh(); });
            backButton.onClick.AddListener(() => { SettingsManager.Save(); Hide(); });
        }

        // shows the saved values (sliders are set without firing their change events)
        void Refresh()
        {
            if (!bound) return;
            masterSlider.SetValueWithoutNotify(SettingsManager.Master);
            musicSlider.SetValueWithoutNotify(SettingsManager.Music);
            sfxSlider.SetValueWithoutNotify(SettingsManager.Sfx);
            sensitivitySlider.SetValueWithoutNotify(SettingsManager.Sensitivity);
            UIFactory.SetButtonText(fullscreenButton, "FULLSCREEN: " + (SettingsManager.Fullscreen ? "ON" : "OFF"));
            UIFactory.SetButtonText(qualityButton, "QUALITY: " + SettingsManager.QualityNames[SettingsManager.Quality]);
            UIFactory.SetButtonText(difficultyButton, "DIFFICULTY: " + SettingsManager.DifficultyNames[SettingsManager.Difficulty]);
        }

        public void Show() { gameObject.SetActive(true); transform.SetAsLastSibling(); }
        public void Hide() { gameObject.SetActive(false); }

        // code-built version, used by the baker and as the fallback when no prefab exists
        public static SettingsPanel Build(Transform canvas, bool bind = true)
        {
            var dim = UIFactory.FullScreen(canvas, "SettingsPanel", new Color(0f, 0f, 0f, 0.85f));
            var panel = dim.gameObject.AddComponent<SettingsPanel>();
            var box = UIFactory.Panel(dim.transform, "Box", new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(900, 800), UIFactory.Dark);
            UIFactory.Label(box.transform, "SETTINGS", 54, new Vector2(0.5f, 1f), new Vector2(0, -30), new Vector2(800, 70), TextAnchor.MiddleCenter, UIFactory.Cyan, FontStyle.Bold);

            float y = -150f;
            panel.masterSlider = AddSlider(box.transform, "MASTER VOLUME", ref y, 0f, 1f, SettingsManager.Master);
            panel.musicSlider = AddSlider(box.transform, "MUSIC VOLUME", ref y, 0f, 1f, SettingsManager.Music);
            panel.sfxSlider = AddSlider(box.transform, "SFX VOLUME", ref y, 0f, 1f, SettingsManager.Sfx);
            panel.sensitivitySlider = AddSlider(box.transform, "MOUSE SENSITIVITY", ref y, 0.5f, 6f, SettingsManager.Sensitivity);

            panel.fullscreenButton = UIFactory.MakeButton(box.transform, "FULLSCREEN", new Vector2(0.5f, 1f), new Vector2(-200, y - 30), new Vector2(380, 70), null);
            panel.qualityButton = UIFactory.MakeButton(box.transform, "QUALITY", new Vector2(0.5f, 1f), new Vector2(200, y - 30), new Vector2(380, 70), null);
            panel.difficultyButton = UIFactory.MakeButton(box.transform, "DIFFICULTY", new Vector2(0.5f, 1f), new Vector2(0, y - 115), new Vector2(380, 70), null);
            panel.backButton = UIFactory.MakeButton(box.transform, "BACK", new Vector2(0.5f, 0f), new Vector2(0, 50), new Vector2(300, 80), null);

            if (bind) panel.Bind();
            dim.gameObject.SetActive(false);
            return panel;
        }

        static Slider AddSlider(Transform parent, string label, ref float y, float min, float max, float value)
        {
            UIFactory.Label(parent, label, 28, new Vector2(0.5f, 1f), new Vector2(-220, y), new Vector2(380, 40), TextAnchor.MiddleLeft, Color.white);
            var slider = UIFactory.MakeSlider(parent, new Vector2(0.5f, 1f), new Vector2(180, y - 5), new Vector2(380, 32), min, max, value, null);
            y -= 80f;
            return slider;
        }
    }
}
