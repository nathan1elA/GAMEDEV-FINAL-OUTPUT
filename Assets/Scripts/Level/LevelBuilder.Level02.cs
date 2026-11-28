using System;
using System.Collections.Generic;
using UnityEngine;

namespace GravityShift
{
    // Level 2: Gravity Maze.
    public partial class LevelBuilder
    {
        // LEVEL 2: four barriers, each with the gap on a different surface. Floating arrows show the direction to use.
        void BuildLevel02_GravityMaze()
        {
            Checkpoint(29f);
            Hint(31f, "Find the gap in each barrier.\nFollow the arrows: make that surface your floor.");
            Barrier("Maze_1_GapCeiling", new Vector3(0, 3.5f, 35), new Vector3(W, 7f, 1));
            Barrier("Maze_2_GapLeft", new Vector3(1.5f, 5f, 43), new Vector3(7f, H, 1));
            Barrier("Maze_3_GapRight", new Vector3(-1.5f, 5f, 51), new Vector3(7f, H, 1));
            Barrier("Maze_4_GapFloor", new Vector3(0, 6.5f, 59), new Vector3(W, 7f, 1));

            Sign(new Vector3(0f, 7.8f, 32.5f), GravityDirection.Up);
            Sign(new Vector3(-2.5f, 5f, 40.5f), GravityDirection.Left);
            Sign(new Vector3(2.5f, 5f, 48.5f), GravityDirection.Right);
            Sign(new Vector3(0f, 2.2f, 56.5f), GravityDirection.Down);

            Cell(new Vector3(0, H - 1f, 37));
            Cell(new Vector3(-4f, 5f, 45));
            Cell(new Vector3(4f, 5f, 53));

            Hint(62f, "This door is gravity-locked.\nCheck the requirement shown on screen.");
            Door("Door_2_GravityRight", 67f, 0, true, GravityDirection.Right);
        }
    }
}
