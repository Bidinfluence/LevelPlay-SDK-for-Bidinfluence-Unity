using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using NUnit.Framework;
using UnityEngine;

namespace BidinfluenceSDK.LevelPlay.Tests
{
    /// <summary>
    /// EditMode smoke tests for UPM / EDM4U hygiene.
    /// </summary>
    public sealed class PackageManifestAndDependenciesTests
    {
        static string PackageRoot
        {
            get
            {
                var dataPath = Application.dataPath;

                var projectRoot = Path.GetFullPath(Path.Combine(dataPath, ".."));
                var rootPkg = Path.Combine(projectRoot, "package.json");
                if (File.Exists(rootPkg) && File.ReadAllText(rootPkg).Contains("com.bidinfluence.levelplay"))
                    return projectRoot;

                var packagesRoot = Path.Combine(projectRoot, "Packages");
                if (Directory.Exists(packagesRoot))
                {
                    foreach (var dir in Directory.GetDirectories(packagesRoot))
                    {
                        var pkg = Path.Combine(dir, "package.json");
                        if (!File.Exists(pkg))
                            continue;
                        var text = File.ReadAllText(pkg);
                        if (text.Contains("\"name\": \"com.bidinfluence.levelplay\"") ||
                            text.Contains("\"name\":\"com.bidinfluence.levelplay\""))
                            return dir;
                    }
                }

                var cacheRoot = Path.Combine(projectRoot, "Library", "PackageCache");
                if (Directory.Exists(cacheRoot))
                {
                    foreach (var dir in Directory.GetDirectories(cacheRoot, "com.bidinfluence.levelplay@*"))
                    {
                        if (File.Exists(Path.Combine(dir, "package.json")))
                            return dir;
                    }
                }

                foreach (var info in UnityEditor.PackageManager.PackageInfo.GetAllRegisteredPackages())
                {
                    if (info != null && info.name == "com.bidinfluence.levelplay" &&
                        !string.IsNullOrEmpty(info.resolvedPath) &&
                        File.Exists(Path.Combine(info.resolvedPath, "package.json")))
                        return info.resolvedPath;
                }

                Assert.Fail("Could not resolve com.bidinfluence.levelplay package root from this Unity project.");
                return null;
            }
        }

        [Test]
        public void PackageJson_HasRequiredKeysAndPeerDependency()
        {
            var path = Path.Combine(PackageRoot, "package.json");
            Assert.IsTrue(File.Exists(path), "package.json missing");

            var json = File.ReadAllText(path);
            Assert.IsFalse(string.IsNullOrWhiteSpace(json));

            Assert.IsTrue(Regex.IsMatch(json, "\"name\"\\s*:\\s*\"com\\.bidinfluence\\.levelplay\""), "name");
            Assert.IsTrue(Regex.IsMatch(json, "\"version\"\\s*:\\s*\"\\d+\\.\\d+\\.\\d+\""), "version semver");
            Assert.IsTrue(Regex.IsMatch(json, "\"unity\"\\s*:\\s*\"2022\\.3\""), "unity min must be 2022.3");
            Assert.IsTrue(Regex.IsMatch(json, "\"com\\.bidinfluence\\.sdk\"\\s*:\\s*\"1\\.0\\.0\""), "peer com.bidinfluence.sdk");
            Assert.IsTrue(Regex.IsMatch(json, "\"version\"\\s*:\\s*\"1\\.0\\.0\""), "package version must be 1.0.0");
            Assert.IsFalse(Regex.IsMatch(json, "(?i)applovin"), "must not reference AppLovin");
        }

        [Test]
        public void PackageJson_VersionMatchesCSharpConstants()
        {
            var path = Path.Combine(PackageRoot, "package.json");
            var json = File.ReadAllText(path);
            var m = Regex.Match(json, "\"version\"\\s*:\\s*\"([^\"]+)\"");
            Assert.IsTrue(m.Success, "version field");
            var pkgVersion = m.Groups[1].Value;

            Assert.AreEqual(pkgVersion, LevelPlayAdapterPackageInfo.UpmVersion);
            Assert.AreEqual(pkgVersion, BidinfluenceLevelPlayBridgeConstants.AdapterVersion);
        }

