---
name: unity-playtest-eyes
description: Use when Claude needs to check a Unity game actually plays, not just compiles. Adds a drop-in PlaytestProbe that records frame rate, errors and screenshots during Play mode or in a build, so Claude can read the results and catch its own bugs. Use for "test the game", "does it work", "check performance", "playtest it".
---

# Give the agent eyes

"It compiles" is not "it works". Claude cannot watch your screen, so give it files it can read.

## Setup (once)

1. Copy [`PlaytestProbe.cs`](PlaytestProbe.cs) into `Assets/Scripts/Debug/` (any folder outside `Editor/`).
2. Add the `PlaytestProbe` component to any object in your main scene (an empty "Debug" object is fine).
3. In **Project Settings > Player > Resolution and Presentation**, turn on **Run In Background**.
   Without it, a build pauses whenever its window loses focus. Automated playtests then freeze or report nonsense timings, and it looks like a game bug. We lost time to this.

## Run a playtest

**In the editor (through MCP):** tick `Run In Editor` on the probe, enter Play mode, wait for the duration, exit Play mode, then read `Playtests/report.json` and look at the screenshots in `Playtests/`.

**In a build (closest to what players get):**
```
MyGame.exe -playtest -playtestSeconds 30 -playtestOut C:/path/Playtests
```
The build quits by itself and writes the same files.

If the game needs input to do anything, add a small bot for the test (a script that presses the main action every second or aims at targets) and enable it only when `-playtest` is on the command line. Keep the bot out of normal play.

## Read the results

`report.json` has: Unity version, platform, average fps, 95th percentile frame time, error count, the first errors, and the screenshot list.

Rules:
- **Any error is a failure**, even if the game "looks fine".
- Frame budget: 16.7 ms for 60 fps, 33.3 ms for 30 fps. Report the p95, not only the average; stutter lives in the p95.
- **Look at every screenshot** and describe it. Check the UI is readable, nothing is missing, and the camera shows the action.
- `ScreenCapture.CaptureScreenshot` writes at the end of the frame. If you change state right after calling it (load a level, reset a round), the picture shows the new state. Wait a frame first. The probe does this for you.

## Report

```
Playtest: build, 30 s, Windows
FPS: avg 136, p95 7.0 ms (budget 16.7 ms) PASS
Errors: 0 PASS
Screens: start (menu readable), action (ball mid-air, HUD ok), end (win panel) PASS
```
