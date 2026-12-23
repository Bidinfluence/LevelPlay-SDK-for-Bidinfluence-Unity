using System;
using System.IO;
using BidinfluenceSDK;
using BidinfluenceSDK.Editor.Android;
using UnityEditor.Android;

namespace BidinfluenceSDK.LevelPlay.Editor.Android
{
    /// <summary>
    /// LevelPlay companion: injects one Bidinfluence core AAR into <c>unityLibrary/libs/</c> via the shared
    /// <see cref="BidinfluenceAndroidGradleProjectPatcher"/> from <c>com.bidinfluence.sdk</c>.
    /// Does <b>not</b> inject <c>com.applovin:applovin-sdk</c> or IronSource (publisher supplies LevelPlay).
    /// </summary>
    internal sealed class BidinfluenceLevelPlayAndroidGradlePostprocessor : IPostGenerateGradleAndroidProject
    {
        public int callbackOrder => 50;

        public void OnPostGenerateGradleAndroidProject(string path)
        {
            BidinfluenceAndroidGradleProjectPatcher.OnPostGenerateGradleAndroidProject(
                path,
                logPrefix: "[Bidinfluence LevelPlay]",
                packageAssembly: typeof(LevelPlayAdapterPackageInfo).Assembly,
                appendAppLovinSdkDependency: false,
                new BidinfluenceAndroidBundledCoreAarNames(
                    LevelPlayAdapterPackageInfo.NativeAndroidBidinfluenceSdkVersion,
                    LevelPlayAdapterPackageInfo.NativeAndroidBundledCoreAarLiteFileName,
                    LevelPlayAdapterPackageInfo.NativeAndroidBundledCoreAarWebViewVideoFileName,
                    LevelPlayAdapterPackageInfo.NativeAndroidBundledCoreAarLegacyMediaVideoFileName,
                    LevelPlayAdapterPackageInfo.NativeAndroidBundledCoreAarFullFileName));
            EnsureMaterialComponents(path);
            EnsureLevelPlayAdapterProguardRules(path);
        }

        /// <summary>
        /// Bundled core AARs may reference Material attrs (e.g. <c>?attr/colorOnSurface</c>) without a POM.
        /// </summary>
        static void EnsureMaterialComponents(string pathFromUnity)
        {
            const string coordinate = "com.google.android.material:material:1.12.0";
            var gradle = ResolveUnityLibraryGradle(pathFromUnity);
            if (string.IsNullOrEmpty(gradle) || !File.Exists(gradle))
                return;

            try
            {
                var content = File.ReadAllText(gradle);
                if (content.IndexOf("com.google.android.material:material", StringComparison.Ordinal) >= 0)
                    return;

                const string needle = "dependencies {";
                var idx = content.IndexOf(needle, StringComparison.Ordinal);
                if (idx < 0)
                {
                    UnityEngine.Debug.LogWarning(
                        "[Bidinfluence LevelPlay] Could not add Material Components: dependencies block not found in " + gradle);
                    return;
                }

                var insertAt = idx + needle.Length;
                content = content.Insert(insertAt, "\n    implementation '" + coordinate + "'");
                File.WriteAllText(gradle, content);
                UnityEngine.Debug.Log("[Bidinfluence LevelPlay] Added " + coordinate + " for Bidinfluence AAR resource linking.");
            }
            catch (Exception e)
            {
                UnityEngine.Debug.LogWarning("[Bidinfluence LevelPlay] Could not add Material Components: " + e.Message);
            }
        }

        static string ResolveUnityLibraryGradle(string pathFromUnity)
        {
            if (string.IsNullOrEmpty(pathFromUnity))
                return null;

            var direct = Path.Combine(pathFromUnity, "build.gradle");
            if (File.Exists(direct) && pathFromUnity.Replace('\\', '/').EndsWith("unityLibrary", StringComparison.OrdinalIgnoreCase))
                return direct;

            var nested = Path.Combine(pathFromUnity, "unityLibrary", "build.gradle");
            if (File.Exists(nested))
                return nested;

            return File.Exists(direct) ? direct : null;
        }

