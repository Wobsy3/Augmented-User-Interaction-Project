// Note: this script was written with the help of an AI assistant (Claude, by Anthropic). See README.md > AI disclosure.
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace ARLingo.EditorTools
{
    /// <summary>
    /// "ARLingo > 5 Configure for Android" and "ARLingo > 6 Build Android APK".
    /// Also runnable headless:  Unity.exe -batchmode -quit -projectPath . -buildTarget Android
    ///                                    -executeMethod ARLingo.EditorTools.ARLingoAndroidBuild.BuildApkBatch
    /// The APK goes to Builds/ARLingo.apk (git-ignored).
    /// </summary>
    public static class ARLingoAndroidBuild
    {
        public const string ApkPath = "Builds/ARLingo.apk";

        [MenuItem("ARLingo/5 Configure for Android")]
        public static void ConfigureMenu()
        {
            Configure();
            EditorUtility.DisplayDialog("ARLingo", "Player settings set for Android:\n" +
                "name ARLingo, portrait, Android 10+, IL2CPP, ARM64.", "OK");
        }

        [MenuItem("ARLingo/6 Build Android APK")]
        public static void BuildMenu()
        {
            string result = BuildApk();
            EditorUtility.DisplayDialog("ARLingo", result, "OK");
            if (result.StartsWith("Built")) EditorUtility.RevealInFinder(ApkPath);
        }

        public static void BuildApkBatch()
        {
            string result = BuildApk();
            Debug.Log("ARLingo ANDROID: " + result);
            EditorApplication.Exit(result.StartsWith("Built") ? 0 : 1);
        }

        /// <summary>Player settings Vuforia needs on Android, plus a proper app name and portrait UI.</summary>
        public static void Configure()
        {
            var android = NamedBuildTarget.Android;
            PlayerSettings.productName = "ARLingo";
            PlayerSettings.companyName = "ARLingo";
            PlayerSettings.SetApplicationIdentifier(android, "com.arlingo.app");
            PlayerSettings.bundleVersion = "1.0";

            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel29;      // Vuforia: Android 10+
            PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevelAuto;
            PlayerSettings.SetScriptingBackend(android, ScriptingImplementation.IL2CPP);      // needed for ARM64
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;           // Vuforia: 64-bit only

            // the GUI is laid out for a portrait phone (1080 x 1920)
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
            PlayerSettings.allowedAutorotateToPortrait = true;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
            PlayerSettings.allowedAutorotateToLandscapeLeft = false;
            PlayerSettings.allowedAutorotateToLandscapeRight = false;

            AssetDatabase.SaveAssets();
        }

        public static string BuildApk()
        {
            if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Android, BuildTarget.Android))
                return "Android Build Support isn't installed for this Unity version. Add it in Unity Hub " +
                       "(Installs > 6000.6.0f1 > Add modules > Android Build Support, with OpenJDK and SDK & NDK).";

            if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android &&
                !EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android))
                return "Couldn't switch the project to Android.";

            Configure();
            EditorUserBuildSettings.buildAppBundle = false;     // a plain APK we can install directly

            string[] scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
            if (scenes.Length == 0) return "No scenes are ticked in the build list.";

            System.IO.Directory.CreateDirectory("Builds");
            BuildReport report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = ApkPath,
                target = BuildTarget.Android,
                targetGroup = BuildTargetGroup.Android,
                options = BuildOptions.None,
            });

            BuildSummary s = report.summary;
            if (s.result != BuildResult.Succeeded)
            {
                string firstError = report.steps.SelectMany(st => st.messages)
                    .FirstOrDefault(m => m.type == LogType.Error || m.type == LogType.Exception).content;
                return $"Build {s.result} with {s.totalErrors} error(s).\n{firstError}";
            }
            return $"Built {ApkPath} ({s.totalSize / (1024f * 1024f):0.0} MB) in {s.totalTime.TotalMinutes:0.0} min.";
        }
    }
}
