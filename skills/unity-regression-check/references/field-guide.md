# Unity field guide: what changed between Play mode and the build?

Pick the symptom closest to yours. Each section gives you a small experiment and tells you what the result can and cannot prove. The examples are exercises, not benchmark results. They work without a particular game, asset pack or AI model.

- [A good-looking replay hides a gameplay bug](#1-a-good-looking-replay-hides-a-gameplay-bug)
- [A fast object passes through a target](#2-a-fast-object-passes-through-a-target)
- [A character slides or bends badly](#3-a-character-slides-or-bends-badly)
- [The editor looks right but the build looks flat](#4-the-editor-looks-right-but-the-build-looks-flat)
- [The camera loses the action on phones](#5-the-camera-loses-the-action-on-phones)
- [The browser loads but input fails](#6-the-browser-loads-but-input-fails)
- [A sound or effect fires at the wrong time](#7-a-sound-or-effect-fires-at-the-wrong-time)
- [Average FPS looks fine but the game stutters](#8-average-fps-looks-fine-but-the-game-stutters)
- [The download is too large](#9-the-download-is-too-large)
- [Copy a test brief](#copy-a-test-brief)

## 1. A good-looking replay hides a gameplay bug

**Exercise: a coin pickup.** A new slow-motion camera makes collecting a coin feel great. Occasionally the player gets two coins. Before changing collision code, find out whether the second coin exists in the saved score or only on the HUD.

1. Start with a fixed spawn and a single coin. Note the starting balance. Cross the trigger, reset, and repeat. Walk past without touching it. Finally, collect it after a restart.
2. For each attempt, record a run ID, pickup ID, physics tick, rendered frame, trigger entry, reward grant, balance, HUD update and sound. Use separate IDs for different attempts. A physics tick and a rendered frame need not line up.
3. Play the same sequence with the camera effect off and on. Keep the input sequence fixed relative to the simulation. Then play normally to check whether the change affected the controls.

**Interpretation:** Two trigger entries but one reward? Inspect child colliders before changing the reward code. One entry but two grants? Check duplicated listeners, especially after scene reload. One grant and two HUD updates? Inspect presentation bindings. Correct until restart? Check persistence and reset order.

**Pass:** one grant per eligible pickup, none on a miss, no extra grant on replay, and a correct balance after reload. A cinematic capture alone tests none of these.

## 2. A fast object passes through a target

Use a sphere and a thin wall in a duplicate scene. Show colliders in Unity’s Physics Debugger. Test a clean hit, a graze and a clear miss from the same starting position. Log the positions on either side of the expected contact and the collision callback.

- **No contact at any speed:** check collider alignment, trigger vs collision callbacks, layer matrix, and which object owns the Rigidbody. Verify the objects belong to the same physics scene.
- **Fails only at speed:** estimate travel per physics step: `speed × fixedDeltaTime`. A 30 m/s projectile travels 0.6 m per 0.02 s step. This warns of possible tunneling; it does not prove it. Try a supported continuous collision mode on the fast body and repeat the miss. Profile before changing the global timestep.
- **Callback correct but image wrong:** compare Rigidbody position, rendered Transform and visible mesh pivot. Check interpolation and whether another script writes the Transform after physics. Interpolation can smooth motion; it cannot create a missing collision.

Repeat at two render rates without changing the fixed timestep. A change in outcomes is a reason to inspect when input is sampled and consumed. Do not assume identical physics across devices just because the seed is fixed.

## 3. A character slides or bends badly

Run the same clip on the original and replacement character. Keep the camera, floor, speed and animation state fixed. Inspect normal speed first, then step through the plant, weight shift and release from the side.

- **Both characters slide:** compare the distance the root travels during one stride with the distance the movement controller requests. Temporarily disable one source of translation at a time in a test scene. Check root motion, navigation and scripts.
- **Only the replacement slides:** check import units, Avatar mapping, reference pose and sole height. Measure a planted foot relative to its support surface, not the screen. On a moving platform, measure in platform space. Exclude intentional sliding and the lift phase.
- **Only a quality tier bends badly:** inspect the imported mesh’s retained weights, active `QualitySettings.skinWeights` and `SkinnedMeshRenderer.quality`. Raising the runtime limit cannot recover weights already discarded during import. Compare duplicate imports before re-exporting the character.
- **A held prop clips through the hand:** check the socket and prop axes first, then inspect the actual mesh before, at and after contact. A correct bone marker does not guarantee clear fingers. Disable constraints one at a time to find the last system writing the pose.

Before buying or commissioning more characters, ask for one sample prefab with a bind pose, bone map, units, materials, LODs and usage rights. Test an extreme pose and a camera-distance change. A good portrait won't tell you whether the silhouette survives gameplay.

## 4. The editor looks right but the build looks flat

**Observed failure:** an effect visible in editor captures vanished in an exported player. The shader was only reachable by an editor-only path. Giving the build a runtime reference restored the effect. This is one cause, not a universal fix.

1. Capture the same camera, time of day and resolution. Confirm the player actually loads the scene you edited. Check the active quality level and render pipeline asset on the target platform.
2. In a development build, log whether the material and shader resolve and whether the shader is supported. Compare a frame with the effect enabled and disabled. If neither changes the image, verify the active camera and render pass before tuning colors.
3. **Missing shader:** check the build log and asset dependencies. Prefer an explicit reference from a material or serialized field on an included asset. A name passed to `Shader.Find` is not an asset dependency.
4. **Shader present, wrong variant:** compare the material keywords and stripping settings for that target. Preserve the needed variant narrowly. Avoid putting every shader into Always Included Shaders as a permanent fix.
5. **Only some surfaces are wrong:** inspect shared materials and atlas regions. A color adjustment meant for fabric can recolor unrelated pixels. Test a masked material on a copy before repainting textures.

Rebuild, serve the new output, verify the build identifier and repeat the capture. If the effect returns, measure its cost on the target hardware separately.

## 5. The camera loses the action on phones

Test the same action in a wide view, a tall view and a short landscape view. Include the extremes: jumping, moving against the edge, and opening the HUD during motion.

For an automated framing check, project the essential points with `Camera.WorldToViewportPoint`. Reject points behind the camera (`z <= 0`). For a full-screen camera, `x` and `y` should be in `[0, 1]` before allowing for HUD margins. For a split viewport, convert through the camera’s pixel rect and compare in the same coordinate system as the safe area.

**Don't stop at a center point.** Check the extremities and the object the player needs to see. A projected point can still be behind a wall or underneath a button. Save the first failing frame, then inspect the preceding motion to see whether follow lag, camera bounds or the UI caused the loss.

If a distant object becomes hard to see, test contrast or a separate visual marker before changing the collider. Repeat the edge miss to confirm the hit area stayed the same.

## 6. The browser loads but input fails

Start with the first failed request or exception. Test the default Unity Web template and your custom page using the **same build**. This isolates the page from the game.

- **Loading stalls:** inspect status, MIME type, `Content-Encoding` and response body for the data, JavaScript and WebAssembly files. A 200 response containing the site’s HTML fallback is not a valid `.wasm` response.
- **Keyboard works, touch fails:** log one gesture at the browser event, canvas, Unity input action and game-state transition. The first missing step narrows the fault. Check canvas ID, focus, overlays and default scrolling. Do not disable all page gestures to fix a single control.
- **Rotating the phone causes a jump:** compare the canvas CSS rectangle and backing buffer before and after resize. Convert pointer coordinates relative to the current rect, account for the Y-axis convention once, and cancel an interrupted action on lost focus.
- **Permission-dependent controls:** test allow, deny, interruption and recovery. No input should mean no action. A synthetic input verifies downstream logic only. It does not test a real sensor, browser permission flow or end-to-end latency.

Use a local server on a different port from your editor bridge. Keep screenshots and logs local; avoid recording personal camera frames.

## 7. A sound or effect fires at the wrong time

Choose a clean impact, a weak impact and a miss. Run each with effects off, then on. Record the gameplay event, audio request and visible effect separately. An animation reaching its impact frame does not prove the object hit anything.

- If the miss plays the impact sound, check which event triggers it. A motion sound can play on a miss; a contact sound should require contact.
- If the correct request happens once but two sounds play, check duplicate sources, animation events and listeners after restart.
- If it sounds right in the game but wrong in the shared clip, compare the live mix, raw capture and final export on the same speaker. A timestamp for `Play()` is not a measurement of when a listener heard the sound.

Try identifying the three cases with the screen hidden, first on headphones and then on a phone speaker. If they blur together, isolate the attack of the sample before adding volume or more layers.

## 8. Average FPS looks fine but the game stutters

Use the included `PlaytestProbe` in a standalone test build. Save each run to a fresh folder. Example for PowerShell, with the probe already in the scene:

```powershell
.\MyGame.exe -playtest -playtestSeconds 30 -playtestOut "$PWD\run-a"
```

Repeat with `run-b` after changing one thing. Exercise the same scene and inputs; the probe does not play for you. Check `report.json` and open the screenshots. Compare `avgFps`, `p95FrameMs`, `errors` and `firstErrors` across repeated runs.

**Example, not a measurement:** at a 60 fps target, a frame has about 16.7 ms. An average of 62 fps with a p95 of 29 ms still means some frames take far longer than the budget. A good p95 can also hide a rare freeze. Inspect the longest frame in the Unity Profiler.

- The probe samples Unity frame intervals and skips the first 30 samples on longer runs. Measure cold start separately. It does not separate CPU and GPU time. Screenshot capture itself can cause spikes; repeat with `shotsAt` empty for a timing-only comparison.
- Compare a spike with the Profiler timeline. Look for managed allocations and collection, synchronous loading, or expensive rendering passes. Lower only the render resolution for one trial. Improvement suggests pixel cost deserves investigation; it does not identify the exact shader.
- Test on a physical device at startup and again after sustained play. Record device, power mode, resolution and quality. A desktop browser resized to a phone is a layout test. Use a development build to diagnose and a release build to confirm.

## 9. The download is too large

In a clean browser session, record transferred bytes by file and time to first accepted input. Separate the engine code, game data and optional downloads. Repeat with a warm cache and label it separately.

If data dominates, inspect the Unity build report for the largest included assets. Test one smaller texture import or remove one unused dependency in a copy. Rebuild and compare transferred bytes, startup time and the gameplay camera image. Changing compression settings alone may barely move already compressed data. Download size and runtime memory are different measurements.

## Copy a test brief

```text
Symptom: after respawn, collecting one coin sometimes adds two.
Control: last good build, same save, same route, same input timing.
Change: only the new pickup camera.
Cases: collect twice from reset, near miss, restart and collect, replay.
Evidence: first differing event, balance before/after, screenshots, errors.
Reject if: a miss awards anything or replay changes the saved balance.
Report: what you ran, what you observed, and what still needs a device.
```

Keep reports outside the published game and out of public issues until reviewed. Share a minimal reproduction with primitives, a redacted log and the failing condition. Leave private assets, account IDs, credentials and unrelated source out.

### Unity references

[FixedUpdate](https://docs.unity3d.com/6000.0/Documentation/ScriptReference/MonoBehaviour.FixedUpdate.html) · [Skinned Mesh Renderer](https://docs.unity3d.com/6000.0/Documentation/Manual/class-SkinnedMeshRenderer.html) · [Shader.Find](https://docs.unity3d.com/6000.0/Documentation/ScriptReference/Shader.Find.html) · [WorldToViewportPoint](https://docs.unity3d.com/6000.0/Documentation/ScriptReference/Camera.WorldToViewportPoint.html) · [Profiler](https://docs.unity3d.com/6000.0/Documentation/Manual/Profiler.html)
