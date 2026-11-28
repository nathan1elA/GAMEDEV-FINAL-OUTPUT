using System;
using System.Collections.Generic;
using UnityEngine;

namespace GravityShift
{
    // Level 5: Gravity Core (cores, escape) and its challenge layer.
    public partial class LevelBuilder
    {
        // LEVEL 5 (part 1): three cores on three different surfaces, guarded by lasers and platforms.
        void BuildLevel05_GravityCore()
        {
            Checkpoint(181f);
            Hint(183f, "Activate all three Gravity Cores.\nThey are on the ceiling, the left wall and the right wall.");
            GravityDoor coreDoor = Door("Door_Core", 214f, 3, false, GravityDirection.Down);
            Core("Core_Ceiling", new Vector3(0, H - 1.3f, 190), coreDoor);
            MovingBlock("Platform_Core1", new Vector3(-3, 3f, 192), new Vector3(3, 3f, 192), new Vector3(3, 0.4f, 3), "Platform", 2.5f, null);
            Laser("Laser_Gate_Core1", new Vector3(0, 5f, 194), new Vector3(W, H, 0.2f), 1.2f, 2.4f, 1.2f, false);
            Core("Core_LeftWall", new Vector3(-W / 2f + 1.3f, 5f, 198), coreDoor);
            MovingBlock("Platform_Core2", new Vector3(0, 2.5f, 200), new Vector3(0, 7.5f, 200), new Vector3(3, 0.4f, 3), "Platform", 2.5f, null);
            Laser("Laser_Gate_Core2", new Vector3(0, 5f, 202), new Vector3(W, H, 0.2f), 1.2f, 2.4f, 0f, false);
            Core("Core_RightWall", new Vector3(W / 2f - 1.3f, 5f, 206), coreDoor);
            Cell(new Vector3(0, 5f, 186));
        }

        // LEVEL 5 (part 2): the corridor you run through while the facility collapses.
        void BuildLevel05_Escape()
        {
            Checkpoint(216f);
            Laser("Laser_Escape_1", new Vector3(0, 5f, 222), new Vector3(W, H, 0.2f), 1.3f, 2.2f, 0f, false);
            Laser("Laser_Escape_2", new Vector3(0, 5f, 230), new Vector3(W, H, 0.2f), 1.3f, 2.2f, 1.0f, false);
            Laser("Laser_Escape_3", new Vector3(0, 5f, 238), new Vector3(W, H, 0.2f), 1.3f, 2.2f, 2.0f, false);
            Cell(new Vector3(0, 5f, 226));
            Cell(new Vector3(0, 5f, 234));
        }


        // LEVEL 5: electrified approach to the cores, a vertical crusher before the door, and a much nastier escape corridor.
        void AddLevel05Challenge()
        {
            // core section: a sentinel guards the left-wall core
            Hint(195.5f, "A sentinel guards the next core.\nDo not stay in its line of sight.");
            SentryDrone.Spawn(hazardsRoot, "Sentry_Core", new[] { P(new Vector3(-3f, 5f, 196.5f)), P(new Vector3(3f, 5f, 199.5f)) }, laserData);

            // core section
            Hint(185.5f, "The floor ahead is electrified.\nThe first core is on the ceiling.");
            Electric("Electric_Core_Floor", new Vector3(0, 0.1f, 188), new Vector3(W, 0.2f, 3f));

            // right before the right-wall core: floor and ceiling are live, only the walls are safe
            Electric("Electric_Core_Pass_Floor", new Vector3(0, 0.1f, 204.25f), new Vector3(W, 0.2f, 2.5f));
            Electric("Electric_Core_Pass_Ceiling", new Vector3(0, H - 0.1f, 204.25f), new Vector3(W, 0.2f, 2.5f));
            Checkpoint(208.5f);
            MovingBlock("Crusher_Core_Vertical", new Vector3(0, 2.5f, 211), new Vector3(0, 7.5f, 211), new Vector3(W, 5f, 1f), "Hazard", 3f, crusherData);

            // escape corridor: live floor right after the door, two sideways crushers between the laser gates, one more gate at the end
            Electric("Electric_Escape_Floor", new Vector3(0, 0.1f, 219.25f), new Vector3(W, 0.2f, 2.5f));
            MovingBlock("Crusher_Escape_1", new Vector3(-2.5f, 5f, 227), new Vector3(2.5f, 5f, 227), new Vector3(5, H, 1), "Hazard", 2.6f, crusherData);
            Checkpoint(232f);
            MovingBlock("Crusher_Escape_2", new Vector3(2.5f, 5f, 235), new Vector3(-2.5f, 5f, 235), new Vector3(5, H, 1), "Hazard", 2.6f, crusherData);
            Laser("Laser_Escape_4", new Vector3(0, 5f, 241), new Vector3(W, H, 0.2f), 1.3f, 2.0f, 0.5f, false);
        }
    }
}
