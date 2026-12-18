using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;

/// <summary>
/// Drop-in playtest recorder. Records frame times, errors and screenshots, then writes Playtests/report.json.
/// Editor: tick Run In Editor and enter Play mode.
/// Build:  MyGame.exe -playtest [-playtestSeconds 30] [-playtestOut C:/folder]
/// Turn on Player Settings > Run In Background, or builds pause when unfocused.
/// Tested on Unity 6000.7.0f1 (Windows build and editor).
/// </summary>
public class PlaytestProbe : MonoBehaviour
{
    public bool runInEditor;
    public float seconds = 30f;
    [Tooltip("Screenshots taken at these fractions of the run.")]
    public float[] shotsAt = { 0.05f, 0.5f, 0.98f };

    readonly List<float> _frameMs = new List<float>();
    readonly List<string> _errors = new List<string>();
    readonly List<string> _shots = new List<string>();
    string _out;
    bool _cli;

    void Awake()
    {
        var args = System.Environment.GetCommandLineArgs();
        _cli = System.Array.IndexOf(args, "-playtest") >= 0;
        if (!_cli && !(Application.isEditor && runInEditor)) { enabled = false; return; }
        seconds = Arg(args, "-playtestSeconds", out var s) && float.TryParse(s, out var f) ? f : seconds;
        _out = Arg(args, "-playtestOut", out var o) ? o
             : Path.Combine(Application.isEditor ? Directory.GetCurrentDirectory() : Application.persistentDataPath, "Playtests");
        Directory.CreateDirectory(_out);
        Application.logMessageReceived += OnLog;
        DontDestroyOnLoad(gameObject);
    }

    static bool Arg(string[] args, string name, out string value)
    {
        int i = System.Array.IndexOf(args, name);
        value = i >= 0 && i + 1 < args.Length ? args[i + 1] : null;
        return value != null;
    }

    void OnLog(string msg, string stack, LogType type)
    {
        if (type == LogType.Error || type == LogType.Exception || type == LogType.Assert) _errors.Add(msg);
    }

    void Start() => StartCoroutine(Run());

    void Update() => _frameMs.Add(Time.unscaledDeltaTime * 1000f);

    IEnumerator Run()
    {
        float start = Time.realtimeSinceStartup;
        int next = 0;
        while (Time.realtimeSinceStartup - start < seconds)
        {
            float u = (Time.realtimeSinceStartup - start) / seconds;
            if (next < shotsAt.Length && u >= shotsAt[next])
            {
                string name = $"shot{next + 1}-{Mathf.RoundToInt(u * 100)}pct.png";
                ScreenCapture.CaptureScreenshot(Path.Combine(_out, name));
                _shots.Add(name);
                next++;
                yield return null;   // the capture happens at end of frame; do not change state this frame
            }
            yield return null;
        }
        yield return null;
        Write();
        Application.logMessageReceived -= OnLog;
        if (_cli && !Application.isEditor) Application.Quit();
    }

    void Write()
    {
        var sorted = new List<float>(_frameMs);
        if (sorted.Count > 30) sorted.RemoveRange(0, 30);   // skip the loading frames
        sorted.Sort();
        float avg = 0f; foreach (var x in sorted) avg += x; avg /= Mathf.Max(1, sorted.Count);
        float p95 = sorted.Count > 0 ? sorted[Mathf.Min(sorted.Count - 1, (int)(sorted.Count * 0.95f))] : 0f;
        var sb = new StringBuilder("{\n");
        sb.Append($"  \"unity\": \"{Application.unityVersion}\",\n  \"platform\": \"{Application.platform}\",\n");
        sb.Append($"  \"seconds\": {seconds:0.0},\n  \"avgFps\": {1000f / Mathf.Max(0.01f, avg):0.0},\n  \"p95FrameMs\": {p95:0.0},\n");
        sb.Append($"  \"errors\": {_errors.Count},\n  \"firstErrors\": [");
        for (int i = 0; i < Mathf.Min(5, _errors.Count); i++) sb.Append((i > 0 ? ", " : "") + Json(_errors[i]));
        sb.Append("],\n  \"screenshots\": [");
        for (int i = 0; i < _shots.Count; i++) sb.Append((i > 0 ? ", " : "") + Json(_shots[i]));
        sb.Append("]\n}\n");
        File.WriteAllText(Path.Combine(_out, "report.json"), sb.ToString());
        Debug.Log("[PlaytestProbe] wrote " + Path.Combine(_out, "report.json"));
    }

    static string Json(string s) => "\"" + s.Replace("\\", "/").Replace("\"", "'").Replace("\n", " ") + "\"";
}
