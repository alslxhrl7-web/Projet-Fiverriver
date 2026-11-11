---
name: auto-check-long-tasks
description: "For long-running jobs (Varco 3D runs, Blender bakes/renders), poll for completion automatically and send a notification when done"
metadata:
  node_type: memory
  type: feedback
  originSessionId: 13aea395-c7f6-4473-b0e9-3e6c84dc65f8
  modified: 2026-10-21T16:02:04.972Z
---

When a long job is running (Varco 3D generation, Blender bakes, renders, exports), keep checking for the result automatically instead of waiting to be asked, and send a PushNotification as soon as it finishes or fails.

**Why:** The user said "항상 결과 나왔는지 자동으로 확인하고 알림 울려" after repeatedly having to ask "결과 나왔는지 확인해줘".

**How to apply:** Start a background waiter (Bash run_in_background with an until-loop on a marker file / status) right after kicking off the job; on completion, verify the output and push a one-line notification with the outcome.
