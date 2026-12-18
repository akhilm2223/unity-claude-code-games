# 03. The agent toolkit we actually use

Claude Code on its own can read and write files and run commands. Each MCP server below gives it another pair of hands or eyes. This is the setup we use to build our games every day, and what each piece is for.

| Tool | Gives Claude | We use it for | Add it |
|---|---|---|---|
| **MCP for Unity** | Hands and eyes inside the Unity Editor | Scenes, components, console, tests, screenshots, packages | See [01](01-connect-claude-code-to-unity.md) |
| **Playwright MCP** | A real browser it can drive | Testing web builds at phone sizes, reading browser errors, checking your live site | `claude mcp add playwright -- npx @playwright/mcp@latest` |
| **Blender MCP** (optional) | Hands inside Blender | Fixing or simplifying 3D models before they go into Unity (scale, pivot, polygon count) | [ahujasid/blender-mcp](https://github.com/ahujasid/blender-mcp) |
| **GitHub CLI** (`gh`) | Your repos, issues, releases | Publishing builds, opening issues from playtest notes | `winget install GitHub.cli` or [cli.github.com](https://cli.github.com) |

Check what is connected any time with `/mcp` inside Claude Code, or `claude mcp list` in a terminal.

---

## How the pieces work together

A normal day building a feature looks like this:

```
1. You describe the feature + "done when"
2. Claude writes the C#                         (files)
3. Claude wires the scene, reads the console    (Unity MCP)
4. Claude runs a playtest, reads report.json    (Unity MCP + PlaytestProbe)
5. Claude builds for Web                        (BuildAll, command line)
6. Claude opens the build at phone sizes        (Playwright MCP)
7. You play it. You decide what feels wrong.
8. Commit.
```

Steps 3, 4 and 6 are the ones a coding agent cannot do without these tools. They are also the steps where most bugs are caught.

## Playwright MCP: more than testing

We use the browser agent for more than checking builds:

- **Reference captures.** If you are porting a web prototype to Unity, have Claude capture screenshots and videos of the web version at laptop and phone sizes first. Then it can compare Unity frames against them instead of guessing what "the same" means.
- **Store and site checks.** After you publish, have it open your itch.io page or site on a phone-sized window and check the game loads and the page reads well.
- **Use a separate browser profile** for the agent if you also let it use logged-in sites. Never let it post, buy or send anything without asking you first.

## Rules for running agents on a real project

1. **One editor, one project.** Unity allows a project to be open in one editor at a time. Batch-mode builds fail if the editor has the project open.
2. **Agents and the live editor.** If an agent is working in the editor, other agents (or you) must not save half-written scripts into `Assets/`. Unity recompiles on every save, and one broken file stops everyone. Draft outside the project, copy in when it compiles.
3. **Record the editor.** Screen-record the Unity window while the agent works. It is your devlog, your debugging trail and your best social media content. Behind-the-scenes "watch the agent build this" clips do well.
4. **Keep a channel file.** When more than one agent works on a project, have them write status to a shared markdown file (what changed, what is next, what is broken). It stops agents redoing each other's work.
5. **Disk space.** Unity's `Library/` folder and builds take many gigabytes. Keep at least 20 GB free. A full disk mid-render or mid-build fails in confusing ways.
