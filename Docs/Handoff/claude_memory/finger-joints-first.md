---
name: finger-joints-first
description: "On every first-person hand fix, check finger joints up close and measure their angles before reporting, even if the fix was elsewhere"
metadata:
  node_type: memory
  type: feedback
  originSessionId: 29940c15-e5f3-4ec7-88ea-dcae631c60ef
  modified: 2026-11-01T08:08:03.105Z
---

Whenever the Five Rivers hands are changed, inspect the finger joints in close-up renders and measure each joint's bend, for every pose including the reload, before reporting.

**Why:** the user said on 2026-11-01 that the finger joints keep looking wrong and must always get attention. General views hid this, and fixes to other parts left the joints unaddressed.

**How to apply:** render finger close-ups, report MCP/PIP/DIP angles per finger, and compare with a real hand photo. Do not build until a preview shows the fix (user, 2026-11-01). Related: [[fiveriver-hands-viewmodel]], [[fix-before-reporting]].
