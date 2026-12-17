# Chibi Balance Brawl

A 2-player local 2D brawler made in **Unity 6 (C#)**. Blue and Red fight on a tilting beam balanced on a ball. Punch,
combo and cast elemental skills to knock your rival off the beam. First to 5 points wins.

![Chibi Balance Brawl: Blue vs Red on the beam](docs/screenshot.png)

## Download and play (Windows)

Get the latest `.zip` from **[Releases](https://github.com/jakejake24523/chibi-balance-brawl/releases)**, unzip it and run
`ChibiBalanceBrawl.exe`.

## Features

- **Physics balance beam:** the beam tilts as the fighters move, so footing matters.
- **100 HP each**, a **3-hit punch combo** and a **double jump**.
- **Elemental skills:** Blue throws water, Red fires flame; each has a cooldown bar.
- 96 hand-aligned animation frames (idle, walk, jump, hurt, punch, skill), with movement and hit effects.
- Desktop HUD with health, combo and skill panels, a central scoreboard and on-screen control guides.
- Replay prompt (Y / N) after each fall, and R to restart.

## Controls

| Action | Blue | Red |
|---|---|---|
| Move | A / D | Left / Right |
| Double jump | W | Up |
| Punch | F | Right Shift |
| Elemental skill | G (water) | P (fire) |

R restarts the match; Y / N answers the replay prompt.

## Open the source in Unity

The game is an asset folder: copy [`Assets/ChibiBalanceGame`](Assets/ChibiBalanceGame) into a Unity 6 2D project, wait for it
to compile, then choose **Tools → Chibi Balance Game → Create or Rebuild Arena** and press Play. See
[`README_IMPORT.txt`](README_IMPORT.txt) for details.
