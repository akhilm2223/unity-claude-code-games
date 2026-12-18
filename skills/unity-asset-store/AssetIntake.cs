using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>
/// Import Asset Store packages you already downloaded, then check they actually render.
/// Put this file in an Editor/ folder (for example Assets/Editor/).
///
/// Menu: Tools > Asset Intake > List downloaded packages / Report pink materials / Fix simple pink materials.
/// Command line (Unity closed for that project):
///   Unity.exe -batchmode -projectPath . -executeMethod AssetIntake.ListCommandLine -logFile intake.log -quit
///   Unity.exe -batchmode -projectPath . -executeMethod AssetIntake.ImportCommandLine -assetName "Low Poly" -logFile intake.log
///   Unity.exe -batchmode -projectPath . -executeMethod AssetIntake.ReportCommandLine -logFile intake.log
///   Unity.exe -batchmode -projectPath . -executeMethod AssetIntake.FixCommandLine -logFile intake.log
/// Do not add -quit to the import command: it waits for the import, then exits 0 (ok) or 1 (failed).
/// Report and Fix exit 0 when no pink materials remain, 3 when some do.
/// Every line it prints starts with [AssetIntake] so it is easy to find in a log or the Console.
///
/// It cannot download or buy anything: that needs your Unity account in Package Manager > My Assets.
/// It only works with .unitypackage files already in your download cache.
/// Tested on Unity 6000.7.0f1 (Windows, URP project): import, report and fix.
/// </summary>
public static class AssetIntake
{
    const string P = "[AssetIntake] ";

    // ---------- where downloads live ----------

    /// The asset package cache. Respects ASSETSTORE_CACHE_PATH, which Unity also uses to move it.
    /// A location changed in Preferences > Package Manager is not read here: set ASSETSTORE_CACHE_PATH to match.
    public static string CacheFolder()
    {
        var env = Environment.GetEnvironmentVariable("ASSETSTORE_CACHE_PATH");
        if (!string.IsNullOrEmpty(env)) return env;
        var home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        switch (Application.platform)
        {
            case RuntimePlatform.WindowsEditor:
                return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Unity", "Asset Store-5.x");
            case RuntimePlatform.OSXEditor:
                return Path.Combine(home, "Library", "Unity", "Asset Store-5.x");
            default:
                return Path.Combine(home, ".local", "share", "unity3d", "Asset Store-5.x");
        }
    }

    public static List<string> DownloadedPackages()
    {
        var root = CacheFolder();
        if (!Directory.Exists(root)) return new List<string>();
        return Directory.GetFiles(root, "*.unitypackage", SearchOption.AllDirectories).OrderBy(p => p).ToList();
    }

    /// The project paths a .unitypackage will write, read without importing it.
    /// A .unitypackage is a gzip'd tar with one folder per asset GUID; each folder's "pathname" entry holds the target path.
    public static List<string> PackagePaths(string packageFile)
    {
        var result = new List<string>();
        using (var gz = new System.IO.Compression.GZipStream(File.OpenRead(packageFile), System.IO.Compression.CompressionMode.Decompress))
        {
            var header = new byte[512];
            string longName = null;
            while (ReadFull(gz, header, 512) == 512 && header[0] != 0)
            {
                var name = longName ?? Ascii(header, 0, 100);
                longName = null;
                var prefix = Ascii(header, 345, 155);
                if (prefix.Length > 0) name = prefix + "/" + name;
                var size = Convert.ToInt64(Ascii(header, 124, 12).Trim(' ', '\0').PadLeft(1, '0'), 8);
                var type = (char)header[156];
                var padded = (size + 511) / 512 * 512;
                bool wanted = type == 'L' || name.EndsWith("/pathname") || name == "pathname";
                if (wanted && size < 65536)
                {
                    var data = new byte[padded];
                    ReadFull(gz, data, (int)padded);
                    var text = System.Text.Encoding.UTF8.GetString(data, 0, (int)size);
                    if (type == 'L') longName = text.TrimEnd('\0');
                    else result.Add(text.Split('\n')[0].Trim().Replace('\\', '/'));
                }
                else Skip(gz, padded);
            }
        }
        return result;
    }

    static string Ascii(byte[] b, int start, int len)
    {
        int end = start;
        while (end < start + len && b[end] != 0) end++;
        return System.Text.Encoding.ASCII.GetString(b, start, end - start);
    }

    static int ReadFull(Stream s, byte[] buf, int count)
    {
        int read = 0, n;
        while (read < count && (n = s.Read(buf, read, count - read)) > 0) read += n;
        return read;
    }

