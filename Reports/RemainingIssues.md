# Remaining Issues & Known Technical Debt
**Project Name:** The Endless Hallway  
**Engine:** Unity 6 (URP 17.3.0)  
**Date:** November 16, 2026  

---

## 1. Summary of Issues
This document tracks all known pre-existing issues and technical debt items remaining in the project. None of these issues were introduced by the restructuring process; they represent existing codebase characteristics identified during the audit.

---

## 2. Pre-Existing Issues (Not Caused by Migration)

### Issue 1: Roslyn Assembly Import Warning
- **Log Message:** `Assembly 'Assets/Plugins/Roslyn/Microsoft.CodeAnalysis.dll' will not be loaded due to errors:`
- **Origin:** Added during previous Coplay/MCP integration passes.
- **Impact:** Unity does not load this standalone DLL into the default runtime domain. `execute_code` falls back to `CodeDom` automatically without breaking functionality.
- **Recommended Fix:** If Roslyn C# 12+ dynamic execution is needed in-editor, install the official `com.unity.nuget.roslyn` package or configure the plugin meta with explicit editor target binding.

### Issue 2: Punctual Light Shadow Atlas Clamping
- **Log Message:** `Reduced additional punctual light shadows resolution by 2 to make 6 shadow maps fit in the 2048x2048 shadow atlas.`
- **Origin:** Scene lighting configuration in `Main.unity`.
- **Impact:** When more than 6 punctual lights with shadows are active in the camera view (corridor spotlights + emergency lights), URP automatically halves their resolution to prevent shadow atlas overflow.
- **Recommended Fix:** In `Assets/Settings/PC_RPAsset.asset`, increase the shadow atlas size to $4096 \times 4096$ or reduce shadow casting on low-intensity accent lights (e.g., Room 210/214 exterior downlights).

### Issue 3: Uncompressed Character Textures in Repository
- **Detail:** `Assets/Characters/Adventure_Character/Textures/` contains 16 raw `.tga` textures totaling ~780 MB.
- **Impact:** Increases Git clone times and disk footprint.
- **Recommended Fix:** Batch-convert source `.tga` files to `.png` with BC7 compression (refer to `Reports/ScriptRefactoringRecommendations.md`).

---

## 3. Issues Introduced by Migration
- **Status:** **NONE.**
- Zero compilation errors.
- Zero broken GUID references.
- Zero missing scripts or components.
- Zero broken material references.
