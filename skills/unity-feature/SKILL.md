---
name: unity-feature
description: Use when building any new mechanic, system or scene change in a Unity project. Runs one feature through plan, build, compile gate, Play-mode check with a screenshot, and commit. Use for "add a feature", "build the jump", "make enemies spawn", "implement scoring".
---

# One Unity feature, done properly

Build exactly one feature. Do not start a second one in the same run.

## 1. Understand
- Read `AGENTS.md` and `DESIGN.md` if they exist.
- Preserve a working checkpoint and note the starting scene, camera and controls. Use local placeholders first. Do not purchase, generate paid assets, upload private files or publish without explicit approval.
- Restate the feature in one sentence and the **done when** check. If the user gave none, propose one that can be seen in Play mode, and use it.

## 2. Plan (show it before writing code)
- Files to create or change (C# scripts, ScriptableObjects, prefabs, scenes).
- Scene objects and components to add or change through the Unity MCP tools.
- Tuning values that belong in a ScriptableObject instead of code.
Keep the plan to 10 lines. For anything touching more than 3 scripts, wait for the user to confirm.

## 3. Build
- Write scripts first. Each script must be complete and compile before it is saved into `Assets/`. For large changes, draft outside the project and copy in when complete.
- Prefer prefabs over one-off scene objects. Prefer ScriptableObjects for numbers a designer will tune.
- Use the new Input System unless the project already uses the old one.
- Then wire the scene through MCP: create objects, add components, assign references.

## 4. Compile gate
- Read the Unity console. 0 errors is required. Fix warnings you introduced.
- If the editor is compiling, wait and read again. Never move on while compile errors exist.

## 5. Look
- Save your scene changes before entering Play mode. Exercise the feature, try the input that should not trigger it, then retry from reset. Capture the Game view and relevant state changes. Exit Play mode.
- Label simulated inputs and untested controls. If you cannot run the editor, give manual steps and stop before declaring success.
- Describe what the screenshot shows and whether the **done when** check passed. If it did not, fix and repeat steps 4 and 5. Stop after 3 failed attempts and report what you tried.

## 6. Commit
- When commits are authorized, commit only the tested feature's files with a descriptive message: `Add charged throw (ThrowController, ThrowSettings)`.
- If you learned a project rule (a gotcha, a convention), add one line to `AGENTS.md`.

## Report
Feature, files changed, done-when result, screenshot description, commit hash, and any tuning values the user should try changing.
