---
name: fiveriver-otherpc-continue-20261106
description: "Five Rivers work happens in C:\\pf (link to personal repo Projet-Fiverriver) since 11-09; C:\\sk is the older team-repo copy; where TASKS, handoff and the daily log are"
metadata:
  node_type: memory
  type: project
  originSessionId: 29940c15-e5f3-4ec7-88ea-dcae631c60ef
  modified: 2026-11-11T14:54:41.517Z
---

Since 2026-11-09 the game is worked on in **C:\pf\five_river**: `C:\pf` is a link to the personal repo `Documents\poject\Projet-Fiverriver` (GitHub alslxhrl7-web/Projet-Fiverriver, private; branches main / Sound / animation / art; pushed with Sourcetree). Unity 6000.6.8f1, scene Assets/_Project/Scenes/Dabudong.unity. `C:\sk` (team repo jinsu-lee-code/fiveriver, moved there 2026-11-07) is the older copy.

**Why:** the Korean user folder name makes `unity command script eval` fail ("Illegal byte sequence") when code references project assemblies, so the project is always opened through a short ASCII path.

**How to apply:** use `--project-path C:/pf/five_river`. Up-to-date records are `TASKS.md` and `FLOW.md` in the repo root, plus `HANDOFF_다섯개의강_20261108.md` sections 8–9; the daily log is Documents\FiveRivers_작업기록_20261106\작업기록_20261107.md with an identical Desktop copy. A copy of these memory files is kept in the repo at `Docs/Handoff/claude_memory/` for other PCs — refresh it when memories change.

State 2026-11-11: tank entrance sequence exists in two takes (Fable = code, Blender = baked); the user put the choice **on hold** after watching the side-by-side video (`source/animation/tank_entrance/compare/`), so `TankConfig.entranceTake` stays 0. Related: [[use-sourcetree]], [[build-only-when-told]], [[fiveriver-hands-viewmodel]].
