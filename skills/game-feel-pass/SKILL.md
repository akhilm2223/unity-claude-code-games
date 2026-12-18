---
name: game-feel-pass
description: Use when a Unity game works but feels flat, floaty or unsatisfying. Adds game-feel techniques one at a time (anticipation, hit-stop, camera shake, sound, particles, slow motion, easing, feedback numbers) with tunable values, checking each in Play mode. Use for "make it feel better", "add juice", "it feels flat", "game feel".
---

# Game feel pass

Feel is tuned, not coded. Build each effect as a small system with its numbers in a ScriptableObject (for example `FeelSettings`), so the user can tune it in the Inspector.

## 1. Find the moments
Read `DESIGN.md` and play the game (or read the core scripts). List the 3 most important moments: the main action, the main impact, the win. Effects go on those first.

## 2. Add effects one at a time
For each, implement, compile, check in Play mode with a screenshot, then move to the next. Suggested order:

| Effect | Starting values |
|---|---|
| Sound on every action, pitch varied +/- 8% | volume tuned so the main impact is loudest |
| Camera shake on big impacts, decaying | 0.1 to 0.3 units, 0.15 to 0.3 s, scaled by impact strength |
| Hit-stop on the biggest impact | 40 to 80 ms of `Time.timeScale` near 0, then restore |
| Particles where things hit | short burst, 10 to 30 particles, matches surface color |
| Anticipation before the main action | 0.1 to 0.2 s wind-up (scale, glow or pull-back) |
| Slow motion on the key moment | 0.3 time scale for 0.5 to 1.0 s, eased back |
| Eased UI | score text scales to 1.3 and settles over 0.2 s |
| Feedback numbers | "+100" rises and fades at the point of reward |

Use unscaled time for anything that must keep running during hit-stop or slow motion (UI, camera shake).

## 3. Guardrails
- Big effects only for big moments. If everything shakes, nothing feels big.
- Every effect can be turned off from `FeelSettings`, so the user can compare with and without.
- Do not add art or new mechanics in this pass.

## Report
For each effect: what it is attached to, the settings asset and fields to tune, and one line on how it looked in Play mode.
