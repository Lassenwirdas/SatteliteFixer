# SatteliteFixer

**P04a – Collaborative Satellite Repair**
Group project for the *Serious Games* course, winter term 2026/27, TU Darmstadt.
Reviewer: Dr.-Ing. (habil.) Stefan Göbel · Supervisor: Lisa Baule

![Project slide](image.png)

The full concept is in [Seriouse_Games_Praktikum-3.pdf](Seriouse_Games_Praktikum-3.pdf)
(project definition, component diagram, work packages, schedule).

## About

Satellites are everywhere in daily life (weather, navigation, crisis communication),
but few people know how they are built or how they work. SatteliteFixer is a
**serious game based on asymmetric co-op** that aims to close that gap.

Two players have to bring a broken satellite back into operation:

- **Operator (PC):** works in a space control centre, for example at ESA. They
  have the mission data, sensor data and a digital handbook, spot the fault and
  guide the astronaut.
- **Astronaut (VR, Meta Quest 3):** floats in space next to the satellite, finds
  the source of the fault, does the repair and reports back what they see.

Each player has different information, so they can only solve the problem by
talking to each other. Both players are **in the same room** and talk directly,
with no in-game voice chat. The **game state is synchronized in real time**
between the PC and the VR app.

From level to level the players meet different **real ESA satellites**, each with
its own look, purpose and sensors. The 3D models come from
[ESA SciFleet](https://scifleet.esa.int/). Faults occur at random.

## Target group & learning goals

- **Where it is played:** DLR School Lab Darmstadt.
- **Players:** kids and teenagers from **grade 8** who are interested in science
  and technology. The content builds on school physics, especially the introduction
  to electricity.
- **Learning goals:**
  1. Basic knowledge of real satellite programmes and the technology they use.
  2. Focused communication and cooperative problem solving when each player has
     different information.

## Architecture

```
Physical room ───────────────────────────────────────────────────────────────
  Player A – Astronaut                          Player B – Operator
  Unity VR app (client)                         Unity PC app (host)
  ├ Interface                 verbal            ├ Interface
  ├ Environment: satellite  ◄──────────►        ├ Environment: control centre,
  │  & sensor models, skybox                    │  handbook, sensor data view
  └ Gameplay: movement in VR,                   └ Gameplay: game state management,
     interaction with sensors   ◄── network ──►    scenario management
     and the satellite          (game state)                │
                                                       local data (game state)
```

There are five technical components:

| # | Component | VR app (astronaut) | PC app (operator) |
|---|-----------|--------------------|-------------------|
| 1 | Interface | HUD and hints | Sensor data, fault states, pending tasks |
| 2 | Environment | Satellite and sensor models, skybox | Control centre, digital handbook (sensors, ESA programmes) |
| 3 | Gameplay VR | Moving around the satellite, inspecting sensors, repairing | |
| 4 | Gameplay PC | | Generating random faults, checking repairs, managing the game state |
| 5 | Network | Client | Host; the game state (e.g. successful repairs) is synced in real time |

Both apps live in **one Unity project** with two scenes and shared code for the game
state (see [Code structure](#code-structure)).

## Setup

| Aspect        | Details                                                       |
|---------------|---------------------------------------------------------------|
| Engine        | Unity 6 (6000.6.6f1), URP                                     |
| XR            | OpenXR + XR Interaction Toolkit (VR Core template)            |
| VR device     | Meta Quest 3                                                  |
| Platforms     | Quest 3 (astronaut, VR client) + Windows PC (operator, host)  |
| Player count  | 2, asymmetric co-op, same room                                |
| 3D assets     | ESA SciFleet satellite models                                 |

## Repository structure

```
SatteliteFixer/                    repo root: README, CLAUDE.md, LICENSE, concept PDFs
└── SatelliteFixer/                Unity project (open this folder in Unity Hub)
    ├── Assets/
    │   ├── _Project/              our own content
    │   │   ├── Data/Satellites/   SatelliteDefinition assets (SMILE, Mars Express, HST)
    │   │   ├── Prefabs/           Session prefab (network + session, DontDestroyOnLoad)
    │   │   ├── Scenes/            Lobby, Operator, Astronaut
    │   │   └── Scripts/
    │   │       ├── Core/          shared game state model (satellites, sensors, faults)
    │   │       ├── Network/       game state sync, Netcode transport, LAN discovery
    │   │       ├── Operator/      PC app: game state, missions, mission control UI
    │   │       ├── Astronaut/     VR app: satellite spawning, repairable sensors, status
    │   │       └── Session/       role, scene flow, bootstrap, smoke test
    │   ├── Models/, Prefabs/, …   satellite and sensor models from the team
    │   └── …                      template content (VRTemplateAssets, Samples, XR, …)
    ├── Packages/
    └── ProjectSettings/
```

### Code structure

- **Core:** `SatelliteDefinition`, `SensorDefinition` and `FaultDefinition` are
  ScriptableObjects (create them via *Assets → Create → SatelliteFixer*). `GameState`
  is the plain, serializable state that both apps share.
- **Network:** gameplay code only talks to `GameStateSync`.
  - `NetcodeGameStateSync` sends the game state over Netcode for GameObjects + Unity Transport
    in the LAN (named messages, no NetworkObjects, Netcode scene management off).
  - `LanDiscovery` lets the Quest find the PC host via UDP broadcast.
  - `LocalGameStateSync` is a loopback for testing both roles in one scene in the editor.
- **Session:**
  - `Session` picks the role (PC = operator/host, Quest = astronaut/client) and starts the network.
  - `SceneFlowController` loads the right scene for each phase:
    Lobby → Loading → Mission → Debrief → Lobby.
  - `SessionBootstrap` in every scene creates the session prefab, so any scene can be played directly.
- **Operator (host):**
  - `GameStateManager` owns the state, saves it locally and publishes every change.
  - `MissionFlow` drives the phases, the mission clock (max. 15 min) and pausing when the astronaut drops.
  - `ScenarioManager` picks random faults and checks repair attempts.
  - `OperatorLobbyView`, `OperatorMissionHud`, `OperatorStatusView` and `HandbookView` are first, minimal UIs.
- **Astronaut (client):**
  - `SatelliteSpawner` spawns the model of the current satellite.
  - `RepairableSensor` sits on a sensor of the model. It reacts to faults and sends repair actions, e.g. from an XRI interactable.
  - `AstronautStatusView` shows connection and mission status in VR.
  - `IpKeypad` lets the astronaut enter the host's IP in the VR lobby if discovery fails.

### Testing host and client

- **In the editor:** open *Window → Multiplayer → Multiplayer Play Mode* and activate a virtual
  player. The main editor becomes the operator, the virtual player the astronaut. Press Play
  in the `Lobby` scene.
- **With a PC headset (Rift S, Quest Link):** give the main editor the player tag `Astronaut` and the
  virtual player the tag `Operator` (tags in the Multiplayer Play Mode / Play Mode Scenarios window),
  so the editor that owns the headset plays the astronaut.
- **Quest + PC:** both in the same network. Start the PC build first; the Quest finds it
  automatically. If discovery is blocked, a keypad opens in the VR lobby after 10 seconds
  (or via *IP manuell eingeben*); type the IP shown in the PC lobby and press *Verbinden*.
- **Automated:** see the smoke test command in `CLAUDE.md`.

### Connection troubleshooting

The **operator PC (host)** must accept incoming UDP packets; the astronaut side only connects out.

1. **Is the host running?** The operator console shows `[Network] Host started on port 7777.`, and
   `Get-NetUDPEndpoint -LocalPort 7777` (PowerShell, on the operator PC) lists an entry.
2. **Network profile "Private"** on the operator PC (Settings → Network & Internet → the connected
   network → Network profile type). On a "Public" network Windows ignores rules made for private
   networks, including the one Unity's firewall prompt creates.
3. **Firewall rule** on the operator PC (admin PowerShell), if the network has to stay public:
   `New-NetFirewallRule -DisplayName "SatelliteFixer" -Direction Inbound -Protocol UDP -LocalPort 7777,47777 -Action Allow -Profile Any`
4. **No block rule for Unity:** if Windows' prompt was closed or denied, it created block rules for
   the Unity Editor, which beat any allow rule. Check
   `Get-NetFirewallApplicationFilter -Program "*Unity.exe" | Get-NetFirewallRule` for `Action: Block`.
5. **Right IP:** use the IP shown in the PC lobby (or `ipconfig` → WLAN/Ethernet adapter), not a
   `vEthernet`/WSL address. Both devices should share the first three blocks (e.g. `192.168.178.x`).

Automatic discovery additionally needs incoming UDP 47777 on the **astronaut** side. If that machine's
firewall can't be changed (e.g. a company laptop running the astronaut in the editor), use the IP keypad.
`ping` may fail even when the game connection works; the keypad connection is what counts.

### Getting started

1. Clone the repo.
2. Install Unity **6000.6.6f1** via Unity Hub, with **Android build support**
   (Quest 3) and Windows build support.
3. In Unity Hub, choose **Add → Add project from disk** and select the `SatelliteFixer/`
   **subfolder**, not the repo root.

Unity creates `Library/`, `Temp/`, `Logs/` and `UserSettings/` on first open. They are
ignored by git.

## Team & schedule

| Work package | Lead |
|--------------|------|
| 0 Management & coordination | Max |
| 1 Interface (satellite data view, handbook) | Max |
| 2 Environment (satellite & sensor models, world graphics) | Max |
| 3 Network (host, VR connection, scenario & game state sync, error handling) | Lasse |
| 4 VR gameplay (movement, satellite & sensor interaction) | Hussain |
| 5 PC gameplay (scenario & game state management) | Joshua |
| 6 Misc (network menu, menu functions) | Lasse |

Team: Hussain El Haouli, Joshua Koch, Lasse Medla, Maximilian Müller.

Milestones (approximate, see the schedule in the concept PDF):

| Milestone | When |
|-----------|------|
| Alpha | mid/late December 2026 |
| Beta | late January 2027 |
| Final | February 2027 |
| Final presentation | early March 2027 |

## License

[MIT](LICENSE)
