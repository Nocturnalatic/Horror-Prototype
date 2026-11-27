# Here Again

| Full sanity | Low sanity |
|---|---|
| ![Full sanity](docs/scarygame.png) | ![Low sanity](docs/scarygame2.png) |

A first-person stealth-horror prototype in Unity (C#). An enemy hunts you by sight and sound while your sanity drains, and the world starts lying to you.

**[Download for Windows (Google Drive)](https://drive.google.com/file/d/102-5Io_l2HIl_MH4LhsS9dk4WteMpZzU/view?usp=sharing)**

## What it is
- Explore dark corridors, avoid the enemy and complete the objective before your sanity runs out.
- The enemy **sees and hears** you. Sneaking, walking and sprinting all change how likely it is to notice you.
- Your sanity drains over time and faster near the enemy. As it falls, colour drains from the screen and the world starts to hallucinate.
- Built solo in 8 weeks (Feb 2025 - Apr 2025).

## What I built
- **Enemy AI:** a finite state machine (idle, patrol, investigate, chase) on Unity's NavMesh.
- **Sight:** line-of-sight raycasts with a spotting chance by stance: 10% standing still, 25% sneaking, 50% walking, 90% sprinting.
- **Hearing:** the player makes noise zones, bigger and higher-priority when sprinting (radius 90 vs 20). The enemy is more likely to hear what is closer, and a louder sound can pull it away from a quieter one.
- **Sanity system:** drains passively and faster when the enemy is near or in view. It drives staged effects: desaturation, vignette and film grain, a muffling low-pass filter, chromatic aberration, lens distortion and motion blur, plus heartbeat and tinnitus audio.
- **Hallucination director:** 11 event types in 4 severity tiers (whispers, fake footsteps, a fake enemy that lunges, a fake wall, light pops, blackouts and more). Events come more often as sanity drops.
- **Tuning from 7 playtests:** a 30-second grace period after the enemy catches you, a clearer tutorial and a better objective.

## Controls
- **WASD:** move
- **Left Shift:** sprint
- **Left Ctrl:** sneak
- **F:** flashlight (find it in-game)
- **Mouse:** look

## Open the project
Unity 2022.3.62f3. Open this folder in Unity Hub and load `Assets/Scenes/TestScene`.

## Tech
Unity, C#, NavMesh (AI Navigation), Universal Render Pipeline post-processing.

## Credits
See [CREDITS.md](CREDITS.md).