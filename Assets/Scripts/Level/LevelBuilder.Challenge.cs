using System;
using System.Collections.Generic;
using UnityEngine;

namespace GravityShift
{
    // Difficulty layer for levels 4 and 5 (extra hazards and tuning on top of the baked scene).
    public partial class LevelBuilder
    {
        // Extra hazards and tuning for the two hardest levels. Works on a level baked into the scene and on a code-built one,
        // and must run before the cell total is read. Numbers come from the level's LevelData asset.
        public void AddChallenge(int levelNumber, Transform levelRoot)
        {
            level = Mathf.Clamp(levelNumber, 1, GameSession.LevelCount);
            if (level < 4 || levelRoot == null) return;
            zStart = Starts[level];
            root = levelRoot;
            LevelData data = LevelData.Get(level);

            // 1. tune what the level already has: faster crushers, shorter safe windows between laser pulses
            foreach (var mp in root.GetComponentsInChildren<MovingPlatform>())
                if (mp.GetComponent<Hazard>() != null) mp.speed *= data.hazardSpeedScale;
            foreach (var laser in root.GetComponentsInChildren<LaserHazard>())
                if (!laser.alwaysOn) laser.offTime = Mathf.Max(0.8f, laser.offTime / data.hazardSpeedScale);

            // 2. add new hazards
            electricData = HazardData.Get("ElectricFloor", "Electric surface", 15f, 0.8f, Sfx.Damage, new Color(1f, 0.85f, 0.2f));
            laserData = HazardData.Get("Laser", "Laser", 25f, 0.8f, Sfx.Damage, new Color(1f, 0.15f, 0.15f));
            crusherData = HazardData.Get("Crusher", "Crushing wall", 40f, 1.0f, Sfx.Damage, new Color(1f, 0.55f, 0.1f));
            Transform extra = Child(root, "Challenge");
            hazardsRoot = Child(extra, "Hazards");
            platformsRoot = Child(extra, "MovingPlatforms");
            collectibles = Child(extra, "Collectibles");
            checkpoints = Child(extra, "Checkpoints");
            if (level == 4) AddLevel04Challenge(); else AddLevel05Challenge();
        }
    }
}
