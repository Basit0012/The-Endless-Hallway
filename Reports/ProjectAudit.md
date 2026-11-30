# Project Audit & Technical Architecture Review
**Project Name:** The Endless Hallway  
**Engine:** Unity 6 (6000.0.x)  
**Render Pipeline:** Universal Render Pipeline (URP 17.3.0)  
**IDE:** Visual Studio Code  
**Audit Date:** November 16, 2026  
**Auditor:** Senior Unity Technical Director & Game Architect  

---

## 1. Executive Summary

A comprehensive, non-destructive audit of **The Endless Hallway** was conducted. The project is an active psychological horror game in the style of *P.T.* and *The Exit 8*, featuring procedural anomalies, dynamic loop management, custom URP volume profiles, retro UI systems, and PBR environments.

While the core game mechanics and runtime scripts follow clean modular design principles with strict namespace encapsulation (`EndlessHallway.*`), the asset directory structure, root folder hygiene, and build asset pipeline have accumulated significant technical debt from iterative development passes, automated tooling, and third-party imports.

### Key Audit Metrics
| Category | Current State | Risk Level | Target Location |
| :--- | :--- | :--- | :--- |
| **Active Scene** | `Assets/_Project/Scenes/Main.unity` (1.76 MB) | Low | `Assets/Scenes/` or `Assets/_Project/Scenes/` |
| **Dangling Scenes** | `SampleScene.unity` (11 KB), `Demo.unity` (30 KB), `0.unity` (387 KB) | Low | Archive / Deprecate |
| **Loose Root Files** | 5 `.log` files, 3 `.txt` reports, 2 standalone `.cs` generators | Medium | `Logs/`, `Reports/`, `Development/Tools/` |
| **Duplicate Files** | 3 audit reports duplicated in root & `Assets/`; clue `.jpg`/`.png` pairs | Low | Deduplicate to `Reports/Audits/` |
| **DCC / Raw Sources** | `source/Snatcher.glb` (4.2 MB), `textures/Chaser_0.png` (2.8 MB) | Medium | `Development/RawArt/` or `Assets/Models/` |
| **Loose Models in Assets** | `Assets/old_ussr_elevator_entrance.glb` (69.6 MB loose in `Assets/`) | High | `Assets/Environment/Props/` |
| **Screenshots in Assets** | 16 PNG images in `Assets/Screenshots/` (~17 MB) polluting AssetDB | Medium | `Documentation/Screenshots/` |
| **Large Textures** | 16 uncompressed TGA textures in `Adventure_Character` (~780 MB) | Medium | Optimize / Compress to ASTC/BC7 |
| **Plugin Assembly Errors** | Incomplete meta on `Assets/Plugins/Roslyn/Microsoft.CodeAnalysis.dll` | Medium | Fix meta / Move to `ThirdParty/` |
| **Editor Script Paths** | Hardcoded `"Assets/_Project/..."` strings in 8+ Editor builder scripts | **CRITICAL** | Batch-update alongside file migration |

---

## 2. Directory Architecture & Current Hygiene

### 2.1 Project Root Breakdown
```text
The-Endless-Hailway/
├── .git/                          <- Git repository (branch: fixes/look)
├── .vscode/                       <- VS Code configs (settings.json, launch.json, extensions.json)
├── Assets/                        <- Unity project assets (contains game assets + duplicates + loose files)
├── Docs/                          <- Contains 32 screenshots & concept art in Docs/Screenshots/
├── Library/                       <- Unity local cache (ignored by git)
├── Logs/                          <- Unity log folder (ignored by git)
├── LookReports/                   <- Look dev comparison images and reports (iteration_0)
├── Packages/                      <- Unity Package Manager manifest & lockfile
├── ProjectSettings/               <- Unity Project Settings (URP, Quality, VFX, Input, etc.)
├── source/                        <- External raw 3D DCC assets (Snatcher.glb - 4.2 MB)
├── Temp/                          <- Unity temp directory (ignored by git)
├── textures/                      <- External raw texture sources (Chaser_0.png - 2.8 MB)
├── Tools/                         <- Standalone C# CLI asset generators (AuthorAssets.cs, GenerateV2Assets.cs)
├── UserSettings/                  <- User editor preferences (ignored by git)
├── .gitattributes                 <- Configured with Git LFS rules
├── .gitignore                     <- Standard Unity gitignore with VS Code rules
├── Assembly-CSharp.csproj         <- VS Code C# project file
├── Assembly-CSharp-Editor.csproj  <- VS Code Editor C# project file
├── README.md                      <- Project overview with markdown image links to Docs/Screenshots/
├── The-Endless-Hailway.slnx        <- Visual Studio modern solution
└── [Root Audit & Log Files]       <- 5 log files & 3 txt reports sitting loosely in root
```

