using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class OneTouchCloudBuild
{
    public static void BuildAndroid()
    {
        // Select Android before creating the scene or invoking the build pipeline.
        if (!EditorUserBuildSettings.SwitchActiveBuildTarget(
            BuildTargetGroup.Android,
            BuildTarget.Android
        ))
        {
            throw new BuildFailedException("Could not switch Unity to the Android build target.");
        }

        // Generate the starter match scene in the Unity project.
        SetupOneTouchScene.BuildScene();

        PlayerSettings.productName = "ONE TOUCH";
        PlayerSettings.SetApplicationIdentifier(
            BuildTargetGroup.Android,
            "com.onetouchvr.game"
        );
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;

        string projectRoot = Directory.GetParent(Application.dataPath).FullName;
        string outputDirectory = Path.Combine(projectRoot, "Build");
        Directory.CreateDirectory(outputDirectory);

        var options = new BuildPlayerOptions
        {
            scenes = new[] { "Assets/Scenes/OneTouchMatch.unity" },
            locationPathName = Path.Combine(outputDirectory, "ONE-TOUCH.apk"),
            target = BuildTarget.Android,
            options = BuildOptions.None
        };

        BuildReport report = BuildPipeline.BuildPlayer(options);
        if (report.summary.result != BuildResult.Succeeded)
        {
            throw new BuildFailedException(
                "ONE TOUCH Android build failed: " + report.summary.result +
                " (" + report.summary.totalErrors + " errors)"
            );
        }

        Debug.Log("ONE TOUCH Android APK created at: " + options.locationPathName);
    }
}
