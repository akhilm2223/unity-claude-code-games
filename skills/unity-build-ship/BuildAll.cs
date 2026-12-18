using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

/// <summary>
/// One-click builds that report errors. Put this file in an Editor/ folder.
/// Menu: Build > Windows / Web / Android.
/// Command line: Unity.exe -batchmode -projectPath . -executeMethod BuildAll.Web -logFile build.log
/// Output: Builds/<platform>/ next to Assets/. Exit code 0 = success, 1 = failed, 2 = module missing.
/// Tested on Unity 6000.7.0f1 (Windows build).
/// </summary>
public static class BuildAll
{
    [MenuItem("Build/Windows")] public static void Windows() => Run(BuildTarget.StandaloneWindows64, "Builds/Windows/" + Name() + ".exe");
    [MenuItem("Build/Web")] public static void Web() => Run(BuildTarget.WebGL, "Builds/Web");
    [MenuItem("Build/Android")] public static void Android() => Run(BuildTarget.Android, "Builds/Android/" + Name() + ".apk");
    [MenuItem("Build/macOS")] public static void Mac() => Run(BuildTarget.StandaloneOSX, "Builds/macOS/" + Name() + ".app");

    static string Name() => string.Concat(PlayerSettings.productName.Split(Path.GetInvalidFileNameChars())).Replace(" ", "");

    static void Run(BuildTarget target, string path)
    {
        var group = BuildPipeline.GetBuildTargetGroup(target);
        if (!BuildPipeline.IsBuildTargetSupported(group, target))
        {
            Debug.LogError($"[BuildAll] {target}: module not installed. Unity Hub > Installs > your version > Add modules.");
            if (Application.isBatchMode) EditorApplication.Exit(2);
            return;
        }
        var scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
        if (scenes.Length == 0)
        {
            Debug.LogError("[BuildAll] No scenes in the build list. Add them in File > Build Profiles.");
            if (Application.isBatchMode) EditorApplication.Exit(1);
            return;
        }
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path)) ?? ".");
        var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = path,
            target = target,
            options = BuildOptions.None,
        });
        var s = report.summary;
        Debug.Log($"[BuildAll] {target}: {s.result}, {s.totalErrors} errors, {s.totalWarnings} warnings, " +
                  $"{s.totalSize / (1024 * 1024)} MB, {s.totalTime.TotalSeconds:0}s -> {path}");
        if (Application.isBatchMode) EditorApplication.Exit(s.result == BuildResult.Succeeded ? 0 : 1);
    }
}
