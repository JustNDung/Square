using System;
using System.IO;
using System.IO.Compression;
using System.Security.Cryptography;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class BuildSquare
{
    static void VerifyCampaign()
    {
        foreach (string layout in Square.Puzzle.Campaign.Levels)
        {
            var board = new Square.Puzzle.Board(layout);
            if (InitSceneUIManager.Par(board) <= 0) throw new Exception("Unsolvable level " + layout);
        }
    }

    [MenuItem("Square/Build itch.io Web")]
    public static void Web()
    {
        VerifyCampaign();
        const string folder = "Builds/SquareWeb";
        var compression = PlayerSettings.WebGL.compressionFormat;
        var fallback = PlayerSettings.WebGL.decompressionFallback;
        var template = PlayerSettings.WebGL.template;
        try
        {
            PlayerSettings.WebGL.template = "PROJECT:Square";
            PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip;
            PlayerSettings.WebGL.decompressionFallback = true;
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = new[] { "Assets/Scenes/InitScene.unity" },
                locationPathName = folder,
                target = BuildTarget.WebGL,
                options = BuildOptions.None
            });
            if (report.summary.result != BuildResult.Succeeded) throw new Exception("Web build failed");
            File.Copy("Assets/Resources/Coast/OFL.txt", folder + "/Lilita-One-License.txt", true);
            PackageWeb(folder);
            Debug.Log("Square web built at " + report.summary.outputPath);
        }
        finally
        {
            PlayerSettings.WebGL.template = template;
            PlayerSettings.WebGL.compressionFormat = compression;
            PlayerSettings.WebGL.decompressionFallback = fallback;
        }
    }

    static void PackageWeb(string folder)
    {
        // Include only the files used by our single-threaded web template.
        string index = File.ReadAllText(Path.Combine(folder, "index.html"));
        string[] entries = { "index.html", "Lilita-One-License.txt", "Build/SquareWeb.loader.js",
            "Build/SquareWeb.data.unityweb", "Build/SquareWeb.framework.js.unityweb",
            "Build/SquareWeb.wasm.unityweb" };
        const string output = "Builds/Itch/Square-Web.zip";
        Directory.CreateDirectory("Builds/Itch");
        string temp = Path.Combine("Builds/Itch", Path.GetRandomFileName());
        try
        {
            long total = 0;
            using (var zip = ZipFile.Open(temp, ZipArchiveMode.Create))
            foreach (string entry in entries)
            {
                string path = Path.Combine(folder, entry);
                long size = new FileInfo(path).Length;
                total += size;
                if (size <= 0 || size > 200000000 || total > 500000000)
                    throw new InvalidDataException("Invalid itch.io file size at " + entry);
                if (entry.StartsWith("Build/") && !index.Contains(entry))
                    throw new InvalidDataException("Missing from the web template: " + entry);
                zip.CreateEntryFromFile(path, entry);
            }
            using (var hash = SHA256.Create())
            using (var zip = ZipFile.OpenRead(temp))
            foreach (string entry in entries)
            using (var original = File.OpenRead(Path.Combine(folder, entry)))
            using (var packed = zip.GetEntry(entry).Open())
            {
                if (!System.Linq.Enumerable.SequenceEqual(hash.ComputeHash(original), hash.ComputeHash(packed)))
                    throw new InvalidDataException("ZIP verification failed for " + entry);
            }
            File.Copy(temp, output, true);
        }
        finally { File.Delete(temp); }
    }

    [MenuItem("Square/Build Windows")]
    public static void Windows()
    {
        VerifyCampaign();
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
