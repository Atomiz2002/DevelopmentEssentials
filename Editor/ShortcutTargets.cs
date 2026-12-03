#if UNITY_EDITOR_WIN
using System;
using System.Diagnostics;
using System.IO;
using DevelopmentEssentials.Extensions.CS;
using DevelopmentEssentials.Extensions.Unity;
using UnityEditor;

namespace DevelopmentEssentials.Editor {

    /// Logs a clickable link to the target of a selected Windows shortcut (.lnk) asset.
    [InitializeOnLoad]
    public static class ShortcutTargets {

        static ShortcutTargets() => Selection.selectionChanged += OnSelectionChanged;

        private static void OnSelectionChanged() {
            if (!Selection.activeObject)
                return;

            string path = AssetDatabase.GetAssetPath(Selection.activeObject);

            if (string.IsNullOrEmpty(path) || !path.EndsWith(".lnk", StringComparison.OrdinalIgnoreCase))
                return;

            string shortcutTarget = GetShortcutTarget(Path.GetFullPath(path));
            if (!string.IsNullOrEmpty(shortcutTarget))
                Selection.activeObject.name.Link(shortcutTarget).LOG();
        }

        private static string GetShortcutTarget(string lnkPath) {
            try {
                using Process proc = new() {
                    StartInfo = new() {
                        FileName               = "powershell",
                        Arguments              = $"-NoProfile -NonInteractive -Command \"(New-Object -ComObject WScript.Shell).CreateShortcut('{lnkPath.Replace("'", "''")}').TargetPath\"",
                        UseShellExecute        = false,
                        RedirectStandardOutput = true,
                        CreateNoWindow         = true
                    }
                };

                proc.Start();
                string target = proc.StandardOutput.ReadToEnd().Trim();

                if (!proc.WaitForExit(5000))
                    proc.Kill();

                return string.IsNullOrEmpty(target) ? null : target.RelativePath();
            }
            catch (Exception) {
                return null;
            }
        }

    }

}
#endif
