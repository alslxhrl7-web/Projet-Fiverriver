---
name: korean-everywhere
description: "Write everything the user sees in Korean, including the next-step box (wrap_up recap/ask/buttons) and progress notes"
metadata:
  node_type: memory
  type: feedback
  originSessionId: 8d653813-a617-4d64-af70-80e93f91452f
  modified: 2026-11-07T09:59:17.637Z
---

Use Korean for every user-facing text: chat replies, every short progress/interim line written between tool calls (these slipped into English repeatedly), the task checklist (update_plan step names), and the app's next-step box (wrap_up recap, ask, button labels).

**Why:** On 2026-11-07 the user saw an English recap/question in the next-step box and asked "이런거 앞으로 한글로 물어봐"; earlier they also said "한글로 이야기해"; later "앞으로 모든 설명은 한글로 하고 체크표시도 한글로 적어줘" (the task list was still English); and again "중간설명도 한글로 해줘" because interim narration between tool calls was in English. It slipped AGAIN on 2026-11-07 evening (sound/ADS work, after a context summary) and the user said "그리고 항상 중간 설명도 한글로 하기" — the rule survives summaries; check every single interim line before sending.

**How to apply:** Even when tool schemas or examples are in English, write recap/ask/labels in Korean. Code, paths and identifiers stay as they are.
