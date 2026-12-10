# Color Challenge

<p align="center">
  <img src="Docs/Images/logo.png" alt="Color Challenge logo" width="500">
</p>

![Unity Version](https://img.shields.io/badge/Unity-6000.2.5f1-blue.svg)
![Platform](https://img.shields.io/badge/Platform-PC-green.svg)
![Netcode](https://img.shields.io/badge/Netcode-Unity%20Netcode%20for%20GameObjects-orange.svg)
![Render Pipeline](https://img.shields.io/badge/Render-URP-purple.svg)

## 🎨 Welcome to Color Challenge!

**Color Challenge** is a colorful 3D multiplayer third-person shooter built with **Unity 6**. Jump into the arena with your friends, grab water guns from item boxes, collect coins and splash your rivals with your color. The first player to reach the target score wins!

Play **online** with friends using a session code, or on your **local network (LAN)**.

---

## 🎮 Core Mechanics

### Third-Person Movement
- **Hierarchical State Machine**: Player movement driven by `PlayerStateDriver` with nested states
  - `GroundedState` → `IdleState` / `MovementState`
  - `AirborneState` → `JumpState`
  - `DashState`
- **Sprint, Jump & Dash**: Fast, arcade-style movement through the arena
- **Client-Side Prediction**: `ClientMovePrediction` keeps movement responsive for the local player
- **Cinemachine Camera**: Free-look camera with a dedicated aim camera

### Aim & Shoot
- **Aim to Shoot**: Hold aim to switch to the over-the-shoulder camera and show the crosshair
- **Center-Screen Raycast**: Shots go towards what the crosshair points at (`PlayerAimCamera`)
- **Server-Authoritative Shots**: The server spawns the real projectile and applies damage, while every client spawns a visual "dummy" projectile for instant feedback
- **Ammo per Weapon**: Each weapon has its own fire rate and bullet count (`WeaponDataSO`)

### Ink Health System
- Players don't lose health: they **fill up with ink** when they get hit
- When a player is **completely filled**, they explode into a splash of their color and respawn
- A **Liquid Fill shader** (`LiquidShaderGraph`) shows how full each player is
- An overhead health bar shows the ink level of every player

### Player Colors
- Every player gets a **unique color** from `PlayerColorLookUp`
- The color is applied to the player, weapon muzzle flash, projectiles, hit effects, explosions and leaderboard entry

---

## 🎯 Gameplay

### Game Flow
1. **Authentication**: Players sign in anonymously through Unity Authentication
2. **Choose a Name**: Pick your player name in the main menu
3. **Create or Join**: Host a session or join one with a code (Online), or connect by IP and port (LAN)
4. **Spawn**: Players spawn at random spawn points in the arena
5. **Fight & Collect**: Grab weapons from item boxes, collect coins and splash other players
6. **Victory**: The first player to reach the **victory score** wins the match

### Score & Respawn
- **Coins** are spread around the arena by `CollectableSpawner` and respawn after being collected
- Your **score is the number of coins** you are holding, shown live on the `Leaderboard`
- When you get filled with ink you **lose part of your coins**: only a percentage is kept after respawn (`RespawnHandler`)
- The first player to reach the target score (**50 by default**) triggers the victory screen

### Weapons & Items
Weapons are found inside **item boxes** that respawn around the map (`ItemBoxSpawner`). Each box gives a random weapon from its list, and weapons support **rarity** tiers (`WeaponRarity`).

| Weapon | Damage | Fire rate | Bullets | Style |
|---|---|---|---|---|
| **Pistol** | 12 | 0.28s | 25 | Slower, hard-hitting shots |
| **Assault Rifle** | 10 | 0.18s | 35 | Strong all-rounder |
| **Submachine Gun** | 4 | 0.14s | 35 | Fastest fire rate, low damage per shot |

Each weapon has:
- Its own data (`WeaponDataSO`): fire rate, bullets, rarity and projectile
- Projectile data (`ProjectileDataSO`): damage, server/client prefabs and hit effect
- Colored muzzle flash, projectiles and hit effects

### Healing Drone
- A **healing drone** (`HealingDrone`) patrols the arena with a NavMeshAgent
- Stay close to it to **drain the ink** from your body
- It has limited heal power and a cooldown, so you'll have to fight for it!

---

## 🕹️ Controls

| Action | Key |
|---|---|
| Move | `W` `A` `S` `D` / Arrow keys |
| Camera | Mouse |
| Aim | Right Mouse Button |
| Shoot | Left Mouse Button (while aiming) |
| Jump | `Space` |
| Sprint | `Ctrl` |
| Dash | `Shift` |
| Options | `Esc` |

All controls can be **rebound** in the Options menu (`RebindManager`), and the bindings are saved between sessions.

---

## 🌐 Networking Implementation

### Host-Client Architecture
- Built with **Netcode for GameObjects**
- One player acts as **host** (server + client), managed by `HostGameManager`
- Clients connect through `ClientGameManager`
- Connection approval in `NetworkServer` receives each player's data (name, auth id) and assigns them a color

### Online Mode (Unity Multiplayer Services)
- Uses **Unity Multiplayer Services sessions** (Relay under the hood) for NAT traversal
- **Session list** to browse open games, plus **join by code**
- The session code can be shown in-game to invite friends (`ShowCodeUI`)

### LAN Mode
- Direct connection through **Unity Transport** using IP and port (`LanMenu`)
- Great for playing with friends on the same network without internet services

### Synchronization
- **NetworkVariables** for health (ink level), coins, player color and item box state
- **RPCs** for shooting, weapon pickup/removal, explosions and item box resets
- **Server Authority**: damage, coins, respawns, item boxes and victory are decided by the server/host
- **Ownership Checks**: only the owner of a weapon can request shots from it

---

## 🔧 Technical Implementations

### Object Pooling
- `ObjectPoolManager` reuses projectiles, hit effects and other frequently spawned objects
- `PooledObjectsLifetime` returns pooled objects automatically after a delay

### Event-Driven Audio
- `SfxManager` listens to static gameplay events (shoot, jump, dash, hit, pickup, explosion...) and plays 3D sounds
- `MusicManager` persists between scenes and shuffles menu/game tracks
- Separate **Music** and **SFX** Audio Mixers, with volumes saved in `PlayerPrefs`

### Data-Driven Design (ScriptableObjects)
- `WeaponDataSO` / `WeaponListSO` - weapons and rarity tables
- `ProjectileDataSO` - projectile damage and prefabs
- `PlayerColorLookUp` - player color palette
- `AudioClipRefsSO` - all sound effect clips
- `CreditsDataSO` - credits screen content

### Input System
- New **Unity Input System** wrapped by `InputReader`, exposing C# events (`OnShootEvent`, `OnAimEvent`, ...)
- Runtime rebinding with persistence

---

## 🛠️ Technical Stack

### Unity & Packages
- **Unity Version**: 6000.2.5f1 (Unity 6)
- **Render Pipeline**: Universal Render Pipeline (URP) + Shader Graph
- **Netcode for GameObjects**: Multiplayer networking
- **Unity Services**:
  - Authentication
  - Multiplayer Services (Sessions / Relay)
- **Multiplayer Play Mode**: Test multiple players inside the editor
- **Input System**: New Unity Input System
- **Cinemachine**: Camera system
- **AI Navigation**: NavMesh for the healing drone
- **Timeline**: Intro cutscene
- **TextMeshPro**: UI text rendering

### Third-Party Assets
- **GUI Pro - Casual Game** (Layer Lab): UI
- **Water Guns Pack** (Polygonal Studios): Weapons
- **Fantasy Pack** and **Platformer 2 - Obstacles** (ithappy): Arena and obstacles
- **Prototype Map**: Level prototyping
- **Master Stylized FX** and **Stylized Shoot & Hit VFX**: Visual effects
- **Text Animator for Unity** (Febucci): Animated UI text
- **Odin Inspector** (Sirenix), **vFolders** and **Sortify**: Editor tools

> Some of these are paid Unity Asset Store packages. Please get them from the Asset Store to use them in your own projects.

### Build Targets
- **Primary**: Windows (PC)

---

## 📁 Project Structure

```
Assets/
├── Scripts/
│   ├── Networking/        # All networking code
│   │   ├── Client/        # Client connection and authentication
│   │   ├── Host/          # Host game manager
│   │   ├── Server/        # Connection approval, spawning, player data
│   │   └── Lan/           # LAN connection menu
│   ├── Player/            # Movement, aim, dash, inventory, colors
│   ├── StatesMachines/    # Hierarchical and simple state machines
│   ├── Weapons/           # Pistol, submachine gun, assault rifle
│   ├── Projectiles/       # Damage, hit effects, projectile lifetime
│   ├── ItemsBox/          # Item boxes and their spawner
│   ├── Collectables/      # Coins, wallet and spawner
│   ├── GameManager/       # Game flow and respawn
│   ├── IA/                # Healing drone
│   ├── Sounds/            # Music and SFX managers
│   ├── Inputs/            # Input reader and generated controls
│   ├── UI/                # Menus, leaderboard, options, rebinding, credits
│   └── Utils/             # Health, object pool, helpers
├── Scenes/                # Bootstrap, NetBootstrap, Menu, Game and Cutscene scenes
├── Prefabs/               # Players, weapons, projectiles, managers, UI
├── ScriptableObjects/     # Game data (weapons, projectiles, audio, colors, credits)
├── Sounds/                # Music, SFX and audio mixers
└── ThirdPartyAssets/      # Asset Store and Unity sample packages
```

---

## 🚀 Getting Started

### Prerequisites
- Unity 6000.2.5f1 or newer
- A Unity Gaming Services project (for online mode)

### Setup
1. Clone the repository
2. Open the project in Unity 6
3. Link the project to Unity Gaming Services in **Project Settings → Services**
4. Open the `Bootstrap` scene and press **Play**
5. To test multiplayer in the editor, use **Window → Multiplayer → Multiplayer Play Mode**

### Playing on LAN
1. One player chooses **LAN → Create Session** and picks a port
2. The other players choose **LAN → Join** with the host's IP and port

---

## 🎨 Features Highlight

### Visual & Audio
- **Liquid Fill Shader**: See how close each player is to exploding
- **Colored Particle Effects**: Shots, hits and explosions use the player's color
- **Intro Cutscene**: Made with Timeline (`IntroTimeline`)
- **Animated UI Text**: Victory screen and UI powered by Text Animator
- **Dynamic Music & 3D SFX**

### Quality of Life
- **Options Menu**: Mouse sensitivity, aim sensitivity, music and SFX volume
- **Key Rebinding**: Change any control and keep it saved
- **Live Leaderboard**: Players sorted by score with their colors
- **Credits Screen**: Lists all the assets used in the game
- **Debug Tools**: Player debug canvas and cheat test helpers for development

---

## 📝 Game Modes

Currently supports:
- **Online**: Create or join sessions with friends through Unity Multiplayer Services
- **LAN**: Play on the local network by IP and port

---

## 🤝 Contributing

This is a learning project showcasing a Unity multiplayer shooter architecture. Feel free to explore the codebase to learn about:
- Unity Netcode for GameObjects (host-client)
- Unity Multiplayer Services sessions and LAN connections
- Server-authoritative shooting with client visual projectiles
- Client-side movement prediction
- Hierarchical state machines for player movement
- Object pooling and event-driven audio

---

## 🙏 Acknowledgments

- Unity Technologies for Netcode for GameObjects and Unity Gaming Services
- All the asset creators listed in the in-game credits screen
- Friends who played and tested the game

---

**Grab your water gun and splash your friends! 🔫🎨**
