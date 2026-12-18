---
name: unity-connect-check
description: Use at the start of a Unity session, or when Unity MCP tools fail, to prove Claude Code can see and control the Unity Editor. Checks the MCP connection, Unity version, open scene, console errors, and takes a Game view screenshot. Use for "check unity", "is unity connected", "unity mcp not working".
---

# Unity connection check

Run these in order. Stop at the first failure and report it with the fix.

1. **MCP connection.** Confirm the Unity MCP server (usually named `UnityMCP`) is connected. If its tools are missing, tell the user:
   - In Unity: Window > MCP for Unity > start the server.
   - In the terminal: `claude mcp list` should show it. If not: `claude mcp add --transport http UnityMCP http://127.0.0.1:8080/mcp` from the project folder, then restart Claude Code.
2. **Editor state.** Report the Unity version, the open scene path, and whether the editor is compiling or in Play mode. If it is compiling, wait and retry; do not start edits mid-compile.
3. **Console.** Read errors and warnings. If there are compile errors, list each file and line. Nothing else works reliably until these are fixed, so offer to fix them first.
4. **Scene.** List the root objects in the open scene (name and main components).
5. **Eyes.** Take a Game view screenshot and describe what is visible in two sentences.

## Report format

```
Unity MCP:   connected (UnityMCP, http)
Unity:       6000.x, scene Assets/Scenes/Main.unity, not compiling, edit mode
Console:     0 errors, 2 warnings (listed below)
Scene:       Main Camera, Directional Light, Ground, Player (PlayerController, Rigidbody)
Game view:   <two-sentence description>
Ready:       yes
```

If any line is not healthy, end with "Ready: no" and the one next step to fix it.