        [Test]
        public void DependenciesXml_IsValidAndHasExpectedSections()
        {
            var path = Path.Combine(PackageRoot, "Editor", "ISBidinfluenceCustomAdapterDependencies.xml");
            Assert.IsTrue(File.Exists(path), "Dependencies.xml missing");
            Assert.Greater(new FileInfo(path).Length, 0, "Dependencies.xml must not be empty");

            var doc = XDocument.Load(path);
            Assert.AreEqual("dependencies", doc.Root?.Name.LocalName);
            Assert.NotNull(doc.Root?.Element("androidPackages"));
            Assert.NotNull(doc.Root?.Element("iosPods"));
        }

        [Test]
        public void DependenciesXml_DoesNotPinNativeOnlyAdapterYet()
        {
            var path = Path.Combine(PackageRoot, "Editor", "ISBidinfluenceCustomAdapterDependencies.xml");
            var text = File.ReadAllText(path);
            var doc = XDocument.Load(path);
            var androidSpecs = doc.Root?
                .Element("androidPackages")?
                .Elements("androidPackage")
                .Select(e => (string)e.Attribute("spec"))
                .Where(s => !string.IsNullOrEmpty(s))
                .ToList() ?? new List<string>();
            var iosPods = doc.Root?
                .Element("iosPods")?
                .Elements("iosPod")
                .Select(e => (string)e.Attribute("name"))
                .Where(s => !string.IsNullOrEmpty(s))
                .ToList() ?? new List<string>();

            CollectionAssert.IsEmpty(androidSpecs);
            CollectionAssert.IsEmpty(iosPods);
            StringAssert.Contains("Unity-bridge", text);
        }

        [Test]
        public void ProguardUserTxt_KeepsUnityCustomAdaptersOnly()
        {
            var path = Path.Combine(PackageRoot, "Runtime", "Plugins", "Android", "proguard-user.txt");
            Assert.IsTrue(File.Exists(path), "proguard-user.txt missing");
            var text = File.ReadAllText(path);

            StringAssert.Contains("BidinfluenceUnityCustomAdapter", text);
            StringAssert.Contains("BidinfluenceUnityCustomBanner", text);
            StringAssert.Contains("BidinfluenceUnityCustomInterstitial", text);
            StringAssert.Contains("BidinfluenceUnityCustomRewardedVideo", text);
            Assert.IsFalse(Regex.IsMatch(text, @"-keep\s+class\s+com\.bidinfluence\.\*\*"),
                "must not use broad com.bidinfluence.** keep");
        }

        [Test]
        public void BundledCoreAarNames_MatchPackageInfo()
        {
            var androidDir = Path.Combine(PackageRoot, "Runtime", "Plugins", "Android");
            Assert.IsTrue(Directory.Exists(androidDir));

            var expected = new[]
            {
                LevelPlayAdapterPackageInfo.NativeAndroidBundledCoreAarLiteFileName,
                LevelPlayAdapterPackageInfo.NativeAndroidBundledCoreAarWebViewVideoFileName,
                LevelPlayAdapterPackageInfo.NativeAndroidBundledCoreAarLegacyMediaVideoFileName,
                LevelPlayAdapterPackageInfo.NativeAndroidBundledCoreAarFullFileName
            };

            foreach (var name in expected)
                Assert.IsTrue(File.Exists(Path.Combine(androidDir, name)), "missing " + name);

            Assert.IsFalse(File.Exists(Path.Combine(androidDir, "bidinfluence-sdk-1.0.0.aar")),
                "stale bidinfluence-sdk-1.0.0.aar must not exist");
        }

        [Test]
        public void DoesNotShipDuplicateCoreWebViewMm()
        {
            var iosDir = Path.Combine(PackageRoot, "Runtime", "Plugins", "iOS");
            Assert.IsFalse(File.Exists(Path.Combine(iosDir, "WebView.mm")),
                "WebView.mm belongs to com.bidinfluence.sdk, not this adapter");
            Assert.IsFalse(File.Exists(Path.Combine(iosDir, "WebViewWithUIWebView.mm")),
                "WebViewWithUIWebView.mm belongs to com.bidinfluence.sdk, not this adapter");
        }
    }
}
