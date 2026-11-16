# Project Architecture & System Design
**Project:** The Endless Hallway  
**Engine:** Unity 6 | Universal Render Pipeline (URP 17.3.0)  

---

## 1. Architectural Philosophy
The Endless Hallway is structured around a modular, data-driven architecture. Game systems communicate through event dispatching, explicit service managers, and serializable ScriptableObject definitions, avoiding tight couplings or circular dependencies.

```mermaid
flowchart TD
    GM[GameManager] --> LM[LoopManager]
    GM --> AM[AnomalyManager]
    GM --> PM[PauseManager]
    GM --> SM[SaveManager]
    GM --> UIM[UIManager]
    
    LM -->|Dispatches Loop Stage| AM
    AM -->|Evaluates SO Configs| LoopConfigSO[LoopConfigSO]
    AM -->|Applies Variations| AnomalyTarget[Anomaly Targets in Scene]
    
    Player[PlayerController & StressSystem] -->|Interaction Raycast| IM[InteractionManager]
    IM -->|Trigger / Examine| IInteractable[IInteractable / Examinable]
    
    AM -.->|Spawns / Drives| Observer[ObserverController AI]
    Player -.->|Line of Sight / Proximity| Observer
    Observer -->|Alters Stress / PostFX| DynamicLensDistortion[DynamicLensDistortion]
```

---

## 2. Core Subsystems

### 2.1 Game Lifecycle & Loop Control (`EndlessHallway.Core`)
- **`GameManager`:** Orchestrates game states (MainMenu, Playing, Paused, GameOver, LoopResetting). Serves as the high-level coordinator.
- **`LoopManager`:** Controls progression through the corridor iterations (Loop 0 through Loop 7). Tracks anomaly detection success and triggers corridor resets via `WorldStateResetter`.
- **`SaveManager` & `SettingsManager`:** Handles persistent player settings (volume, sensitivity, quality tier) and progression checkpointing with JSON serialization.
- **`WorldStateResetter`:** Cleans up active anomalies, teleports the player back to corridor spawn with seamless camera fading, and resets interactive objects (doors, lights, drawers).

### 2.2 Anomaly & Variation System (`EndlessHallway.Anomaly`)
- **`AnomalyDefinitionSO`:** ScriptableObject defining an anomaly's type (Geometry, Lighting, Painting, Audio, Entity), spawn probability, trigger conditions, and target references.
- **`LoopConfigSO`:** Defines the guaranteed and random anomaly pool for each loop iteration.
- **`AnomalyManager`:** Reads the active loop config, activates selected anomaly targets in the environment, and verifies whether the player correctly turns around or proceeds.
- **`AnomalyTarget`:** Component attached to environment GameObjects (e.g., paintings, doors, lights) that executes visual or mechanical shifts when triggered.

### 2.3 Player & Interaction (`EndlessHallway.Player` & `EndlessHallway.Interaction`)
- **`PlayerController`:** CharacterController-based first-person movement featuring realistic footstep cadence, headbob, and crouch state.
- **`PlayerStressSystem`:** Accumulates psychological stress based on darkness, Observer proximity, and anomalous occurrences. Drives dynamic lens distortion and audio whisper intensity.
- **`InteractionManager`:** Raycasts forward to detect objects implementing `IInteractable`, presenting contextual HUD prompts and driving inspection overlays.

### 2.4 Entity & AI (`EndlessHallway.Entity`)
- **`ObserverController`:** Anomaly entity that appears down corridors, behind doorframes, or in mirrors. Incorporates sight-detection (disappears when the player blinks or turns their back) and stalking behavior.

### 2.5 Audio Architecture (`EndlessHallway.Audio`)
- **`AudioManager`:** Manages ambient loop cross-fading, dynamic heartbeat acceleration, audio mixers, and one-shot sound effects via `OneShotPool`.
- **`ProximityWhispers`:** Spatially modulates binaural audio cues as the player nears anomalous triggers or utility rooms.

### 2.6 User Interface (`EndlessHallway.UI`)
- **`UIManager`:** Central UI controller managing the stack of HUD overlays, retro CRT scanline effects, pause menu, inspection screens, and subtitle popups.

---

## 3. Editor Tooling & Pipeline Utilities (`EndlessHallway.Editor`)
The project features a dedicated suite of procedural editor tools:
- **`MasterBuildUtility`:** Master setup utility configuring scene geometry, volume profiles, audio clips, and anomaly SO bindings.
- **`SceneSetupUtility`:** Scene hierarchy builder ensuring collider bounds, lighting tags, and asset references are properly wired.
- **`ElevatorMaterialFixer`:** Configures Soviet elevator PBR materials with URP Lit shaders.
- **`CharacterAnimationSetupUtility`:** Configures humanoid animation clips and blend trees.
- **`LightingAuditor` & `EnvironmentAuditor`:** Automated validation tools analyzing shadow atlas budgets, light bleed, collision thresholds, and reporting findings to `Reports/`.
- **`LookCaptureAndCompare`:** Multi-camera visual verification tool capturing standardized shots and evaluating color metrics against target look standards.
