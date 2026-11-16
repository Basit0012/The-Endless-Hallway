# Asset Naming Conventions & Art Standards
**Project:** The Endless Hallway  

---

## 1. File & Asset Naming Standards

To ensure rapid searching, predictable imports, and clean version control diffs, all new assets must adhere to prefix-based PascalCase conventions.

### 1.1 Scripts
- **Pattern:** `<DescriptiveName>.cs`
- **Examples:**
  - `PlayerController.cs`
  - `AnomalyManager.cs`
  - `ElevatorController.cs`
  - `DynamicLensDistortion.cs`

### 1.2 Prefabs
- **Pattern:** `PF_<Category>_<Name>`
- **Examples:**
  - `PF_Player_FirstPerson`
  - `PF_Door_Hotel_Room214`
  - `PF_Light_Fluorescent_Flickering`
  - `PF_Prop_Telephone_Bakelite`

### 1.3 Materials
- **Pattern:** `M_<Category>_<Name>` or `MAT_<Category>_<Name>`
- **Examples:**
  - `M_Corridor_Wall`
  - `M_Corridor_Floor`
  - `M_Elevator_Metal`
  - `M_Painting_Canvas`

### 1.4 Textures
- **Pattern:** `T_<Subject>_<MapType>`
- **Map Suffixes:**
  - `_BaseColor` or `_Albedo`: Diffuse/Albedo color map
  - `_Normal`: Tangent-space normal map
  - `_Metallic`: Greyscale metallic map
  - `_Roughness` or `_Smoothness`: Smoothness/roughness map
  - `_AO`: Ambient occlusion
  - `_Mask`: Packed channel mask (R=Metallic, G=AO, B=Detail, A=Smoothness)
  - `_Emissive`: Emission map
- **Examples:**
  - `T_Corridor_Wall_Albedo.png`
  - `T_Corridor_Wall_Normal.png`
  - `T_Door_Albedo.jpg`
  - `T_Attic_Floor_Mask.png`

### 1.5 Audio Clips
- **Pattern:** `<type>_<category>_<name>.wav`
- **Type Prefixes:**
  - `sfx_`: Sound effect (e.g., `sfx_door_open.wav`, `sfx_footstep.wav`)
  - `amb_`: Ambient loop / background sound (e.g., `amb_hallway_drone.wav`, `amb_whispers.wav`)
  - `ui_`: Interface feedback (e.g., `ui_click.wav`, `ui_hover.wav`)
  - `mus_`: Musical cue or sting

### 1.6 ScriptableObjects
- **Pattern:** `<Category>_<Index>_<Name>.asset`
- **Examples:**
  - `Anom_Light_214_Flicker.asset`
  - `Anom_Observer_Doorway.asset`
  - `Loop_00_Baseline.asset`
  - `Loop_01_FirstWrongness.asset`

### 1.7 Scenes
- **Pattern:** `<SceneName>.unity` (or `SCN_<SceneName>.unity` for new auxiliary scenes)
- **Examples:**
  - `Main.unity` (Active core game scene)
  - `SCN_MainMenu.unity`
  - `SCN_LightingBake.unity`

---

## 2. Texture Import Settings Standard (URP)

| Texture Type | sRGB | Compression | Max Size | Notes |
| :--- | :---: | :---: | :---: | :--- |
| **Albedo / BaseColor** | Checked | BC7 (Desktop) / ASTC 6x6 (Mobile) | 2048 / 4096 | Linear workflow requires sRGB for color |
| **Normal Map** | Unchecked | BC5 / DXT5nm | 2048 / 4096 | Set Texture Type to "Normal Map" |
| **MaskMap / Packed** | Unchecked | BC7 / ASTC | 2048 | Must be linear (sRGB disabled) |
| **UI Sprite** | Checked | Default / High Quality | 512 / 1024 | Sprite (2D and UI) with 9-slice borders |