### 2.2 Problems in Project Root
1. **Dangling Log Files in Root:** `audit_after.log`, `audit_batch.log`, `fixes_batch.log`, `lighting_audit.log`, `navmesh_bake.log`. These clutter root and should be filed under `Logs/` or `Reports/Audits/`.
2. **Audit Reports in Root:** `EnvironmentAuditReport.txt`, `EnvironmentChangeLog.txt`, `LightingAuditReport.txt` exist in the root directory while also existing verbatim inside `Assets/`.
3. **Dispersed Raw Art Assets:** `source/Snatcher.glb` and `textures/Chaser_0.png` are stored in separate ad-hoc folders (`source/` and `textures/`) at the project root instead of a structured art pipeline directory (`Development/RawArt/` or `Documentation/SourceAssets/`).
4. **Standalone Automation Scripts in Root:** `Tools/AuthorAssets.cs` and `Tools/GenerateV2Assets.cs` are offline C# asset generators. They belong under `Development/Tools/` or `Development/Automation/`.
5. **Documentation Fragmentation:** `Docs/Screenshots/` exists in root, while `Assets/Screenshots/` exists inside `Assets/`, and `LookReports/iteration_0/` sits at the root.

---

## 3. Detailed Assets Audit (`Assets/`)

### 3.1 Folder Structure in `Assets/`
Currently, `Assets/` contains 10 top-level directories and 5 loose files:

1. **`Assets/_Project/`** (Primary game assets):
   - `Animations/`: `Adventure_Character_AC.controller`, `Adventure_Character_Minimal_AC.controller`, `Idle.anim`
   - `Art/Clues/`: 10 files (calendar, incident reports, voicemail, drawing, fire drill notice; pairs of `.jpg` and `.png`)
   - `Art/Textures/`: 7 corridor PBR textures (wall, ceiling, floor, trim, noticeboard)
   - `Art/Textures/Attic/`: 7 attic textures (crates, floor mask/normal, rug, chimney stone, portraits)
   - `Art/Textures/Paintings/`: 11 painting textures (progressive anomaly stages 0–4, bug-eyed bee, clown tires, grinning boar, penguin, tray boy)
   - `Art/UI/`: 6 retro UI 9-slice textures (`spr_ui_button_*`, `spr_ui_panel_retro`, `spr_ui_scanlines`)
   - `Audio/`: 17 WAV audio clips (SFX, ambient whispers, drones, phone, UI)
   - `Materials/`: 22 corridor materials + 10 `Attic/` mats + 5 `Elevator/` mats + 10 `Paintings/` mats
   - `References/`: `corridor_reference.png`
   - `Scenes/`: `Main.unity` (the active game scene, 1.76 MB)
   - `ScriptableObjects/Anomalies/`: 17 anomaly definitions (`AnomalyDefinitionSO`) + 1 `PaintingSet` SO
   - `ScriptableObjects/Loops/`: 8 loop definitions (`LoopConfigSO`: Loop 0 to 7)
   - `Scripts/`: 53 C# scripts organized in 8 subfolders (`Anomaly/`, `Audio/`, `Core/`, `Editor/`, `Entity/`, `Interaction/`, `Player/`, `UI/`)
   - `Settings/Volumes/`: 5 post-processing Volume profiles (`VolumeProfile_Normal`, `VolumeProfile_NearDark`, `VolumeProfile_FlickerShift`, `VolumeProfile_Erosion`, `VolumeProfile_Acceptance`)
   - `Shaders/`: `ObserverSilhouette.shader`
   - `Textures/Elevator/`: 5 elevator textures (`texture_0_image_0.jpg` through `texture_4_image_4.jpg`)

2. **`Assets/Adventure_Character/`** (Imported character asset package):
   - `Mesh/`: `Man_Mesh.FBX` (9.1 MB), `Stand.obj`
   - `Materials/`: 8 character PBR materials
   - `Prefabs/`: 5 prefabs (`Man_01` to `Man_04`, `Man_Full`)
   - `Scenes/`: `Demo.unity` (package demo scene)
   - `Textures/`: 16 uncompressed TGA textures totaling ~780 MB

