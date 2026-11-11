---
name: build-only-when-told
description: "Never run final builds, FBX exports or Unity updates for the Five Rivers hands unless the user says to build in that message"
metadata:
  node_type: memory
  type: feedback
  originSessionId: 29940c15-e5f3-4ec7-88ea-dcae631c60ef
  modified: 2026-11-01T09:58:33.232Z
---

Do not build unless the user explicitly asks. That covers `rb_build.py final`, `rb_export.py`, `rb_reload.py` (it saves the blend and writes the FBX), and copying to or rebuilding in Unity. Read-only checks and preview renders written to the scratchpad are fine.

**Why:** the user said on 2026-11-01 "앞으로 빌드하지 말고 내가 빌드 하라고 할때만 해", after many builds that did not fix the finger joints.

**How to apply:** show previews and wait for the go-ahead. Related: [[finger-joints-first]].
