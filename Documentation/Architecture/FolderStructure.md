# Project Folder Structure & Workspace Standard

## Overview
**The Endless Hallway** follows an industry-standard, scalable Unity project structure adhering to AAA production practices and Git LFS repository hygiene.

---

## Directory Map

```text
The-Endless-Hallway/
├── .github/
│   └── workflows/                       # CI/CD and automated test validation workflows
│
├── .vscode/                             # Workspace IDE configuration
│   ├── extensions.json                  # Recommended C# & Unity extensions
│   ├── launch.json                      # Unity Editor debugging targets
│   └── settings.json                    # Formatter, omnisharp & analyzer settings
│
├── Assets/                              # Primary Unity Project Folder
│   ├── _Archive/                        # Quarantined template scenes, prototypes & deprecated assets
│   │   ├── Scenes/                      # SampleScene.unity, 0.unity (crash recovery)
│   │   └── TutorialInfo/                # Unity default template scripts & UI
│   │
│   ├── _Project/                        # First-Party Game Project Architecture
│   │   ├── Animations/                  # Runtime Animator Controllers & animation clips
│   │   ├── Art/                         # Art sub-assets, clues, and UI elements
│   │   │   ├── Clues/                   # Narrative inspection textures (calendar, incident reports)
│   │   │   ├── Textures/                # PBR textures (corridor walls, floor, ceiling, trim)
│   │   │   │   ├── Attic/               # Wood, rafter, rug, chimney stone textures
│   │   │   │   └── Paintings/           # Wall paintings & 5 mutating anomaly stages
│   │   │   └── UI/                      # Retro UI 9-slice sprites and button states
│   │   │
│   │   ├── Audio/                       # Game audio clips (.wav)
│   │   │   ├── Ambient/                 # Background drones & environmental whispers
│   │   │   ├── SFX/                     # Footsteps, doors, elevator bells, jumpscares
│   │   │   └── UI/                      # Button hover & click sounds
│   │   │
│   │   ├── Configurations/              # Input actions, project configuration assets
│   │   │   └── InputSystem_Actions      # Unity Input System asset
│   │   │
│   │   ├── Materials/                   # Universal Render Pipeline Lit materials
│   │   │   ├── Attic/                   # Attic woodwork, stone & prop materials
│   │   │   ├── Elevator/                # Authentic Soviet elevator PBR materials
│   │   │   └── Paintings/               # Painting frames & mutating canvas materials
│   │   │
│   │   ├── Models/                      # First-party 3D geometry
│   │   ├── Scenes/                      # Production scenes
│   │   │   └── Main.unity               # Primary game scene (Marrow Point Residences)
│   │   │
│   │   ├── ScriptableObjects/           # Data-driven architecture
│   │   │   ├── Anomalies/               # 17 AnomalyDefinitionSO assets + PaintingSet
│   │   │   └── Loops/                   # 8 LoopConfigSO assets (Loop 0 through 7)
│   │   │
│   │   ├── Scripts/                     # C# source code (strictly namespaced `EndlessHallway.*`)
│   │   │   ├── Anomaly/                 # Anomaly detection, spawning & target state
│   │   │   ├── Audio/                   # AudioManager, spatial whispers, one-shot pooling
│   │   │   ├── Core/                    # GameManager, LoopManager, SaveManager, SettingsManager
│   │   │   ├── Editor/                  # MasterBuildUtility, SceneSetupUtility, EnvironmentFixer
│   │   │   ├── Entity/                  # Observer AI state machine & spawn management
│   │   │   ├── Interaction/             # IInteractable, doors, elevator, inspection
│   │   │   ├── Player/                  # First-person controller, look, stress & lens distortion
│   │   │   └── UI/                      # Retro UI windows, prompts, subtitles, settings menu
│   │   │
│   │   ├── Settings/                    # Post-processing volume profiles
│   │   │   └── Volumes/                 # Acceptance, Erosion, FlickerShift, NearDark, Normal
│   │   │
│   │   ├── Shaders/                     # Custom shaders
│   │   │   └── ObserverSilhouette       # Silhouette outline shader for anomaly entity
│   │   │
│   │   └── Textures/                    # Specialized textures (Elevator multi-tile PBR sets)
│   │
│   ├── Animations/                      # Character animation source packages
│   │   └── Main-Character-Animation/    # FBX animations (Walking, Crouched, Turns)
│   │
│   ├── Characters/                      # Character rigs, meshes, and materials
│   │   └── Adventure_Character/         # Man_Mesh.FBX, prefabs, and textures
│   │
│   ├── Models/                          # Environment props and imported glTF models
│   │   └── Elevator/                    # old_ussr_elevator_entrance.glb
│   │
│   ├── Settings/                        # Project-level URP pipeline assets & renderers
│   │   ├── PC_RPAsset.asset             # Desktop High Quality URP configuration
│   │   ├── Mobile_RPAsset.asset         # Mobile/Scalable URP configuration
│   │   └── UniversalRenderPipelineGlobalSettings.asset
│   │
│   ├── TextMesh Pro/                    # TextMesh Pro package resources & fonts
│   └── ThirdParty/                      # External dependencies and managed plugins
│
├── Builds/                              # Standalone player builds (ignored by Git)
│   ├── Android/
│   ├── Linux/
│   └── Windows/
│
├── Development/                         # Offline development assets, tools & raw DCC files
│   ├── Automation/                      # Build automation & batch runners
│   ├── EditorUtilities/                 # Helper scripts for editor automation
│   ├── RawArt/                          # Source 3D meshes & textures (Snatcher.glb, Chaser_0.png)
│   ├── Scripts/                         # CLI & helper scripts
│   └── Tools/                           # C# asset authors (AuthorAssets.cs, GenerateV2Assets.cs)
│
├── Documentation/                       # Markdown guides, specifications & art assets
│   ├── Architecture/                    # ProjectArchitecture.md, FolderStructure.md
│   ├── ArtPipeline/                     # AssetNamingConvention.md
│   ├── Development/                     # DevelopmentGuide.md, ProjectSetup.md
│   ├── GameDesign/                      # GDD, anomaly design, loop progressions
│   ├── Screenshots/                     # In-engine showcase screenshots & concept art
│   └── Technical/                       # TechnicalOverview.md, URPConfiguration.md
│
├── Logs/                                # Editor logs, bake logs & execution transcripts
│
├── Packages/                            # Unity Package Manager manifest & package lockfile
├── ProjectSettings/                     # ProjectSettings (Input, Graphics, Quality, VFX, etc.)
│
├── QA/                                  # Quality Assurance
│   ├── BugReports/                      # Issue tracking and reproduction steps
│   ├── Checklists/                      # Release and regression checklists
│   └── TestPlans/                       # Anomaly verification & stress test plans
│
├── Reports/                             # Audits, performance profiles & look reports
│   ├── Audits/                          # ProjectAudit.md, EnvironmentAuditReport.txt
│   ├── Lighting/                        # LightingAuditReport.txt
│   ├── LookReports/                     # In-engine visual metric passes (iteration_0)
│   └── Performance/                     # Frame timing, memory & draw call profiles
│
├── .gitattributes                       # Git LFS rules for large binary assets
├── .gitignore                           # Production Unity gitignore
└── README.md                            # Repository landing page with screenshot showcase
```
