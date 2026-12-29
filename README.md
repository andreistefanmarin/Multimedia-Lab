# PlatformerLab (Multimedia Project: World2)

A 2D platformer built in Unity 6.6 (`6000.6.x`) inside the `PlatformerLab` folder for the Multimedia seminar.

## Controls & Flow

- **Move:** `A` / `D` or Left / Right Arrow keys
- **Jump:** `Space` (tap for a short hop, hold for a full jump)
- **Scene progression:** `MovementLab` -> `World1` -> `World2`

## Project Changes & Features

### Changes to World1
- Touching the end pole plays a sound once instead of ending the game.
- The exit door after the pole uses a trigger with the `Door` script to load `World2`.

### World2
- Built as a new 220-tile-wide scene (`200+` tiles) using the Kenney Pixel Platformer Industrial Expansion tileset.
- Looping background music (`jingles_STEEL13.ogg`) that persists across restarts via `MusicPlayer`.
- **Three enemy types** (each with its own sprites, animation, and movement):
  - **Patroller:** Walks on ground platforms and turns at ledges and walls.
  - **Flyer:** Patrols in mid-air along a set path with a vertical bob and wing-flap animation.
  - **Hopper:** Idles on the ground and periodically leaps in arcs, switching between idle and jump animations while avoiding walls and pits.
- **Three collectible types** (each with a distinct sprite and point value):
  - **Coin:** 10 points
  - **Barrel:** 25 points
  - **PowerCell:** 50 points
- Ends at a goal pole that triggers `Level complete!`.

## Kenney Asset Packs Used (CC0 License)

All art and audio assets are from [kenney.nl](https://kenney.nl) under the CC0 1.0 Universal (Public Domain) license:

- **Pixel Platformer:** https://kenney.nl/assets/pixel-platformer (base tiles, characters, enemies, backgrounds, spikes, doors, coins)
- **Pixel Platformer Industrial Expansion:** https://kenney.nl/assets/pixel-platformer-industrial-expansion (`World2` tileset, decorations, and industrial collectibles)
- **Interface Sounds:** https://kenney.nl/assets/interface-sounds (jump and collectible pickup sound effects)
- **Impact Sounds:** https://kenney.nl/assets/impact-sounds (landing and enemy stomp sound effects)
- **Music Jingles:** https://kenney.nl/assets/music-jingles (win/lose stings and `World2` looping background music)