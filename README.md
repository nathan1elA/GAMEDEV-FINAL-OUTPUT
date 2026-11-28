# Gravity Shift

A 3D puzzle-platformer made in Unity. You play a small robot trapped in a failing, tunnel-shaped facility. Your power is changing which way is "down": walls and ceilings become floors, and every level is a puzzle about picking the right surface at the right time.

**Author:** Nathaniel Adiong
**Engine:** Unity (Universal Render Pipeline), C#
**Platform:** PC (Windows / macOS), keyboard and mouse
**Playtime:** about 10 minutes or more for a full run (par times add up to roughly 8 minutes)

## Features

- Gravity shifting in four directions, with the world and camera rotating smoothly around you
- Gravity energy and cooldown system, with collectible Gravity Cells that refill energy
- Five levels that build on each other: gravity basics, a maze, switches and moving platforms, lasers and crushers, and a final escape
- Hazards: lasers, electric surfaces, crushing walls, a void pit and a flying Sentry drone that chases you
- Gravity Surf: long falls give you a speed boost and bonus points
- Checkpoints, three difficulty settings, star ratings per level, final score and rank (S to D), saved high score
- Third-person and first-person cameras
- Main menu, pause menu, settings (volume, sensitivity, fullscreen, quality, difficulty), exit confirmation, game over and results screens
- Per-level visual themes, post-processing, pooled particle effects, procedural audio fallbacks

## How to Play

| Key | Action |
|---|---|
| W A S D / arrow keys | Move |
| Mouse | Look |
| Space | Jump |
| Q / E | Turn gravity one step around the tunnel (either direction) |
| 1 / 2 / 3 / 4 | Gravity toward floor / ceiling / left wall / right wall |
| R | Reset gravity to the floor |
| F | Interact (buttons, switches, Gravity Cores) |
| V | Switch third-person / first-person camera |
| Esc | Pause |

Each shift costs 20 gravity energy and has a short cooldown. Pick up blue Gravity Cells for more energy. Reach the green exit of each level. Walk through glowing frames to save checkpoints.

See the Player Manual for the full guide.

## Levels

1. **Orientation Chamber:** learn to shift gravity.
2. **Gravity Maze:** four barriers, each with a gap on a different wall.
3. **Facility Systems:** switches, plates, locked doors, electric zones, moving platforms.
4. **Hazard Sector:** lasers, crushers, a void pit and a Sentry drone.
5. **Gravity Core:** activate three cores, then escape the collapsing facility while gravity flips by itself.

## Running the Project

1. Open the project folder in Unity (the project uses URP and the Input System package; both come from the Unity Registry).
2. Open **Assets/Scenes/MainMenu/MainMenu.unity**. The five level scenes, the UI prefabs and the materials are already in the project, so nothing needs to be generated or set up by hand.
3. Make sure Build Settings lists the scenes in this order: MainMenu, Level01, Level02, Level03, Level04, Level05, Ending.
4. Press Play, or build a standalone player from File > Build Settings.

## Project Structure

```
Assets/
  Scenes/          MainMenu, Levels (Level01-05), Ending
  Scripts/         Core, Data, Gravity, Player, Level, Hazards, Interaction,
                   Effects, Audio, Settings, Input, Factories, UI
  Prefabs/         Player, Hazards, Platforms, Doors, Triggers, Checkpoints, Collectibles
  ScriptableObjects/  Level and hazard tuning data
  Art/             Materials, Textures
  Resources/       UI prefabs, Models, Audio, Animations, Skybox
  Docs/            Technical Design Document and Player Manual (PDF)
```

All game code is in the `GravityShift` namespace.

## Documentation

- **Technical Design Document** (`Assets/Docs/Gravity_Shift_Technical_Design_Document.pdf`): scripts, techniques and features implemented in the game
- **Player Manual** (`Assets/Docs/Gravity Shift Player Manual.pdf`): how to play, written for players

## Credits

- Code, level design and project setup: Nathaniel Adiong
- Unity Registry packages used: Universal Render Pipeline (`com.unity.render-pipelines.universal`), Input System (`com.unity.inputsystem`) and Unity UI / UGUI (`com.unity.ugui`)
- Models, textures, sound effects and music: made for this project (the low-poly models are generated OBJ files and the audio is synthesised). No Unity Asset Store assets are used.