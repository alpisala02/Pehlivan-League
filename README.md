# Pehlivan League

Pehlivan League is a wrestling-themed idle, training and tournament game made with Unity. Train your wrestler, improve their stamina, power, and agility, then take on a series of opponents in timing-based fights.

## Features

- Train three wrestler stats through interactive training activities.
- Challenge opponents with individual portraits, stats, arenas, and music.
- Manage stamina and timing during fights, with a quick-time event when an opponent is weakened.

## Requirements

- Unity **6000.3.0f1** (Unity 6.3), as specified in `ProjectSettings/ProjectVersion.txt`.

## Getting started

1. Clone or download this repository.
2. Open Unity Hub and choose **Add > Add project from disk**, then select the repository root.
3. Open the project with Unity 6000.3.0f1 and allow Unity Package Manager to resolve the packages.
4. Open `Assets/Scenes/MainMenuScene.unity` and press **Play**, or build the project from **File > Build Profiles**. The build scenes are configured in `ProjectSettings/EditorBuildSettings.asset`.

## Gameplay and controls

- Use the on-screen buttons and interface with the mouse (or a supported pointer/touch input) to navigate, train, and start fights.
- During a quick-time event, click the on-screen action button repeatedly before its meter runs out.
- The project currently includes keyboard stat-test shortcuts: **Z** increases stamina, **X** increases power, and **C** increases agility. These are development/test shortcuts, not required for normal play.

## Project layout

| Path | Contents |
| --- | --- |
| `Assets/Scenes/` | Main menu, introduction, gameplay, and end-game scenes |
| `Assets/Scripts/` | Gameplay, training, audio, scene, and UI behaviours |
| `Assets/Enemies/` | Enemy ScriptableObjects and their type definition |
| `Assets/Sprites/`, `Assets/Sound/` | Visual and audio assets |
| `Packages/` | Unity package manifest and resolved package lock |
| `ProjectSettings/` | Unity editor, input, and build configuration |