3. **`Assets/Main-Character-Animation/`**:
   - Contains 6 animation FBX files (`Walking.fbx`, `Crouched Walking.fbx`, `Start Walking.fbx`, `Stop Walking.fbx`, `Walking Left Turn.fbx`, `Walking Turn 180.fbx`) + 1 `.anim` (`Crouched Walking.anim`).

4. **`Assets/Plugins/`**:
   - `Roslyn/Microsoft.CodeAnalysis.dll` with invalid/incomplete `.meta` file.

5. **`Assets/Scenes/`**:
   - `SampleScene.unity` (11 KB default Unity template scene).

6. **`Assets/Screenshots/`**:
   - 16 PNG screenshots directly inside `Assets/` (~17 MB), forcing Unity to import them as textures in the Asset Database.

7. **`Assets/Settings/`**:
   - URP Render Pipeline configuration: `PC_RPAsset`, `Mobile_RPAsset`, `PC_Renderer`, `Mobile_Renderer`, `UniversalRenderPipelineGlobalSettings`, `DefaultVolumeProfile`, `SampleSceneProfile`.

8. **`Assets/TextMesh Pro/`**:
   - Standard TextMesh Pro package resources, fonts, shaders, and styles.

9. **`Assets/TutorialInfo/`**:
   - Default Unity URP template tutorial assets: `Readme.cs`, `ReadmeEditor.cs`, `Readme.asset`, `Layout.wlt`, `Icons/URP.png`.

10. **`Assets/_Recovery/`**:
    - `0.unity` (387 KB) – an obsolete crash recovery scene file.

11. **Loose Files in `Assets/` Root:**
    - `old_ussr_elevator_entrance.glb` (69.6 MB) – 3D model sitting in the root of `Assets/`. Referenced actively by `Main.unity` (GUID `fa4fc1b64ad809b43b41251462f0ba62`).
    - `EnvironmentAuditReport.txt` and `.meta` – Duplicate text report.
    - `EnvironmentChangeLog.txt` and `.meta` – Duplicate text log.
    - `LightingAuditReport.txt` and `.meta` – Duplicate text report.
    - `InputSystem_Actions.inputactions` and `.meta` – Unity Input System asset.
    - `Readme.asset` and `.meta` – Unity template tutorial asset.

---

## 4. C# Scripts & Code Architecture

### 4.1 Script Organization & Namespaces
The project contains 55 scripts within `Assets/` and 2 scripts in `Tools/`:

