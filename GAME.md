# GAME.md — Build one playable moment in Unity

Give this file to Codex with GPT-6.3 Astra, a rough idea and one picture or short clip you have permission to share. You can also follow the steps yourself. The goal for the first session is a small build you can win, lose and immediately try again.

This is an original Unity guide inspired by [PJ Accetturo’s article](https://x.com/PJaccetturo/status/2133321658165539088), [his GAME.md](https://gist.github.com/theatlas-hub/3b0c9acff4ae13ce65025151faa184ae) and the creators linked below. Their examples use different tools and engines. Their budgets and timelines are not estimates for your game.

## Give this to Codex

Copy this file to the Unity project root beside `Assets/`. If you already have a `GAME.md`, keep it and save this as `UNITY-GUIDE.md` instead. Use the name you saved in the prompt. Keep project rules in `AGENTS.md` and your own design decisions in `DESIGN.md`. The example below is a teaching aid, not a request to change an existing game.

**New project:** replace the brackets before sending.

```text
Read GAME.md. My game is [one-sentence idea] on [device].
The satisfying moment is [action and consequence]. The player uses [controls].
Show me the smallest scene that can prove this. List what you will leave out.
Build it with local primitives and existing packages. No paid services, asset
uploads or publishing. Keep a working checkpoint. Let me win, fail and retry.
Give me the controls, the scene to open and one thing to judge while playing.
If you cannot run Unity, say so and give me the exact manual checks.
```

**Existing game:** attach a short capture or describe how to reproduce the problem.

```text
Read GAME.md. At [timestamp] I expected [A], but saw [B].
Reproduce that moment before editing. Show which event or frame first differs
from the intended behavior. Keep the original. Try one reversible local fix.
Compare both versions with the same input and camera, then try the opposite
input. Tell me what still fails. Spend nothing on generation or cloud services.
```

If you install the toolkit, use `/skills` to find `first-game-coach` for scoping, `unity-feature` for one change, and `unity-regression-check` for comparisons. These prompts also work without the plugin. A text prompt alone does not connect Codex to the Unity Editor.

## Worked example: the last light in the sky

Imagine a city floating above a storm. A crane operator is trying to lower the last working battery into a lighthouse on a drifting island. The interesting decision is **when to release the battery**. The city can wait.

### 1. Decide what the player must see

Start with a side-on camera, a suspended yellow cube, a dark gap and a moving landing pad. Put the pad, battery and drop path in the same frame. Draw a white stripe on the landing surface. The player should be able to tell whether the battery will land without reading a tutorial.

Save a still from the gameplay camera. Shrink it to the target phone size and ask someone to point at the destination. If they point at the bright skyline instead, adjust the big shapes and contrast. More windows won't fix it. Keep that view as a reference when you add the rest of the city.

**Try it elsewhere:** for a flying game, prove one turn through a gate with the exit visible. For a stealth game, prove one guard, one shadow and one escape route.

### 2. Research the decision, not the genre

Ask a narrow question: *Should dropping a load from a moving crane preserve its sideways speed?* Compare release from rest with release during travel. Watch the first few frames after release. Try both versions locally and see which one lets a player predict the landing.

```text
Find one public developer explanation of [specific behavior]. Link the exact
section or timestamp. Separate what the creator says from what the clip shows.
Give me a tiny Unity experiment that distinguishes two plausible explanations.
Do not import third-party code or assets. If you can't open the source, say so.
```

For reference, compare [Shikhar’s city preview](https://x.com/xikhar/status/2131710174582960467) with [his detailed brief for a different project](https://gist.github.com/xikhar/4ebdb9a8e5d01f2ada942dedaefcf525). A preview helps you choose a look. A brief helps you decide what to build and what to exclude.

### 3. Approve a single design before making variations

For the crane, draw the hook open and closed. Mark the attachment point, the clearance around the battery, the hinge and the size relative to the pad. Ask for front and side views at the same scale. Correct the brief before asking for a mesh.

For a character, do the equivalent with a silhouette, neutral pose and one difficult movement. Put the same action on a mannequin and the dressed character. If both slide, inspect movement and root motion. If only one does, check scale and retargeting before paying for new art. See [Başak’s design process](https://x.com/basakzsy/status/2132809891873972561) and [the motion comparison around 2:31](https://x.com/xingbugengming/status/2132675707956605370).

### 4. Make the cheap version playable

In a new test scene, make `Crane`, `Battery`, `Pad` and `FailZone` from primitives. Keep the art as children of these gameplay objects. Use simple colliders. Start without wind, rope simulation or camera shake.

1. **Aim:** A/D moves the crane horizontally within bounds. Space releases the battery once. R resets from any state. Use the project's input system. Consume a press once, even if several physics steps occur during one rendered frame.
2. **Drop:** give the battery a Rigidbody. During transport keep it kinematic; on release detach it while preserving its world pose, switch to dynamic and apply the chosen release velocity. Move the pad with a kinematic Rigidbody in fixed steps.
3. **Judge:** count a win only when the battery settles on the upper face inside the marked region. A side scrape is not a delivery. Falling into the fail zone loses the round. Resolve a round once, even if multiple colliders report contact.
4. **Retry:** restore the starting pose, velocities, attachment, pad phase, score for this round and camera. Clear pending input. Make sure resetting halfway through a fall cannot award the next round a win.

Run these tests before adding art:

- Drop directly onto a stationary pad twice. Each round turns the light on exactly once.
- Release too early. The battery falls, the beacon stays dark, and retry works.
- Brush the side, hold Space, and press reset in midair. No duplicate drop or delayed reward.
- Turn pad movement on. From the same start, changing your release time must change the outcome.

**Stop here if it isn't fun.** Let someone try without instructions. If they cannot tell why they missed, try a better shadow or pad marker. If they always win, change the pad travel before adding hazards. Keep the test scene as a fast way to check future art swaps.

### 5. Make one spectacular effect tell the truth

Add a moving beam through the storm when the delivery succeeds. Drive the light, audio cue and score from the same confirmed result. Use a cheap cone mesh or a lit patch first. Disable the effect: the same drop should still win. Force a miss: the beam must stay off.

[Kevin Ngo’s harbor breakdown, around 0:49](https://x.com/kevin_t_ngo/status/2132492085748265166) illustrates the distinction between motion that affects the object and small details that sell the surface. For the crane, the actual pad position must agree with collision. Decorative fog can move independently.

When the scene feels lifeless, leave the controls alone for five seconds. Pick **one** background change, such as a passing cloud shadow. Study [Gökay Aydoğan’s shader examples](https://github.com/gokayfem/glsl-studies) for ideas. Check that the effect doesn't hide the pad. Test the exported build, not just the editor.

### 6. Price the rejected versions too

The default budget for external generation is **$0**. Use local modeling, existing assets or primitives first. Before using a paid tool, request a quote and explicit approval. Do not enable auto-reload or upload private project files.

```text
Asset and reason a local version is insufficient:
Provider, model, settings, unit price, currency and date checked:
One attempt / likely number of attempts / hard total cap:
Inputs leaving this machine and rights to use the output:
What counts as accepted in Unity:
Fallback if rejected or over budget:
```

Example arithmetic only: a $0.40 attempt with a four-attempt cap is $1.60 before cleanup, storage or other services. A timeout is not evidence that a job failed. Check its original request ID and billing status before retrying. Stop if the status is unknown.

Review [Space Hoops](https://github.com/kevintngo/space-hoops) for the work between generation and an in-game asset. For each candidate, check pivot, scale, materials, collision and frame time at the actual camera distance. Reject a beautiful hook if swapping it in breaks the drop.

### 7. Give the player control and prove it

Label every clip **playable capture**, **scripted engine capture**, or **concept video**. If it mixes modes, identify the transitions. [Low Sun](https://github.com/lovisdotio/low-sun) is a useful example of separating a demo from driving.

Hand someone the build. Ask them to drop early, then retry and land it. If the camera takes over and delivers the battery regardless, it's a demo. Watch the actual exported clip with sound; an audio event in a log does not prove the mix made it to the file.

Only then expand. First add a second island with a different motion pattern. Then try wind. Save one change per checkpoint so you can tell which one made the game worse.

## Before leaving Codex to work unattended

```text
Work only on the agreed scene and acceptance test. Keep the last playable
version intact. Stop on missing permission, a paid step, or two failed fixes
for the same symptom. Do not publish, purchase, or upload project files.
Leave HANDOFF.md with: Unity version, scene, controls, how to run, checkpoint,
tests actually run, evidence paths, known failures and the next small test.
If blocked, leave the blocker, not a claim of completion.
```

When you return, open the checkpoint from a fresh session and try the failure first. The handoff worked if you can reproduce it without reading the chat.
