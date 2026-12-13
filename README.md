# seguay

You're a mall cop on a Segway. Civilians drive Lamborghinis through the mall.
Your job: bonk them.

## How to play

Open `Assets/Scenes/Main.unity` and press **Play**.

| Input | Action |
|---|---|
| W / S | Drive forward / reverse |
| A / D | Steer (inverts in reverse, like a real Segway) |
| Left Shift | Scooter-kick boost |
| R | Restart the round |

**Goal:** bonk 15 Lamborghinis in 90 seconds. Every bonk makes that Lamborghini
angrier (faster) — and the whole fleet slowly speeds up as the round goes on.
They honk when you get close. Physics in the mall is optional.

## Architecture

Everything is built procedurally at runtime — no hand-placed scene content:

- `Assets/Scripts/GameManager.cs` — builds the mall (floor, walls, storefronts,
  fountains, planters, skylights), spawns actors, runs the round + HUD.
- `Assets/Scripts/SegwayPlayer.cs` — arcade Segway physics: momentum, speed-scaled
  steering, cosmetic wobble/shiver at speed.
- `Assets/Scripts/LamborghiniAI.cs` — wandering AI, honks, bonk reactions,
  anger ramp per hit.
- `Assets/Scripts/SegwayFactory.cs`, `LamborghiniFactory.cs` — primitive-based
  low-poly models (the Lambo is a wedge with a spoiler, obviously).
- `Assets/Scripts/Materials.cs` — shared URP material cache.
- `Assets/Editor/SeguayTools.cs` — `Seguay/Build Main Scene` menu item rebuilds
  `Main.unity` (camera, sun, GameManager) and enables Both input handling.

## Built with

Unity 6000.7.0f1, URP.
