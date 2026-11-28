using System;
using System.Collections.Generic;
using UnityEngine;

namespace GravityShift
{
    // Builds a level at runtime. Every level is a 10x10 tube, any wall can end up being the floor.
    //   one partial file per level: LevelBuilder.Level01.cs ... Level05.cs, plus LevelBuilder.Challenge.cs
    // The BuildLevelNN methods use the z positions of the old long facility, Build() shifts them so each level starts at 0.
    // Prefabs come from GameCatalog, code-built versions are only the fallback.
    public partial class LevelBuilder
    {
        public const float W = 10f;        // inner width  (x from -5 to 5)
        public const float H = 10f;        // inner height (y from 0 to 10)
        // read by PlayerHealth for the out-of-bounds check
        public static float Length = 40f;

        // absolute z where each level begins / ends (index 1..5) and where its exit zone is
        static readonly float[] Starts = { 0f, 0f, 29f, 69f, 139f, 181f };
        static readonly float[] Ends = { 0f, 31f, 71f, 141f, 183f, 246f };
        static readonly float[] ExitZ = { 0f, 29.5f, 69.5f, 139.5f, 181.5f, 243f };

        public List<Light> Lights = new List<Light>();
        public int TotalCells;
        public Vector3 PlayerStart = new Vector3(0f, 1.2f, 3f);

        int level;
        float zStart;
        Transform root, env, obstacles, signs, doorsRoot, buttonsRoot, platesRoot, hazardsRoot, platformsRoot, collectibles, checkpoints, lighting;
        HazardData electricData, laserData, crusherData;

        public GameObject Build(int levelNumber)
        {
            level = Mathf.Clamp(levelNumber, 1, GameSession.LevelCount);
            zStart = Starts[level];
            Length = Ends[level] - zStart;

            electricData = HazardData.Get("ElectricFloor", "Electric surface", 15f, 0.8f, Sfx.Damage, new Color(1f, 0.85f, 0.2f));
            laserData = HazardData.Get("Laser", "Laser", 25f, 0.8f, Sfx.Damage, new Color(1f, 0.15f, 0.15f));
            crusherData = HazardData.Get("Crusher", "Crushing wall", 40f, 1.0f, Sfx.Damage, new Color(1f, 0.55f, 0.1f));

            root = new GameObject("Level0" + level).transform;
            env = Child(root, "Environment");
            Transform gameplay = Child(root, "Gameplay");
            obstacles = Child(env, "Obstacles");
            signs = Child(env, "GravitySigns");
            doorsRoot = Child(gameplay, "GravityDoors");
            buttonsRoot = Child(gameplay, "Buttons");
            platesRoot = Child(gameplay, "PressurePlates");
            hazardsRoot = Child(gameplay, "Hazards");
            platformsRoot = Child(gameplay, "MovingPlatforms");
            collectibles = Child(root, "Collectibles");
            checkpoints = Child(root, "Checkpoints");
            lighting = Child(root, "Lighting");

            BuildShell();
            BuildDecor();
            switch (level)
            {
                case 1: BuildLevel01_Orientation(); break;
                case 2: BuildLevel02_GravityMaze(); break;
                case 3: BuildLevel03_Switches(); BuildLevel03_ElectricZones(); break;
                case 4: BuildLevel04_LasersAndCrushers(); break;
                default: BuildLevel05_GravityCore(); BuildLevel05_Escape(); break;
            }
            ExitPortal();
            BuildLights();

            // marker so the player start is visible (and movable) in the Hierarchy when the level is baked into the scene
            var startMarker = Child(root, "PlayerStart");
            startMarker.position = PlayerStart;
            return root.gameObject;
        }

        // level was baked into the scene in the editor, only collect what the rest of the game needs
        public void Adopt(int levelNumber, Transform bakedRoot)
        {
            level = Mathf.Clamp(levelNumber, 1, GameSession.LevelCount);
            zStart = Starts[level];
            Length = Ends[level] - zStart;
            root = bakedRoot;
            Lights.AddRange(root.GetComponentsInChildren<Light>());
            TotalCells = root.GetComponentsInChildren<GravityCell>().Length;
            Transform marker = root.Find("PlayerStart");
            if (marker != null) PlayerStart = marker.position;
        }

