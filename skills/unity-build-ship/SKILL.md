---
name: unity-build-ship
description: Use when building or shipping a Unity game (Windows, Web, Android, iPhone). Adds a drop-in BuildAll editor script that builds with one menu item or command and reports errors, plus the real-world gotchas for each platform. Use for "build the game", "ship it", "make a web build", "upload to itch", "android build", "build failed".
---

# Build and ship

"It compiles in the editor" and "it builds" are different things. Build early, build often.

## Setup (once)

1. Copy [`BuildAll.cs`](BuildAll.cs) into any `Editor/` folder (for example `Assets/Editor/`).
2. Make sure your scenes are listed in **File > Build Profiles** (the script uses that list).
3. Install the platform modules you need in **Unity Hub > Installs > your version > Add modules** (Web, Android, iOS).

Menu: **Build > Windows / Web / Android**. Command line (Unity closed for that project):

```
Unity.exe -batchmode -projectPath <project> -executeMethod BuildAll.Web -logFile build.log
```

It prints `[BuildAll] <target>: Succeeded/Failed, N errors, size, time` and exits with code 0 or 1, so scripts and Claude can tell.

## Gotchas we actually hit

**All platforms**
- **A project can be open in only one Unity at a time.** A batch-mode build fails if the editor already has the project open. Close it or build from the editor menu.
- **Library/ is big** (gigabytes per project) and builds add more. Keep 20 GB free. A full disk mid-build fails in confusing ways.
- **Run In Background** (Player Settings) off means the build pauses when its window loses focus. Fine for players, bad for automated tests.

**Web (WebGL)**
- Upload the whole build folder (zip it for itch.io, with `index.html` at the top level of the zip).
- Unity compresses web builds. If your host does not send the right `Content-Encoding` headers, the page fails to load. Fix: **Player Settings > Publishing Settings > Decompression Fallback** on, or set compression to Gzip, or configure the server headers.
- Test the web build in a real browser before sharing. The `unity-web-check` skill does this with Playwright, including phone sizes.
- Web builds cannot open local files or use threads by default. Design for that early.

**Android**
- The Android module includes its own SDK, NDK and JDK. Use those unless you know why not.
- If you install the module from a downloaded installer instead of Unity Hub, point it at the **version folder** (for example `...\Unity\Hub\Editor\6000.7.0f1`), not the `Editor` folder inside it. The wrong folder fails with "Failed to locate Unity.exe".
- An emulator is fine for a smoke test, but its frame rate tells you nothing about real phones. Test on a real device before release.

**iPhone**
- Unity on Windows can export an iOS project, but you need a Mac with Xcode to build and sign it.

## After every release build
1. Run the build, read the `[BuildAll]` line. 0 errors or it is not shipped.
2. Run the game once (or run a `unity-playtest-eyes` playtest on the build).
3. Write the build size down. If it jumps, find out why before shipping.
