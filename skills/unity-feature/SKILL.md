---
name: unity-feature
description: Use when building any new mechanic, system or scene change in a Unity project. Runs one feature through plan, build, compile gate, Play-mode check with a screenshot, and commit. Use for "add a feature", "build the jump", "make enemies spawn", "implement scoring".
argument-hint: "<feature> [done when: <how we know it works>]"
---

# One Unity feature, done properly

Build exactly one feature. Do not start a second one in the same run.

## 1. Understand
- Read `CLAUDE.md` and `DESIGN.md` if they exist.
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
- Enter Play mode, exercise the feature (simulate input or let physics run), take a Game view screenshot, exit Play mode.
- Describe what the screenshot shows and whether the **done when** check passed. If it did not, fix and repeat steps 4 and 5. Stop after 3 failed attempts and report what you tried.

## 6. Commit
- Save the scene. Commit with a message naming the feature: `Add charged throw (ThrowController, ThrowSettings)`.
- If you learned a project rule (a gotcha, a convention), add one line to `CLAUDE.md`.

## Report
Feature, files changed, done-when result, screenshot description, commit hash, and any tuning values the user should try changing.
