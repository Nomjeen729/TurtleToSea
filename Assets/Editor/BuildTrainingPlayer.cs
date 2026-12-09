using System;
using UnityEditor;
using UnityEditor.Build.Reporting;

public static class BuildTrainingPlayer
{
    private const string ScenePath = "Assets/Scenes/TurtleBeach.unity";

    [MenuItem("TurtleToSea/Build Training Player")]
    public static void Build()
    {
        BuildWindowsPlayer("TrainingPlayer/TurtleTraining.exe");
    }

    [MenuItem("TurtleToSea/Build Windows Demo")]
    private static void BuildDemo()
    {
        BuildWindowsPlayer("DemoBuild/TurtleToSea.exe");
    }

    private static void BuildWindowsPlayer(string output)
    {
        var report = BuildPipeline.BuildPlayer(
            new[] { ScenePath }, output, BuildTarget.StandaloneWindows64, BuildOptions.None);
        if (report.summary.result != BuildResult.Succeeded)
            throw new Exception($"Build failed for {output}: {report.summary.result}");
    }
}
