using UnityEngine;

namespace GravityShift
{
    // code-built objects, only used when the prefabs from the setup menu are missing
    public static class PrefabFactory
    {
        static GameObject Cube(string objectName, string material, bool collider = true)
        {
            var g = GameObject.CreatePrimitive(PrimitiveType.Cube);
            g.name = objectName;
            g.GetComponent<Renderer>().sharedMaterial = MaterialLibrary.Get(material);
            if (!collider) Object.DestroyImmediate(g.GetComponent<Collider>());
            return g;
        }

        public static GameObject CreatePlayer()
        {
            var p = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            p.name = "Player";
            p.GetComponent<Renderer>().sharedMaterial = MaterialLibrary.Get("Player");

            // visor shows which way the player faces
            var visor = GameObject.CreatePrimitive(PrimitiveType.Cube);
            visor.name = "Visor";
            visor.transform.SetParent(p.transform, false);
            visor.transform.localPosition = new Vector3(0f, 0.5f, 0.38f);
            visor.transform.localScale = new Vector3(0.55f, 0.18f, 0.3f);
            visor.GetComponent<Renderer>().sharedMaterial = MaterialLibrary.Get("Glow");
            Object.DestroyImmediate(visor.GetComponent<Collider>());

            p.AddComponent<GravityController>();   // must be added before PlayerController
            p.AddComponent<PlayerController>();    // adds the Rigidbody automatically
            p.AddComponent<PlayerHealth>();
            p.AddComponent<PlayerInteraction>();
            GameTags.Apply(p, GameTags.Player);
            return p;
        }

        public static GameObject CreateGravityCell()
        {
            var g = Cube("GravityCell", "Energy", false);
            g.transform.localScale = Vector3.one * 0.5f;
            var sc = g.AddComponent<SphereCollider>();
            sc.isTrigger = true; sc.radius = 1.6f;
            g.AddComponent<GravityCell>();
            GameTags.Apply(g, GameTags.Collectible);
            return g;
        }

        public static GameObject CreateCheckpoint()
        {
            const float w = LevelBuilder.W, h = LevelBuilder.H;
            var root = new GameObject("Checkpoint");
            var bc = root.AddComponent<BoxCollider>();
            bc.isTrigger = true; bc.size = new Vector3(w, h, 1.5f);
            var cp = root.AddComponent<Checkpoint>();

            Renderer[] frames = new Renderer[4];
            frames[0] = Frame(root.transform, "Frame_Floor", new Vector3(0, -h / 2f + 0.06f, 0), new Vector3(w, 0.12f, 0.3f));
            frames[1] = Frame(root.transform, "Frame_Ceiling", new Vector3(0, h / 2f - 0.06f, 0), new Vector3(w, 0.12f, 0.3f));
            frames[2] = Frame(root.transform, "Frame_Left", new Vector3(-w / 2f + 0.06f, 0, 0), new Vector3(0.12f, h, 0.3f));
            frames[3] = Frame(root.transform, "Frame_Right", new Vector3(w / 2f - 0.06f, 0, 0), new Vector3(0.12f, h, 0.3f));
            cp.frames = frames;
            GameTags.Apply(root, GameTags.Checkpoint);
            return root;
        }

        static Renderer Frame(Transform parent, string frameName, Vector3 localPos, Vector3 size)
        {
            var g = Cube(frameName, "Energy", false);
            g.transform.SetParent(parent, false);
            g.transform.localPosition = localPos;
            g.transform.localScale = size;
            return g.GetComponent<Renderer>();
        }

        public static GameObject CreateDoor()
        {
            var g = Cube("Door", "Door");
            g.AddComponent<GravityDoor>();
            GameTags.Apply(g, GameTags.Door);
            return g;
        }

        public static GameObject CreateButton()
        {
            var g = Cube("Button", "Interactive");
            g.AddComponent<SwitchButton>();
            GameTags.Apply(g, GameTags.Interactable);
            return g;
        }

        public static GameObject CreateBarrier()
        {
            var g = Cube("Barrier", "Platform");
            GameTags.Apply(g, GameTags.Platform);
            return g;
        }

