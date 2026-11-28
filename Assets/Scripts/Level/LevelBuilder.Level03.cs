using System;
using System.Collections.Generic;
using UnityEngine;

namespace GravityShift
{
    // Level 3: Facility Systems (switches, electric zones, moving platforms).
    public partial class LevelBuilder
    {
        // LEVEL 3 (part 1): gravity buttons on the floor, ceiling and wall, plus weighted plates on the ceiling and a wall.
        // The floor + ceiling buttons are the "gravity reversal" puzzle: Down -> button -> Up -> button.
        void BuildLevel03_Switches()
        {
            Checkpoint(69f);
            Hint(72f, "Five switches open the next door:\nfloor, ceiling and left-wall buttons plus two pressure plates.");
            GravityDoor d3 = Door("Door_3", 96f, 5, false, GravityDirection.Down);

            Button("Button_Floor", new Vector3(2.5f, 0.2f, 76), new Vector3(1.4f, 0.4f, 1.4f), d3);
            Button("Button_Ceiling", new Vector3(0, H - 0.2f, 80), new Vector3(1.4f, 0.4f, 1.4f), d3);
            Button("Button_LeftWall", new Vector3(-W / 2f + 0.2f, 5f, 84), new Vector3(0.4f, 1.4f, 1.4f), d3);
            Plate("Plate_Ceiling", new Vector3(0, H - 0.15f, 88), Vector3.down, d3);
            Plate("Plate_RightWall", new Vector3(W / 2f - 0.15f, 5f, 92), Vector3.left, d3);

            Cell(new Vector3(3, H - 1f, 78));
            Cell(new Vector3(-4, 2f, 93));
        }

        // LEVEL 3 (part 2): electrified surfaces and moving platforms.
        void BuildLevel03_ElectricZones()
        {
            Checkpoint(98f);
            Hint(100f, "Red surfaces are electrified!\nFind a safe surface to stand on.");

            // Zone A (z 103-117): floor, left and right are electric -> the ceiling is safe
            Electric("Electric_A_Floor", new Vector3(0, 0.1f, 110), new Vector3(W, 0.2f, 14));
            Electric("Electric_A_Left", new Vector3(-W / 2f + 0.1f, H / 2f, 110), new Vector3(0.2f, H, 14));
            Electric("Electric_A_Right", new Vector3(W / 2f - 0.1f, H / 2f, 110), new Vector3(0.2f, H, 14));
            MovingBlock("Platform_A1", new Vector3(-3, 5f, 106), new Vector3(3, 5f, 106), new Vector3(3, 0.4f, 3), "Platform", 2.5f, null);
            MovingBlock("Platform_A2", new Vector3(3, 5f, 112), new Vector3(-3, 5f, 112), new Vector3(3, 0.4f, 3), "Platform", 2.5f, null);
            Cell(new Vector3(0, 6f, 106));
            Cell(new Vector3(0, 6f, 112));

            // safe gap
            Hint(118f, "Safe zone.\nThe next section electrifies different surfaces.");
            Checkpoint(120f);

            // Zone B (z 123-137): floor, ceiling and right are electric -> the left wall is safe
            Electric("Electric_B_Floor", new Vector3(0, 0.1f, 130), new Vector3(W, 0.2f, 14));
            Electric("Electric_B_Ceiling", new Vector3(0, H - 0.1f, 130), new Vector3(W, 0.2f, 14));
            Electric("Electric_B_Right", new Vector3(W / 2f - 0.1f, H / 2f, 130), new Vector3(0.2f, H, 14));
            MovingBlock("Platform_B1", new Vector3(0, 2.5f, 127), new Vector3(0, 7.5f, 127), new Vector3(3, 0.4f, 3), "Platform", 2.5f, null);
            MovingBlock("Platform_B2", new Vector3(0, 7.5f, 133), new Vector3(0, 2.5f, 133), new Vector3(3, 0.4f, 3), "Platform", 2.5f, null);
            Cell(new Vector3(0, 5f, 130));
            Cell(new Vector3(-3.5f, 5f, 135));
        }
    }
}
