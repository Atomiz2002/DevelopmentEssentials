#if UNITY_EDITOR
using UnityEditor.Build;
using UnityEditor.Build.Reporting;

namespace DevelopmentEssentials.FilteredConsole {

    /// Logs are always on while building, restored afterwards (also when the build fails).
    public class FilteredConsoleBuildLogHandler : IPreprocessBuildWithReport, IPostprocessBuildWithReport {

        private static bool wasEnabled = true;
        private static bool active;

        public int callbackOrder => 0;

        public void OnPreprocessBuild(BuildReport report) {
            FilteredConsoleLogger.ToggleLogs(true, out wasEnabled, "Build started");
            active = true;
            UnityEditor.EditorApplication.delayCall += RestoreIfBuildFailed;
        }

        public void OnPostprocessBuild(BuildReport report) => Restore("Build ended");

        // OnPostprocessBuild isn't called for failed/cancelled builds
        private static void RestoreIfBuildFailed() {
            if (!UnityEditor.BuildPipeline.isBuildingPlayer)
                Restore("Build stopped");
            else
                UnityEditor.EditorApplication.delayCall += RestoreIfBuildFailed;
        }

        private static void Restore(string reason) {
            if (!active)
                return;

            active = false;
            FilteredConsoleLogger.ToggleLogs(wasEnabled, reason);
        }

    }

}
#endif
