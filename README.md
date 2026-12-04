# Platformer-CS464

A 2D platformer built in Unity for the CS 464 experiment on how **display size** (monitor vs. TV) and **input method** (keyboard/mouse vs. Xbox controller) affect player performance and enjoyment.

The player runs and jumps through a single level, collecting items and avoiding fall zones, until they reach the finish.

## Play the game (no Unity needed)

**Download:** [Platformer-CS464 for Windows](https://github.com/xsrichmond/Platformer-CS464/releases/latest)

1. Download and unzip the file. Don't run it from inside the zip.
2. Double-click `My project.exe`.
3. If Windows shows "Windows protected your PC", click **More info**, then **Run anyway**.

Requires Windows 10 or 11 (64-bit). Controls are listed below. A short README is also included inside the zip.

## Repository layout

| Path | Contents |
|---|---|
| `My project/` | The Unity project. Open this folder in Unity Hub to edit or rebuild the game. |
| `My project/Assets/Scripts/` | All game code |
| `Release/` | Prebuilt Windows game and its README |
| `README.md` | This file |

## Gameplay

- **Goal:** reach the finish zone.
- **Hazards:** gaps in the level. Falling into a fall zone counts as a miss and respawns the player at the start.
- **Collectibles:** optional side objective. Collecting them is not required to finish.
- **Timer:** an in-game timer runs to enforce a 5-minute cutoff for the sake of saving time on the experiment, though this is not visible to players.


## Controls

| Action | Keyboard | Xbox controller |
|---|---|---|
| Move | [A / D or arrow keys] | [Left stick / D-pad] |
| Jump | [Space] | [A button] |


## Requirements

- Unity [version 6000.6.7f1].
- TextMeshPro (included with Unity's UI package)
- [Input System package]

## Getting started (may not be necessary for grading, all files are available to open outside Unity)

1. Clone the repository:
   ```
   git clone https://github.com/xsrichmond/Platformer-CS464.git 
   ```
2. Open **Unity Hub**, choose **Add project from disk**, and select the `My project` folder.
3. Open the matching Unity version when prompted. The first import can take a few minutes.
4. Open the scene `Assets/Scenes/Level 1` and press **Play**.

To make a standalone build, go to **File > Build Profiles** (or **Build Settings**), make sure `Level 1` is in the scene list, select Windows, and click **Build**.

## Project structure

```
My project/
└── Assets/
    ├── Scenes/       Level 1 (the only scene)
    ├── Scripts/      All game logic (see below)
    ├── Animations/   Character animations and animator controllers (only one was used because software kept crashing)
    ├── Audio/        Royalty-free sound effects and music
    ├── Cainos/       Texture pack (environment art)
    ├── Act RPG Sprites/   Texture pack (character sprites)
    └── TextMesh Pro/ UI text assets
```


### Scripts

| Script | Purpose |
|---|---|
| `PlayerMovement.cs` | Movement, jumping, facing direction, and animation triggers |
| `FallZone.cs` | Detects falls and triggers a game over screen|
| `FinishZone.cs` | Detects the player reaching the end of the level |
| `GameWin.cs` / `GameEnd.cs` | Win and end-of-game handling and screens |
| `Collector.cs` | Lets the player pick up collectibles |
| `IItem.cs` | Interface implemented by collectible items |
| `Ball.cs` | Code for the collectables themselves |
| `SoundEffectLibrary.cs` / `SoundEffectManager.cs` | Stores and plays sound effects |


## About

Made by Alexander Richmond specifically and Group 10 in general for CS 464, Colorado State University, Fall 2026.