    static void Skip(Stream s, long count)
    {
        var buf = new byte[8192];
        while (count > 0)
        {
            int n = s.Read(buf, 0, (int)Math.Min(buf.Length, count));
            if (n <= 0) break;
            count -= n;
        }
    }

    [MenuItem("Tools/Asset Intake/List downloaded packages")]
    public static void List()
    {
        var all = DownloadedPackages();
        Debug.Log(P + $"cache: {CacheFolder()} ({all.Count} packages)");
        if (all.Count == 0)
            Debug.Log(P + "nothing downloaded yet. Package Manager > My Assets > pick the asset > Download.");
        foreach (var p in all)
            Debug.Log(P + $"{Path.GetFileNameWithoutExtension(p)}  ({new FileInfo(p).Length / 1048576f:0.0} MB)  {p}");
    }

    // ---------- import ----------

    // Package import runs after this call returns, and a package with scripts reloads the editor.
    // So the "before" snapshot and the pending state live on disk / in SessionState, and the summary
    // runs when Unity reports the import finished (or after a reload, or after a timeout).
    const string KeyPending = "AssetIntake.pending", KeyExit = "AssetIntake.exitWhenDone", KeyStart = "AssetIntake.start";
    static string BeforeFile => Path.Combine(Path.GetDirectoryName(Application.dataPath), "Temp", "AssetIntake-before.txt");
    const double TimeoutSeconds = 600;

    [InitializeOnLoadMethod]
    static void Hook()
    {
        AssetDatabase.importPackageCompleted += n => Finish(true, null);
        AssetDatabase.importPackageFailed += (n, err) => Finish(false, err);
        AssetDatabase.importPackageCancelled += n => Finish(false, "cancelled");
        EditorApplication.update += Watch;
    }

    static void Watch()
    {
        if (!SessionState.GetBool(KeyPending, false) || EditorApplication.isCompiling || EditorApplication.isUpdating) return;
        var started = double.Parse(SessionState.GetString(KeyStart, "0"), System.Globalization.CultureInfo.InvariantCulture);
        var elapsed = EditorApplication.timeSinceStartup - started;
        if (elapsed < 3) return;
        // The completed event can be lost to the script reload a code package triggers: new assets + idle editor = done.
        if (File.Exists(BeforeFile) && AddedSinceSnapshot().Count > 0) Finish(true, null);
        else if (elapsed > TimeoutSeconds) Finish(false, $"no import result after {TimeoutSeconds} s");
    }

    static List<string> AddedSinceSnapshot()
    {
        var before = new HashSet<string>(File.ReadAllLines(BeforeFile));
        return AssetDatabase.GetAllAssetPaths().Where(a => !before.Contains(a) && a.StartsWith("Assets/")).OrderBy(a => a).ToList();
    }

    static void Finish(bool ok, string error)
    {
        if (!SessionState.GetBool(KeyPending, false)) return;
        SessionState.SetBool(KeyPending, false);
        var exit = SessionState.GetBool(KeyExit, false);
        if (ok)
        {
            AssetDatabase.Refresh();
            Summarize(File.Exists(BeforeFile) ? AddedSinceSnapshot() : new List<string>());
        }
        else Debug.LogError(P + "import failed: " + error);
        if (File.Exists(BeforeFile)) File.Delete(BeforeFile);
        if (exit) EditorApplication.Exit(ok ? 0 : 1);
    }

    /// Import a downloaded package whose file name contains nameFragment (case ignored). Non-interactive.
    /// Returns false if no single package matches. The summary and pink report print when the import finishes.
    public static bool Import(string nameFragment) => Import(nameFragment, false);

