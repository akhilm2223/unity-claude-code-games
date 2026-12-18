<div align="center">

# Claude Code skills for building games in Unity

**The skills, drop-in tools and hard-won lessons Claude Code does not have on its own: connect it to the Unity Editor, make it use the engine instead of rebuilding it, let it see and playtest its own work, and ship.**

Free and MIT-licensed. Built by [Akhil](https://github.com/akhilm2223), who ships webcam-controlled sports games ([livewebtennis.com](https://livewebtennis.com)).

![Webcam tennis built in Unity](docs/media/demo.gif)

*The game above is built in Unity, with Claude Code working inside the editor.*

**[Never built a game? Start here](docs/00-start-here-beginner.md)** · [Skills](#the-skills) · [Connect Claude Code to Unity](docs/01-connect-claude-code-to-unity.md) · [Agent toolkit](docs/03-the-agent-toolkit.md) · [Lessons](docs/04-lessons-from-real-sessions.md) · [First game guide](docs/02-build-your-first-game.md)

</div>

---

## Why this exists

I built games on the web for a long time. My one big mistake was building them in Three.js.

Every feature Unity gives you for free (physics, lighting, an editor, one build for web, Android and iPhone) I was rebuilding by hand. When I moved to Unity with Claude Code connected to the editor, the agent could create scenes, read the console, fix its own compile errors and take screenshots to check its work.

A simple game is a few minutes of work on the web. The reason to use Unity is everything it gives you. But a coding agent out of the box does not know how to use it well: it cannot see the editor, it hand-writes systems Unity already ships, its API knowledge is out of date, and it says "done" without ever playing the game.

This repo fixes that. Every skill here is something Claude cannot do or does not know by itself, taken from building and shipping real games with it.

## What this is, and what it is not

**It is** scaffolding and hard-won process: the setup that lets Claude work inside Unity, skills that make it work like a careful game developer, tested drop-in tools, and lessons that save you hours.

**It is not** a "make me a game" button, an engine or a code generator. It does not supply art, audio or taste. You are the designer; Claude is the engineer. If you do the design and play every feature yourself, it meaningfully raises your odds of actually shipping a small Unity game.

**Honest requirements:** Unity 6, Claude Code, git, uv (Python), a machine that runs Unity, and about 20 GB free disk. It depends on the third-party [MCP for Unity](https://github.com/CoplayDev/unity-mcp) package for the editor connection. iPhone builds need a Mac.

**Never built a game?** Follow **[00. Start here](docs/00-start-here-beginner.md)**: four evenings from setup to a shipped game, with exactly what you do and what Claude does at each step.

## Quickstart (3 steps)

1. **Install Unity 6** (any 6000.x; tested on 6000.7.0f1) and [Claude Code](https://code.claude.com).
2. **Add the Unity MCP package** to your project: Package Manager, `+`, *Add package from git URL*:
   ```
   https://github.com/CoplayDev/unity-mcp.git?path=/MCPForUnity#main
   ```
3. **Connect Claude Code** from your Unity project folder:
   ```bash
   claude mcp add --transport http UnityMCP http://127.0.0.1:8080/mcp
   ```
   Then open Window > MCP for Unity, start the server, and ask Claude: *"Check the Unity connection and list the scene objects."*

   **Using OpenAI Codex?** Same Unity server: `codex mcp add UnityMCP --url http://127.0.0.1:8080/mcp`. Skills go in `~/.codex/skills/`, and the rules template goes in as `AGENTS.md`. [Details](docs/01-connect-claude-code-to-unity.md#using-openai-codex-instead-or-as-well).

Full walkthrough with every gotcha: **[docs/01-connect-claude-code-to-unity.md](docs/01-connect-claude-code-to-unity.md)**

<details>
<summary><b>Or let Claude Code install the skills for you</b></summary>

Paste this into Claude Code inside your Unity project:

```
Install the skills and the CLAUDE.md template from https://github.com/akhilm2223/unity-claude-code-games into this project (.claude/skills and ./CLAUDE.md). Do not overwrite an existing CLAUDE.md; merge it.
```

Or as a plugin:

```
/plugin marketplace add akhilm2223/unity-claude-code-games
/plugin install unity-gamedev@unity-claude-code-games
```

</details>

## The skills

| Skill | What Claude cannot do without it | Drop-in tool |
|---|---|---|
| [`/unity-connect-check`](skills/unity-connect-check/SKILL.md) | See your editor at all: proves the connection, scene, console and a screenshot | |
| [`/first-game-coach`](skills/first-game-coach/SKILL.md) | Be your design mentor: scopes your idea down to one small game you will finish and writes `DESIGN.md` with a build order | |
| [`/unity-use-the-engine`](skills/unity-use-the-engine/SKILL.md) | Pick Unity's built-in system (Cinemachine, NavMesh, Input System, URP post, Audio Mixer, Timeline...) instead of hand-writing it like web code, and check APIs against your Unity version | |
| [`/unity-feature`](skills/unity-feature/SKILL.md) | Build one feature properly: plan, build, compile, play, screenshot, commit | |
| [`/unity-compile-gate`](skills/unity-compile-gate/SKILL.md) | Keep the project green: one half-written script stops the whole editor | |
| [`/unity-playtest-eyes`](skills/unity-playtest-eyes/SKILL.md) | Know if the game actually plays: frame rate, errors and screenshots from Play mode or a real build | `PlaytestProbe.cs` |
| [`/game-feel-pass`](skills/game-feel-pass/SKILL.md) | Feel: hit-stop, shake, slow motion with **values tuned by playtesting a shipped game**, not tutorial defaults | `FeelKit.cs` |
| [`/unity-build-ship`](skills/unity-build-ship/SKILL.md) | Build every platform with one command that reports errors, plus the platform gotchas we hit | `BuildAll.cs` |
| [`/unity-web-check`](skills/unity-web-check/SKILL.md) | Test the web build in a real browser at phone sizes (portrait and sideways) with Playwright | |
| [`/unity-asset-store`](skills/unity-asset-store/SKILL.md) | Bring in Asset Store art and sound properly: you download (it needs your login), Claude imports it, finds what came in, fixes pink materials, scale, colliders and texture sizes, and keeps store files out of a public repo | `AssetIntake.cs` |

The four drop-in tools were compiled and run in a Unity 6 (6000.7.0f1) Windows build before publishing: 0 errors, 0 warnings, and the playtest probe wrote its report and screenshots.

## What is in this repo

```
skills/        10 Claude Code skills, 4 with drop-in C# tools (copy to .claude/skills/ or install as a plugin)
docs/
  00-start-here-beginner.md            the full beginner path: 4 evenings, what you do vs what Claude does, when stuck
  01-connect-claude-code-to-unity.md   setup, transports, troubleshooting, how the agent "sees"
  02-build-your-first-game.md          how to scope, design and build a first small game with Claude
  03-the-agent-toolkit.md              the MCP servers we use (Unity, Playwright, Blender) and how they fit together
  04-lessons-from-real-sessions.md     14 things that went wrong for us, and the rule each one taught
template/
  CLAUDE.md                            rules for Claude in a Unity project (under 200 lines)
  .mcp.json                            project-scoped MCP config, commit it for your team
```

## What this has actually built

Honest numbers, so you know what to expect.

**Shown:**
- A web cricket game ported to a native Unity 6 project (URP, Input System) with Claude Code driving the editor through MCP. Clean builds with 0 errors for PC and Android.
- The tennis game in the GIF above, built in Unity.
- Claude creating scenes, wiring components, reading the console and fixing its own compile errors, and taking Game view screenshots to check its work.

**Not shown yet:**
- An iPhone build through this workflow (needs a Mac with Xcode).
- A full commercial game made by the agent alone. You are still the designer. Claude is the fastest junior engineer you will ever have, not a studio.

## The rules that matter most

These come from real overnight sessions where things broke:

1. **Never leave half-written C# in `Assets/` or `Packages/`.** Unity recompiles on every save. One broken file stops the whole editor, and the agent loses its tools. Write work in progress outside the project and copy it in only when it compiles.
2. **The agent must look before it says done.** A screenshot of the Game view beats "I added the component."
3. **One feature per step, committed.** Small steps are cheap to undo.
4. **Write down what you learn** in `CLAUDE.md` so the next session does not repeat the mistake.

## References and inspiration

- [gstack](https://github.com/garrytan/gstack) by Garry Tan (President and CEO of Y Combinator): the skills-repo format this follows.
- [Anthropic skills](https://github.com/anthropics/skills) and the [Claude Code skills docs](https://code.claude.com/docs/en/skills).
- [MCP for Unity](https://github.com/CoplayDev/unity-mcp) by Coplay: the bridge between Claude Code and the editor.
- [Claude Code Game Studios](https://github.com/Donchitos/Claude-Code-Game-Studios): the browser-game route. This repo is the engine-native Unity route.
- [Hugging Face: VibeGame](https://huggingface.co/blog/vibegame): why one-shot prompting does not make good games.
- [YC gaming companies](https://www.ycombinator.com/companies/industry/gaming), including AI game builders like [Rosebud](https://www.ycombinator.com/companies/rosebud-ai).

## Contributing

Found a gotcha? Built something with this? Open an issue or PR. See [CONTRIBUTING.md](CONTRIBUTING.md).

⭐ **If this helped you, star the repo.** It is the only way other beginners find it.

## License

MIT. Not affiliated with Unity Technologies or Anthropic.
