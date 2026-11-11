---
name: unity-sound-on
description: Keep Unity audio ON during Play/checks (user overrode the repo's "무음" rule on 2026-11-07)
metadata:
  type: feedback
---

When entering Play mode or running in-editor checks for 다섯개의강, do not set `EditorUtility.audioMasterMute = true`; leave sound on.

**Why:** On 2026-11-07 the user said "소리도 켜놓고" while I was capturing Play-mode comparisons with audio muted (the repo AGENTS.md says Unity checks should be silent). The latest user instruction wins.

**How to apply:** Remove mute calls from capture/route scripts; if the editor is muted, unmute it. Mention in the log that checks now run with sound. Related: [[fiveriver-otherpc-continue-20261106]].