        // optional: Resources/Decor/WallProp gets placed every 10 m on both side walls
        void BuildDecor()
        {
            var prop = Resources.Load<GameObject>("Decor/WallProp");
            if (prop == null) return;
            Transform decor = Child(env, "Decor");
            for (float z = zStart + 5f; z < zStart + Length - 2f; z += 10f)
            {
                var left = UnityEngine.Object.Instantiate(prop, decor);
                left.name = "WallProp_L";
                left.transform.position = P(new Vector3(-W / 2f, 0f, z));
                left.transform.rotation = Quaternion.Euler(0f, 90f, 0f);
                var right = UnityEngine.Object.Instantiate(prop, decor);
                right.name = "WallProp_R";
                right.transform.position = P(new Vector3(W / 2f, 0f, z));
                right.transform.rotation = Quaternion.Euler(0f, -90f, 0f);
            }
        }

        // Every level ends with a glowing gate; walking into it completes the level.
        void ExitPortal()
        {
            float z = ExitZ[level];
            var exit = Spawn(c => c.exitZone, PrefabFactory.CreateExitZone, "ExitZone", root);
            exit.transform.position = P(new Vector3(0, H / 2f, z));
            Box(env, "ExitGlow", new Vector3(0, H / 2f, z + 1.3f), new Vector3(W, H, 0.2f), "Exit", false);
            AddLight(new Vector3(0, 6f, z - 2f), new Color(0.2f, 1f, 0.4f), 2f, 14f);
        }

        // Sections where the floor is missing (a void): absolute z ranges.
        List<float[]> FloorGaps()
        {
            var gaps = new List<float[]>();
            if (level == 4) gaps.Add(new[] { 175f, 180f });
            return gaps;
        }

        void BuildShell()
        {
            Transform s = Child(env, "Shell");
            float zEnd = zStart + Length;
            float cz = zStart + Length / 2f;

            // floor (and its glowing strip) in pieces so a void can be cut out of it
            var pieces = new List<float[]>();
            float cursor = zStart - 1f;
            foreach (var gap in FloorGaps())
            {
                pieces.Add(new[] { cursor, gap[0] });
                cursor = gap[1];
            }
            pieces.Add(new[] { cursor, zEnd + 1f });
            for (int i = 0; i < pieces.Count; i++)
            {
                float len = pieces[i][1] - pieces[i][0];
                float mid = (pieces[i][0] + pieces[i][1]) / 2f;
                Box(s, "Floor_" + i, new Vector3(0, -0.5f, mid), new Vector3(W + 2, 1, len), "Metal");
                Box(s, "Strip_Floor_" + i, new Vector3(0, 0.02f, mid), new Vector3(0.4f, 0.04f, len), "Glow", false);
            }

            Box(s, "Ceiling", new Vector3(0, H + 0.5f, cz), new Vector3(W + 2, 1, Length + 2), "Metal");
            Box(s, "LeftWall", new Vector3(-W / 2f - 0.5f, H / 2f, cz), new Vector3(1, H, Length + 2), "Wall");
            Box(s, "RightWall", new Vector3(W / 2f + 0.5f, H / 2f, cz), new Vector3(1, H, Length + 2), "Wall");
            Box(s, "StartCap", new Vector3(0, H / 2f, zStart - 0.5f), new Vector3(W + 2, H + 2, 1), "Wall");
            Box(s, "EndCap", new Vector3(0, H / 2f, zEnd + 0.5f), new Vector3(W + 2, H + 2, 1), "Wall");
            // glowing guide strips so every surface reads as "a floor you can use"
            Box(s, "Strip_Ceiling", new Vector3(0, H - 0.02f, cz), new Vector3(0.4f, 0.04f, Length), "Glow", false);
            Box(s, "Strip_Left", new Vector3(-W / 2f + 0.02f, H / 2f, cz), new Vector3(0.04f, 0.4f, Length), "Glow", false);
            Box(s, "Strip_Right", new Vector3(W / 2f - 0.02f, H / 2f, cz), new Vector3(0.04f, 0.4f, Length), "Glow", false);
        }

