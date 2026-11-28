using System.Collections.Generic;
using UnityEngine;

namespace GravityShift
{
    // Visual identity of each level: accent colour, fog, wall tint and post-processing look.
    public struct LevelTheme
    {
        public Color accent;       // decor trim and lights (never the gameplay colours: Glow, Hazard, Interactive, Exit, Door)
        public Color wallTint;     // multiplies the Wall and Metal materials
        public Color fog;
        public float fogDensity;
        public Color filter;       // colour grading
        public float bloom;

        static readonly LevelTheme[] Themes =
        {
            default(LevelTheme),
            // 1 Orientation Chamber: clean cyan lab
            new LevelTheme { accent = new Color(0.10f, 0.80f, 1.00f), wallTint = new Color(0.90f, 1.00f, 1.10f), fog = new Color(0.02f, 0.05f, 0.08f), fogDensity = 0.010f, filter = new Color(0.95f, 1.00f, 1.05f), bloom = 0.8f },
            // 2 Gravity Maze: green-teal
            new LevelTheme { accent = new Color(0.25f, 0.95f, 0.75f), wallTint = new Color(0.85f, 1.05f, 0.95f), fog = new Color(0.02f, 0.07f, 0.06f), fogDensity = 0.012f, filter = new Color(0.95f, 1.05f, 1.00f), bloom = 0.9f },
            // 3 Facility Systems: copper industrial
            new LevelTheme { accent = new Color(1.00f, 0.55f, 0.25f), wallTint = new Color(1.10f, 1.00f, 0.85f), fog = new Color(0.08f, 0.05f, 0.02f), fogDensity = 0.013f, filter = new Color(1.05f, 1.00f, 0.92f), bloom = 0.9f },
            // 4 Hazard Sector: cold steel light so the red hazards stand out
            new LevelTheme { accent = new Color(0.75f, 0.82f, 1.00f), wallTint = new Color(1.15f, 0.90f, 0.90f), fog = new Color(0.09f, 0.02f, 0.02f), fogDensity = 0.015f, filter = new Color(1.06f, 0.96f, 0.96f), bloom = 1.0f },
            // 5 Gravity Core: violet
            new LevelTheme { accent = new Color(0.65f, 0.40f, 1.00f), wallTint = new Color(1.00f, 0.90f, 1.20f), fog = new Color(0.05f, 0.02f, 0.09f), fogDensity = 0.016f, filter = new Color(1.02f, 0.95f, 1.08f), bloom = 1.2f },
        };

        public Color ambient { get { return new Color(0.20f, 0.22f, 0.28f) + accent * 0.05f; } }

        public static LevelTheme Get(int level)
        {
            return Themes[Mathf.Clamp(level, 1, Themes.Length - 1)];
        }

        // level lights lean towards the accent colour (must run before LightingController.Init stores base colours)
        public static void TintLights(List<Light> lights, int level)
        {
            var t = Get(level);
            foreach (var l in lights)
                if (l != null) l.color = Color.Lerp(l.color, t.accent, 0.25f);
        }
    }
}
