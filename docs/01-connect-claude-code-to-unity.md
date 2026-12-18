# 01. Connect Claude Code to Unity

By the end of this guide, Claude Code can see and change your Unity Editor. It can create GameObjects, edit scenes, read the console, run tests and take screenshots. That last part is what makes the difference: an agent that can *look* at its work fixes its own mistakes.

Time: about 20 minutes the first time.

---

## Contents

1. [How it works](#1-how-it-works)
2. [What you need](#2-what-you-need)
3. [Create the Unity project](#3-create-the-unity-project)
4. [Install the MCP for Unity package](#4-install-the-mcp-for-unity-package)
5. [Connect Claude Code](#5-connect-claude-code)
6. [Prove it works](#6-prove-it-works)
7. [Add the CLAUDE.md rules](#7-add-the-claudemd-rules)
8. [How the agent "sees" your game](#8-how-the-agent-sees-your-game)
9. [Working day to day](#9-working-day-to-day)
10. [Troubleshooting](#10-troubleshooting)

---

## 1. How it works

```
 You  ──prompt──▶  Claude Code (terminal)
                        │
                        │  MCP (Model Context Protocol) over HTTP
                        ▼
              MCP for Unity server (localhost:8080)
                        │
                        ▼
              Unity Editor (your open project)
```

- **Claude Code** is the agent. It reads and writes your files directly, like any coding agent.
- **MCP** is the plug that lets Claude call tools that live somewhere else, in this case inside the Unity Editor.
- **MCP for Unity** ([CoplayDev/unity-mcp](https://github.com/CoplayDev/unity-mcp), MIT) is a Unity package that exposes the editor as tools: manage scenes, GameObjects, components, materials, scripts, the console, tests, the camera and more.

So Claude has two hands. One edits C# files on disk. The other reaches into the running editor.

## 2. What you need

| Thing | Version we use | Notes |
|---|---|---|
| Unity | 6000.7.0f1 (Unity 6) | MCP for Unity supports 2021.3 LTS and up. Use Unity 6 for new projects. |
| Claude Code | latest | `npm install -g @anthropic-ai/claude-code` or the native installer from [code.claude.com](https://code.claude.com) |
| Python + uv | Python 3.10+, `uv` | The MCP server runs on Python. Install uv: `pip install uv` or see [docs.astral.sh/uv](https://docs.astral.sh/uv/) |
| git | any | Unity needs it on PATH to install packages from a git URL |

Check them:

```bash
claude --version
uv --version
git --version
```

## 3. Create the Unity project

In Unity Hub, create a project with the **Universal 3D (URP)** template. URP looks good, runs on phones, and is what most current tutorials assume.

Then, before anything else:

1. **Edit > Project Settings > Player > Active Input Handling**: set to *Input System Package (New)* or *Both*. The new Input System is the modern default.
2. **Put the project under git.** Use Unity's `.gitignore` (`github/gitignore` has one called `Unity.gitignore`). Commit the empty project. You will be glad you did the first time the agent goes the wrong way.

```bash
cd MyGame
git init
curl -o .gitignore https://raw.githubusercontent.com/github/gitignore/main/Unity.gitignore
git add -A && git commit -m "Empty URP project"
```

## 4. Install the MCP for Unity package

In Unity: **Window > Package Manager > `+` > Add package from git URL** and paste:

```
https://github.com/CoplayDev/unity-mcp.git?path=/MCPForUnity#main
```

That adds one line to `Packages/manifest.json`:

```json
"com.coplaydev.unity-mcp": "https://github.com/CoplayDev/unity-mcp.git?path=/MCPForUnity#main"
```

When it finishes importing, open **Window > MCP for Unity**. Start the server from that window. By default it listens on HTTP at `http://127.0.0.1:8080/mcp`.

## 5. Connect Claude Code

Open a terminal **in your Unity project folder** (the one with `Assets/` in it) and run:

```bash
claude mcp add --transport http UnityMCP http://127.0.0.1:8080/mcp
```

That registers the server for this project only (local scope).

### Share it with your team (optional)

To commit the setup so everyone who clones the project gets it, use project scope instead. It writes `.mcp.json` at the project root:

```bash
claude mcp add --transport http --scope project UnityMCP http://127.0.0.1:8080/mcp
```

```json
{
  "mcpServers": {
    "UnityMCP": { "type": "http", "url": "http://127.0.0.1:8080/mcp" }
  }
}
```

There is a ready copy in [`template/.mcp.json`](../template/.mcp.json). Claude Code asks each person to approve a project server the first time.

### The other way: stdio

The MCP for Unity window also has **Configure All Detected Clients**, which can write the config for you. If you choose the stdio transport, Claude Code starts the server itself. On Windows, give the full path to `uvx.exe`. After switching transports, restart Claude Code.

HTTP is simpler to debug: if `http://127.0.0.1:8080/mcp` is not reachable, you know the editor side is down.

### Using OpenAI Codex instead (or as well)

The Unity side is the same. Codex connects to the same server:

```bash
codex mcp add UnityMCP --url http://127.0.0.1:8080/mcp
codex mcp list        # should show UnityMCP, enabled
```

- **Skills:** Codex uses the same `SKILL.md` format. Copy this repo's `skills/` folders into `~/.codex/skills/` (all projects) instead of `.claude/skills/`.
- **Project rules:** Codex reads `AGENTS.md`. Copy [`template/CLAUDE.md`](../template/CLAUDE.md) to your project root as `AGENTS.md` (keep both files if your team uses both agents).
- **Invoking skills:** mention the skill by name in your prompt (for example *"use the unity-feature skill to add the jump"*).

We run both agents on the same Unity project. Do not let both edit at the same time: one half-written script from either stops the editor for both.

## 6. Prove it works

Start Claude Code in the project folder:

```bash
claude
```

Type `/mcp`. You should see `UnityMCP` as connected. Then ask:

> Check the Unity connection. List the objects in the open scene, read the console for errors, and tell me the Unity version.

Then make it do something visible:

> Create a 20x20 ground plane, a red cube floating 2 units above it with a Rigidbody, and point the main camera at it. Enter Play mode for 3 seconds, then take a Game view screenshot and tell me what you see.

If Claude describes a red cube sitting on the plane, you are connected. The skill [`/unity-connect-check`](../skills/unity-connect-check/SKILL.md) runs this whole check for you.

## 7. Add the CLAUDE.md rules

`CLAUDE.md` is a file at your project root that Claude Code reads at the start of every session. It is where you tell the agent how *your* project works. Copy [`template/CLAUDE.md`](../template/CLAUDE.md) to your project root and edit the top section.

The most important rule in it, learned the hard way:

> **Never save half-written C# into `Assets/` or `Packages/`.** Unity recompiles on every save. One file with a syntax error stops compilation for the whole project, and while the project does not compile, the MCP tools that depend on the editor stop working. The agent then spends its time fighting a broken editor instead of building your game.

In one overnight session of ours, half-finished scripts left in `Assets/` broke the live editor's compile and cost about 25 minutes before anyone noticed. The fix is simple: draft big changes outside the project (or in one file at a time), and only save into `Assets/` when it compiles.

Keep `CLAUDE.md` under about 200 lines. Put long references in separate files and link them.

## 8. How the agent "sees" your game

Claude cannot watch your screen. It has four ways to know what is going on. Use all of them:

| Sense | Tool | Ask for it like this |
|---|---|---|
| **Eyes** | Game view or Scene view screenshot | "Take a Game view screenshot and describe it." |
| **Ears** | Unity console | "Read the console. Any errors or warnings?" |
| **Touch** | Scene and component inspection | "What components are on Player, and what are their values?" |
| **Memory** | Your files and `CLAUDE.md` | "Read CLAUDE.md before you start." |

Rule of thumb: **no screenshot, no "done".** An agent that says "I added the jump" without looking has a good chance of being wrong about how it plays.

## 9. Working day to day

A good loop for each feature (the [`/unity-feature`](../skills/unity-feature/SKILL.md) skill does exactly this):

1. **Describe** one feature in plain words, plus how you will know it works. *"The ball bounces off the paddle and speeds up 5% each hit. Done when: 10 hits in a row in Play mode without the ball passing through."*
2. **Plan.** Ask Claude to list the files and objects it will touch before it writes anything.
3. **Build.** Scripts first, then scene wiring through MCP.
4. **Compile gate.** Console clean: 0 errors.
5. **Look.** Play mode, screenshot, describe.
6. **Commit.** One feature, one commit.

Things that save hours:

- **Prefabs over scene objects.** Ask Claude to make reusable things prefabs. Scenes become simple and merge conflicts shrink.
- **ScriptableObjects for tuning.** Put speeds, damage and timings in a ScriptableObject asset so you can tweak them in the Inspector without touching code.
- **Edit Mode tests for logic.** Scoring, rules and state machines are easy to test, and Claude can run them through MCP.
- **Screenshots in your git history.** Save a screenshot per milestone. It becomes your devlog and your social media content.

## 10. Troubleshooting

| Symptom | Likely cause | Fix |
|---|---|---|
| `/mcp` shows UnityMCP failed | Server not started in Unity | Window > MCP for Unity > start server. Check `http://127.0.0.1:8080/mcp` responds. |
| Tools time out mid-session | Unity is compiling or a modal dialog is open | Wait for compile to finish; close dialogs in the editor. |
| Everything worked, then nothing does | A script with an error stopped compilation | Read the console. Fix or move the broken file out of `Assets/`. |
| Package will not install from git URL | `git` not on PATH for Unity | Install git, restart Unity Hub and Unity. |
| Two Unity projects open | MCP routes to the wrong editor | Close one, or tell Claude which instance to use. |
| Changed transport, now broken | Claude Code cached the old config | Restart Claude Code. `claude mcp list` to check. |
| Claude edits the wrong scene | Scene not saved or not open | Tell Claude the scene path; ask it to open that scene first. |

---

Next: **[02. Build your first game](02-build-your-first-game.md)**
