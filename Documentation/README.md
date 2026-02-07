# 3D Platformer Starter Kit

**Complete foundation for creating 3D platformer games in Unity**

## Features

### Player Controller
- **Movement** - Smooth acceleration/deceleration with air control
- **Jumping** - Double jump, wall jump, wall slide
- **Advanced Mechanics** - Coyote time, jump buffering
- **Lives & Score** - Built-in tracking with events

### Camera System
- 3rd person follow camera
- Mouse orbit control
- Obstacle avoidance
- Smooth damping

### Gameplay Components
- **Collectibles** - Coins, gems, extra lives
- **Checkpoints** - Save respawn positions
- **Hazards** - Spikes, lava, damage zones
- **Moving Platforms** - Multiple waypoint patterns
- **Spring Pads** - Bounce mechanics
- **Death Zones** - Fall-off-map detection

### UI System
- Score display
- Lives counter
- Pause menu
- Game over screen

## Installation

1. Import this package into your Unity project
2. Drag the `PlatformerPlayer` prefab into your scene
3. Add the `PlatformerCamera` to your camera
4. Add collectibles, hazards, and checkpoints as needed

## Quick Setup

1. Create an empty GameObject, add the `PlatformerPlayer` script
2. Add a Character Controller component (Height: 2, Radius: 0.5)
3. Create a capsule as a child for visuals
4. Add `PlatformerCamera` script to your Main Camera

## Scripts Included

| Script | Description |
|--------|-------------|
| PlatformerPlayer | Complete player controller |
| PlatformerCamera | 3rd person camera |
| Collectible | Coins, gems, pickups |
| Checkpoint | Respawn points |
| Hazard | Damage zones |
| MovingPlatform | Waypoint-based platforms |
| SpringPad | Bounce pads |
| DeathZone | Fall detection |
| PlatformerUI | HUD and menus |

## Requirements

- Unity 6 LTS or later
- CharacterController component

## Version History

- **1.0** - Initial release
