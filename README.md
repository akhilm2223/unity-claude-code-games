<div align="center">

# Build real Unity games by talking to Claude Code

**Connect Claude Code to the Unity Editor, give it the right rules and skills, and build a playable game one verified step at a time.**

Free and MIT-licensed. Built by [Akhil](https://github.com/akhilm2223), who ships webcam-controlled sports games ([livewebtennis.com](https://livewebtennis.com)).

![Webcam tennis built in Unity](docs/media/demo.gif)

*My real swing plays the shot. The game above is built in Unity, with Claude Code working inside the editor.*

[Connect Claude Code to Unity](docs/01-connect-claude-code-to-unity.md) · [Build your first game](docs/02-build-your-first-game.md) · [Skills](#start-with-four-skills) · [What this has built](#what-this-has-actually-built)

</div>

---

## Why this exists

I built games on the web for a long time. My one big mistake was building them in Three.js.

Every feature Unity gives you for free (physics, lighting, animation, an editor, one build for web, Android and iPhone) I was rebuilding by hand. When I moved to Unity with Claude Code connected to the editor, the agent could create scenes, read the console, fix its own compile errors and take screenshots to check its work.

Most "AI makes a game" demos are one prompt and a browser toy. One-shot prompting does not make a good game. A **workflow** does: small steps, a compile gate, and the agent looking at what it built before it moves on. This repo is that workflow.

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

## Start with four skills

| Skill | What it does | Use it when |
|---|---|---|
| [`/unity-connect-check`](skills/unity-connect-check/SKILL.md) | Proves Claude can see your editor: connection, scene, console, a screenshot | First thing every session |
| [`/unity-feature`](skills/unity-feature/SKILL.md) | Plan, build, compile, look, then commit. One feature at a time | Every new mechanic or system |
| [`/unity-compile-gate`](skills/unity-compile-gate/SKILL.md) | Zero errors before anything is called done; never leaves half-written C# in `Assets/` | Before every commit |
| [`/game-feel-pass`](skills/game-feel-pass/SKILL.md) | Juice checklist: hit-stop, camera shake, sound, particles, easing | When it works but feels flat |

Stop there. You will know in one evening if this is for you.

## What is in this repo

```
docs/
  01-connect-claude-code-to-unity.md   setup, transports, troubleshooting, how the agent "sees"
  02-build-your-first-game.md          from empty project to a playable, juicy first game
skills/                                Claude Code skills (copy to .claude/skills/ or install as a plugin)
template/
  CLAUDE.md                            rules for Claude in a Unity project (under 200 lines)
  .mcp.json                            project-scoped MCP config, commit it for your team
```

## What this has actually built

Honest numbers, so you know what to expect.

**Shown:**
- A web cricket game ported to a native Unity 6 project (URP, Input System, glTFast models) with Claude Code driving the editor through MCP. Clean builds with 0 errors for PC and Android.
- Webcam-controlled tennis in Unity (the GIF above): the player's real swing picks the shot.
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

If this helped you ship something, a star helps other people find it.

## License

MIT. Not affiliated with Unity Technologies or Anthropic.
