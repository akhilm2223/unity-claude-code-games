---
name: unity-regression-check
description: Compare two Unity builds or reproduce a gameplay, animation, input, rendering or performance regression. Use for "it broke on mobile", "only happens in the build", or "did this change gameplay?". For a single build smoke test use unity-playtest-eyes instead.
---

# Find the first difference

Start read-only. Do not install packages, change quality settings, switch branches, overwrite a build or change the game to make a test pass. Ask before making a change outside the requested scope.

1. State the symptom, the last known good version, and one rule that should stay true. If only one version exists, capture it as the baseline. Do not invent a before/after result.
2. Pick one small action that exposes the issue. Read the relevant section of the [field guide](references/field-guide.md). State the **first observable difference** you expect if your hypothesis is right, and what would disprove it.
3. Record the build ID, platform/device, resolution, quality level, render pipeline, scene, camera, input source, physics timestep and starting state. Keep them fixed except for the one variable under test. Save runs in separate fresh folders outside Assets. Do not capture personal data.
4. Run a success twice from reset, a deliberate failure and a retry. Record input, state changes, visible result, sound and score separately. If the two baseline successes disagree, report the variation before attributing a difference to the change. If you can't run Unity or exercise the input, return the exact manual steps and mark the result untested.
5. Repeat on the candidate. Align captures by the event, not the video start. Compare the events before comparing the images. If a new build looks better but changes the rules, report both. If using PlaytestProbe, check the report **and** the files it names. It does not drive input or verify outcomes.
6. If asked to fix the problem, make one reversible change at the first divergence. Rerun the same cases, including the failure. Keep the original evidence.

## Return

- **Verdict:** reproduced / not reproduced under these conditions / inconclusive.
- **First difference:** event or frame, expected vs observed, and the evidence path for each run.
- **Unchanged behavior:** success, repeat, failure and retry. Note any duplicate events.
- **Limits:** actual player input vs simulated input, build vs editor, real device vs resized viewport. List any missing checks.
- **Next test:** the cheapest change or observation that would distinguish the remaining causes.
