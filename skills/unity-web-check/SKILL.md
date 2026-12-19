---
name: unity-web-check
description: Use after making a Unity Web (WebGL) build, before sharing the link. Uses the Playwright MCP browser to load the build, wait for it to start, read browser console errors, and take screenshots at desktop and phone sizes (portrait and landscape). Use for "test the web build", "does it work on phones", "check the itch page", "web build is blank".
---

# Check the web build in a real browser

The editor is not the browser. Web builds fail in ways the editor never shows: blank pages from compression headers, memory errors on phones, UI cut off on small or sideways screens. Check before anyone else sees it.

## Needs

- The Playwright MCP server: `codex mcp add playwright -- npx -y @playwright/mcp@latest`
- A web build (see `unity-build-ship`) served over HTTP. Opening `index.html` from disk does not work.
  From the project root, serve `BuildAll`'s output locally: `npx http-server Builds/Web -a 127.0.0.1 -p 8081 --brotli --gzip -c-1`. Leave port 8080 free for Unity MCP.

## Steps

1. **Load.** Navigate to the build URL. Wait until the Unity loading bar is gone and the canvas is drawing (wait up to 60 seconds on first load; web builds are large).
2. **Console.** Read the browser console. Any error is a failure. Common ones:
   - `Unable to parse ... .br` or `.gz` / `Content-Encoding`: the host is not sending compression headers. Fix: Decompression Fallback in Player Settings, or Gzip compression, or server headers.
   - `Out of memory`: profile peak allocations during loading, try smaller textures and retest on the affected device. Resizing a desktop viewport does not reproduce a phone's memory limits.
   - `404` for `.data` / `.wasm`: the upload is missing files or the folder structure changed.
3. **Screens.** Resize and screenshot at each size, describe each one:

   | Size | Why |
   |---|---|
   | 1366 x 768 | common laptop |
   | 390 x 844 | phone portrait |
   | 844 x 390 | phone sideways (landscape) |
   | 768 x 1024 | tablet |

   Check: canvas fills the space, nothing important is cut off, text is readable, buttons are big enough to tap (about 44 px).
4. **Play a little.** Click the canvas to focus it, use the main control for a few seconds, screenshot again. Web input bugs (focus, pointer lock, touch) show up here.
5. **Size.** With an empty cache, record transferred bytes and time to the first accepted input. Check the largest file first. Test caching separately on the intended host.

## Report

```
URL: http://127.0.0.1:8081
Load: 14 s, canvas drawing
Console: 0 errors, 1 warning (listed)
1366x768 ok | 390x844 HUD top-right cut off | 844x390 ok | 768x1024 ok
Input: click to throw works; touch untested
Download: 22 MB
Verdict: fix the HUD anchor for portrait, then ship
```

Sideways phones are the most-missed case. We shipped a scoreboard that broke only in phone landscape; players found it before we did.
