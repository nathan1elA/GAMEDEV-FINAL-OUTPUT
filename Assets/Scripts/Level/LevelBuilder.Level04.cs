using System;
using System.Collections.Generic;
using UnityEngine;

namespace GravityShift
{
    // Level 4: Hazard Sector (lasers, crushers, void) and its challenge layer.
    public partial class LevelBuilder
    {
        // LEVEL 4: lasers, crushing walls and a void pit in the floor.
        void BuildLevel04_LasersAndCrushers()
        {
            Checkpoint(139f);
            Hint(141f, "Lasers!\nSome beams only block certain heights.\nFind the safe lane.");
            Laser("Laser_FloorBand", new Vector3(0, 1.75f, 146), new Vector3(W, 3.5f, 0.2f), 0, 0, 0, true);
            Laser("Laser_CeilingBand", new Vector3(0, 8.25f, 152), new Vector3(W, 3.5f, 0.2f), 0, 0, 0, true);
            Cell(new Vector3(0, 5f, 149));

            Checkpoint(155f);
            Hint(156f, "Crushing walls!\nWait for a gap and run through.");
            MovingBlock("Crusher_1", new Vector3(-2.5f, 5f, 160), new Vector3(2.5f, 5f, 160), new Vector3(5, H, 1), "Hazard", 2.2f, crusherData);
            MovingBlock("Crusher_2", new Vector3(2.5f, 5f, 166), new Vector3(-2.5f, 5f, 166), new Vector3(5, H, 1), "Hazard", 2.2f, crusherData);
            Laser("Laser_Gate", new Vector3(0, 5f, 172), new Vector3(W, H, 0.2f), 1.2f, 2.4f, 0f, false);

            Hint(168.5f, "VOID AHEAD!\nThe floor ends. Falling out of the facility is fatal.\nCross on the walls or the ceiling.");
            Cell(new Vector3(0, 5f, 177.5f));   // floats over the void
        }


        // LEVEL 4: a timing gate between the two laser bands, a vertical crusher, and an electrified void.
        void AddLevel04Challenge()
        {
            // between the floor band (z 146) and ceiling band (z 152) you are mid-flip, so the gate has to be timed on top
            Laser("Laser_MidGate", new Vector3(0, 5f, 149), new Vector3(W, H, 0.2f), 0.9f, 2.0f, 0.5f, false);

            // a sentinel patrols the start area and chases the player when it has line of sight
            Hint(143.5f, "SENTINEL!\nIt chases you when it sees you.\nBreak line of sight or outrun it.");
            SentryDrone.Spawn(hazardsRoot, "Sentry_1", new[] { P(new Vector3(-3f, 6f, 142.5f)), P(new Vector3(3f, 6f, 145f)) }, laserData);

            // the existing crushers close sideways; this one closes top and bottom, so staying low or high is not enough
            Hint(162f, "A crusher that moves up and down.\nCross while it is at the top or the bottom.");
            MovingBlock("Crusher_3_Vertical", new Vector3(0, 2.5f, 163), new Vector3(0, 7.5f, 163), new Vector3(W, 5f, 1f), "Hazard", 2.8f, crusherData);
            Cell(new Vector3(-3.5f, 5f, 163f));     // risky: sits right in the crusher lane

            Checkpoint(169.5f);

            // void z 175-180: the ceiling is electric all the way, the left wall in the first half, the right wall in the second,
            // so the only safe surface changes in the middle of the void
            Electric("Electric_Void_Ceiling", new Vector3(0, H - 0.1f, 177.5f), new Vector3(W, 0.2f, 5f));
            Electric("Electric_Void_A_Left", new Vector3(-W / 2f + 0.1f, H / 2f, 176.25f), new Vector3(0.2f, H, 2.5f));
            Electric("Electric_Void_B_Right", new Vector3(W / 2f - 0.1f, H / 2f, 178.75f), new Vector3(0.2f, H, 2.5f));
        }
    }
}
