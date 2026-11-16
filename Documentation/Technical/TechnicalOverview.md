# Technical Overview & Engine Configuration
**Project:** The Endless Hallway  
**Engine:** Unity 6 (6000.0.x)  
**Render Pipeline:** Universal Render Pipeline (URP 17.3.0)  

---

## 1. Engine & Runtime Specifications

| Parameter | Specification | Notes |
| :--- | :--- | :--- |
| **Unity Version** | Unity 6 LTS (6000.0.x) | Verified on Unity 6000.0.39f1 |
| **Render Pipeline** | Universal Render Pipeline 17.3.0 | Forward+ Rendering Path |
| **Color Space** | Linear | Required for accurate PBR lighting |
| **Input System** | New Input System (com.unity.inputsystem 1.18.0) | Asset: `Assets/_Project/Configurations/InputSystem_Actions` |
| **Physics** | Unity 3D Physics (PhysX 4.x) | Fixed timestep: 0.02s (50 Hz) |
| **Audio Engine** | Unity Audio (FMOD backend) | Spatial 3D logarithmic roll-off |
| **Scripting Backend** | Mono (Editor) / IL2CPP (Production Builds) | .NET Standard 2.1 / C# 12 |

---

## 2. Package Dependencies (`Packages/manifest.json`)

The project uses modular Unity packages:
- **`com.unity.render-pipelines.universal` (17.3.0):** Universal Render Pipeline core renderer and shaders.
- **`com.unity.inputsystem` (1.18.0):** Event-based input abstraction supporting keyboard/mouse and gamepads.
- **`com.unity.probuilder` (6.1.4):** In-editor 3D level prototyping and architectural blockout.
- **`com.unity.visualeffectgraph` (17.3.0):** GPU particle simulations for dust motes, fog, and atmospheric drift.
- **`com.unity.cinemachine` (3.1.7):** Camera framing, shake, and cinematic transitions.
- **`com.unity.ai.navigation` (2.0.10):** Dynamic runtime NavMesh baking for the Observer entity.
- **`com.unity.cloud.gltfast` (6.21.0):** Fast runtime and editor glTF / GLB model importer.
- **`com.unity.ugui` (2.0.0):** Canvas-based retro UI hierarchy.
- **`com.unity.textmeshpro`:** SDF font rendering for crisp inspection documents and HUD subtitles.
- **`com.coplaydev.unity-mcp`:** Antigravity AI MCP bridge for editor automation.

---

## 3. Performance & Memory Targets

### 3.1 Target Budgets (Desktop High - 1080p @ 60 FPS)
- **Target Frame Time:** $\le 16.6\text{ ms}$
- **Draw Calls (Batches):** $\le 450$ per frame
- **SetPass Calls:** $\le 120$ per frame
- **Vertex Count:** $\le 350,000$ visible vertices
- **Texture Memory:** $\le 1.8\text{ GB}$ VRAM
- **Shadow Atlas Budget:** $2048 \times 2048$ punctual shadow atlas (clamped to max 6 simultaneous punctual shadow maps)

### 3.2 Optimization Techniques
1. **Forward+ Rendering:** Leverages Forward+ light culling in URP to support multiple spot and point lights without deferred G-buffer overhead.
2. **GPU Instancing:** Enabled on all shared corridor trim, doors, and baseboard materials.
3. **Occlusion Culling:** Pre-baked occlusion cells across hallway segments, attic headroom, and opposing rooms.
4. **Light Layers:** Room 214 and utility spaces use light layers to prevent light bleed into adjacent corridor segments.
