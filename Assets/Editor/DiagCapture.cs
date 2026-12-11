// TEMP diagnostic (remove after use): mirror Unity's log to a file so the platform's
// filtered check note can be compared against the full sequence.
using System.IO;
using UnityEditor;
using UnityEngine;

[InitializeOnLoad]
static class DiagCapture
{
    static DiagCapture()
    {
        string path = Path.Combine(System.Environment.GetFolderPath(System.Environment.SpecialFolder.MyDocuments), "craft_diag_capture.log");
        try { File.WriteAllText(path, "=== capture start " + System.DateTime.UtcNow.ToString("O") + " ===\n"); } catch { return; }
        Application.logMessageReceived += (condition, msg, stack) =>
        {
            try { File.AppendAllText(path, "[" + condition + "] " + msg + "\n" + stack + "\n"); } catch { }
        };
        Debug.Log("DiagCapture: active, logging to " + path);
    }
}