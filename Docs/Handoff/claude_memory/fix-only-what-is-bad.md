---
name: fix-only-what-is-bad
description: "On the Five Rivers hands, change only the part that looks wrong and leave parts that already look fine untouched"
metadata:
  node_type: memory
  type: feedback
  originSessionId: 29940c15-e5f3-4ec7-88ea-dcae631c60ef
  modified: 2026-11-01T14:44:28.682Z
---

Change only the part that looks wrong. Do not touch what already looks fine, and do not make changes that affect the whole hand to solve a local problem.

**Why:** on 2026-11-01 the user said "괜찮은거 냅두고 안좋은것만 수정해야지 다 수정해버리면 어떻해", after a "더 수정해" request got changes across all fingers and a rewritten pose.

**How to apply:** before an edit, name the one spot it targets and check whether it also changes other poses or fingers. If a trial does not help, revert it. Keep the last good state so it can be restored. This narrows [[fix-until-nothing-left]], and [[finger-joints-first]] still applies.
