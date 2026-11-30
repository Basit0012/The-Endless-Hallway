# Development & Contribution Guide
**Project:** The Endless Hallway  

---

## 1. Development Principles

1. **Non-Destructive Workflows:**
   - Never regenerate `.meta` files manually. Every file moved within `Assets/` must be moved with its `.meta` file intact or using Unity Editor asset operations.
2. **Namespace Discipline:**
   - All runtime C# scripts must belong to their appropriate `EndlessHallway.<Subsystem>` namespace.
   - Do not write code in the global namespace.
3. **Strict Separation of Editor & Runtime:**
   - Any script referencing `UnityEditor` must reside inside an `Editor/` folder or be wrapped in `#if UNITY_EDITOR` preprocessor directives.
4. **Data-Driven Anomalies:**
   - New anomalies must be configured as `AnomalyDefinitionSO` ScriptableObjects in `Assets/_Project/ScriptableObjects/Anomalies/` rather than hardcoded scene logic.
5. **Report & Log Hygiene:**
   - Development logs belong in `Logs/`.
   - Technical audits and look comparisons belong in `Reports/`.
   - Do not create `.txt` or `.log` files directly under `Assets/` or project root.

---

## 2. Git Workflow & Branching Strategy

- **`main`:** Production-ready releases only.
- **`develop`:** Active staging and integration branch.
- **`feature/<name>`:** Discrete gameplay, UI, or audio features.
- **`fixes/<name>`:** Bug fixes and visual polish passes.

### Commit Message Standard (Conventional Commits)
- `feat(anomaly): add grandfather clock ticking sound anomaly`
- `fix(player): resolve crouch ceiling raycast threshold issue`
- `perf(lighting): optimize punctual shadow atlas allocation`
- `refactor(ui): decouple examine overlay from pause manager`
- `docs(setup): update project onboarding instructions`

---

## 3. Creating a New Anomaly (Step-by-Step)

1. Open Unity and locate `Assets/_Project/ScriptableObjects/Anomalies/`.
2. Right-click and choose `Create > Endless Hallway > Anomaly Definition`.
3. Name the asset `Anom_<Category>_<Description>.asset`.
4. Configure fields:
   - **`AnomalyId`:** Unique identifier (e.g., `anom_painting_inverted`).
   - **`AnomalyType`:** Geometry, Lighting, Audio, Texture, or Entity.
   - **`SpawnChance`:** Value between $0.05$ and $1.0$.
   - **`Description`:** Summary for QA checklists.
5. In `Main.unity`, assign the corresponding `AnomalyTarget` component on the target scene GameObject.
6. Add the new anomaly to the desired loop pool in `Assets/_Project/ScriptableObjects/Loops/Loop_XX.asset`.
