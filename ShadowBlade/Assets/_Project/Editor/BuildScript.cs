using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace Game.Editor
{
    /// <summary>
    /// Builds usable from the Tools menu or the command line, e.g.:
    /// Unity.exe -batchmode -quit -projectPath ShadowBlade -buildTarget Android
    ///     -executeMethod Game.Editor.BuildScript.BuildAndroidDevApk
    /// Output goes to the git-ignored Builds/ folder. Test rooms in Scenes/Dev/ are only included
    /// in development builds.
    /// </summary>
    public static class BuildScript
    {
        private const string BuildRoot = "Builds";
        private const string DevScenesFolder = "/Scenes/Dev/";

        [MenuItem("Tools/Build/Android Dev APK")]
        public static void BuildAndroidDevApk()
        {
            EditorUserBuildSettings.buildAppBundle = false;
            Build(BuildTarget.Android, Path.Combine(BuildRoot, "Android", "ShadowBlade-dev.apk"), BuildOptions.Development);
        }

        [MenuItem("Tools/Build/Android Release APK")]
        public static void BuildAndroidReleaseApk()
        {
            EditorUserBuildSettings.buildAppBundle = false;
            Build(BuildTarget.Android, Path.Combine(BuildRoot, "Android", "ShadowBlade.apk"), BuildOptions.None);
        }

        [MenuItem("Tools/Build/Windows Dev")]
        public static void BuildWindowsDev()
        {
            Build(BuildTarget.StandaloneWindows64, Path.Combine(BuildRoot, "Windows", "ShadowBlade.exe"), BuildOptions.Development);
        }

        private static void Build(BuildTarget target, string outputPath, BuildOptions options)
        {
            bool development = (options & BuildOptions.Development) != 0;
            string[] scenes = EditorBuildSettings.scenes
                .Where(scene => scene.enabled && (development || !scene.path.Contains(DevScenesFolder)))
                .Select(scene => scene.path)
                .ToArray();

            BuildReport report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = outputPath,
                target = target,
                targetGroup = BuildPipeline.GetBuildTargetGroup(target),
                options = options,
            });

            BuildSummary summary = report.summary;
            // summary.totalSize doesn't match the APK on disk, so measure the file when there is one.
            long sizeBytes = File.Exists(outputPath) ? new FileInfo(outputPath).Length : (long)summary.totalSize;
            float sizeMb = sizeBytes / (1024f * 1024f);
            Debug.Log($"[BuildScript] {target} build {summary.result}: {outputPath} ({sizeMb:F1} MB, {summary.totalTime})");

            if (Application.isBatchMode && summary.result != BuildResult.Succeeded)
                EditorApplication.Exit(1);
        }
    }
}