        void BuildLights()
        {
            for (float z = zStart + 6f; z < zStart + Length; z += 14f)
            {
                Color c;
                if (z < 100f) c = new Color(0.7f, 0.9f, 1f);          // cool white
                else if (z < 140f) c = new Color(1f, 0.65f, 0.3f);    // electric zone: amber
                else if (z < 182f) c = new Color(1f, 0.45f, 0.4f);    // hazards: warning red
                else c = new Color(0.5f, 0.6f, 1f);                   // core: blue
                AddLight(new Vector3(0, H - 1.5f, z), c, 1.8f, 22f);
            }
        }

        Vector3 P(Vector3 absolute) { absolute.z -= zStart; return absolute; }

        static Transform Child(Transform parent, string objectName)
        {
            var g = new GameObject(objectName);
            g.transform.SetParent(parent, false);
            return g.transform;
        }

        GameObject Box(Transform parent, string objectName, Vector3 center, Vector3 size, string mat, bool collider = true)
        {
            var g = GameObject.CreatePrimitive(PrimitiveType.Cube);
            g.name = objectName;
            g.transform.SetParent(parent, false);
            g.transform.position = P(center);
            g.transform.localScale = size;
            g.GetComponent<Renderer>().sharedMaterial = MaterialLibrary.Get(mat);
            if (!collider) UnityEngine.Object.DestroyImmediate(g.GetComponent<Collider>());
            else GameTags.Apply(g, GameTags.Platform);   // anything solid counts as a surface
            return g;
        }

        GameObject Spawn(Func<GameCatalog, GameObject> pick, Func<GameObject> factory, string objectName, Transform parent)
        {
            var g = PrefabLibrary.Spawn(pick, factory);
            g.name = objectName;
            g.transform.SetParent(parent, false);
            return g;
        }

        void AddLight(Vector3 pos, Color color, float intensity, float range)
        {
            var g = new GameObject("PointLight");
            g.transform.SetParent(lighting, false);
            g.transform.position = P(pos);
            var l = g.AddComponent<Light>();
            l.type = LightType.Point;
            l.color = color; l.intensity = intensity; l.range = range;
            l.shadows = LightShadows.None;
            Lights.Add(l);
        }

        void Barrier(string objectName, Vector3 center, Vector3 size)
        {
            var g = Spawn(c => c.barrier, PrefabFactory.CreateBarrier, objectName, obstacles);
            g.transform.position = P(center);
            g.transform.localScale = size;
        }

        void Sign(Vector3 pos, GravityDirection dir)
        {
            var arrow = GravityIndicator.BuildArrow(signs, dir, 2.2f, MaterialLibrary.Get("Glow"));
            arrow.transform.position = P(pos);
            arrow.AddComponent<GravityIndicator>().direction = dir;
        }

        GravityDoor Door(string objectName, float z, int switches, bool needGravity, GravityDirection dir)
        {
            var g = Spawn(c => c.door, PrefabFactory.CreateDoor, objectName, doorsRoot);
            g.transform.position = P(new Vector3(0, H / 2f, z));
            g.transform.localScale = new Vector3(W, H, 1f);
            var d = g.GetComponent<GravityDoor>();
            d.doorName = objectName; d.switchesRequired = switches; d.requireGravity = needGravity; d.requiredGravity = dir;
            GameTags.Apply(g, GameTags.Door);
            return d;
        }

        void Button(string objectName, Vector3 pos, Vector3 size, GravityDoor door)
        {
            var g = Spawn(c => c.button, PrefabFactory.CreateButton, objectName, buttonsRoot);
            g.transform.position = P(pos);
            g.transform.localScale = size;
            var b = g.GetComponent<SwitchButton>();
            b.door = door; b.prompt = "Activate button";
            GameTags.Apply(g, GameTags.Interactable);
            FX.Ambient(g.transform, new Color(1f, 0.9f, 0.2f), 6f, 0.7f);
        }

