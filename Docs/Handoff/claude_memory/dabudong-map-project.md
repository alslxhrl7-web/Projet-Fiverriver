---
name: dabudong-map-project
description: "Dabudong (1950) environment map built in Blender; where files are, how to rebuild, current quality and what's left"
metadata:
  node_type: memory
  type: project
  originSessionId: 13aea395-c7f6-4473-b0e9-3e6c84dc65f8
  modified: 2026-10-23T12:24:41.280Z
---

Map workspace: `C:\Users\나민재\Documents\poject\Fiveriver\Dabudong_Map\` (outside git repos).
Rebuild: carve_assets.py -> make_foliage.py -> build_map.py (shared values in scripts/dabudong_common.py) (`render res=60 spp=32 cams=CAM_X`), output `Dabudong_Map.blend`, QC renders in `qc\map\`.

Rules from the user: environment only (no people/guns/bodies/fire), Blender-only (no Unity/game runs/captures/new Varco runs), PushNotification ONLY when the map is commercial-quality or the before/after is clearly visible. Not notified yet.

**Why:** [[auto-check-long-tasks]] is overridden by this "don't call me until it's done" instruction.

State (latest): ridge rock now warm brown (rock_face_03, tint hue must stay 0.5 - hue 0.04-0.07 turns it blue/cyan). Paddy tint fixed to neutral (dry_mud_field_001), reads sage green with faint plot variation. Remaining: sandbags look blue-grey in shade, mountain surface still CG-smooth, paddy plots weak, WORKLOG not updated. Not commercial-grade by self-check; user NOT notified.

Unity port: export_unity.py writes to guide repo Assets/_Project/Art/Dabudong (uncommitted there); importer at Assets/_Project/Scripts/Editor/DabudongEnvImporter.cs (duplicate Assets/Dabudong_Env removed 2026-10-30). Scene Dabudong_Env.unity generated 2026-10-25.
Team repo delivery (2026-10-30): committed a82e420 `10.30/Art/DabudongEnvBlenderMap` on art branch of jinsu-lee-code/fiveriver (local: Documents/poject/My project/fiveriver), at five_river/Assets/_Project/Art/Maps/Dabudong_Env + Docs/Art/DabudongEnv_20261030. Not pushed. Not verified in Unity 6000.3 (team engine). Team rules: new map out of scope / 10-30 freeze / art branch no code — user chose to deliver anyway.

2026-11-07: team repo main pulled to 3dc3d73 (11.05 demo merge, made on another PC). This PC's uncommitted Dabudong_Env scene/prefabs, hand variants, CorrectedM1 anims were judged superseded and kept OUT of main; preserved on branch `backup/local-work-20261107` and in `Documents\poject\conflict_backup_20261107\` (README there explains each item). 11.05 uses ImportedMapSetup + RefinedM1Setup instead.
