# Universal Render Pipeline (URP) Configuration
**Project:** The Endless Hallway  
**Pipeline:** URP 17.3.0 (Unity 6)  

---

## 1. Pipeline Asset Architecture

Project settings link directly to configuration assets inside `Assets/Settings/`:
- **Desktop High Asset:** `Assets/Settings/PC_RPAsset.asset`
- **Mobile / Fallback Asset:** `Assets/Settings/Mobile_RPAsset.asset`
- **Renderer Asset:** `Assets/Settings/PC_Renderer.asset`
- **Global Settings:** `Assets/Settings/UniversalRenderPipelineGlobalSettings.asset`

---

## 2. Lighting & Shadow Budget

### 2.1 Lighting Setup
- **Rendering Path:** Forward+
- **Main Light Direction:** Directional moonlight penetrating far windows.
- **Additional Lights:** Punctual Spot & Point lights representing hallway ceiling fixtures, emergency corridor lights, and attic lanterns.
- **Per-Object Additional Light Limit:** 8
- **Lightmapping:** Mixed Lighting (Subtractive / Shadowmask for static hallway geometry).

### 2.2 Shadow Atlas Management
```text
Shadow Atlas Size: 2048 x 2048
Max Punctual Shadows: 6 simultaneous active shadow casters
Shadow Distance: 25.0 meters
Shadow Cascades: 2 splits (0.25, 1.0)
Soft Shadows: Enabled (HQ Gaussian Filtering)
```

> [!WARNING]
> If more than 6 punctual lights with cast-shadows are active in the same camera frustum, URP will automatically downscale shadow map resolution by $2\times$ to prevent atlas overflow. Use light culling volumes and proximity attenuation.

---

## 3. Post-Processing & Psychological Horror Stack

Post-processing volumes are staged under `Assets/_Project/Settings/Volumes/`:

1. **`VolumeProfile_Normal.asset` (Baseline):**
   - Tonemapping: ACES
   - Color Adjustments: Cold cyan-green tint, contrast +15
   - Film Grain: Standard retro noise ($I=0.3$)
   - Bloom: Subtle threshold ($T=0.9$, scatter $0.4$)
   - Vignette: Intensity $0.35$

2. **`VolumeProfile_NearDark.asset` (Extreme Tension):**
   - Exposure compensation down $-2.5\text{ EV}$
   - Shadows crushed into deep blacks
   - High film grain ($I=0.7$)

3. **`VolumeProfile_FlickerShift.asset` (Chromatic Anomaly):**
   - Chromatic Aberration ($I=0.85$)
   - Lens Distortion ($I=-0.25$)
   - Color split driven by `DynamicLensDistortion.cs`

4. **`VolumeProfile_Erosion.asset` & `VolumeProfile_Acceptance.asset`:**
   - Used during Loop 5 and Loop 7 for narrative climax and psychological decay.
