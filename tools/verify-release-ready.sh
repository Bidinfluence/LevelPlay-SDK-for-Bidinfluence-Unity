#!/usr/bin/env bash
# Release sanity checks for com.bidinfluence.levelplay (run from repository root).
set -euo pipefail
ROOT="$(cd "$(dirname "$0")/.." && pwd)"
cd "$ROOT"
ERR=0

fail() { echo "FAIL: $*" >&2; ERR=1; }

python3 -m json.tool package.json >/dev/null || fail "package.json must be valid JSON (python3 -m json.tool)"

py_pkg() { python3 -c "import json; d=json.load(open('package.json')); print(d$1)"; }

[[ "$(py_pkg "['name']")" == "com.bidinfluence.levelplay" ]] || fail "package name must be com.bidinfluence.levelplay"
[[ "$(py_pkg "['version']")" == "1.0.0" ]] || fail "package version must be 1.0.0"
[[ "$(py_pkg "['unity']")" == "2022.3" ]] || fail "package unity must be 2022.3"
[[ "$(py_pkg "['dependencies']['com.bidinfluence.sdk']")" == "1.0.0" ]] || fail "com.bidinfluence.sdk dependency must be 1.0.0"

[[ -s Editor/ISBidinfluenceCustomAdapterDependencies.xml ]] || fail "Editor/ISBidinfluenceCustomAdapterDependencies.xml must exist and not be empty"
python3 -c "import xml.etree.ElementTree as ET; ET.parse('Editor/ISBidinfluenceCustomAdapterDependencies.xml')" \
  || fail "Dependencies.xml must be well-formed XML"

[[ -s Runtime/Plugins/Android/proguard-user.txt ]] || fail "proguard-user.txt missing"
grep -q 'BidinfluenceUnityCustomAdapter' Runtime/Plugins/Android/proguard-user.txt || fail "proguard-user.txt must keep BidinfluenceUnityCustomAdapter"
if grep -E '^[[:space:]]*-keep[[:space:]]+class[[:space:]]+com\.bidinfluence\.\*\*' Runtime/Plugins/Android/proguard-user.txt >/dev/null; then
  fail "proguard-user.txt must not use broad com.bidinfluence.** keep"
fi

[[ -f Editor/iOS/BidinfluenceLevelPlayIosSkAdNetworkPostProcess.cs ]] || fail "missing iOS SKAdNetwork PostProcess"
[[ -f Tests/Editor/BidinfluenceLevelPlay.Editor.Tests.asmdef ]] || fail "missing Tests/Editor asmdef"
[[ -f Tests/Editor/PackageManifestAndDependenciesTests.cs ]] || fail "missing package hygiene tests"

if [[ -f Runtime/Plugins/iOS/WebView.mm ]] || [[ -f Runtime/Plugins/iOS/WebViewWithUIWebView.mm ]]; then
  fail "duplicate core WebView.mm must not ship in this adapter (use com.bidinfluence.sdk)"
fi

if git ls-files | grep -F 'bidinfluence-sdk-1.0.0.aar' >/dev/null; then
  fail "legacy monolithic bidinfluence-sdk-1.0.0.aar must not be tracked"
fi
if git ls-files | grep -F 'bidinfluence-sdk-1.0.0.aar.meta' >/dev/null; then
  fail "legacy monolithic bidinfluence-sdk-1.0.0.aar.meta must not be tracked"
fi

