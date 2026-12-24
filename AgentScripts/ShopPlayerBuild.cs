using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
public static class ShopPlayerBuild
{
    public static string All()
    {
        const string output="Builds/THE SHOP";
        Directory.CreateDirectory(output);
        var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions {
            scenes=new[]{"Assets/THE_SHOP/Scenes/Night Shift.unity"},
            locationPathName=output+"/THE SHOP.exe",
            target=BuildTarget.StandaloneWindows64,
            options=BuildOptions.None
        });
        return "Build: "+report.summary.result+"; errors: "+report.summary.totalErrors+
            "; warnings: "+report.summary.totalWarnings+"; size: "+report.summary.totalSize;
    }
}