    static bool Import(string nameFragment, bool exitWhenDone)
    {
        var hits = DownloadedPackages()
            .Where(p => Path.GetFileNameWithoutExtension(p).IndexOf(nameFragment, StringComparison.OrdinalIgnoreCase) >= 0)
            .ToList();
        if (hits.Count == 0)
        {
            Debug.LogError(P + $"no downloaded package matches \"{nameFragment}\". Run List, or download it in Package Manager > My Assets first.");
            return false;
        }
        if (hits.Count > 1)
        {
            Debug.LogError(P + $"\"{nameFragment}\" matches {hits.Count} packages, be more specific:\n  " + string.Join("\n  ", hits.Select(Path.GetFileNameWithoutExtension)));
            return false;
        }
        var path = hits[0];
        var contents = PackagePaths(path);
        var settings = contents.Where(c => c.StartsWith("ProjectSettings/") || c.StartsWith("Packages/manifest")).ToList();
        if (settings.Count > 0 && Environment.GetCommandLineArgs().All(a => a != "-allowProjectSettings"))
        {
            Debug.LogError(P + $"{Path.GetFileName(path)} would overwrite project settings ({string.Join(", ", settings.Take(5))}). " +
                           "Import it into a new empty project and copy what you need, or rerun with -allowProjectSettings if you are sure.");
            return false;
        }
        var clashes = contents.Where(c => c.StartsWith("Assets/") && File.Exists(Path.Combine(Path.GetDirectoryName(Application.dataPath), c))).ToList();
        if (clashes.Count > 0)
            Debug.LogWarning(P + $"{clashes.Count} files already exist and will be overwritten (first: {clashes[0]}). Fine for an update of the same pack; commit first.");
        Directory.CreateDirectory(Path.GetDirectoryName(BeforeFile));
        File.WriteAllLines(BeforeFile, AssetDatabase.GetAllAssetPaths());
        SessionState.SetBool(KeyPending, true);
        SessionState.SetBool(KeyExit, exitWhenDone);
        SessionState.SetString(KeyStart, EditorApplication.timeSinceStartup.ToString(System.Globalization.CultureInfo.InvariantCulture));
        Debug.Log(P + $"importing {Path.GetFileName(path)} (summary follows when Unity finishes)");
#if UNITY_6000_7_OR_NEWER
        UnityEditor.AssetPackage.Package.Import(path, false); // AssetDatabase.ImportPackage is obsolete from 6000.7
#else
        AssetDatabase.ImportPackage(path, false);
#endif
        return true;
    }

    static void Summarize(List<string> added)
    {
        Debug.Log(P + $"added {added.Count} assets");
        if (added.Count == 0)
        {
            Debug.Log(P + "no new files: it only overwrote existing ones (an update). Any fixes you made to the pack's own materials are undone; check the report below.");
            Report();
            return;
        }
        var top = added.Select(a => string.Join("/", a.Split('/').Take(2))).Distinct().OrderBy(a => a).ToList();
        Debug.Log(P + "top folders: " + string.Join(", ", top));
        int Count(string ext) => added.Count(a => a.EndsWith(ext, StringComparison.OrdinalIgnoreCase));
        Debug.Log(P + $"prefabs {Count(".prefab")}, models {Count(".fbx") + Count(".obj") + Count(".glb") + Count(".gltf") + Count(".blend")}, " +
                  $"materials {Count(".mat")}, textures {Count(".png") + Count(".jpg") + Count(".tga") + Count(".psd") + Count(".exr")}, " +
                  $"audio {Count(".wav") + Count(".mp3") + Count(".ogg")}, scripts {Count(".cs")}, scenes {Count(".unity")}");
        foreach (var demo in added.Where(a => a.EndsWith(".unity")).Take(5))
            Debug.Log(P + "demo scene: " + demo);
        var asmdef = added.Where(a => a.EndsWith(".asmdef")).ToList();
        if (Count(".cs") > 0)
            Debug.Log(P + $"this package brings code ({Count(".cs")} scripts, {asmdef.Count} asmdef). Check the Console for compile errors before going on.");
        Report();
    }

    // ---------- pink check ----------

    static bool UsingSrp => GraphicsSettings.currentRenderPipeline != null;

    static readonly string[] BuiltInOnly = { "Standard", "Standard (Specular setup)", "Legacy Shaders/", "Mobile/", "Nature/" };

    static string Problem(Material m)
    {
        var s = m.shader;
        if (s == null) return "no shader";
        if (s.name == "Hidden/InternalErrorShader") return "shader missing or failed to compile";
        if (!s.isSupported) return $"shader {s.name} not supported on this pipeline/platform";
        if (UsingSrp && BuiltInOnly.Any(b => s.name == b || (b.EndsWith("/") && s.name.StartsWith(b))))
            return $"Built-in shader {s.name} in a {GraphicsSettings.currentRenderPipeline.GetType().Name} project";
        if (!UsingSrp && (s.name.StartsWith("Universal Render Pipeline/") || s.name.StartsWith("HDRP/")))
            return $"{s.name} needs URP/HDRP but this project uses Built-in";
        return null;
    }

    public static List<(string path, string why)> PinkMaterials()
    {
        var list = new List<(string, string)>();
        foreach (var guid in AssetDatabase.FindAssets("t:Material", new[] { "Assets" }))
        {
            var path = AssetDatabase.GUIDToAssetPath(guid);
            var m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (m == null) continue;
            var why = Problem(m);
            if (why != null) list.Add((path, why));
        }
        return list;
    }

