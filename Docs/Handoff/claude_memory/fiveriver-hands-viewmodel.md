---
name: fiveriver-hands-viewmodel
description: "First-person hands + M1 Garand viewmodel work; the handoff doc holds current values, export steps, open issues and the change log"
metadata:
  node_type: memory
  type: project
  originSessionId: 29940c15-e5f3-4ec7-88ea-dcae631c60ef
  modified: 2026-11-01T05:19:53.457Z
---

Before changing the Five Rivers first-person hands or viewmodel, read `C:\Users\나민재\Documents\FiveRivers_Hands_HANDOFF.md`, and append what changed to its "수정 기록" section afterwards. The user asked on 2026-11-01 for changes to be recorded there so later edits can refer back.

Scripts are in `Documents\FiveRivers_Hands_Tools`. Mesh edits in `rigfix.py` and paint.py's `smooth_geo`/`displace` are already applied; rerunning them stacks the effect.

State on 2026-11-01: after trying 2D layers (`Documents\FiveRivers_Hands_2D`, parked), the user asked to go back to 3D. Hands and arms were rebuilt from scratch with `rb_build.py` (old mesh scripts rigfix/paint/pose no longer apply). It now runs in Unity (AssetCheck_20261026) with a reload, captured via `FPHandsSetup.BatchShots`. User cares most about natural joint bends and clean, uncrushed forms, and wants real photo references checked, with proportions measured from them.

**Why:** the work spans several sessions, and five copies of `M1MapPlayer.cs` exist with only the `Codex\AssetCheck_20261026` copy updated, so values drift easily.

**How to apply:** treat the doc as the source of truth, verify values in the scene before relying on them, and keep the Unity hip anchor in sync with Viewmodel_Root frame 1. Related: [[fiveriver-weapon-assets-handoff]].