NATIVE_VER="$(sed -n 's/.*NativeAndroidBidinfluenceSdkVersion = "\([^"]*\)".*/\1/p' Runtime/LevelPlay/LevelPlayAdapterPackageInfo.cs | head -n1)"
[[ -n "$NATIVE_VER" ]] || fail "could not parse NativeAndroidBidinfluenceSdkVersion"
[[ "$NATIVE_VER" == "1.0.0" ]] || fail "NativeAndroidBidinfluenceSdkVersion must be 1.0.0"

for kind in lite-no-video full-video; do
  AAR="Runtime/Plugins/Android/bidinfluence-sdk-${kind}-${NATIVE_VER}.aar"
  [[ -f "$AAR" ]] || fail "expected bundled core AAR at $AAR"
done

if [[ -f Runtime/Plugins/Android/bidinfluence-sdk-1.0.0.aar ]] || [[ -f Runtime/Plugins/Android/bidinfluence-sdk-1.0.0.aar.meta ]]; then
  fail "legacy monolithic bidinfluence-sdk-1.0.0.aar files must not exist on disk"
fi
if ls Runtime/Plugins/Android/bidinfluence-sdk-webview-video-*.aar >/dev/null 2>&1; then
  fail "webview-video AAR must not ship; Android SDK 1.0.0 publishes lite and full only"
fi
if ls Runtime/Plugins/Android/bidinfluence-sdk-legacy-media-video-*.aar >/dev/null 2>&1; then
  fail "legacy-media-video AAR must not ship; Android SDK 1.0.0 publishes lite and full only"
fi

POST="Editor/Android/BidinfluenceLevelPlayAndroidGradlePostprocessor.cs"
[[ -f "$POST" ]] || fail "missing $POST"
grep -q "BidinfluenceAndroidGradleProjectPatcher" "$POST" || fail "$POST must delegate to BidinfluenceAndroidGradleProjectPatcher"
grep -q "appendAppLovinSdkDependency: false" "$POST" || fail "LevelPlay must not inject AppLovin SDK line"
grep -q "NativeAndroidBundledCoreAarWebViewVideoFileName" "$POST" || fail "$POST must pass bundled AAR names"
grep -q "EnsureLevelPlayAdapterProguardRules" "$POST" || fail "$POST must inject LevelPlay ProGuard rules"

if git ls-files '*.apk' '*.aab' '*.ipa' 2>/dev/null | grep -q .; then
  fail "APK/AAB/IPA must not be tracked"
fi
for p in Library Temp Logs UserSettings; do
  if git ls-files "$p" 2>/dev/null | grep -q .; then
    fail "Unity artifact path should not be tracked: $p"
  fi
done

grep -q 'v1\.0\.0' README.md || fail "README must mention v1.0.0"
grep -q '\[1\.0\.0\]' CHANGELOG.md || fail "CHANGELOG must mention [1.0.0]"
grep -q 'v1\.0\.0' RELEASE.md || fail "RELEASE.md must mention v1.0.0"
grep -q '2022\.3' README.md || fail "README must mention Unity 2022.3"
grep -q 'UserId\|user_id' Documentation~/LEVELPLAY.md || fail "LEVELPLAY.md must document user_id"
grep -q '1\.0\.0' README.md || fail "README must mention core peer 1.0.0"
grep -q 'bidinfluence-sdk-android' README.md || fail "README must mention bidinfluence-sdk-android"

if grep -RIl --exclude-dir=.git --exclude='*.aar' --exclude='verify-release-ready.sh' -e 'bidscube' -e 'Bidscube' -e 'BidsCube' -e 'BIDSCUBE' . >/dev/null; then
  fail "repository still contains Bidscube mentions"
fi

[[ -s RELEASE.md ]] || fail "RELEASE.md must not be empty"

grep -q 'public const string AdapterVersion = "1.0.0";' Runtime/LevelPlay/BidinfluenceLevelPlayBridgeConstants.cs || fail 'AdapterVersion must be "1.0.0"'
grep -q 'public const string UpmVersion = "1.0.0";' Runtime/LevelPlay/LevelPlayAdapterPackageInfo.cs || fail 'UpmVersion must be "1.0.0"'
grep -q 'ADAPTER_VERSION = "1.0.0";' Runtime/Plugins/Android/com/ironsource/adapters/custom/bidinfluence/BidinfluenceUnityCustomAdapter.java || fail 'Android ADAPTER_VERSION must be 1.0.0'
grep -q 'SDK_VERSION = "1.0.0";' Runtime/Plugins/Android/com/ironsource/adapters/custom/bidinfluence/BidinfluenceUnityCustomAdapter.java || fail 'Android SDK_VERSION must be 1.0.0'
grep -q 'kBidinfluenceLP_AdapterVersion = @"1.0.0";' Runtime/Plugins/iOS/BidinfluenceLevelPlayAdapterShared.h || fail 'iOS kBidinfluenceLP_AdapterVersion must be 1.0.0'
grep -q 'kBidinfluenceLP_NetworkSdkVersion = @"1.0.0";' Runtime/Plugins/iOS/BidinfluenceLevelPlayAdapterShared.h || fail 'iOS kBidinfluenceLP_NetworkSdkVersion must be 1.0.0'
grep -q 'setDisplayActivity' Runtime/LevelPlay/BidinfluenceLevelPlayAndroidInterop.cs || fail 'Android interop must call setDisplayActivity'

grep -qi 'applovin' package.json && fail "package.json must not reference AppLovin"
grep -qi 'Adapter for AppLovin' package.json 2>/dev/null && fail 'package.json must not claim "Adapter for AppLovin SDK"'

DESC="$(py_pkg "['description']")"
echo "$DESC" | grep -qi 'applovin' && fail "package description must not reference AppLovin"

if [[ $ERR -ne 0 ]]; then
  echo "verify-release-ready: completed with errors" >&2
  exit 1
fi
echo "verify-release-ready: OK"