    [MenuItem("Tools/Asset Intake/Report pink materials")]
    public static int Report()
    {
        var pipe = UsingSrp ? GraphicsSettings.currentRenderPipeline.GetType().Name : "Built-in";
        var bad = PinkMaterials();
        Debug.Log(P + $"pipeline: {pipe}. pink or broken materials: {bad.Count}");
        foreach (var (path, why) in bad.Take(50)) Debug.LogWarning(P + $"{path}: {why}");
        if (bad.Count > 50) Debug.LogWarning(P + $"...and {bad.Count - 50} more");
        if (bad.Count > 0 && UsingSrp)
            Debug.Log(P + "fix order: 1) the publisher's URP package or .unitypackage, if they ship one; 2) Window > Rendering > Render Pipeline Converter (Material Upgrade); 3) Tools > Asset Intake > Fix simple pink materials for the rest; 4) custom shaders need the publisher or a hand port.");
        return bad.Count;
    }

    // ---------- simple fix (Built-in Standard/Legacy -> URP Lit) ----------

    [MenuItem("Tools/Asset Intake/Fix simple pink materials (URP)")]
    public static void FixSimple()
    {
        var lit = Shader.Find("Universal Render Pipeline/Lit");
        if (!UsingSrp || lit == null)
        {
            Debug.LogError(P + "this fix is for URP projects only (Universal Render Pipeline/Lit not found).");
            return;
        }
        int fixedCount = 0, skipped = 0;
        foreach (var (path, _) in PinkMaterials())
        {
            var m = AssetDatabase.LoadAssetAtPath<Material>(path);
            var name = m.shader != null ? m.shader.name : "";
            bool simple = BuiltInOnly.Any(b => name == b || (b.EndsWith("/") && name.StartsWith(b)));
            if (!simple) { skipped++; Debug.LogWarning(P + $"skipped {path} ({name}): custom shader, needs the publisher's URP version"); continue; }

            var tex = m.HasProperty("_MainTex") ? m.GetTexture("_MainTex") : null;
            var col = m.HasProperty("_Color") ? m.GetColor("_Color") : Color.white;
            var nrm = m.HasProperty("_BumpMap") ? m.GetTexture("_BumpMap") : null;
            var emi = m.HasProperty("_EmissionMap") ? m.GetTexture("_EmissionMap") : null;
            var emiCol = m.HasProperty("_EmissionColor") ? m.GetColor("_EmissionColor") : Color.black;
            var metal = m.HasProperty("_Metallic") ? m.GetFloat("_Metallic") : 0f;
            var smooth = m.HasProperty("_Glossiness") ? m.GetFloat("_Glossiness") : 0.5f;
            var cutout = name.Contains("Cutout") || (m.HasProperty("_Mode") && Mathf.RoundToInt(m.GetFloat("_Mode")) == 1);

            Undo.RecordObject(m, "Asset Intake fix");
            m.shader = lit;
            if (tex) m.SetTexture("_BaseMap", tex);
            m.SetColor("_BaseColor", col);
            if (nrm) { m.SetTexture("_BumpMap", nrm); m.EnableKeyword("_NORMALMAP"); }
            if (emi || emiCol.maxColorComponent > 0.01f)
            {
                if (emi) m.SetTexture("_EmissionMap", emi);
                m.SetColor("_EmissionColor", emiCol);
                m.EnableKeyword("_EMISSION");
            }
            m.SetFloat("_Metallic", metal);
            m.SetFloat("_Smoothness", smooth);
            if (cutout) { m.SetFloat("_AlphaClip", 1f); m.EnableKeyword("_ALPHATEST_ON"); }
            EditorUtility.SetDirty(m);
            fixedCount++;
        }
        AssetDatabase.SaveAssets();
        Debug.Log(P + $"fixed {fixedCount} materials to URP/Lit, skipped {skipped}. Transparent materials may need Surface Type set to Transparent by hand.");
        Report();
    }

    // ---------- command line ----------

    public static void ListCommandLine() { List(); }

    public static void ImportCommandLine()
    {
        var args = Environment.GetCommandLineArgs();
        var i = Array.IndexOf(args, "-assetName");
        if (i < 0 || i + 1 >= args.Length) { Debug.LogError(P + "pass -assetName \"part of the package name\""); EditorApplication.Exit(1); return; }
        // Do not exit here: the import runs after this returns. Finish() exits 0 or 1 when it is done.
        if (!Import(args[i + 1], true)) EditorApplication.Exit(1);
    }

    public static void ReportCommandLine() { EditorApplication.Exit(Report() == 0 ? 0 : 3); }

    public static void FixCommandLine() { FixSimple(); EditorApplication.Exit(Report() == 0 ? 0 : 3); }
}
