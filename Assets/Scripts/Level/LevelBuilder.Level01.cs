using System;
using System.Collections.Generic;
using UnityEngine;

namespace GravityShift
{
    // Level 1: Orientation Chamber.
    public partial class LevelBuilder
    {
        // LEVEL 1: teaches the mechanic. A barrier blocks the floor, the only way on is over the ceiling.
        void BuildLevel01_Orientation()
        {
            Hint(2f, "Gravity is malfunctioning.\nPress Q or E to shift it (or 1-4 to pick a direction).");
            Hint(8f, "That barrier blocks the floor.\nMake the CEILING your floor: press 2.");
            Barrier("Barrier_Low", new Vector3(0, 3.25f, 13), new Vector3(W, 6.5f, 1));

            GravityDoor d1 = Door("Door_1", 26f, 1, false, GravityDirection.Down);
            Button("Button_Ceiling", new Vector3(0, H - 0.2f, 20), new Vector3(1.4f, 0.4f, 1.4f), d1);
            Hint(17f, "Walk to the glowing button and press F.\nThen shift back to the floor (press 1).");

            Cell(new Vector3(-3, H - 1f, 9));
            Cell(new Vector3(3, H - 1f, 16));
        }
    }
}
