# Bidinfluence LevelPlay Adapter (`com.bidinfluence.levelplay`)

This UPM package is **`com.bidinfluence.levelplay`**: a Unity ↔ native **LevelPlay (IronSource) custom adapter bridge** for Bidinfluence. It is **not** the Bidinfluence core SDK, **not** the official Unity LevelPlay package, and **not** an AppLovin adapter.

**Minimum Unity:** **2022.3** (aligned with peer `com.bidinfluence.sdk`).

## Compatibility matrix

| Component | Version |
|-----------|---------|
| **This UPM** (`com.bidinfluence.levelplay`) | **1.0.0** |
| Peer **`com.bidinfluence.sdk`** | **1.0.0** |
| Bundled Android core AARs | **1.0.0** (lite-no-video / full-video) from [bidinfluence-sdk-android](https://github.com/Bidinfluence/bidinfluence-sdk-android/releases/tag/v1.0.0) |
| Official LevelPlay Unity | install separately (e.g. `com.unity.services.levelplay` **9.4.0+**) |
| Native LevelPlay Android adapter (Maven, non-Unity apps) | `com.bidinfluence:levelplay-bidinfluence-adapter` — **not** used by this Unity bridge |
| Native LevelPlay iOS adapter (CocoaPods) | `LevelPlayMediationBidinfluenceAdapter` — **not** used by this Unity bridge |

## Architecture

```text
Game (Unity)
  → BidinfluenceSDK.Initialize (com.bidinfluence.sdk)
    → LevelPlay / IronSource mediation
       → BidinfluenceUnityCustom* / ISBidinfluenceCustom* (this package)
            → BidinfluenceLevelPlayBridge (C#)
                 → BidinfluenceSDK creatives / native Java BidinfluenceSDK
```

Core advertising runtime (URL builders, OpenRTB response parsing, video policies, consent, `PrivacyInfo.xcprivacy` + SKAdNetwork merge) lives in **[`bidinfluence-sdk-unity`](https://github.com/Bidinfluence/bidinfluence-sdk-unity)** (`com.bidinfluence.sdk`). This repo only adds the **LevelPlay mediation layer**.

## Core SDK (required)

Add **`com.bidinfluence.sdk`** at **[v1.0.0](https://github.com/Bidinfluence/bidinfluence-sdk-unity.git#v1.0.0)**. Core **C# runtime**, **`BidinfluenceAndroidExportSettings`** (Lite / WebView / LegacyMedia / Full video), and shared **`BidinfluenceAndroidGradleProjectPatcher`** live there.

This adapter ships **bundled** native core AARs under **`Runtime/Plugins/Android/`** (Android PluginImporter **off**; postprocessor copies one into **`unityLibrary/libs/`**). EDM4U cannot select a single feature-set flavor at export time, so these AARs remain local until feature-set-aware Maven resolution exists. See [`Documentation~/ANDROID_BUNDLED_SDK.md`](Documentation~/ANDROID_BUNDLED_SDK.md).

Android SDK **1.0.0** publishes two flavors. WebView / LegacyMedia feature sets reuse the full-video AAR.

| Feature set (from core) | Bundled file |
|-------------------------|--------------|
| LiteNoVideo | `bidinfluence-sdk-lite-no-video-1.0.0.aar` |
| WebViewVideoNoDesugar | `bidinfluence-sdk-full-video-1.0.0.aar` |
| LegacyMediaVideoNoDesugar | `bidinfluence-sdk-full-video-1.0.0.aar` |
| FullWithVideo | `bidinfluence-sdk-full-video-1.0.0.aar` |

Refresh AARs with `./tools/fetch-android-sdk-aars.sh 1.0.0`.

## Official LevelPlay (required, install separately)

Add **`com.unity.services.levelplay`** (or your LevelPlay distribution) from Unity / vendor docs. This adapter **does not** bundle the official LevelPlay SDK.

## This adapter package

Add **`com.bidinfluence.levelplay`** by Git tag **[v1.0.0](https://github.com/Bidinfluence/LevelPlay-SDK-for-Bidinfluence-Unity.git#v1.0.0)**.

Do not add a second legacy **`bidinfluence-sdk-1.0.0.aar`** or duplicate core Maven lines — the postprocessor owns **`unityLibrary/libs/`** for the selected mode.

### Minimal `manifest.json` example

```json
{
  "dependencies": {
    "com.bidinfluence.sdk": "https://github.com/Bidinfluence/bidinfluence-sdk-unity.git#v1.0.0",
    "com.bidinfluence.levelplay": "https://github.com/Bidinfluence/LevelPlay-SDK-for-Bidinfluence-Unity.git#v1.0.0"
  }
}
```

### Fuller example (core + adapter + LevelPlay)

```json
{
  "dependencies": {
    "com.bidinfluence.sdk": "https://github.com/Bidinfluence/bidinfluence-sdk-unity.git#v1.0.0",
    "com.bidinfluence.levelplay": "https://github.com/Bidinfluence/LevelPlay-SDK-for-Bidinfluence-Unity.git#v1.0.0",
    "com.unity.services.levelplay": "9.4.0"
  }
}
```

## What this package provides

- Unity `BidinfluenceLevelPlayBridge` and Android/iOS **Unity-bridge** adapter sources under `Runtime/Plugins` (`BidinfluenceUnityCustom*` / `ISBidinfluenceCustom*`).
- Android Gradle export hook that reuses core’s **`BidinfluenceAndroidGradleProjectPatcher`** (no AppLovin Maven line) and injects targeted **ProGuard** keep rules for LevelPlay reflection entry points.
- iOS **`PostProcessBuild`** merges IronSource / LevelPlay **SKAdNetworkItems** without duplicates (`PrivacyInfo.xcprivacy` stays in peer `com.bidinfluence.sdk`).
- **Android TV / Apple TV:** Leanback manifest merge, `BidinfluenceTvPlatform` detection, `BidinfluenceTvRemoteDriver` for Unity `VideoAdView` (D-pad / Siri Remote). See [`Documentation~/TV.md`](Documentation~/TV.md).
- **`Editor/ISBidinfluenceCustomAdapterDependencies.xml`** — EDM4U placeholder; Unity-bridge adapters stay source-based until a Unity-flavored Maven/CocoaPods artifact is published (do not swap in native-only LevelPlay adapters).

## Mediation model

1. Call **`BidinfluenceSDK.Initialize(SDKConfig)`** in C# **before** LevelPlay loads the Bidinfluence network (optionally **`.UserId(...)`** / **`SetUserId`** for SSP `user_id`).
2. Initialize **LevelPlay** per vendor documentation.
3. Load/show ads **through LevelPlay**; custom adapters call the bridge, which uses the core SDK / native Java Bidinfluence for creatives.

See **`Documentation~/LEVELPLAY.md`**.

## Tests

EditMode NUnit coverage lives under **`Tests/Editor/`** (package.json / Dependencies.xml / ProGuard / AAR hygiene + TV back-policy). Open the package in a Unity **2022.3+** project with the Test Framework to run them. After first import, let Unity generate **`.meta`** for new test/editor files.

## Release checks

- **`RELEASE.md`** — tag **v1.0.0**.
- **`tools/verify-release-ready.sh`** — run before tagging.
