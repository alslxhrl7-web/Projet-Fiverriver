---
name: fix-until-nothing-left
description: "For the Five Rivers hands, keep fixing leftovers in previews until none remain instead of reporting them and stopping"
metadata:
  node_type: memory
  type: feedback
  originSessionId: 29940c15-e5f3-4ec7-88ea-dcae631c60ef
  modified: 2026-11-01T13:57:42.183Z
---

When a fix leaves or creates a visible problem, keep working on it in previews before talking to the user. Report only what could not be solved after real attempts, and say why.

**Why:** on 2026-11-01 the user said "남은거 생기면 생기지 않을때까지 계속 건들여", after several reports that listed leftovers and stopped.

**How to apply:** this does not lift the no-build rule: see [[build-only-when-told]]. Also see [[fix-before-reporting]].
