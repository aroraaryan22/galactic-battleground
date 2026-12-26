# Galactic Battleground

A 2D space shooter made in Unity with C#. Dodge asteroids, collect coins, and fight an enemy ship that follows you and fires back.

![The player's ship facing an enemy ship](docs/screenshot.png)

This was a team project for CMPT 306 at the University of Saskatchewan, finished in December 2023 by team 18. This repository holds the original scripts, scenes and prefabs, recovered from my computer and uploaded in 2026.

## How it plays

- Move up and down with the arrow keys or W and S. Hold Space to fire.
- Hitting an asteroid ends the run. Enemy bullets wear down your health bar.
- Every 10 points an enemy ship arrives, and asteroids stop until you beat it.
- Coins buy a special bullet or a full health refill from the pause menu.

## Where things are

| Path | What it holds |
| --- | --- |
| `Assets/Scripts/Player.cs` | Movement, shooting, health and death |
| `Assets/Scripts/Enemy.cs` | Enemy movement and aimed shots |
| `Assets/Scripts/ScoreManager.cs` | Score, and switching between asteroids and enemy fights |
| `Assets/Scripts/GameManager.cs` | Coins, the shop and pausing |
| `Assets/Scenes` | `MainMenu`, `scene_1-306` (the game) and `Scene2` (game over) |

## Opening it

Use Unity 2022.3.7f1. The project opens without its art and sound, because those files belong to other people and I can't redistribute them. You will see missing sprites until you import these packs:

- 2D Space Kit
- 3D Games Effects Pack Free (Creepy Cat)
- Pirate Coin (DavePixel)
- Galaxy Fire Skybox
- Warped Shooting Fx
- Bruce Forever font
- TextMesh Pro essentials (Window > TextMeshPro > Import TMP Essential Resources)

A few background images and the music are also left out, so the game can't be rebuilt exactly from this repository alone.
