## [1.0.0] - 2026-12-23

First Bidinfluence LevelPlay Unity adapter release.

Depends on `com.bidinfluence.sdk` **1.0.0** (`v1.0.0`). Android core AARs are taken from [bidinfluence-sdk-android v1.0.0](https://github.com/Bidinfluence/bidinfluence-sdk-android/releases/tag/v1.0.0) (`sdk-liteNoVideo-release.aar`, `sdk-fullVideo-release.aar`).

### Changed

- Rebrand: packages, namespaces, native class names, and docs use **Bidinfluence**.
- UPM package **`com.bidinfluence.levelplay` 1.0.0**. Peer **`com.bidinfluence.sdk` 1.0.0**.
- Android JNI binds the foreground Activity through `BidinfluenceSDK.setDisplayActivity`.
- WebView / LegacyMedia Android feature sets reuse the full-video AAR.
- Refresh core AARs with `./tools/fetch-android-sdk-aars.sh 1.0.0`.

### Pre-rebrand lineage

The sections below keep the previous Unity LevelPlay adapter history.

---

## [1.2.13] - 2026-12-09

### Added

- **Tests/Editor:** NUnit EditMode coverage for `package.json` keys, EDM4U `Dependencies.xml` validity, ProGuard keep rules, bundled AAR hygiene, and `BidinfluenceTvVideoBackPolicy`.
- **Android:** `Runtime/Plugins/Android/proguard-user.txt` with targeted LevelPlay `BidinfluenceUnityCustom*` keep rules; Gradle postprocessor injects them into `unityLibrary` for R8.
- **iOS:** `BidinfluenceLevelPlayIosSkAdNetworkPostProcess` merges IronSource / LevelPlay `SKAdNetworkItems` without duplicates (`PrivacyInfo.xcprivacy` remains in peer `com.bidinfluence.sdk`).

### Changed

- Minimum Unity **`2022.3`** (aligned with peer `com.bidinfluence.sdk` and AppLovin companion).
- **`Editor/ISBidinfluenceCustomAdapterDependencies.xml`:** documents why Unity-bridge adapters stay source-based and reserves future Unity-flavored Maven/CocoaPods pins.
- README compatibility matrix: UPM ↔ LevelPlay ↔ Android/iOS native adapters ↔ core SDK / AAR pins.
- Package / adapter version **1.2.13** (aligned with native LevelPlay Android adapter train).

### Removed

- Duplicate iOS **`WebView.mm`** / **`WebViewWithUIWebView.mm`** (owned by peer `com.bidinfluence.sdk`).

### Notes

- Bundled core AARs **1.2.20** remain local (PluginImporter off + feature-set copy) until EDM4U can select a single Maven flavor at export. Native `levelplay-bidinfluence-adapter` / `LevelPlayMediationBidinfluenceAdapter` must not replace Unity bridge sources.

---

## [1.0.7] - 2026-11-16

### Added

- **Android TV / Apple TV:** `BidinfluenceTvPlatform`, `BidinfluenceTvVideoBackPolicy`, `BidinfluenceTvRemoteDriver`, `BidinfluenceMenuInput`; `AndroidManifest.xml` merges leanback/touchscreen as optional. Docs: `Documentation~/TV.md`.

### Changed

- **Peer dependency:** **`com.bidinfluence.sdk` 1.2.18** (aligned with [bidinfluence-sdk-unity](https://github.com/Bidinfluence/bidinfluence-sdk-unity) core — OpenRTB response helpers, video policies, Android feature-set tooling).
- Bundled native Android core AARs **1.2.20** with **four** flavors: lite-no-video, webview-video, legacy-media-video, full-video (same matrix as core `BidinfluenceAndroidFeatureSet` / AppLovin companion packaging).
- **`BidinfluenceLevelPlayAndroidGradlePostprocessor`** passes all four AAR names into shared **`BidinfluenceAndroidGradleProjectPatcher`**; adds Material Components when missing for AAR resource linking.
- **`BidinfluenceLevelPlayAndroidInterop`**: forwards **`BaseURL`** and **`AutoClose`** to native Java `SDKConfig.Builder` (parity with core Android sync).
- iOS / non-Android video show path uses **`BidinfluenceSDK.ShowRewardedVideoAd`** for LevelPlay rewarded placements.
- Package / adapter version **1.0.7**.

### Docs

- README clarifies architecture: this package is the **LevelPlay mediation layer**; creatives/runtime live in `com.bidinfluence.sdk`.

---

## [1.0.6] - 2026-07-27

### Added

- Forward publisher **`SDKConfig.UserId`** / **`BidinfluenceSDK.GetUserId()`** into native Android `SDKConfig.Builder.userId` during LevelPlay Java sync (SSP query param `user_id` for postback).
- Bundled native AARs refreshed with Bidinfluence Android **1.2.8** (`userId` / `user_id` on ad requests).

### Changed

- Package / adapter version **1.0.6**.
- **Peer dependency:** **`com.bidinfluence.sdk` 1.2.16** (C# `UserId` / `SetUserId` / `GetUserId` and native sync).

---

## [1.0.5] - 2026-05-06

### Changed

- **Peer dependency:** **`com.bidinfluence.sdk` 1.2.9** (assembly **`BidinfluenceSDK.Android`**; Gradle patcher / **`BidinfluenceDefineApplicator`** fixes in core).
- **Package / adapter version** **1.0.5** across UPM `package.json`, `BidinfluenceLevelPlayBridgeConstants.AdapterVersion`, Android `ADAPTER_VERSION` / `SDK_VERSION`, iOS `kBidinfluenceLP_*` strings.

---

### Added

- **Android:** Bundled **`bidinfluence-sdk-lite-no-video-1.2.4.aar`** (and optional **`bidinfluence-sdk-full-video-1.2.4.aar`** for **FullWithVideo**), plus **`BidinfluenceLevelPlayAndroidGradlePostprocessor`** using the shared **`BidinfluenceAndroidGradleProjectPatcher`** from **`com.bidinfluence.sdk` 1.2.8** (same **LiteNoVideo** / **FullWithVideo** behaviour as the AppLovin adapter, without injecting **`com.applovin:applovin-sdk`**).

### Changed

- **Peer dependency:** **`com.bidinfluence.sdk` 1.2.8** (align with core Unity SDK release).
- **Package / adapter version** **1.0.4** across UPM `package.json`, `BidinfluenceLevelPlayBridgeConstants.AdapterVersion`, Android `ADAPTER_VERSION` / `SDK_VERSION`, iOS `kBidinfluenceLP_*` strings.

---

## [1.0.3] - 2026-05-04

### Fixed

- Fixed invalid `package.json` formatting caused by a multiline description string.
- Updated adapter version constants to `1.0.3`.
- Updated documentation and install examples to `v1.0.3`.
- Ensured dependency XML is valid and not empty.

### Confirmed

- Package remains a companion adapter for `com.bidinfluence.sdk#v1.2.5`.
- Old `bidinfluence-sdk-1.0.0.aar` remains removed.
- Official Unity LevelPlay SDK remains external.

## [1.0.2] - 2026-05-04

### Fixed

- Fixed `package.json` formatting and trimmed dependencies to the adapter scope.
- Removed duplicated old `bidinfluence-sdk-1.0.0.aar` (and other stale Android binary templates bundled by mistake).
- Aligned adapter package with `com.bidinfluence.sdk#v1.2.5`.
- Clarified that official Unity LevelPlay SDK is external.
- Added or documented LevelPlay custom adapter dependency XML (`Editor/ISBidinfluenceCustomAdapterDependencies.xml`).

### Changed

- Bumped package version to `1.0.2`.
- Updated bridge adapter version constants to `1.0.2` (C#, Android, iOS).
- Android: `BidinfluenceUnityCustomAdapter` no longer initializes Java Bidinfluence SDK with a default config; it waits for Unity C# init and JVM sync via the bridge.

### Validation

- Package should install as `com.bidinfluence.levelplay`.
- No old core AAR should be bundled from this repo.
- Unity-Test-App should be able to add this package by Git tag `v1.0.2`.

## [1.0.1] - 2026-04-30

### Added

- Android: explicit JNI `BidinfluenceSDK.setActivity` via `(Landroid/app/Activity;)V` so `UnityPlayerGameActivity` (Unity 6) binds correctly; optional Unity Ads mediation artifacts documented for custom `mainTemplate` projects.

### Changed

- Package / adapter version **1.0.1** across UPM `package.json`, `BidinfluenceLevelPlayBridgeConstants.AdapterVersion`, Android `ADAPTER_VERSION` / `SDK_VERSION`, iOS `kBidinfluenceLP_*` strings (single release train per `RELEASE.md`).

### Notes

- Tag **`v1.0.1`** for GitHub Release / UPM git URL must match these strings (CI `release.yml`).

## [1.0.0] - 2026-03-18

### Added

- Bundled **`bidinfluence-sdk-1.0.0.aar`** under `Runtime/Plugins/Android` and Editor **`BidinfluenceAndroidGradlePostprocessor`** to inject required Maven dependencies (full Bidinfluence Android stack without a separate Maven install). See `Documentation~/ANDROID_BUNDLED_SDK.md`.
- Unity LevelPlay bridge contract for Banner, Interstitial, Video, and Native.
- iOS bridge callback routing for interstitial and rewarded lifecycle events.
- Documentation split between core Unity SDK usage and `Documentation~/LEVELPLAY.md` for mediation flow.

### Changed

- Unified package version to `1.0.0`.
- Aligned preload/show behavior in `BidinfluenceLevelPlayBridge` for interstitial and video flows.
- iOS LevelPlay: refactored into **`BidinfluenceLevelPlayAdapterShared.h`** (version **1.0.0**, placement key, main-thread helper, IronSource macro), **`BidinfluenceLevelPlayISAdapterHelpers.h`**, slimmer **`BidinfluenceLevelPlayBridge.mm`**; adapters use shared helpers; `LEVELPLAY.md` updated.

### Notes

- The Unity package remains the runtime SDK for Unity applications.
- Native LevelPlay integration details live in `Documentation~/LEVELPLAY.md`.
