using UnityEngine;

namespace GravityShift
{
    // static on purpose, it has to survive scene loads
    public static class GameSession
    {
        public const int LevelCount = 5;

        public static int CurrentLevel = 1;
        public static float ElapsedTime;                       // whole run
        public static int GravityShifts, CellsCollected, Deaths, Score, Surfs;
        public static int TimeBonus, CellBonus, HealthBonus, DeathPenalty, ShiftPenalty, SurfBonus;
        public static float HealthPercent;
        public static bool Completed, NewHighScore;
        public static string Rank = "-";

        // index 1..5
        public static int[] CellsInLevel = new int[LevelCount + 1];
        public static int[] LevelStars = new int[LevelCount + 1];
        public static float[] LevelTimes = new float[LevelCount + 1];

        // totals at the start of the current level, so per-level numbers and "restart level" work
        static float snapTime;
        static int snapShifts, snapCells, snapDeaths, snapSurfs;

        public static int TotalCells { get { int t = 0; for (int i = 1; i <= LevelCount; i++) t += CellsInLevel[i]; return t; } }
        public static int TotalStars { get { int t = 0; for (int i = 1; i <= LevelCount; i++) t += LevelStars[i]; return t; } }
        public static float LevelTime { get { return ElapsedTime - snapTime; } }
        public static int LevelCells { get { return CellsCollected - snapCells; } }
        public static int LevelDeaths { get { return Deaths - snapDeaths; } }

        public static int HighScore { get { return PlayerPrefs.GetInt("gs_highscore", 0); } }
        public static int BestStars { get { return PlayerPrefs.GetInt("gs_beststars", 0); } }

        public static void Reset()
        {
            CurrentLevel = 1;
            ElapsedTime = 0; GravityShifts = 0; CellsCollected = 0; Deaths = 0; Score = 0; Surfs = 0;
            TimeBonus = CellBonus = HealthBonus = DeathPenalty = ShiftPenalty = SurfBonus = 0;
            HealthPercent = 1f; Completed = false; NewHighScore = false; Rank = "-";
            System.Array.Clear(CellsInLevel, 0, CellsInLevel.Length);
            System.Array.Clear(LevelStars, 0, LevelStars.Length);
            System.Array.Clear(LevelTimes, 0, LevelTimes.Length);
            TakeSnapshot();
        }

        static void TakeSnapshot()
        {
            snapTime = ElapsedTime; snapShifts = GravityShifts; snapCells = CellsCollected; snapDeaths = Deaths; snapSurfs = Surfs;
        }

        // pause menu restart
        public static void RestartLevel()
        {
            ElapsedTime = snapTime; GravityShifts = snapShifts; CellsCollected = snapCells; Deaths = snapDeaths; Surfs = snapSurfs;
        }

        // 3 stars: under par, every cell, no deaths. 1 star: died twice or more. otherwise 2
        public static int ComputeStars(float time, int cells, int totalCells, int deaths, float parTime)
        {
            if (deaths >= 2) return 1;
            if (deaths == 0 && cells >= totalCells && time <= parTime) return 3;
            return 2;
        }

        public static int FinishLevel(int level, float parTime)
        {
            int stars = ComputeStars(LevelTime, LevelCells, CellsInLevel[level], LevelDeaths, parTime);
            LevelStars[level] = stars;
            LevelTimes[level] = LevelTime;
            string key = "gs_stars_level" + level;
            if (stars > PlayerPrefs.GetInt(key, 0)) PlayerPrefs.SetInt(key, stars);
            TakeSnapshot();
            return stars;
        }

        public static void CalculateResults(float healthPercent)
        {
            HealthPercent = healthPercent;
            TimeBonus = Mathf.Max(0, 3000 - Mathf.RoundToInt(ElapsedTime * 4f));
            CellBonus = CellsCollected * 100;
            HealthBonus = Mathf.RoundToInt(700f * healthPercent);
            DeathPenalty = Deaths * 500;
            ShiftPenalty = Mathf.Max(0, GravityShifts - 40) * 20;
            SurfBonus = Surfs * 25;
            Score = Mathf.Max(0, TimeBonus + CellBonus + HealthBonus + SurfBonus - DeathPenalty - ShiftPenalty);
            Score = Mathf.RoundToInt(Score * SettingsManager.ScoreScale);       // harder difficulty, bigger score
            Rank = Score >= 3200 ? "S" : Score >= 2400 ? "A" : Score >= 1600 ? "B" : Score >= 800 ? "C" : "D";
            Completed = true;
            NewHighScore = Score > HighScore;
            if (NewHighScore) PlayerPrefs.SetInt("gs_highscore", Score);
            if (TotalStars > BestStars) PlayerPrefs.SetInt("gs_beststars", TotalStars);
            PlayerPrefs.Save();
        }

        public static string TimeText() { return FormatTime(ElapsedTime); }

        public static string FormatTime(float seconds)
        {
            int m = (int)(seconds / 60f), s = (int)(seconds % 60f);
            return m.ToString("00") + ":" + s.ToString("00");
        }
    }
}
