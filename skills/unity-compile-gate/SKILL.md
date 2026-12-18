---
name: unity-compile-gate
description: Use before every commit or before saying a Unity task is done. Ensures the project compiles with 0 errors, no half-written C# is left in Assets/ or Packages/, and tests pass. Use for "does it compile", "check errors", "before commit", "unity is broken".
---

# Unity compile gate

Unity recompiles on every script save. One broken file stops compilation for the whole project, and while it does not compile, editor tools stop working. This gate keeps the project green.

## Checks

1. **Wait for idle.** If the editor is compiling or importing, wait until it finishes.
2. **Console.** Read errors. Required: 0 compile errors. List any warnings introduced by recent changes.
3. **No half-written files.** List C# files changed since the last commit (`git status`). For each, confirm it is complete: no TODO stubs that break the build, no placeholder classes referenced elsewhere, no files that only compile because another unfinished file exists.
4. **Tests.** If the project has Edit Mode tests, run them through the Unity MCP test tool. Report pass and fail counts.
5. **Optional build check.** If `Assets/Editor/BuildAll.cs` (or a similar build script) exists and the user asked for a release check, run it and report errors per platform.

## If the gate fails

- Fix compile errors first, smallest file first.
- If a feature is half done and cannot be finished now, move its unfinished scripts out of `Assets/` (for example to a `_wip/` folder outside the project) so the project compiles again, and say so in the report.
- Never commit a red project.

## Report

```
Compile:   0 errors (3 warnings, none new)
WIP files: none in Assets/
Tests:     24 passed, 0 failed
Gate:      PASS
```
