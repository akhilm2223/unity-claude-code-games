# 04. Lessons from real sessions

These lessons came from earlier Unity projects and informed the Codex skills in this repository. If you have a bug right now, the [Unity field guide](../skills/unity-regression-check/references/field-guide.md) gives you nine small experiments to isolate the cause. For a new idea, start with [GAME.md](../GAME.md).

---

### 1. One broken script stops the whole editor
**What happened:** an agent left half-finished scripts in `Assets/` overnight. Unity recompiled, failed, and every editor tool the other agent relied on stopped working. About 25 minutes lost before anyone noticed.
**Rule:** only save C# into `Assets/` or `Packages/` when it compiles. Draft big changes outside the project. Put this rule in `AGENTS.md`.

### 2. "It compiles" is not "it works"
**What happened:** features that compiled cleanly did nothing in Play mode (a reference never assigned, a component on the wrong object).
**Rule:** no screenshot, no "done". Use `unity-playtest-eyes`.

### 3. Builds pause when the window is not focused
**What happened:** our automated playtest froze halfway and reported timings that made no sense. It looked like a game bug. It was Unity pausing the build because its window was behind other windows.
**Rule:** turn on **Player Settings > Run In Background** for any build you test automatically.

### 4. Screenshots are taken at the end of the frame
**What happened:** the "end of round" screenshot showed the next round's start screen, because the code reset the round in the same frame it asked for the picture.
**Rule:** after `ScreenCapture.CaptureScreenshot`, wait one frame before changing state.

### 5. The agent's Unity knowledge is out of date
**What happened:** perfectly normal-looking code produced obsolete-API warnings on Unity 6 (for example, the `FindObjectsByType` overload with a sort mode was deprecated). Older advice also suggests APIs that changed names (`Rigidbody.velocity` is now `linearVelocity`).
**Rule:** treat new obsolete warnings as errors. Have Codex check APIs against your installed version, not its memory.

### 6. Agents hand-roll what Unity already has
**What happened:** asked for a camera follow, an agent wrote a custom smoothing script instead of using Cinemachine. It worked, then fought every other camera feature we added.
**Rule:** use `unity-use-the-engine` before building any system.

### 7. Sideways phones break UI
**What happened:** a scoreboard that looked fine on laptops and portrait phones was cut off when a player turned their phone sideways. Players found it before we did.
**Rule:** check landscape phone (about 844 x 390) on every UI change. `unity-web-check` does it.

### 8. Fixed hit-stop feels like lag
**What happened:** a classic 40 to 50 ms impact freeze made our game feel unresponsive on phones.
**Rule:** in games where the player reacts right after an impact, hit-stop of about one frame (8 to 24 ms). Details in `game-feel-pass`.

### 9. The disk fills up
**What happened:** the drive hit 0 GB free in the middle of rendering and building. Everything failed at once, with unrelated-looking errors.
**Rule:** keep 20 GB free. Unity's `Library/`, builds and video captures grow fast.

### 10. Installing modules by hand
**What happened:** installing the Android module from a downloaded installer failed with "Failed to locate Unity.exe".
**Rule:** point the installer at the Unity **version folder** (`...\Hub\Editor\6000.x.y`), not the `Editor` folder inside it. Better: install modules from Unity Hub.

### 11. iPhone needs a Mac
**What happened:** we planned an iPhone test from Windows.
**Rule:** Unity on Windows exports the Xcode project, but building and signing needs a Mac with Xcode. Plan for it.

### 12. Emulators lie about speed
**Rule:** an Android emulator is fine to check the game starts and the UI fits. Its frame rate says nothing about real phones. Test on a real device before release.

### 13. Moving a project folder breaks the next compile
**What happened:** after moving a Unity project to a new folder, the first batch-mode run failed with "Scripts have compiler errors" and a missing-file error pointing at the *old* path inside `Library/`. No real code error.
**Rule:** after moving or renaming a project folder, delete `Library/Bee/` (or all of `Library/`) and let Unity rebuild it. Run once more before you believe a compile error.

### 14. Even our own new script used an old Unity API
**What happened:** writing the Asset Store import tool, the obvious call `AssetDatabase.ImportPackage` compiled, but Unity 6000.7 marked it obsolete (the replacement is `UnityEditor.AssetPackage.Package.Import`). Every tutorial and every model's training data still uses the old one.
**Rule:** compile against your real Unity version and read the warnings, not just the errors. An obsolete warning today is a compile error in a later version. If a tool must support several versions, switch with `#if UNITY_6000_7_OR_NEWER`.

---

Hit something that is not here? Open an issue or PR. Real stories only.
