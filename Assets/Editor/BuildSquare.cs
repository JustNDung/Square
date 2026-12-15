using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class BuildSquare
{
    [MenuItem("Square/Build Windows")]
    public static void Windows()
    {
        foreach (string layout in Square.Puzzle.Campaign.Levels)
        {
            var board = new Square.Puzzle.Board(layout);
            if (InitSceneUIManager.Par(board) <= 0) throw new Exception("Unsolvable level " + layout);
        }
        const string folder = "Builds/Windows";
        Directory.CreateDirectory(folder);
        var result = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = new[] { "Assets/Scenes/InitScene.unity" },
            locationPathName = folder + "/Square.exe",
            target = BuildTarget.StandaloneWindows64,
            options = BuildOptions.None
        });
        if (result.summary.result != BuildResult.Succeeded) throw new Exception("Windows build failed");
        File.Copy("Assets/Resources/Coast/OFL.txt", folder + "/Lilita-One-License.txt", true);
        Debug.Log("Square built at " + result.summary.outputPath);
    }
}
