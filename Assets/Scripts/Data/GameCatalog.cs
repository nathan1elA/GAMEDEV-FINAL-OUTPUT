using UnityEngine;

namespace GravityShift
{
    // single asset (Resources/GameCatalog) pointing at materials, SOs and prefabs. Game falls back to code-built objects without it.
    public class GameCatalog : ScriptableObject
    {
        [Header("Art")]
        public Material[] materials;
        public Material particleMaterial;

        [Header("ScriptableObjects")]
        public HazardData[] hazards;
        public LevelData[] levels;

        [Header("Prefabs")]
        public GameObject player;
        public GameObject gravityCell;
        public GameObject checkpoint;
        public GameObject door;
        public GameObject button;
        public GameObject movingPlatform;
        public GameObject laser;
        public GameObject electricSurface;
        public GameObject barrier;
        public GameObject pressurePlate;
        public GameObject crusher;
        public GameObject gravityCore;
        public GameObject sentry;
        public GameObject exitZone;
        public GameObject hintZone;

        static GameCatalog instance;
        public static GameCatalog Instance
        {
            get
            {
                if (instance == null) instance = Resources.Load<GameCatalog>("GameCatalog");
                return instance;
            }
            set { instance = value; }
        }

        public Material FindMaterial(string materialName)
        {
            if (materials == null) return null;
            foreach (var m in materials) if (m != null && m.name == materialName) return m;
            return null;
        }

        public HazardData FindHazard(string key)
        {
            if (hazards == null) return null;
            foreach (var h in hazards) if (h != null && h.name == key) return h;
            return null;
        }

        public LevelData FindLevel(int number)
        {
            if (levels == null) return null;
            foreach (var l in levels) if (l != null && l.levelNumber == number) return l;
            return null;
        }
    }
}
