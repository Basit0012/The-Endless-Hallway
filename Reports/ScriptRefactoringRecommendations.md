# Script Refactoring & Technical Debt Recommendations
**Project:** The Endless Hallway  
**Role:** Senior Unity Technical Director & Game Architect  

---

## 1. Overview
During the project audit and restructuring of **The Endless Hallway**, the C# gameplay scripts were preserved in their entirety to maintain 100% functional integrity. However, several architectural areas were identified for post-restructuring optimization and technical debt reduction.

---

## 2. Priority Findings & Recommendations

### Priority 1: Introduce Assembly Definitions (`.asmdef`)
- **Current Issue:** All scripts compile into the monolithic `Assembly-CSharp.dll` and `Assembly-CSharp-Editor.dll`. Any single-line change triggers a full recompile of all 55+ scripts.
- **Recommendation:** Implement modular assembly definitions:
  - `EndlessHallway.Core.asmdef`: Core game lifecycle and managers.
  - `EndlessHallway.Player.asmdef`: Movement, stress, and camera controller (references `Core`, `InputSystem`).
  - `EndlessHallway.Anomaly.asmdef`: ScriptableObjects and anomaly targets (references `Core`).
  - `EndlessHallway.Interaction.asmdef`: Doors, elevators, examine triggers.
  - `EndlessHallway.UI.asmdef`: HUD and menus (references `TextMeshPro`, `Core`).
  - `EndlessHallway.Audio.asmdef`: AudioManager and spatial pool.
  - `EndlessHallway.Editor.asmdef`: Editor-only assembly with explicit platform constraint `[Editor]`.

---

### Priority 2: Centralize Asset Paths in a Configuration Class
- **Current Issue:** Multiple editor scripts (`MasterBuildUtility.cs`, `ElevatorMaterialFixer.cs`, `SceneSetupUtility.cs`, `CharacterAnimationSetupUtility.cs`) contain hardcoded path strings such as `"Assets/_Project/Materials/..."`.
- **Recommendation:** Create a single static constants class:
  ```csharp
  namespace EndlessHallway.Core
  {
      public static class AssetPaths
      {
          public const string ProjectRoot = "Assets/_Project";
          public const string Scenes = ProjectRoot + "/Scenes";
          public const string Materials = ProjectRoot + "/Materials";
          public const string Audio = ProjectRoot + "/Audio";
          public const string ScriptableObjects = ProjectRoot + "/ScriptableObjects";
          public const string ElevatorModel = "Assets/Models/Elevator/old_ussr_elevator_entrance.glb";
          public const string CharacterPrefab = "Assets/Characters/Adventure_Character/Prefabs/Man_03.prefab";
      }
  }
  ```

---

### Priority 3: Decompose `MasterBuildUtility.cs` Monolith
- **Current Issue:** `MasterBuildUtility.cs` spans 2,750+ lines, performing procedural audio synthesis, 9-slice sprite texture generation, painting mutation setup, light budget auditing, volume profile generation, and scene reconstruction.
- **Recommendation:** Split into domain-specific builders under `Assets/_Project/Scripts/Editor/Builders/`:
  - `MasterAudioBuilder.cs`: Synthesizes extended audio clips and procedural sound waves.
  - `MasterPaintingBuilder.cs`: Authors painting textures and anomaly stages.
  - `MasterVolumeBuilder.cs`: Builds and assigns URP Volume profiles.
  - `MasterUIBuilder.cs`: Constructs canvas hierarchies and button states.

---

### Priority 4: Event-Driven UI Decoupling
- **Current Issue:** UI components directly query singletons (`GameManager.Instance`, `PauseManager.Instance`, `PlayerStressSystem.Instance`).
- **Recommendation:** Introduce C# event actions or UnityEvents:
  - `GameManager.OnGameStateChanged += HandleGameStateChanged;`
  - `PlayerStressSystem.OnStressLevelUpdated += UpdateVignetteAndDistortion;`
  - This eliminates null-reference risks when testing UI prefabs in isolated scenes.

---

### Priority 5: Texture Compression & Format Migration
- **Current Issue:** `Assets/Characters/Adventure_Character/Textures/` contains 16 raw uncompressed TGA files totaling ~780 MB.
- **Recommendation:** Re-encode source TGAs into PNG or compressed textures with BC7 (Desktop) and ASTC (Mobile) compression settings. This will reduce repository size by $\sim 700\text{ MB}$ and cut initial import times significantly.
