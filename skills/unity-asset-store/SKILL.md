---
name: unity-asset-store
description: Use when bringing Asset Store assets (or any downloaded models, textures, sounds) into a Unity project. Splits the work between you (buying and downloading need your Unity login) and Claude (import, find what came in, fix pink materials, scale, colliders, compression, prefabs, place and screenshot). Adds a drop-in AssetIntake editor script. Use for "use this Asset Store pack", "import my asset", "materials are pink", "add art to my game", "is it ok to put store assets on GitHub".
---

# Asset Store intake

Getting an Asset Store pack into a project is easy. Getting it to **look right, run fast and stay legal** is where beginners lose a day. This skill does that second part.

## Who does what

| Step | You | Claude |
|---|---|---|
| Pick the asset | Choose it on the store. Claude can check the listing with you (pipeline, Unity version, size, license, last update). | Reads the listing details you paste and flags problems before you spend money or disk |
| Get it | Buy or claim it, then **Window > Package Manager > My Assets > Download**. This needs your Unity login; Claude cannot do it. | Nothing. Wait for "downloaded" |
| Import | Nothing (or click Import yourself) | Imports it with `AssetIntake`, lists what came in |
| Make it work | Look at the screenshot, say what looks wrong | Fixes pink materials, scale, colliders, texture sizes, builds prefabs, places it, screenshots |
| Keep it legal | Decide public or private repo | Keeps store files out of a public repo |

## Setup (once)

Copy [`AssetIntake.cs`](AssetIntake.cs) into any `Editor/` folder (for example `Assets/Editor/`). It adds **Tools > Asset Intake** and command-line methods. It finds downloads in Unity's asset package cache:

- Windows: `%APPDATA%\Unity\Asset Store-5.x`
- macOS: `~/Library/Unity/Asset Store-5.x`
- Linux: `~/.local/share/unity3d/Asset Store-5.x`
- If you moved the cache (Preferences > Package Manager > My Assets > Cache Location), set the `ASSETSTORE_CACHE_PATH` environment variable to the same folder. The script reads it.

## Before you download: check the listing

Ask these five, in this order. Any "no" is a reason to pick a different pack.

1. **Render pipeline.** The listing shows compatibility for Built-in, URP and HDRP. Match your project (most beginner projects are URP). A Built-in-only pack in a URP project means pink materials and possibly custom shaders you cannot convert.
2. **Unity version.** Recently updated for Unity 6? An old pack with scripts may not compile.
3. **Size.** A 3 GB pack for three rocks makes every import, build and backup slower. Prefer small, focused packs.
4. **License.** Normal store assets use the Standard Unity Asset Store EULA: you can ship them inside your game, you cannot share the files themselves. Check for "Restricted Asset" or a custom license on the listing.
5. **What is inside.** Art only, or code too? Code packs can bring compile errors, their own input systems and project settings.

## Import safely

1. **Commit first** (`git commit`), so you can undo a bad import: `git checkout .` restores changed files, `git clean -n Assets` then `git clean -fd Assets` removes the new ones.
2. Import: **Tools > Asset Intake > List downloaded packages**, then either
   - with the editor open, Claude runs `AssetIntake.Import("part of the name")` through the MCP code tool and reads the Console when it finishes, or
   - with Unity closed for that project (no `-quit`: it waits for the import, then exits 0 or 1):
   ```
   Unity.exe -batchmode -projectPath <project> -executeMethod AssetIntake.ImportCommandLine -assetName "part of the name" -logFile intake.log
   ```
   You can always use Package Manager's own Import button instead.
3. **Project settings are blocked.** Before importing, the script reads the package and refuses if it would overwrite `ProjectSettings/` (tags, layers, input, quality). "Complete project" packs do this. Import those into a new empty project and copy what you need. It also warns when files already exist (normal for an update).
4. Read the summary it prints: top folders, counts of prefabs, models, materials, textures, audio, scripts, demo scenes, then the pink report.
5. If it brought scripts, run the compile gate (`/unity-compile-gate`) before anything else.

## Make it look right

**Pink materials** are the number one problem. The script reports them automatically after import, or run **Tools > Asset Intake > Report pink materials**. Fix in this order:

1. The publisher's own URP version (many packs ship a URP `.unitypackage` inside, or a separate download). Best result.
2. **Window > Rendering > Render Pipeline Converter**, Built-in to URP, Material Upgrade. Back up first: it changes files in place.
3. **Tools > Asset Intake > Fix simple pink materials (URP)**: moves Standard, Legacy and Mobile shader materials to URP/Lit, keeping color, main texture, normal map, emission, metallic, smoothness and cutout.
4. Custom shaders: neither tool can convert them. Ask the publisher, or replace the material by hand.

Then report again. Zero is the goal.

## Make it game-ready (Claude does these, then screenshots)

- **Scale.** Drop the model next to a 1 m cube. A character should be about 1.8 m tall. Fix it in the model's import settings (Scale Factor), not by scaling the object in the scene.
- **Colliders.** Store models usually have none. Use simple primitive colliders (box, capsule) for anything that moves; Mesh Collider only on static level geometry.
- **Prefab variants, not edits.** Never change the pack's original files: make a prefab variant or a material copy in your own folder. We tested it: re-importing (updating) a pack overwrote its materials and every pink fix was gone. Run the pink report after every pack update.
- **Keep each pack in its own folder** (for example `Assets/ThirdParty/<Pack>`) and your own work outside it, so you always know which files an update can overwrite.
- **Texture size for web and phones.** Store textures are often 2K or 4K. In the texture import settings set Max Size to 1024 (or 512 for small props) per platform. This is usually the biggest single win for web build size and load time.
- **Audio.** Long music: Load Type Streaming. Short sounds: Decompress On Load. Mono for 3D sounds.
- **Delete what you do not use** (demo scenes, sample scripts, unused textures) after the game works, then build to confirm.
- Screenshot the Game view after placing it. No screenshot, no "done".

## Keep it legal: Asset Store files and GitHub

- **Do not commit Asset Store files to a public repo.** That is redistributing them, which the EULA does not allow. Your built game is fine; the raw files are not.
- Options: keep the repo **private**, or keep store packs in their own folder (for example `Assets/ThirdParty/`), add that folder to `.gitignore`, and write in the README which packs to download.
- Large binary files make git slow. If the repo is private and has lots of art, use Git LFS.

## Free assets you can share

If the repo must be public, or you just need placeholders, these are free with very open licenses (check each page for the exact terms):

- **Kenney** (kenney.nl): 3D, 2D, UI, sounds. CC0.
- **Quaternius** (quaternius.com): low-poly 3D packs. CC0.
- **Poly Haven** (polyhaven.com): textures, HDRIs, models. CC0.
- **ambientCG** (ambientcg.com): PBR textures. CC0.
- **Free packs on the Asset Store**: free to use in your game, but still under the store EULA, so the same "not in a public repo" rule applies unless the listing says otherwise.

## Report back

End with: what was imported, pink count before and after, what you changed (scale, colliders, texture sizes), what you could not fix, and a screenshot.
