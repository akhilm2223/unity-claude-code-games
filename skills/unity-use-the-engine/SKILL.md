---
name: unity-use-the-engine
description: Use before building any system in Unity (camera, physics, UI, audio, effects, AI movement, input, tuning, save data). Stops Claude from hand-writing what Unity already ships, and picks the built-in system instead. Use for "add a camera", "make enemies move", "add effects", "add UI", "how should I build X in Unity".
---

# Use the engine, do not rebuild it

The reason to build in Unity instead of the web is that Unity already ships the hard systems. Coding agents trained mostly on web code tend to hand-roll them (a custom camera script, custom pathfinding, custom tweening, custom sound mixing). That is slower, buggier and worse.

Before writing a new system, check this table. Use the built-in option unless there is a clear reason not to, and say which one you picked.

| Need | Use this (built in or official package) | Do not |
|---|---|---|
| Camera follow, framing, shake, cutscene cameras | **Cinemachine** (`com.unity.cinemachine`): follow, look-at, impulse for shake, blending between cameras | Hand-write a smoothing camera script |
| Physics feel (bounce, friction) | **Physics Materials**, Rigidbody interpolation, Continuous collision for fast objects | Fake bounce in code |
| Enemies walking around obstacles | **AI Navigation** (`com.unity.ai.navigation`): NavMesh Surface + NavMesh Agent | Write A* yourself |
| Input (keyboard, mouse, gamepad, touch) | **Input System** with an Input Actions asset, so one action works on every device | `if (Input.GetKey(...))` everywhere |
| Particles, sparks, dust, trails | **Particle System** (or VFX Graph on URP/HDRP for large counts) | Spawn and move GameObjects per particle |
| Look: color, bloom, vignette, depth of field | **URP Volume** post-processing (Global Volume + overrides) | Custom shaders for basic grading |
| Sound mixing, ducking, volume sliders | **Audio Mixer** with groups and exposed parameters | Set `volume` on every source by hand |
| Sequenced moments (intro, victory, cutscene) | **Timeline** | Long coroutines with waits |
| Numbers designers tune | **ScriptableObject** assets, edited in the Inspector | Constants in code |
| Reusable objects | **Prefabs** and prefab variants | Copy-pasted scene objects |
| Menus and HUD | **UI Toolkit** (or uGUI if the project already uses it) | IMGUI `OnGUI` for shipped UI |
| Loading lots of content | **Addressables** once the build gets big | Everything in `Resources/` |
| Why is it slow | **Profiler** and **Frame Debugger** | Guessing |
| Quality per device | **Quality Settings** levels + URP asset per level | Custom detection code first |

## How to apply

1. Name the built-in system you will use and why, in one line, before writing code.
2. If the package is not installed, install it through the Package Manager (or the MCP package tool) and wait for compile.
3. Configure it through components and assets in the editor (via MCP) as much as possible. Write code only for the game-specific part.
4. **Check the API against the installed version.** Your training data is full of old Unity APIs. Before using an API you are not sure about, look it up for the project's Unity version (the MCP docs or reflection tools if available, or the Unity docs for that version), and treat new console warnings about obsolete APIs as errors to fix.

## When hand-writing is right

- The built-in system cannot do what the design needs, and you checked.
- It is a tiny one-off (a 10-line script) and adding a package would be heavier than the code.

Say which case applies.
