using System;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;

namespace FindTheExit.Editor
{
    // Also callable from the command line with -executeMethod.
    public static class BuildMenu
    {
        private const string OutputPath = "Builds/Windows/FindTheExit.exe";

        [MenuItem("Find the Exit/Build for Windows")]
        public static void BuildWindows()
        {
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = EditorBuildSettings.scenes.Select(scene => scene.path).ToArray(),
                locationPathName = OutputPath,
                target = BuildTarget.StandaloneWindows64
            });
            if (report.summary.result != BuildResult.Succeeded)
                throw new InvalidOperationException($"Build failed with {report.summary.totalErrors} errors.");
        }
    }
}
