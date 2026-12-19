# AGENTS.md (Unity project)

Codex reads this file at the start of every session. Edit the top section for your game. Keep the whole file under about 200 lines.

## This project

- Game: <one line: what it is and why it is fun>
- Design doc: `DESIGN.md` (read it before building any feature)
- Unity: 6000.x, URP, new Input System
- Main scene: `Assets/Scenes/Main.unity`
- Target platforms: <web / Android / iPhone / PC>

## How we work

- One feature at a time: plan, build, compile gate, look (Play mode screenshot), commit.
- Save a working baseline. Test the intended action, a deliberate miss and a retry from the same start. A screenshot proves appearance, not input or sound.
- Use local primitives first. External generation budget: $0. Ask for approval before spending, uploading project data or publishing. Quote the total cost including retries.
- Ask before changing more than 3 scripts in one step.
- Commit after each working feature with a message that names it.

## Unity rules

- **Never save half-written C# into `Assets/` or `Packages/`.** Unity recompiles on every save; one broken file stops the whole project and the editor tools. Draft large changes outside the project and copy them in when they compile.
- Wait for the editor to finish compiling before using editor tools. Read the console after every script change. 0 errors before moving on.
- Do not edit `.meta` files, `Library/`, `Temp/` or `ProjectSettings/` by hand unless asked.
- Prefer prefabs for anything placed more than once. Prefer ScriptableObjects for any number a designer will tune.
- Use the new Input System (`UnityEngine.InputSystem`).
- Physics: move Rigidbodies with forces or `MovePosition` in `FixedUpdate`, not by setting `transform.position`.
- Use `Time.unscaledDeltaTime` for UI and camera effects that must run during slow motion or pause.
- Put editor-only code in an `Editor/` folder so it is excluded from builds.

## Seeing the game

- Game view screenshot after every visible change. Describe what you see.
- Read the console for errors and warnings, not just the compile result.
- If something looks wrong, say so. Do not claim it works without looking.
- Label human play, scripted tests and concept video separately. Report what is untested. Leave the scene path, controls, checkpoint and steps to reproduce any remaining failure.

## Lessons learned

Add one line each time Codex makes a mistake twice, with the date.

- <date>: <rule>
