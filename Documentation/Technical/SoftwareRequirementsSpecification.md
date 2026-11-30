# SOFTWARE REQUIREMENTS SPECIFICATION (SRS) & SYSTEM GAP ANALYSIS
## The Endless Hallway 🕯️
**Document Version:** 1.0.0  
**Engine & Pipeline:** Unity 6 (`6000.3.10f1`) — Universal Render Pipeline (URP 17.3.0)  
**Target Platform:** PC / Windows (Steam / Standalone)  
**Date:** November 30, 2026  
**Document Classification:** Technical Architecture & Game Production Reference  

---

## TABLE OF CONTENTS
1. [Executive Summary & Purpose](#1-executive-summary--purpose)
2. [Game Vision & High-Level Architecture](#2-game-vision--high-level-architecture)
3. [Current Implementation Status (As-Is State)](#3-current-implementation-status-as-is-state)
4. [Functional Requirements & Gap Analysis (System by System)](#4-functional-requirements--gap-analysis)
   - [4.1 Player Character, Rig & Locomotion](#41-player-character-rig--locomotion)
   - [4.2 The Loop Engine & Anomaly Detection System](#42-the-loop-engine--anomaly-detection-system)
   - [4.3 Entity & AI System (The Observer / Elias Voss)](#43-entity--ai-system-the-observer--elias-voss)
   - [4.4 Interaction, Puzzles & Inspection System](#44-interaction-puzzles--inspection-system)
   - [4.5 Audio Architecture & Sound Design](#45-audio-architecture--sound-design)
   - [4.6 Environment, Level Design & Lighting](#46-environment-level-design--lighting)
   - [4.7 User Interface, Menus & Feedback](#47-user-interface-menus--feedback)
   - [4.8 Save, Persistence & Game State](#48-save-persistence--game-state)
5. [Non-Functional Requirements (NFR)](#5-non-functional-requirements-nfr)
6. [Master Gap Matrix — The "Exact Things Missing" Checklist](#6-master-gap-matrix--the-exact-things-missing-checklist)
7. [Prioritized Production Roadmap](#7-prioritized-production-roadmap)

---

## 1. EXECUTIVE SUMMARY & PURPOSE

### 1.1 Purpose of this Document
The purpose of this Software Requirements Specification (SRS) is to provide an exhaustive, clear, and actionable audit of **The Endless Hallway**. It establishes:
1. **What is currently implemented and functional** within the project codebase and assets.
2. **What is currently a prototype placeholder or broken**.
3. **The exact missing features, mechanics, assets, and technical plumbing** required to transform this prototype into a finished, commercially viable psychological horror title.

### 1.2 Target Audience
* **Game Director & Lead Designer:** For validating game loop pacing, player psychology, and narrative beats.
* **Technical Director & Lead Programmer:** For tracking gameplay architecture, input plumbing, AI behavior, and optimization.
* **Technical Artist & Audio Designer:** For diagnosing model imports, shaders, lighting budgets, and foley requirements.

---

## 2. GAME VISION & HIGH-LEVEL ARCHITECTURE

### 2.1 Narrative & Concept
* **Title:** *The Endless Hallway*
* **Core Setting:** Marrow Point Residences — an eerie, vintage Soviet/Eastern European brutalist apartment hotel frozen in time.
* **Protagonist:** Aiden, trapped in a recurring liminal anomaly, forced to confront the tragic fire of October 14th tied to Room 214.
* **Antagonist:** The Observer (Elias Voss) — a shadowy, stalking entity manifesting across loops.
* **Inspirations:** *The Exit 8* (anomaly detection & directional choice), *P.T.* (psychological looping corridor & atmospheric dread), *Iron Lung* (claustrophobic tension).

```mermaid
graph TD
    A[Start: USSR Elevator Spawn] --> B[Corridor Exploration: Z=0 to 24]
    B --> C{Player Decision Point}
    C -->|Anomaly Present -> Turn Back| D[Elevator: Correct Choice -> Advance Loop]
    C -->|Anomaly Present -> Proceed Forward| E[Attic / Far End: Wrong Choice -> Reset Loop to 0]
    C -->|No Anomaly -> Proceed Forward| F[Attic / Far End: Correct Choice -> Advance Loop]
    C -->|No Anomaly -> Turn Back| G[Elevator: Wrong Choice -> Reset Loop to 0]
    D --> H{Loop Progression}
    F --> H
    H -->|Loops 1 - 6| B
    H -->|Loop 7: Climax| I{Final Choice}
    I -->|Enter Room 214: Face Truth| J[Acceptance Ending: Fade to White]
    I -->|Flee to Elevator: Deny Truth| K[Erosion Ending: Fade to Black / Infinite Loop]
```

---

## 3. CURRENT IMPLEMENTATION STATUS (AS-IS STATE)

The project currently contains an extensive suite of foundational systems built by procedural editor utilities (`MasterBuildUtility.cs`, `AtticRoomBuilder.cs`, `HotelExpansionBuilder.cs`). However, **significant discrepancies exist between the intended game mechanics and the actual runtime code**:

| Pillar | Current Implemented State | Readiness Score |
| :--- | :--- | :---: |
| **Player Locomotion** | Functional CharacterController with WASD, crouch, sprint, and mouse look. | **65%** |
| **Character Visual Rig** | Full-body model (`Man_Mesh.FBX`) with multiple clipping sub-meshes, no proper first-person arm animations, head meshes blocking downward view. | **25%** |
| **Anomaly Loop Engine** | ScriptableObject loop data (Loops 0–7) applied sequentially upon elevator ride; **lacks player choice / detection rules**. | **35%** |
| **Entity / AI (The Observer)** | Linear raycast gaze-detection, disappearance coroutine, and straight-line aggressive charge; **no NavMesh or complex behaviors**. | **40%** |
| **Interaction System** | Raycast prompt (`[E] Inspect`), 2D paper clue examine modal, basic door swing. | **60%** |
| **Audio Architecture** | Procedurally synthesized sine/square/noise waveforms for all 17 sound effects; **zero authentic recorded foley**. | **20%** |
| **Level Geometry** | Corridor, USSR elevator entrance, and grand cathedral attic built; **hotel rooms 210, 212, 216 are locked facades**. | **60%** |
| **UI & Menus** | Retro Canvas UI with Main Menu, Pause, Settings, Subtitles, and Game Over. | **75%** |
| **Save & Persistence** | Simple `PlayerPrefs` integer loop save; **no save slots, no json data, no cloud save**. | **30%** |

---

## 4. FUNCTIONAL REQUIREMENTS & GAP ANALYSIS

### 4.1 Player Character, Rig & Locomotion

#### Functional Requirements:
* **FR-1.1:** First-person locomotion must support responsive Walking (3.0 m/s), Sprinting (5.5 m/s), and Crouching (1.8 m/s) with zero input delay.
* **FR-1.2:** The camera must be locked to realistic human eye-height (1.60 m to 1.65 m above the floor).
* **FR-1.3:** Looking downward (pitching camera -40° to -80°) must show the player's chest, legs, and feet naturally without any floating geometry, clipping collars, or severed neck holes.
* **FR-1.4:** First-person hands/arms must be visible in the camera view during locomotion, sprinting, door opening, and object inspection.
* **FR-1.5:** Dynamic head bobbing, camera sway, and surface-specific footsteps (carpet, floorboards, concrete, metal, wooden stairs) must provide visceral ground feedback.

#### ❌ Gap Analysis — What is Missing / Broken:
1. **Broken Body Rig:** The active model (`Adventure_Character`) has 17 overlapping sub-meshes enabled simultaneously (`Man_Body_Mesh`, `Man_Body_For_Jacket_Mesh`, `Man_Half_ Body_Mesh`, etc.). When the player looks down, the character's own head, jaw, eyes, and balaclava float right into the camera lens because `Main Camera` culls nothing (`cullingMask = -1`).
2. **Invisible Arms:** The walk cycle is a standard third-person animation where arms hang at hip level ($Y = -0.3\text{m}$), leaving the first-person camera view completely empty.
3. **Animation Input Latency:** In `PlayerController.cs`, `smoothedSpeed`, `smoothedTurn`, and `smoothedMoveX/Z` are dampened with slow `Mathf.MoveTowards(..., 10f)` interpolation, causing sluggish start/stop responses.
4. **Footstep Audio Uniformity:** A single procedural synth blip (`sfx_footstep.wav`, 13 KB) plays on all surfaces. There is no surface detection via PhysicMaterial or Raycast.
5. **No Stamina System:** Sprinting is currently unlimited, diminishing the survival horror tension during entity chases.

---

### 4.2 The Loop Engine & Anomaly Detection System

#### Functional Requirements:
* **FR-2.1 (The Core Deduction Rule):** The player enters the hallway from the elevator on each loop.
  * **Rule A:** If an anomaly is observed, the player **must turn around and return to the elevator**.
  * **Rule B:** If NO anomaly is observed (the corridor is normal), the player **must proceed forward through the far exit / staircase**.
* **FR-2.2:** Correctly following the rule increments progress ($N \rightarrow N+1$). Making an incorrect decision immediately resets progress back to Loop 0 (or inflicts an Observer attack).
* **FR-2.3:** The anomaly pool must contain at least **30 to 50 distinct, randomized anomalies** spanning environmental, visual, acoustic, architectural, and supernatural categories.
* **FR-2.4:** Loop 8 represents the escape exit; Loop 7 presents the climax choice between Facing Truth (Room 214) and Denial (Elevator).

#### ❌ Gap Analysis — What is Missing / Broken:
1. **NO Active Anomaly Choice Mechanic:** In the current game, the elevator simply contains a trigger that calls `LoopManager.Instance.AdvanceLoop()` blindly. There is **no logic checking whether the player followed Rule A or Rule B**! A player can walk with their eyes closed, enter the elevator, press E, and complete the game without ever identifying an anomaly.
2. **Strictly Linear Hardcoded Loops:** There are only 8 hardcoded `LoopConfigSO` assets. There is no randomized anomaly spawning system. Once played once, the game has zero replay value.
3. **Limited Anomaly Pool:** Only 8 anomalies are authored in `Assets/_Project/ScriptableObjects/Anomalies/` (e.g. tilted painting, flickering light, door ajar). Missing categories:
   * *Architectural:* Lengthened corridor, missing doors, inverted staircase, duplicate elevator doors.
   * *NPC / Entity:* Doppelganger standing at end of hallway, shadowy faces in glass, mannequins turning heads.
   * *Acoustic:* Backward footsteps echoing behind player, weeping behind Room 210, wrong elevator bell pitch.
   * *Textual / Environmental:* Altered room numbers (e.g., Room 404, Room 666), inverted signs, bleeding walls.
4. **No Visual / Audio Loop Outcome Indicator:** No subtle feedback indicating whether the player made the correct or incorrect choice upon entering a new loop.

---

### 4.3 Entity & AI System (The Observer / Elias Voss)

#### Functional Requirements:
* **FR-3.1:** The Observer must function as an intelligent stalking entity governed by an autonomous state machine:
  * `Lurking`: Standing at corridor threshold or door frame; disappears when directly observed for $>0.5\text{s}$.
  * `Stalking`: Silently following the player from behind, maintaining distance when looked at, creeping closer when player turns away.
  * `Aggressive (Hunt)`: Spawns during late loops or rule violations; chases player along navigable geometry.
* **FR-3.2:** Navigation must use Unity NavMesh with dynamic obstacle avoidance (doors, furniture).
* **FR-3.3:** When caught, the game must trigger a bespoke attack sequence: physical grab animation, camera lock, dynamic audio stinger, stress maxout, and game-over/reset screen.

#### ❌ Gap Analysis — What is Missing / Broken:
1. **No NavMesh Pathfinding:** In `ObserverController.cs`, aggressive movement is implemented via `Vector3.MoveTowards(transform.position, lookTarget, step)`. The entity slides in a direct geometric line, phasing through walls, closed doors, and stairs!
2. **Missing Character Model & Rig:** The Observer is represented by an untextured, shadowy capsule/primitive silhouette. There is no high-fidelity humanoid model, no stalking locomotion animations, and no grab/attack animations.
3. **Vanish Logic Flaw:** The gaze check uses a basic `Vector3.Angle` from the camera without full frustum visibility checks, causing premature vanishing when the player's view barely grazes the collider.
4. **No Auditory Clues for Proximity:** Proximity whispers use a synthetic generated WAV without 3D HRTF curve falloff.

---

### 4.4 Interaction, Puzzles & Inspection System

#### Functional Requirements:
* **FR-4.1:** Interactive crosshair HUD that changes state when hovering over interactable objects (`[E] Inspect`, `[E] Open`, `[E] Call`).
* **FR-4.2:** 3D Inspection Mode allowing players to pick up, rotate, zoom, and inspect physical objects (keys, lighters, cassette tapes, hotel ledgers) in full 3D space with depth-of-field blur.
* **FR-4.3:** Physical door mechanics supporting both binary animation (open/close) and smooth mouse-drag pushing/peeking.
* **FR-4.4:** Inventory System supporting key item collection (Room 214 Key, Fuse, Flashlight).
* **FR-4.5:** Interactive Puzzles in Room 214 and the Attic (rotary phone dialing, fuse box restoration, clock alignment).

#### ❌ Gap Analysis — What is Missing / Broken:
1. **No 3D Item Inspection:** The current `ExamineUI.cs` only displays 2D flat sprites (`T_Clue_IncidentReport1.png`). There is no 3D item examination rig.
2. **No Inventory / Key System:** There is no inventory data structure, HUD item bar, or key usage logic. Keys cannot be collected or used to unlock doors.
3. **No Flashlight / Light Mechanic:** The player has no handheld light source. During `VolumeProfile_NearDark` or light outage loops, the player is left in pitch blackness with no gameplay mechanism to see.
4. **Static Doors:** Doors only support an automatic lerp coroutine on interaction. There is no analog door opening/peeking mechanic.

---

### 4.5 Audio Architecture & Sound Design

#### Functional Requirements:
* **FR-5.1:** Professional audio mastering using Unity AudioMixer with dedicated sub-busses: `Master`, `SFX`, `Ambience`, `Foley`, `Dialogue`, and `Music`.
* **FR-5.2:** Realistic recorded Foley: multi-surface footsteps (heel-toe variations for walk/sprint/crouch), door latches, creaking floorboards, cloth rustle.
* **FR-5.3:** Dynamic Audio DSP Filters: low-pass muffling when stress/panic exceeds 80%, directional reverb zones differentiating the narrow carpeted hallway from the cavernous 8.8m cathedral attic.
* **FR-5.4:** Ambient soundtrack composed of eerie evolving drone layers, subtle tonal dissonance, and sudden musical stingers.

#### ❌ Gap Analysis — What is Missing / Broken:
1. **100% Placeholder Synthetic SFX:** All 17 audio files in `Assets/_Project/Audio/` were mathematically generated in C# by `MasterBuildUtility.cs`. The footsteps sound like electronic beeps, the phone ring sounds like a Commodore 64 dial tone, and the breathing is filtered white noise.
2. **No AudioMixer Asset:** The project does not contain a single `.mixer` asset. All sounds play directly to AudioListener with zero bus control, ducking, or DSP effects.
3. **No Audio Reverb Zones:** Hallway and Attic sound acoustically identical.
4. **No Surface Material Audio Detection:** Running on wood stairs sounds identical to walking on hallway carpet.

---

### 4.6 Environment, Level Design & Lighting

#### Functional Requirements:
* **FR-6.1:** Fully realized Soviet-era hotel corridor: realistic wall decay, peeling wallpaper, vintage carpet runners, fire alarms, electrical conduits, radiator pipes.
* **FR-6.2:** Fully furnished hotel room interiors for Room 210, Room 212, Room 214, and Room 216.
* **FR-6.3:** URP lighting budget maintaining $< 6$ shadow-casting punctual lights visible simultaneously to prevent URP shadow atlas resolution downsampling.
* **FR-6.4:** Baked Mixed Lighting with lightmap resolution calibrated for high visual fidelity on static architecture.
* **FR-6.5:** Attic Room dressed with physical clutter: vintage steamer trunks, dust motes, creaking floorboard triggers, spiderwebs, charred chimney debris.

#### ❌ Gap Analysis — What is Missing / Broken:
1. **Locked / Empty Facade Rooms:** Rooms 210, 212, and 216 have doors in the corridor, but opening them reveals empty void or blank walls. Only Room 214 has a furnished interior.
2. **Shadow Atlas Overload Warning:** Active scene exceeds URP's punctual light shadow limit: `Reduced additional punctual light shadows resolution by 2 to make 6 shadow maps fit in 2048x2048 atlas`. Accent lights need shadow casting disabled or shadow atlas increased to $4096 \times 4096$.
3. **Attic Interactivity:** The Attic room is visually impressive (cathedral roof, stone fireplace) but has zero interactive gameplay elements. The fireplace cannot be interacted with, crates cannot be opened, and the desk has no readable notes.
4. **Missing Occlusion Culling:** Occlusion culling is not baked for `Main.unity`, resulting in off-screen room geometry being processed by the GPU.

---

### 4.7 User Interface, Menus & Feedback

#### Functional Requirements:
* **FR-7.1:** Main Menu with options for New Game, Continue, Chapter/Loop Select, Settings, and Quit.
* **FR-7.2:** Comprehensive Settings Menu: Display (Resolution, VSync, Fullscreen), Graphics (Quality Presets, Shadow Quality, Motion Blur), Audio (Master, Music, SFX, Ambience sliders), Gameplay (Invert Y, Mouse Sensitivity, Head Bob toggle, Photosensitivity Mode).
* **FR-7.3:** Accessibility Suite: Configurable subtitles (speaker names, background plate, font size), camera shake scaling, motion sickness crosshair.
* **FR-7.4:** First-Boot Gamma / Brightness Calibration Screen (standard horror "adjust until the logo on the left is barely visible").

#### ❌ Gap Analysis — What is Missing / Broken:
1. **No Input Rebinding UI:** Key bindings are hardcoded in `PlayerController.cs`. Players cannot rebind movement or interaction keys.
2. **No First-Boot Gamma Calibration:** The game launches directly into the dark environment without allowing players to calibrate display black levels.
3. **No Gamepad Menu Navigation:** Menus require mouse clicks; controller D-pad / thumbstick UI navigation is incomplete.
4. **Hardcoded English Strings:** UI lacks a localization table or key-value dictionary for future translations.

---

### 4.8 Save, Persistence & Game State

#### Functional Requirements:
* **FR-8.1:** Robust save system storing: current loop index, discovered clue IDs, active anomalies witnessed, game time, and settings.
* **FR-8.2:** Persistence stored in encrypted local JSON file with automated backup/restore in case of unexpected crash or power loss.
* **FR-8.3:** Multiple save profiles / slots (Slot 1, Slot 2, Slot 3).

#### ❌ Gap Analysis — What is Missing / Broken:
1. **PlayerPrefs Fragility:** Currently uses plain `PlayerPrefs.SetInt("EndlessHallway_SavedLoop", ...)`. PlayerPrefs can be easily wiped, corrupted, or edited in Windows Registry.
2. **No Multiple Save Slots:** Starting a "New Game" immediately overwrites the existing progress.
3. **No Clue Ledger / Journal UI:** Although `SaveManager` records clue IDs, there is no in-game journal or notebook where the player can review previously examined clues.

---

## 5. NON-FUNCTIONAL REQUIREMENTS (NFR)

| ID | Requirement Category | Target Specification | Current Status / Gap |
| :--- | :--- | :--- | :--- |
| **NFR-1** | **Target Framerate** | Solid 60 FPS @ 1080p on GTX 1660 / RX 580; 120 FPS on RTX 3060+. | Unbenchmarked; unbaked lighting causes dynamic shadow spikes. |
| **NFR-2** | **Draw Call Budget** | $< 500$ draw calls in corridor; $< 800$ draw calls in attic. | Currently $\approx 350$, within budget, but lacks occlusion culling. |
| **NFR-3** | **Disk Footprint** | Complete installed build $< 2.5\text{ GB}$. | Repository currently holds 780 MB of uncompressed `.tga` files in `Assets/Characters/`. Must convert to `.png` / BC7. |
| **NFR-4** | **Compilation & Architecture** | Modular Assembly Definitions (`.asmdef`) for Core, Player, Anomaly, UI, Editor. | **Missing**: All code resides in default `Assembly-CSharp.dll`, resulting in slow domain reloads. |
| **NFR-5** | **Engine Stability** | Zero console errors or unhandled exceptions on game launch and state switches. | Roslyn DLL import warning in editor; otherwise clean. |

---

## 6. MASTER GAP MATRIX — THE "EXACT THINGS MISSING" CHECKLIST

This checklist provides the exact backlog of missing features, categorized by urgency and subsystem:

### Legend:
* **[P0 - Critical Blocker]:** Core game loop or player visuals are broken; must be resolved before playtesting.
* **[P1 - High Priority]:** Core gameplay mechanic or essential horror feature missing.
* **[P2 - Medium Priority]:** Content expansion, polish, and UX enhancement.
* **[P3 - Low Priority]:** Non-essential polish, achievements, and post-launch features.

---

### 🔴 Phase 1: Player Character & Camera (P0)

| Item Code | Subsystem | Description of Missing Feature / Defect | Priority | Estimated Effort |
| :--- | :--- | :--- | :---: | :---: |
| **GAP-PL-01** | Player Rig | Replace `Adventure_Character` with clean single-mesh humanoid survivor (Mixamo/CC0). | **P0** | 4 hours |
| **GAP-PL-02** | Camera Culling | Create `"PlayerHead"` layer, assign head/neck to it, cull from `Main Camera` with `ShadowsOnly`. | **P0** | 1 hour |
| **GAP-PL-03** | Locomotion Anim | Import and configure Humanoid `Idle`, `Walk`, `Run` FBX clips (In-Place, Loop Time, Root Transform Baked). | **P0** | 3 hours |
| **GAP-PL-04** | Animator Controller | Build `PlayerAnimator.controller` with `Speed` (float) and `IsRunning` (bool) transitions (0.15s duration). | **P0** | 2 hours |
| **GAP-PL-05** | Viewport Offset | Set `CameraPivot` local Y to $0.70\text{m}$ (1.6m eye height) and offset character body backward $-0.12\text{m}$ on Z. | **P0** | 1 hour |
| **GAP-PL-06** | Input Latency | Strip artificial `Mathf.MoveTowards` smoothing from `PlayerController.UpdateAnimations()` for instant response. | **P0** | 1 hour |

---

### 🟠 Phase 2: Anomaly Deduction Loop Engine (P0 / P1)

| Item Code | Subsystem | Description of Missing Feature / Defect | Priority | Estimated Effort |
| :--- | :--- | :--- | :---: | :---: |
| **GAP-LP-01** | Core Game Rule | Implement **The Exit 8 Decision Rule**: Returning to elevator when anomaly exists advances loop; continuing forward when no anomaly exists advances loop; incorrect choice resets loop to 0. | **P0** | 6 hours |
| **GAP-LP-02** | Anomaly Spawner | Implement procedural randomized anomaly selector drawing from a pool of tagged anomaly configurations. | **P1** | 6 hours |
| **GAP-LP-03** | Anomaly Content Pool | Author 25+ new ScriptableObject anomalies (flickering hallway signs, missing doors, blood under door 210, paintings watching player, inverted stairs). | **P1** | 12 hours |
| **GAP-LP-04** | Loop Feedback | Add subtle visual/audio feedback when loop resets (distant metallic chime or discordant note). | **P2** | 2 hours |

---

### 🟡 Phase 3: AI Entity System — The Observer (P1)

| Item Code | Subsystem | Description of Missing Feature / Defect | Priority | Estimated Effort |
| :--- | :--- | :--- | :---: | :---: |
| **GAP-AI-01** | NavMesh | Bake NavMesh for corridor and rooms; replace direct `Vector3.MoveTowards` with `NavMeshAgent`. | **P1** | 4 hours |
| **GAP-AI-02** | 3D Entity Model | Replace placeholder capsule with high-quality shadowy humanoid model with twitching animations. | **P1** | 6 hours |
| **GAP-AI-03** | Attack Sequence | Build dedicated jump scare sequence: physical lunge, camera grab, and violent audio stinger. | **P1** | 5 hours |
| **GAP-AI-04** | Dynamic Behaviors | Add door-peeking behavior (peeking from Room 212 ajar door) and stalking behind player. | **P2** | 8 hours |

---

### 🟢 Phase 4: Audio & Sound Design (P1 / P2)

| Item Code | Subsystem | Description of Missing Feature / Defect | Priority | Estimated Effort |
| :--- | :--- | :--- | :---: | :---: |
| **GAP-AU-01** | AudioMixer Asset | Create master `AudioMixer.mixer` with Master, Ambience, SFX, Foley, and UI busses with ducking. | **P1** | 3 hours |
| **GAP-AU-02** | Foley Replacement | Replace all 17 procedural synth WAV files with high-quality recorded studio Foley. | **P1** | 6 hours |
| **GAP-AU-03** | Multi-Surface Steps | Implement surface raycast footstep system detecting Carpet, Wood, Concrete, and Metal. | **P1** | 4 hours |
| **GAP-AU-04** | Panic Low-Pass Filter | Hook `PlayerStressSystem` into AudioMixer snapshot to dynamically muffle high frequencies during high panic. | **P2** | 3 hours |

---

### 🔵 Phase 5: Interaction, Items & Level Dressing (P2)

| Item Code | Subsystem | Description of Missing Feature / Defect | Priority | Estimated Effort |
| :--- | :--- | :--- | :---: | :---: |
| **GAP-IN-01** | Flashlight Mechanic | Implement toggleable vintage flashlight (`[F]`) with authentic beam flicker and battery pickup. | **P1** | 5 hours |
| **GAP-IN-02** | 3D Item Inspect | Build 3D inspection viewport allowing 360° rotation and zoom for physical keys and clues. | **P2** | 8 hours |
| **GAP-IN-03** | Room Interiors | Furnish interiors of Room 210 (guest room) and Room 216 (storage room) with PBR assets. | **P2** | 14 hours |
| **GAP-IN-04** | Attic Interactions | Add interactive elements to the Attic (openable shipping crate with clue, lighting the fireplace). | **P2** | 6 hours |

---

### 🟣 Phase 6: Menus, Persistence & Optimization (P2 / P3)

| Item Code | Subsystem | Description of Missing Feature / Defect | Priority | Estimated Effort |
| :--- | :--- | :--- | :---: | :---: |
| **GAP-UI-01** | Key Rebinding UI | Build input rebinding panel in Settings for keyboard and gamepad. | **P2** | 6 hours |
| **GAP-UI-02** | Gamma Calibration | Create first-boot brightness calibration screen with visual reference logo. | **P2** | 2 hours |
| **GAP-SV-01** | JSON Save System | Replace `PlayerPrefs` with encrypted local JSON save file supporting 3 save slots. | **P2** | 4 hours |
| **GAP-OP-01** | Shadow Atlas Tuning | Disable shadow casting on interior accent lights to eliminate URP atlas clamping warning. | **P1** | 1 hour |
| **GAP-OP-02** | Texture Compression | Convert 16 uncompressed `.tga` textures (780 MB) to BC7 `.png` to reduce repository size. | **P2** | 2 hours |
| **GAP-OP-03** | Assembly Definitions | Create `.asmdef` files for Core, Player, Anomaly, Interaction, UI, and Editor modules. | **P2** | 3 hours |

---

## 7. PRIORITIZED PRODUCTION ROADMAP

```mermaid
flowchart TD
    subgraph Sprint 1: Critical Character & Camera
        A1[GAP-PL-01: Replace Humanoid Model] --> A2[GAP-PL-02: Setup PlayerHead Layer & Culling]
        A2 --> A3[GAP-PL-03: Setup Idle/Walk/Run Anim Clips]
        A3 --> A4[GAP-PL-04: Connect PlayerAnimator.controller]
        A4 --> A5[GAP-PL-06: Remove Locomotion Input Smoothing]
    end

    subgraph Sprint 2: Core Deduction Loop Engine
        B1[GAP-LP-01: Implement Exit 8 Decision Rule] --> B2[GAP-LP-02: Procedural Anomaly Selector]
        B2 --> B3[GAP-LP-03: Author 25+ Anomaly ScriptableObjects]
        B3 --> B4[GAP-IN-01: Add Flashlight System]
    end

    subgraph Sprint 3: Audio & AI Overhaul
        C1[GAP-AU-01: Create AudioMixer Hierarchy] --> C2[GAP-AU-02: Replace Synthetic SFX with Studio Foley]
        C2 --> C3[GAP-AU-03: Multi-surface Footstep System]
        C3 --> C4[GAP-AI-01: NavMesh AI Pathfinding for Observer]
        C4 --> C5[GAP-AI-03: Observer Jump Scare Attack Sequence]
    end

    subgraph Sprint 4: Content & Release Polish
        D1[GAP-IN-02: 3D Item Inspection Rig] --> D2[GAP-IN-03: Furnish Room 210 & 216]
        D2 --> D3[GAP-SV-01: JSON 3-Slot Save System]
        D3 --> D4[GAP-UI-01: Key Rebinding & Gamma Screen]
        D4 --> D5[GAP-OP-01: Shadow Atlas & Texture Optimization]
    end

    Sprint 1 --> Sprint 2
    Sprint 2 --> Sprint 3
    Sprint 3 --> Sprint 4
```

---

## 8. CONCLUSION & NEXT STEPS
By systematically executing this roadmap:
1. **Immediate Focus (Sprint 1):** Resolve the character model, first-person camera culling, and responsive animations.
2. **Core Gameplay (Sprint 2):** Introduce the active deduction rule and randomized anomaly engine so the game can be actively played and tested.
3. **Atmospheric Polish (Sprint 3 & 4):** Elevate the game with authentic Foley, intelligent AI navigation, interactive room interiors, and rock-solid performance.