        /// <summary>
        /// Appends targeted LevelPlay CustomAdapter keep rules into unityLibrary so R8
        /// cannot strip reflection entry points (no broad <c>com.bidinfluence.**</c> keep).
        /// </summary>
        static void EnsureLevelPlayAdapterProguardRules(string pathFromUnity)
        {
            const string marker = "BidinfluenceUnityCustomAdapter";
            var unityLibrary = ResolveUnityLibraryRoot(pathFromUnity);
            if (string.IsNullOrEmpty(unityLibrary))
                return;

            var dest = Path.Combine(unityLibrary, "proguard-bidinfluence-levelplay.txt");
            try
            {
                var rules = LoadPackageProguardUserTxt();
                if (string.IsNullOrEmpty(rules))
                    return;

                if (File.Exists(dest) && File.ReadAllText(dest).IndexOf(marker, StringComparison.Ordinal) >= 0)
                    return;

                File.WriteAllText(dest, rules);
                AppendProguardFileReference(ResolveUnityLibraryGradle(pathFromUnity), "proguard-bidinfluence-levelplay.txt");
                UnityEngine.Debug.Log("[Bidinfluence LevelPlay] Wrote LevelPlay adapter ProGuard keep rules for R8.");
            }
            catch (Exception e)
            {
                UnityEngine.Debug.LogWarning("[Bidinfluence LevelPlay] Could not inject ProGuard rules: " + e.Message);
            }
        }

        static string ResolveUnityLibraryRoot(string pathFromUnity)
        {
            if (string.IsNullOrEmpty(pathFromUnity))
                return null;

            var normalized = pathFromUnity.Replace('\\', '/');
            if (normalized.EndsWith("unityLibrary", StringComparison.OrdinalIgnoreCase))
                return pathFromUnity;

            var nested = Path.Combine(pathFromUnity, "unityLibrary");
            return Directory.Exists(nested) ? nested : null;
        }

        static string LoadPackageProguardUserTxt()
        {
            try
            {
                var packageInfo = UnityEditor.PackageManager.PackageInfo.FindForAssembly(
                    typeof(LevelPlayAdapterPackageInfo).Assembly);
                if (packageInfo != null && !string.IsNullOrEmpty(packageInfo.resolvedPath))
                {
                    var candidate = Path.Combine(
                        packageInfo.resolvedPath, "Runtime", "Plugins", "Android", "proguard-user.txt");
                    if (File.Exists(candidate))
                        return File.ReadAllText(candidate);
                }
            }
            catch
            {
                // package lookup optional outside UPM
            }

            // Fallback keep rules (must stay in sync with Runtime/Plugins/Android/proguard-user.txt).
            return
                "# LevelPlay Unity CustomAdapter reflection entry points\n" +
                "-keep class com.ironsource.adapters.custom.bidinfluence.BidinfluenceUnityCustomAdapter {\n" +
                "    public <init>(com.ironsource.mediationsdk.model.NetworkSettings);\n" +
                "}\n" +
                "-keep class com.ironsource.adapters.custom.bidinfluence.BidinfluenceUnityCustomBanner {\n" +
                "    public <init>(com.ironsource.mediationsdk.model.NetworkSettings);\n" +
                "}\n" +
                "-keep class com.ironsource.adapters.custom.bidinfluence.BidinfluenceUnityCustomInterstitial {\n" +
                "    public <init>(com.ironsource.mediationsdk.model.NetworkSettings);\n" +
                "}\n" +
                "-keep class com.ironsource.adapters.custom.bidinfluence.BidinfluenceUnityCustomRewardedVideo {\n" +
                "    public <init>(com.ironsource.mediationsdk.model.NetworkSettings);\n" +
                "}\n";
        }

        static void AppendProguardFileReference(string gradlePath, string relativeProguardFile)
        {
            if (string.IsNullOrEmpty(gradlePath) || !File.Exists(gradlePath))
                return;

            var content = File.ReadAllText(gradlePath);
            if (content.IndexOf(relativeProguardFile, StringComparison.Ordinal) >= 0)
                return;

            // Unity exports vary; prefer consumerProguardFiles when present, else proguardFiles.
            const string consumerNeedle = "consumerProguardFiles";
            var consumerIdx = content.IndexOf(consumerNeedle, StringComparison.Ordinal);
            if (consumerIdx >= 0)
            {
                var open = content.IndexOf('\'', consumerIdx);
                if (open < 0)
                    open = content.IndexOf('"', consumerIdx);
                if (open > 0)
                {
                    content = content.Insert(open + 1, relativeProguardFile + "', '");
                    File.WriteAllText(gradlePath, content);
                    return;
                }
            }

            const string proguardNeedle = "proguardFiles";
            var idx = content.IndexOf(proguardNeedle, StringComparison.Ordinal);
            if (idx < 0)
                return;

            var paren = content.IndexOf('(', idx);
            if (paren < 0)
                return;

            content = content.Insert(paren + 1, " '" + relativeProguardFile + "',");
            File.WriteAllText(gradlePath, content);
        }
    }
}