| Subsystem | Location | Script Count | Namespace | Purpose |
| :--- | :--- | :---: | :--- | :--- |
| **Core** | `Assets/_Project/Scripts/Core` | 6 | `EndlessHallway.Core` | `GameManager`, `LoopManager`, `PauseManager`, `SaveManager`, `SettingsManager`, `WorldStateResetter` |
| **Anomaly** | `Assets/_Project/Scripts/Anomaly` | 6 | `EndlessHallway.Anomaly` | `AnomalyManager`, `AnomalyDefinitionSO`, `AnomalyTarget`, `AnomalyTriggerVolume`, `LoopConfigSO`, `PaintingSet` |
| **Entity / AI** | `Assets/_Project/Scripts/Entity` | 3 | `EndlessHallway.Entity` | `ObserverController`, `ObserverSpawnPoint`, `UtilityRoomJumpScareTrigger` |
| **Interaction** | `Assets/_Project/Scripts/Interaction` | 7 | `EndlessHallway.Interaction` | `IInteractable`, `InteractionManager`, `InteractionPrompt`, `DoorController`, `ElevatorController`, `Examinable`, `Room214EntryTrigger` |
| **Player** | `Assets/_Project/Scripts/Player` | 5 | `EndlessHallway.Player` | `PlayerController`, `PlayerCameraLook`, `PlayerInteraction`, `PlayerStressSystem`, `DynamicLensDistortion` |
| **UI** | `Assets/_Project/Scripts/UI` | 10 | `EndlessHallway.UI` | `UIManager`, `MainMenuUI`, `PauseMenuUI`, `SettingsUI`, `GameOverUI`, `ExamineUI`, `SubtitleUI`, `PromptUI`, `FadeController`, `RetroButtonEffect` |
| **Audio** | `Assets/_Project/Scripts/Audio` | 3 | `EndlessHallway.Audio` | `AudioManager`, `OneShotPool`, `ProximityWhispers` |
| **Editor Tools** | `Assets/_Project/Scripts/Editor` | 10 | `EndlessHallway.Editor` | `MasterBuildUtility`, `SceneSetupUtility`, `RetroUIBuilder`, `HotelExpansionBuilder`, `AtticRoomBuilder`, `EnvironmentAuditor`, `EnvironmentFixer`, `LightingAuditor`, `LookCaptureAndCompare`, `CharacterAnimationSetupUtility`, `ElevatorMaterialFixer` |
| **Template** | `Assets/TutorialInfo/Scripts` | 2 | None / `UnityEditor` | `Readme.cs`, `ReadmeEditor.cs` (Template leftovers) |
| **CLI Tools** | `Tools/` | 2 | None | `AuthorAssets.cs`, `GenerateV2Assets.cs` (Standalone C# generators) |

### 4.2 Assembly Definitions (`.asmdef`)
- **Current State:** No `.asmdef` files exist in `Assets/`. All runtime code compiles into the default root `Assembly-CSharp.dll`, and all editor code compiles into `Assembly-CSharp-Editor.dll`.
- **Recommendation:** Introducing assembly definitions (`EndlessHallway.Core.asmdef`, `EndlessHallway.Editor.asmdef`, etc.) will dramatically improve iteration times and enforce architectural boundaries once the folder structure is stabilized.

---

## 5. Critical Technical Risks & Hardcoded Paths

### 5.1 Hardcoded String Paths in Editor Scripts (CRITICAL)
Several editor scripts contain hardcoded asset paths using `AssetDatabase.LoadAssetAtPath<T>("Assets/_Project/...")`:

1. **`ElevatorMaterialFixer.cs`:**
   - `"Assets/_Project/Materials/Elevator"`
   - `"Assets/_Project/Textures/Elevator"`
   - `"Assets/_Project/Materials/M_Elevator_Interior.mat"`
   - `"Assets/_Project/Materials/M_Elevator_Metal.mat"`
   - *Note:* Has `[InitializeOnLoad]`. If folders are moved without updating these constants, it will attempt to recreate empty folders or throw null reference errors on startup.
2. **`CharacterAnimationSetupUtility.cs`:**
   - `"Assets/Main-Character-Animation"`
   - `"Assets/_Project/Animations"`
   - `"Assets/Adventure_Character/Prefabs/Man_03.prefab"`
   - `"Assets/Adventure_Character/Mesh/Man_Mesh.FBX"`
   - *Note:* Has `[InitializeOnLoad]` checking for controller existence.
3. **`MasterBuildUtility.cs`:**
   - `"Assets/_Project/Scenes/Main.unity"`
   - `"Assets/_Project/Art/Clues"`
   - `"Assets/_Project/Art/Textures/Paintings"`
   - `"Assets/_Project/Materials/Paintings"`
   - `"Assets/_Project/ScriptableObjects/Anomalies"`
   - `"Assets/_Project/ScriptableObjects/Loops"`
   - `"Assets/_Project/Materials/..."`
   - `"Assets/_Project/Audio/..."`
   - `"Assets/_Project/Settings/Volumes/..."`
   - `"Assets/_Project/Art/UI/..."`
   - `"Assets/Adventure_Character/Prefabs/Man_03.prefab"`
   - *Note:* `AutoBuildRunner` checks `Temp/AutoBuildRan_v2.flag` on `[InitializeOnLoad]`.
4. **`AtticRoomBuilder.cs`, `HotelExpansionBuilder.cs`, `EnvironmentFixer.cs`, `SceneSetupUtility.cs`:**
   - Contain multiple hardcoded paths to materials, textures, and scenes.

### 5.2 Resolution Strategy
Any asset migration must be accompanied by an atomic update to these constant strings in the corresponding Editor scripts to guarantee zero editor breakage and full compilation stability.

---

## 6. Duplicate Files, Inconsistencies & Dead Assets

1. **Duplicate Text Reports:**
   - `Assets/EnvironmentAuditReport.txt` == `EnvironmentAuditReport.txt` (Identical SHA-256)
   - `Assets/EnvironmentChangeLog.txt` == `EnvironmentChangeLog.txt` (Identical SHA-256)
   - `Assets/LightingAuditReport.txt` == `LightingAuditReport.txt` (Identical SHA-256)
   - *Action:* Retain single copies in `Reports/Audits/` and `Reports/Lighting/`; remove the duplicate copies and their `.meta` files from `Assets/`.
2. **Duplicate Clue Assets (`.jpg` vs `.png`):**
   - `T_Clue_Calendar.jpg` (78 KB) vs `T_Clue_Calendar.png` (410 KB)
   - `T_Clue_IncidentReport1.jpg` (74 KB) vs `T_Clue_IncidentReport1.png` (607 KB)
   - `T_Clue_IncidentReport2.jpg` (73 KB) vs `T_Clue_IncidentReport2.png` (578 KB)
   - `T_Clue_Voicemail.jpg` (79 KB) vs `T_Clue_Voicemail.png` (428 KB)
   - *Audit Finding:* `Main.unity` explicitly references both the `.png` and `.jpg` versions across different mesh renderers and examine triggers.
   - *Action:* **Preserve both files** to ensure zero broken GUID references. Group them together under `Assets/Textures/Clues/` (or `Assets/_Project/Art/Clues/`).
3. **Redundant Template Files:**
   - `Assets/Scenes/SampleScene.unity` (Default template scene; unused)
   - `Assets/_Recovery/0.unity` (Old crash recovery scene)
   - `Assets/TutorialInfo/` (Template scripts and icons)
   - `Assets/Readme.asset` (Template asset)
   - *Action:* Move to `_Archive/` or remove with user permission.
4. **Assembly Error in Plugins:**
   - `Assets/Plugins/Roslyn/Microsoft.CodeAnalysis.dll` has a truncated 2-line `.meta` file causing Unity to report an assembly load failure.
   - *Action:* Re-import or fix the plugin meta file with proper `PluginImporter` settings.

---

## 7. Recommended Migration Plan

### Strategy Comparison
We propose two migration strategies for the user's review:

#### **Option 1: Full Top-Level Canonical Architecture (As specified in Phase 2 prompt)**
Move all assets directly under `Assets/` into their canonical top-level directories:
- `Assets/_Project/Scripts/*` -> `Assets/Scripts/*`
- `Assets/_Project/Materials/*` -> `Assets/Materials/*`
- `Assets/_Project/Audio/*` -> `Assets/Audio/*`
- `Assets/_Project/Scenes/*` -> `Assets/Scenes/*`
- `Assets/_Project/Art/Textures/*` -> `Assets/Textures/*`
- `Assets/_Project/Shaders/*` -> `Assets/Shaders/*`
- `Assets/old_ussr_elevator_entrance.glb` -> `Assets/Models/Elevator/`
- `Assets/Adventure_Character/` -> `Assets/Characters/`
- External `source/` & `textures/` -> `Development/RawArt/`
- External `Tools/` -> `Development/Tools/`
- `Docs/Screenshots/` & `Assets/Screenshots/` -> `Documentation/Screenshots/`
- `LookReports/` -> `Reports/LookReports/`
- Root logs -> `Logs/`
- **Requires:** Updating all string path constants in `MasterBuildUtility.cs`, `ElevatorMaterialFixer.cs`, etc.

#### **Option 2: Hybrid Scoped Architecture (AAA Best Practice)**
Keep game-specific assets encapsulated under `Assets/_Project/` to strictly segregate first-party code/assets from third-party packages and plugins, while fully implementing the professional workspace outside `Assets/`:
- `Assets/_Project/` retains internal structure (`Scripts/`, `Materials/`, `Audio/`, `Scenes/`, `Textures/`, `ScriptableObjects/`, etc.)
- Clean up all clutter: Move loose `old_ussr_elevator_entrance.glb` into `Assets/_Project/Models/`
- Move screenshots from `Assets/Screenshots/` to `Documentation/Screenshots/`
- Move `Docs/` to `Documentation/` and `Tools/` to `Development/Tools/`
- Move `source/` and `textures/` to `Development/RawArt/`
- Move root logs to `Logs/` and reports to `Reports/`
- Clean up obsolete template scenes (`SampleScene`, `_Recovery/0.unity`)
- **Advantage:** Minimizes risk of breaking hardcoded procedural editor scripts while achieving a pristine, production-ready workspace.

---

## 8. Conclusion & Next Steps
The project's underlying technical foundation is sound, but asset hygiene, loose root files, and hardcoded script paths require careful, coordinated execution.

Awaiting user approval before initiating **STAGE 4 (Backup Creation)** and **STAGE 5 (Incremental Migration)**.
