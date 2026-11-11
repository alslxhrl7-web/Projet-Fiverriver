---
name: fiveriver-weapon-assets-handoff
description: "Where the finished M1 Garand / Mosin-Nagant assets and their Blender source live, and which handoff doc to read first"
metadata:
  node_type: memory
  type: project
  originSessionId: 13aea395-c7f6-4473-b0e9-3e6c84dc65f8
  modified: 2026-10-21T16:51:34.650Z
---

Five Rivers weapon assets were finalized on 2026-10-22. Read `HANDOFF_CLAUDE_CODE.md` (section "무기 에셋") in the Unity repo root before touching weapons; `WORKLOG.md` has the 2026-10-21~22 entry.

- In repo (Git LFS for images/models): `Assets/_Project/Resources/Weapons/M1_Garand_Final/` and the Mosin prefab + `Art/Weapons/Mosin_ReferenceMatch_v2/`.
- Outside repo: Google Drive `내 드라이브/FiveRivers/` (G: drive on this PC) holds `M1Garand_Assembly.blend` (391 MB) and `FiveRivers_Weapons_M1Garand_Mosin.unitypackage`; local copy in `Documents/poject/Fiveriver/M1Garand_Parts/`.

**Why:** the user asked to hand off so another PC/project (or a later Claude session) can continue without this conversation.

**How to apply:** start from the handoff doc; regenerate Unity materials/LOD via menu Tools → Five Rivers → M1 Garand Final → Setup after re-exporting from Blender. Pushing is done by the user in GitHub Desktop (no git credentials in this shell). See also [[auto-check-long-tasks]].