        // plate with a child trigger; LevelBuilder sizes the trigger and assigns the door
        public static GameObject CreatePressurePlate()
        {
            var g = Cube("PressurePlate", "Interactive");
            var trig = new GameObject("PlateTrigger");
            trig.transform.SetParent(g.transform, false);
            var bc = trig.AddComponent<BoxCollider>();
            bc.isTrigger = true;
            var p = trig.AddComponent<PressurePlate>();
            p.plateRenderer = g.GetComponent<Renderer>();
            GameTags.Apply(g, GameTags.Interactable);
            return g;
        }

        public static GameObject CreateMovingPlatform()
        {
            var g = Cube("MovingPlatform", "Platform");
            var rb = g.AddComponent<Rigidbody>();
            rb.isKinematic = true;
            rb.interpolation = RigidbodyInterpolation.Interpolate;
            g.AddComponent<MovingPlatform>();
            GameTags.Apply(g, GameTags.Platform);
            return g;
        }

        public static GameObject CreateLaser()
        {
            var g = Cube("Laser", "Laser");
            g.GetComponent<Collider>().isTrigger = true;
            g.AddComponent<Hazard>();
            g.AddComponent<LaserHazard>();
            GameTags.Apply(g, GameTags.Hazard);
            return g;
        }

        // a moving platform that hurts; LevelBuilder assigns the HazardData
        public static GameObject CreateCrusher()
        {
            var g = CreateMovingPlatform();
            g.name = "Crusher";
            g.GetComponent<Renderer>().sharedMaterial = MaterialLibrary.Get("Hazard");
            g.AddComponent<Hazard>();
            GameTags.Apply(g, GameTags.Hazard);
            return g;
        }

        // LevelBuilder assigns the door it opens
        public static GameObject CreateGravityCore()
        {
            var g = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            g.name = "GravityCore";
            g.transform.localScale = Vector3.one * 1.6f;
            g.GetComponent<Renderer>().sharedMaterial = MaterialLibrary.Get("Energy");
            g.GetComponent<Collider>().isTrigger = true;
            g.AddComponent<GravityCore>();
            GameTags.Apply(g, GameTags.Interactable);
            return g;
        }

        // flying guard; SentryDrone.Spawn assigns the waypoints and the HazardData
        public static GameObject CreateSentry()
        {
            var body = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            body.name = "Sentry";
            body.transform.localScale = Vector3.one * SentryDrone.Radius * 2f;
            body.GetComponent<Renderer>().sharedMaterial = MaterialLibrary.Get("Hazard");
            var collider = body.GetComponent<SphereCollider>();
            collider.isTrigger = true;
            collider.radius = 0.6f;                       // slightly generous touch range

            var eye = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            eye.name = "Eye";
            Object.DestroyImmediate(eye.GetComponent<Collider>());
            eye.transform.SetParent(body.transform, false);
            eye.transform.localPosition = new Vector3(0f, 0f, 0.42f);
            eye.transform.localScale = Vector3.one * 0.35f;
            eye.GetComponent<Renderer>().sharedMaterial = MaterialLibrary.Get("Glow");

            body.AddComponent<Hazard>();
            GameTags.Apply(body, GameTags.Hazard);
            var rb = body.AddComponent<Rigidbody>();
            rb.isKinematic = true;
            rb.useGravity = false;
            body.AddComponent<SentryDrone>().eye = eye.GetComponent<Renderer>();
            return body;
        }

        // trigger that completes the level
        public static GameObject CreateExitZone()
        {
            var g = new GameObject("ExitZone");
            var bc = g.AddComponent<BoxCollider>();
            bc.isTrigger = true; bc.size = new Vector3(LevelBuilder.W, LevelBuilder.H, 2f);
            g.AddComponent<ExitZone>();
            GameTags.Apply(g, GameTags.Exit);
            return g;
        }

        // trigger that shows a message once; LevelBuilder assigns the text
        public static GameObject CreateHintZone()
        {
            var g = new GameObject("HintZone");
            var bc = g.AddComponent<BoxCollider>();
            bc.isTrigger = true; bc.size = new Vector3(LevelBuilder.W, LevelBuilder.H, 2f);
            g.AddComponent<HintZone>();
            return g;
        }

        public static GameObject CreateElectricSurface()
        {
            var g = Cube("ElectricSurface", "Hazard");
            g.AddComponent<ElectricFloor>();
            GameTags.Apply(g, GameTags.Hazard);
            return g;
        }
    }
}
