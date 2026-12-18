---
name: unity-web-check
description: Use after making a Unity Web (WebGL) build, before sharing the link. Uses the Playwright MCP browser to load the build, wait for it to start, read browser console errors, and take screenshots at desktop and phone sizes (portrait and landscape). Use for "test the web build", "does it work on phones", "check the itch page", "web build is blank".
---

# Check the web build in a real browser

The editor is not the browser. Web builds fail in ways the editor never shows: blank pages from compression headers, memory errors on phones, UI cut off on small or sideways screens. Check before anyone else sees it.

## Needs

- The Playwright MCP server: `claude mcp add playwright -- npx @playwright/mcp@latest`
- A web build (see `unity-build-ship`) served over HTTP. Opening `index.html` from disk does not work.
  Local server from the build folder: `npx http-server Builds/Web -p 8080 --brotli --gzip` (or upload to itch.io and test that URL).

## Steps

1. **Load.** Navigate to the build URL. Wait until the Unity loading bar is gone and the canvas is drawing (wait up to 60 seconds on first load; web builds are large).
2. **Console.** Read the browser console. Any error is a failure. Common ones:
   - `Unable to parse ... .br` or `.gz` / `Content-Encoding`: the host is not sending compression headers. Fix: Decompression Fallback in Player Settings, or Gzip compression, or server headers.
   - `Out of memory`: lower texture sizes or the memory setting in Player Settings; test again on phone size.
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
5. **Size.** Note the total download size. Over about 30 MB, players on phones leave before it loads.

## Report

```
URL: http://localhost:8080
Load: 14 s, canvas drawing
Console: 0 errors, 1 warning (listed)
1366x768 ok | 390x844 HUD top-right cut off | 844x390 ok | 768x1024 ok
Input: click to throw works; touch untested
Download: 22 MB
Verdict: fix the HUD anchor for portrait, then ship
```

Sideways phones are the most-missed case. We shipped a scoreboard that broke only in phone landscape; players found it before we did.
