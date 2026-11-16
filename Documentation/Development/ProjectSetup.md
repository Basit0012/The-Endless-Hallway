# Project Setup Guide for New Developers
**Project:** The Endless Hallway  
**Engine:** Unity 6 | Visual Studio Code  

---

## 1. Prerequisites & Environment Setup

Before cloning or opening the project, verify that the following tools are installed:

1. **Unity Hub & Unity Editor:**
   - Install **Unity 6 (6000.0.x)** with the **Universal Windows Platform** and **Linux Build Support** modules.
2. **Git & Git LFS:**
   - Git 2.40+ installed.
   - Run `git lfs install` in your terminal to enable Git Large File Storage hooks.
3. **IDE (Visual Studio Code):**
   - Install the **C# Dev Kit** extension (`ms-dotnettools.csdevkit`).
   - Install the **Unity** extension for Visual Studio Code (`visualstudiotools.unity`).
   - Install the **ShaderLab** extension for syntax highlighting in `.shader` files.

---

## 2. Cloning the Repository

```bash
# Clone the repository
git clone https://github.com/Basit0012/The-Endless-Hailway.git

# Navigate to project directory
cd The-Endless-Hailway

# Ensure LFS assets are pulled
git lfs pull
```

---

## 3. Opening the Project in Unity

1. Open **Unity Hub**.
2. Click **Add > Add project from disk**.
3. Select the `The-Endless-Hailway` root folder.
4. Open the project. On first open, Unity will import package assets and build the Library cache (approx. 2–4 minutes).
5. Load the primary scene located at:
   ```text
   Assets/_Project/Scenes/Main.unity
   ```

---

## 4. First-Time Verification & Build Setup

1. **Verify Elevator Materials:**
   - From the Unity Editor menu, select:
     `Tools > Endless Hallway > Fix Elevator Materials (URP Lit)`
   - This verifies that Soviet elevator PBR materials are correctly assigned to URP Lit shaders.
2. **Verify Animation Rigging:**
   - From the Unity Editor menu, select:
     `Tools > Endless Hallway > Build Full Character Animation System`
   - Confirms that humanoid animation blend trees and controllers are connected.
3. **Run Environment & Lighting Audits:**
   - Select `Tools > Endless Hallway > Run Environment Audit` and `Tools > Endless Hallway > Run Lighting Audit`.
   - Results are automatically recorded to `Reports/Audits/EnvironmentAuditReport.txt` and `Reports/Lighting/LightingAuditReport.txt`.
4. **Enter Play Mode:**
   - Press **Play** in the Unity Editor toolbar.
   - Move with `W/A/S/D`, look with `Mouse`, sprint with `Shift`, crouch with `Ctrl`, and interact with `E`.
