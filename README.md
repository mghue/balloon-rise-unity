# Balloon Rise

A small Unity 2D prototype where the player steers a rising balloon left and right, collects air bubbles to keep climbing, and avoids both overinflation and sharp branches.

## Open and Play

1. Open this folder as a Unity project:
   `/Users/manugoel/Documents/Codex/2026-10-06/bui`
2. Open any scene, including Unity's default empty scene.
3. Press Play. The game creates the camera, balloon, branches, bubbles, and HUD automatically.

## Controls

- `A` / `D` or left / right arrows: move the balloon horizontally.
- Collect bubbles to add air.
- Avoid branches.
- Do not collect too much air, or the balloon bursts.
- Press `R` after bursting to restart.

## Gameplay Files

- `Assets/Scripts/BalloonController.cs`: player movement, air meter, and burst rules.
- `Assets/Scripts/LevelSpawner.cs`: endless bubble and branch spawning.
- `Assets/Scripts/GameManager.cs`: air meter UI, height tracking, and restart handling.
- `Assets/Scripts/RuntimeGameBootstrap.cs`: creates the playable scene automatically when Play starts.

## Notes

The prototype does not need a prebuilt Unity scene. `RuntimeGameBootstrap` creates the game objects at play time, which keeps the project easy to open across Unity versions.
