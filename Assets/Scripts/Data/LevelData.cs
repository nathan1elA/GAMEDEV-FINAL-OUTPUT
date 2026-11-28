using UnityEngine;

namespace GravityShift
{
    [CreateAssetMenu(fileName = "LevelData", menuName = "Gravity Shift/Level Data")]
    public class LevelData : ScriptableObject
    {
        public int levelNumber = 1;
        public string levelName = "Level";
        [TextArea] public string objective = "";
        [Tooltip("Finish faster than this (and with every cell and no deaths) for 3 stars")]
        public float parTime = 90f;

        [Header("Difficulty")]
        [Tooltip("Speeds up the crushers and shortens the safe window of blinking lasers in this level")]
        public float hazardSpeedScale = 1f;
        [Tooltip("Gravity energy regained per second (lower = fewer free shifts)")]
        public float energyRegenPerSecond = 8f;

        public static readonly string[] DefaultNames =
            { "", "Orientation Chamber", "Gravity Maze", "Facility Systems", "Hazard Sector", "Gravity Core" };
        public static readonly string[] DefaultObjectives =
        {
            "",
            "Learn to shift gravity and reach the exit.",
            "Find the gap in every barrier and make that surface your floor.",
            "Press every switch, ride the moving platforms and cross the electrified zones.",
            "Cross the lasers, crushing walls and the void.",
            "Activate three Gravity Cores and escape the collapsing facility."
        };
        public static readonly float[] DefaultPar = { 0f, 60f, 90f, 150f, 125f, 170f };
        public static readonly float[] DefaultHazardScale = { 1f, 1f, 1f, 1f, 1.3f, 1.25f };
        public static readonly float[] DefaultRegen = { 8f, 8f, 8f, 8f, 6.5f, 6f };

        public static LevelData Defaults(int n)
        {
            n = Mathf.Clamp(n, 1, 5);
            var d = CreateInstance<LevelData>();
            d.name = "Level0" + n;
            d.levelNumber = n; d.levelName = DefaultNames[n]; d.objective = DefaultObjectives[n]; d.parTime = DefaultPar[n];
            d.hazardSpeedScale = DefaultHazardScale[n]; d.energyRegenPerSecond = DefaultRegen[n];
            return d;
        }

        public static LevelData Get(int n)
        {
            var cat = GameCatalog.Instance;
            LevelData d = cat != null ? cat.FindLevel(n) : null;
            return d != null ? d : Defaults(n);
        }
    }
}
