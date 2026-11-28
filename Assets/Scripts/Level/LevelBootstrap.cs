using UnityEngine;

namespace GravityShift
{
    // goes on an empty object in each Level scene, set "level". Builds everything at start.
    public class LevelBootstrap : MonoBehaviour
    {
        [Range(1, 5)] public int level = 1;

        [Tooltip("Set by Gravity Shift > Bake Level Into Open Scene. When assigned, the level already exists in the scene and is NOT rebuilt at runtime.")]
        public Transform bakedLevelRoot;

        [Tooltip("Set by the baker for levels 4 and 5. When true, the extra challenge hazards are already in the scene and are NOT added at runtime.")]
        public bool challengeBaked;

        void Awake()
        {
            Time.timeScale = 1f;
            GameSession.CurrentLevel = level;
            MovingPlatform.SpeedMultiplier = 1f;
            LaserHazard.TimeScale = 1f;
            GravityCore.ResetStatics();

            AudioManager.Ensure().PlayMusic("Level0" + level);
            SettingsManager.Apply();
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.20f, 0.22f, 0.28f);

            // level
            var builder = new LevelBuilder();
            Transform levelRoot = bakedLevelRoot;
            if (bakedLevelRoot != null) builder.Adopt(level, bakedLevelRoot);   // designer-built level, visible in the Hierarchy
            else levelRoot = builder.Build(level).transform;                    // runtime builder
            if (!challengeBaked) builder.AddChallenge(level, levelRoot);        // extra hazards on levels 4 and 5 (older bakes)
            GameSession.CellsInLevel[level] = builder.TotalCells;

            // player
            GameObject player = CreatePlayer(builder.PlayerStart);
            PlayerVisual.Attach(player);
            player.GetComponent<GravityController>().energyRegenPerSecond = LevelData.Get(level).energyRegenPerSecond * SettingsManager.EnergyRegenScale;

            // camera
            Camera cam = SceneUtil.CreateCamera(new Color(0.02f, 0.03f, 0.05f));
            cam.fieldOfView = 70f;
            cam.nearClipPlane = 0.1f;
            var cc = cam.gameObject.AddComponent<CameraController>();
            cc.target = player.transform;

            // systems
            var systems = new GameObject("LevelManager");
            var lm = systems.AddComponent<LevelManager>();
            lm.Init(level);
            var lightingCtrl = systems.AddComponent<LightingController>();
            LevelTheme.TintLights(builder.Lights, level);
            lightingCtrl.Init(builder.Lights);
            systems.AddComponent<EscapeSequence>();
            HudController.Create(systems.transform);                            // HudUI prefab, or built in code if missing
            var pause = PauseManager.Create(systems.transform);                 // PauseUI prefab, or built in code if missing
            var gm = systems.AddComponent<GameManager>();
            gm.player = player.GetComponent<PlayerController>();
            gm.health = player.GetComponent<PlayerHealth>();
            gm.pause = pause;
            gm.level = level;

            // look and extras
            ThemeController.Create(level, levelRoot, cam);
            LevelDecorator.Create(level, levelRoot);
        }

        static GameObject CreatePlayer(Vector3 start)
        {
            GameObject p = PrefabLibrary.Spawn(c => c.player, PrefabFactory.CreatePlayer);
            p.name = "Player";
            p.transform.position = start;
            GameTags.Apply(p, GameTags.Player);
            return p;
        }
    }
}
