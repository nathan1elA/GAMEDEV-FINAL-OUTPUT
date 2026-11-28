using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace GravityShift
{
    public static class SettingsManager
    {
        const string KMaster = "gs_master", KMusic = "gs_music", KSfx = "gs_sfx",
                     KFull = "gs_fullscreen", KQuality = "gs_quality", KSens = "gs_sens", KFirstPerson = "gs_firstperson", KDifficulty = "gs_difficulty";

        public static float Master { get { return PlayerPrefs.GetFloat(KMaster, 0.8f); } set { PlayerPrefs.SetFloat(KMaster, value); AudioListener.volume = value; } }
        public static float Music { get { return PlayerPrefs.GetFloat(KMusic, 0.5f); } set { PlayerPrefs.SetFloat(KMusic, value); RefreshAudio(); } }
        public static float Sfx { get { return PlayerPrefs.GetFloat(KSfx, 0.8f); } set { PlayerPrefs.SetFloat(KSfx, value); RefreshAudio(); } }
        public static float Sensitivity { get { return PlayerPrefs.GetFloat(KSens, 2f); } set { PlayerPrefs.SetFloat(KSens, value); } }
        public static bool Fullscreen { get { return PlayerPrefs.GetInt(KFull, 1) == 1; } set { PlayerPrefs.SetInt(KFull, value ? 1 : 0); Screen.fullScreen = value; } }
        public static readonly string[] DifficultyNames = { "EASY", "NORMAL", "HARD" };
        public static int Difficulty { get { return PlayerPrefs.GetInt(KDifficulty, 1); } set { PlayerPrefs.SetInt(KDifficulty, Mathf.Clamp(value, 0, 2)); } }
        public static float DamageScale { get { return Difficulty == 0 ? 0.6f : Difficulty == 2 ? 1.5f : 1f; } }
        public static float EnergyRegenScale { get { return Difficulty == 0 ? 1.3f : Difficulty == 2 ? 0.8f : 1f; } }
        public static float ScoreScale { get { return Difficulty == 0 ? 0.8f : Difficulty == 2 ? 1.25f : 1f; } }
        public static bool FirstPerson { get { return PlayerPrefs.GetInt(KFirstPerson, 0) == 1; } set { PlayerPrefs.SetInt(KFirstPerson, value ? 1 : 0); } }
        // 0 low, 1 medium, 2 high
        public static int Quality { get { return PlayerPrefs.GetInt(KQuality, 1); } set { PlayerPrefs.SetInt(KQuality, value); ApplyQuality(); } }

        public static readonly string[] QualityNames = { "LOW", "MEDIUM", "HIGH" };

        static void RefreshAudio() { if (AudioManager.Instance != null) AudioManager.Instance.Refresh(); }

        struct QualityPreset
        {
            public float renderScale;          // fraction of the screen resolution that is rendered (lower = faster, blurrier)
            public int msaa;                   // anti-aliasing samples: 1 (off), 2, 4
            public float shadowDistance;       // how far from the camera shadows are drawn
            public int extraLights;            // point lights that can affect one object at once
            public AnisotropicFiltering aniso; // texture sharpness at grazing angles (floors and walls seen from far)
            public float lodBias;              // higher = detailed models are kept for longer
        }

        static readonly QualityPreset[] Presets =
        {
            new QualityPreset { renderScale = 0.75f, msaa = 1, shadowDistance = 15f, extraLights = 4, aniso = AnisotropicFiltering.Disable,     lodBias = 0.7f },  // LOW
            new QualityPreset { renderScale = 1.0f,  msaa = 2, shadowDistance = 30f, extraLights = 6, aniso = AnisotropicFiltering.Enable,      lodBias = 1.0f },  // MEDIUM
            new QualityPreset { renderScale = 1.0f,  msaa = 4, shadowDistance = 50f, extraLights = 8, aniso = AnisotropicFiltering.ForceEnable, lodBias = 1.5f },  // HIGH
        };

        // The values the pipeline asset had before we touched it. Changing the asset at runtime would otherwise leave the
        // project file changed after leaving Play mode in the editor, so they are put back when the game quits.
        static bool originalsSaved;
        static float origScale, origShadow;
        static int origMsaa, origLights;

        static void ApplyQuality()
        {
            // Always use the PC quality level: the project's other level (Mobile) uses a different, weaker render pipeline asset.
            int pc = System.Array.IndexOf(QualitySettings.names, "PC");
            if (pc < 0) pc = QualitySettings.names.Length - 1;
            if (QualitySettings.GetQualityLevel() != pc) QualitySettings.SetQualityLevel(pc, true);

            QualityPreset p = Presets[Mathf.Clamp(Quality, 0, Presets.Length - 1)];
            QualitySettings.anisotropicFiltering = p.aniso;
            QualitySettings.lodBias = p.lodBias;

            var urp = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
            if (urp == null) return;
            if (!originalsSaved)
            {
                originalsSaved = true;
                origScale = urp.renderScale; origMsaa = urp.msaaSampleCount;
                origShadow = urp.shadowDistance; origLights = urp.maxAdditionalLightsCount;
                Application.quitting += RestorePipelineAsset;
            }
            urp.renderScale = p.renderScale;
            urp.msaaSampleCount = p.msaa;
            urp.shadowDistance = p.shadowDistance;
            urp.maxAdditionalLightsCount = p.extraLights;
        }

        static void RestorePipelineAsset()
        {
            var urp = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
            if (urp == null || !originalsSaved) return;
            urp.renderScale = origScale; urp.msaaSampleCount = origMsaa;
            urp.shadowDistance = origShadow; urp.maxAdditionalLightsCount = origLights;
        }

        public static void Apply()
        {
            AudioListener.volume = Master;
            Screen.fullScreen = Fullscreen;
            ApplyQuality();
            RefreshAudio();
        }

        public static void Save() { PlayerPrefs.Save(); }
    }
}