        // inward points from the mounting surface into the room
        void Plate(string objectName, Vector3 pos, Vector3 inward, GravityDoor door)
        {
            bool onWall = Mathf.Abs(inward.x) > 0.5f;
            Vector3 size = onWall ? new Vector3(0.3f, 3f, 3f) : new Vector3(3f, 0.3f, 3f);
            Vector3 triggerWorld = onWall ? new Vector3(1.5f, 3f, 3f) : new Vector3(3f, 1.5f, 3f);
            var g = Spawn(c => c.pressurePlate, PrefabFactory.CreatePressurePlate, objectName, platesRoot);
            g.transform.position = P(pos);
            g.transform.localScale = size;

            // the trigger is a separate child so it reaches into the room above the plate
            var trig = g.transform.Find("PlateTrigger");
            trig.position = g.transform.position + inward * 0.8f;
            var bc = trig.GetComponent<BoxCollider>();
            bc.size = new Vector3(triggerWorld.x / size.x, triggerWorld.y / size.y, triggerWorld.z / size.z);   // undo the plate scale
            trig.GetComponent<PressurePlate>().door = door;
        }

        void Core(string objectName, Vector3 pos, GravityDoor door)
        {
            var g = Spawn(c => c.gravityCore, PrefabFactory.CreateGravityCore, objectName, buttonsRoot);
            g.transform.position = P(pos);
            var core = g.GetComponent<GravityCore>();
            core.door = door; core.prompt = "Activate Gravity Core";
            GameTags.Apply(g, GameTags.Interactable);
            FX.Ambient(g.transform, new Color(0.3f, 0.6f, 1f), 14f, 1.1f);
        }

        void Cell(Vector3 pos)
        {
            var g = Spawn(c => c.gravityCell, PrefabFactory.CreateGravityCell, "GravityCell", collectibles);
            g.transform.position = P(pos);
            GameTags.Apply(g, GameTags.Collectible);
            TotalCells++;
        }

        void Checkpoint(float z)
        {
            var g = Spawn(c => c.checkpoint, PrefabFactory.CreateCheckpoint, "Checkpoint_" + z.ToString("0"), checkpoints);
            g.transform.position = P(new Vector3(0, H / 2f, z));
            GameTags.Apply(g, GameTags.Checkpoint);
        }

        void Hint(float z, string text)
        {
            var g = Spawn(c => c.hintZone, PrefabFactory.CreateHintZone, "Hint_" + z.ToString("0"), checkpoints);
            g.transform.position = P(new Vector3(0, H / 2f, z));
            g.GetComponent<HintZone>().text = text;
        }

        void Electric(string objectName, Vector3 center, Vector3 size)
        {
            var g = Spawn(c => c.electricSurface, PrefabFactory.CreateElectricSurface, objectName, hazardsRoot);
            g.transform.position = P(center);
            g.transform.localScale = size;
            g.GetComponent<Hazard>().data = electricData;
            GameTags.Apply(g, GameTags.Hazard);
        }

        void Laser(string objectName, Vector3 center, Vector3 size, float on, float off, float offset, bool always)
        {
            var g = Spawn(c => c.laser, PrefabFactory.CreateLaser, objectName, hazardsRoot);
            g.transform.position = P(center);
            g.transform.localScale = size;
            g.GetComponent<Hazard>().data = laserData;
            GameTags.Apply(g, GameTags.Hazard);
            var l = g.GetComponent<LaserHazard>();
            l.alwaysOn = always; l.onTime = on; l.offTime = off; l.offset = offset;
        }

        void MovingBlock(string objectName, Vector3 a, Vector3 b, Vector3 size, string mat, float speed, HazardData hazard)
        {
            // crushers (blocks that hurt) have their own prefab, plain platforms use the platform prefab
            var g = hazard != null
                ? Spawn(c => c.crusher, PrefabFactory.CreateCrusher, objectName, platformsRoot)
                : Spawn(c => c.movingPlatform, PrefabFactory.CreateMovingPlatform, objectName, platformsRoot);
            g.transform.localScale = size;
            g.GetComponent<Renderer>().sharedMaterial = MaterialLibrary.Get(mat);
            g.GetComponent<MovingPlatform>().Init(P(a), P(b), speed, 0.4f);
            if (hazard != null)
            {
                var h = g.GetComponent<Hazard>();
                if (h == null) h = g.AddComponent<Hazard>();
                h.data = hazard;
            }
            GameTags.Apply(g, hazard != null ? GameTags.Hazard : GameTags.Platform);   // crushers hurt, platforms carry
        }
    }
}
