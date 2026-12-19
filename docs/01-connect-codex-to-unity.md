# 01. Connect Codex to Unity

By the end of this guide, Codex can see and change your Unity Editor. It can create GameObjects, edit scenes, read the console, run tests and take screenshots. That last part is what makes the difference: an agent that can *look* at its work fixes its own mistakes.

Time: about 20 minutes the first time.

---

## Contents

1. [How it works](#1-how-it-works)
2. [What you need](#2-what-you-need)
3. [Create the Unity project](#3-create-the-unity-project)
4. [Install the MCP for Unity package](#4-install-the-mcp-for-unity-package)
5. [Connect Codex](#5-connect-codex)
6. [Prove it works](#6-prove-it-works)
7. [Add the AGENTS.md rules](#7-add-the-agentsmd-rules)
8. [How the agent "sees" your game](#8-how-the-agent-sees-your-game)
9. [Working day to day](#9-working-day-to-day)
10. [Troubleshooting](#10-troubleshooting)

---

## 1. How it works

```
 You  ──prompt──▶  Codex (terminal)
                        │
                        │  MCP (Model Context Protocol) over HTTP
                        ▼
              MCP for Unity server (localhost:8080)
                        │
                        ▼
              Unity Editor (your open project)
```

- **Codex** is the agent. It reads and writes your files directly, like any coding agent.
- **MCP** is the plug that lets Codex call tools that live somewhere else, in this case inside the Unity Editor.
- **MCP for Unity** ([CoplayDev/unity-mcp](https://github.com/CoplayDev/unity-mcp), MIT) is a Unity package that exposes the editor as tools: manage scenes, GameObjects, components, materials, scripts, the console, tests, the camera and more.

So Codex has two hands. One edits C# files on disk. The other reaches into the running editor.

## 2. What you need

| Thing | Version we use | Notes |
|---|---|---|
| Unity | 6000.7.0f1 (Unity 6) | MCP for Unity supports 2021.3 LTS and up. Use Unity 6 for new projects. |
| Codex | latest | `npm install -g @openai/codex` or follow the [CLI guide](https://developers.openai.com/codex/cli/) |
| Python + uv | Python 3.10+, `uv` | The MCP server runs on Python. Install uv: `pip install uv` or see [docs.astral.sh/uv](https://docs.astral.sh/uv/) |
| git | any | Unity needs it on PATH to install packages from a git URL |

Check them:

```bash
codex --version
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

## 5. Connect Codex

Choose **one** configuration. Use the URL shown in Unity if your port differs.

**For this project:** merge [`template/config.toml`](../template/config.toml) into `.codex/config.toml` beside `Assets/`. Codex loads project configuration only for trusted projects. Review the project before trusting it.

**For your user account:** register the same HTTP server in your user config instead:

```bash
codex mcp add UnityMCP --url http://127.0.0.1:8080/mcp
```

Run `codex mcp list` from the project directory to check registration. An entry in the list does not prove the editor is running.

### Install the skills

Copy the directories inside this repo's `skills/` to `.agents/skills/` in your Unity project. Keep each `SKILL.md` with its C# files and references. To use them across projects, use `~/.agents/skills/` instead. Alternatively, use the [plugin install](../README.md#install-the-skills). Choose one method to avoid duplicate entries.

The guides use `$unity-connect-check` for a copied skill. The plugin adds a prefix: `$unity-gamedev:unity-connect-check`. Use `/skills` to select the installed version.

Only run one editing agent against a Unity project at a time. If two editors are open, check which instance the tools are targeting before making changes.

## 6. Prove it works

Start Codex in the project folder:

```bash
codex -m gpt-6.3-astra
```

Sign in when prompted. If your account does not offer GPT-6.3 Astra, run `codex` and use `/model` to see your choices. In the CLI, type `/skills` or `$` to find the installed skills.

Type `/mcp`. You should see `UnityMCP` as connected. Then ask:

> Check the Unity connection. List the objects in the open scene, read the console for errors, and tell me the Unity version.

Optional: in an empty test scene, try a visible change:

> Create a 20x20 ground plane, a red cube floating 2 units above it with a Rigidbody, and point the main camera at it. Enter Play mode for 3 seconds, then take a Game view screenshot and tell me what you see.

If Codex describes a red cube sitting on the plane, you are connected. The skill [`$unity-connect-check`](../skills/unity-connect-check/SKILL.md) checks your existing scene without adding the test objects.

## 7. Add the AGENTS.md rules

`AGENTS.md` is a file at your project root that Codex reads at the start of every session. It is where you tell the agent how *your* project works. Copy [`template/AGENTS.md`](../template/AGENTS.md) to your project root and edit the top section. If you already have rules, merge them instead of replacing the file. Restart Codex to pick up the changes.

The most important rule in it, learned the hard way:

> **Never save half-written C# into `Assets/` or `Packages/`.** Unity recompiles on every save. One file with a syntax error stops compilation for the whole project, and while the project does not compile, the MCP tools that depend on the editor stop working. The agent then spends its time fighting a broken editor instead of building your game.

In one overnight session of ours, half-finished scripts left in `Assets/` broke the live editor's compile and cost about 25 minutes before anyone noticed. The fix is simple: draft big changes outside the project (or in one file at a time), and only save into `Assets/` when it compiles.

Keep `AGENTS.md` under about 200 lines. Put long references in separate files and link them.

## 8. How the agent "sees" your game

Do not assume Codex can see the editor. It has four ways to know what is going on. Use all of them:

| Sense | Tool | Ask for it like this |
|---|---|---|
| **Eyes** | Game view or Scene view screenshot | "Take a Game view screenshot and describe it." |
| **Ears** | Unity console | "Read the console. Any errors or warnings?" |
| **Touch** | Scene and component inspection | "What components are on Player, and what are their values?" |
| **Memory** | Your files and `AGENTS.md` | "Read AGENTS.md before you start." |

Rule of thumb: **no screenshot, no "done".** An agent that says "I added the jump" without looking has a good chance of being wrong about how it plays.

## 9. Working day to day

A good loop for each feature (the [`$unity-feature`](../skills/unity-feature/SKILL.md) skill does exactly this):

1. **Describe** one feature in plain words, plus how you will know it works. *"The ball bounces off the paddle and speeds up 5% each hit. Done when: 10 hits in a row in Play mode without the ball passing through."*
2. **Plan.** Ask Codex to list the files and objects it will touch before it writes anything.
3. **Build.** Scripts first, then scene wiring through MCP.
4. **Compile gate.** Console clean: 0 errors.
5. **Look.** Play mode, screenshot, describe.
6. **Commit.** One feature, one commit.

Things that save hours:

- **Prefabs over scene objects.** Ask Codex to make reusable things prefabs. Scenes become simple and merge conflicts shrink.
- **ScriptableObjects for tuning.** Put speeds, damage and timings in a ScriptableObject asset so you can tweak them in the Inspector without touching code.
- **Edit Mode tests for logic.** Scoring, rules and state machines are easy to test, and Codex can run them through MCP.
- **Screenshots in your git history.** Save a screenshot per milestone. It becomes your devlog and your social media content.

## 10. Troubleshooting

| Symptom | Likely cause | Fix |
|---|---|---|
| `/mcp` shows UnityMCP failed | Server not started in Unity | Window > MCP for Unity > start server. Check `http://127.0.0.1:8080/mcp` responds. |
| Tools time out mid-session | Unity is compiling or a modal dialog is open | Wait for compile to finish; close dialogs in the editor. |
| Everything worked, then nothing does | A script with an error stopped compilation | Read the console. Fix or move the broken file out of `Assets/`. |
| Package will not install from git URL | `git` not on PATH for Unity | Install git, restart Unity Hub and Unity. |
| Two Unity projects open | MCP routes to the wrong editor | Close one, or tell Codex which instance to use. |
| Changed transport, now broken | Codex cached the old config | Restart Codex. `codex mcp list` to check. |
| Codex edits the wrong scene | Scene not saved or not open | Tell Codex the scene path; ask it to open that scene first. |

---

Next: **[02. Build your first game](02-build-your-first-game.md)**
