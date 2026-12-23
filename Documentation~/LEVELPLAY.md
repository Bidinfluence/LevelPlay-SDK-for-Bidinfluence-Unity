# LevelPlay integration — `com.bidinfluence.levelplay`

This document is the contract for using Bidinfluence as a **custom network** in **Unity LevelPlay** mediation. The core SDK is **`com.bidinfluence.sdk`**; this package adds the bridge and adapter sources only.

## Installation (order)

1. Add **`com.bidinfluence.sdk`** (**v1.0.0** from [bidinfluence-sdk-unity](https://github.com/Bidinfluence/bidinfluence-sdk-unity)) — core Bidinfluence Unity runtime (**required**, Unity **2022.3+**). Creatives, OpenRTB response helpers, Android export settings, and `PrivacyInfo.xcprivacy` live there.
2. Add **`com.unity.services.levelplay`** (or your LevelPlay distribution), version per Unity / IronSource guidance — **required** for mediation; **not** shipped by this package.
3. Add **`com.bidinfluence.levelplay`** (**v1.0.0** tag recommended) — LevelPlay bridge + Unity custom adapter sources (this repo).
4. **Android**: this adapter bundles **`bidinfluence-sdk-lite-no-video-1.0.0.aar`** and **`bidinfluence-sdk-full-video-1.0.0.aar`** from [bidinfluence-sdk-android](https://github.com/Bidinfluence/bidinfluence-sdk-android/releases/tag/v1.0.0) and uses core’s **`BidinfluenceAndroidGradleProjectPatcher`** (without AppLovin SDK lines), plus targeted ProGuard keep rules for `BidinfluenceUnityCustom*`. See **`ANDROID_BUNDLED_SDK.md`**. Avoid a **second** core line in Custom Gradle.
5. **iOS**: export to Xcode with LevelPlay (IronSource) linked; adapter sources under `Runtime/Plugins/iOS` compile with the app. This package merges LevelPlay SKAdNetwork IDs without duplicates.

Then configure the Bidinfluence network in the LevelPlay dashboard (`placementId` in ad data).

**EDM4U:** **`Editor/ISBidinfluenceCustomAdapterDependencies.xml`** documents reserved Unity-flavored Maven/CocoaPods pins. Active `androidPackages` / `iosPods` stay empty because Unity mediation uses **Unity-bridge** sources (`BidinfluenceUnityCustom*` / `ISBidinfluenceCustom*` + `UnitySendMessage`), which are not interchangeable with native-only `levelplay-bidinfluence-adapter` / `LevelPlayMediationBidinfluenceAdapter`.

## Required external packages (summary)

| Package | Role |
|--------|------|
| `com.bidinfluence.sdk` | Core Bidinfluence Unity + native SDK |
| `com.unity.services.levelplay` | Official LevelPlay for Unity |
| `com.bidinfluence.levelplay` | Bridge + custom adapter sources (this repo) |

## Android adapter classes (dashboard / network setup)

Register these **Unity Player** classes in the LevelPlay dashboard (not the pure-native `BidinfluenceCustom*` names unless you are on a non-Unity stack):

| Component | Class |
|-----------|--------|
| Base / init | `com.ironsource.adapters.custom.bidinfluence.BidinfluenceUnityCustomAdapter` |
| Banner | `com.ironsource.adapters.custom.bidinfluence.BidinfluenceUnityCustomBanner` |
| Interstitial | `com.ironsource.adapters.custom.bidinfluence.BidinfluenceUnityCustomInterstitial` |
| Rewarded video | `com.ironsource.adapters.custom.bidinfluence.BidinfluenceUnityCustomRewardedVideo` |

Supporting types: `BidinfluenceLevelPlayBridge`, `BidinfluenceLevelPlayState` (same Java package).

**Instance / ad data key:** `placementId` (must match your Bidinfluence placement).

## iOS adapter classes

Objective-C implementations (with IronSource headers available):

| Type | Implementation |
|------|----------------|
| Base | `ISBidinfluenceCustomAdapter` |
| Banner | `ISBidinfluenceCustomBanner` |
| Interstitial | `ISBidinfluenceCustomInterstitial` |
| Rewarded | `ISBidinfluenceCustomRewardedVideo` |

Shared constants: **`BidinfluenceLevelPlayAdapterShared.h`** (`kBidinfluenceLP_PlacementIdKey`, adapter version strings). Bridge: **`BidinfluenceLevelPlayBridge.mm`** / **`BidinfluenceLevelPlayBridge.h`**.

## Unity bridge — GameObject and methods

- **GameObject name:** `BidinfluenceLevelPlayBridge` (must match `BidinfluenceLevelPlayBridgeConstants.UnityBridgeGameObjectName` and Android `UNITY_BRIDGE_OBJECT` constants).
- **Entry points** (called from native via `UnitySendMessage`):

| Method | Purpose |
|--------|---------|
| `GetImageAdView` | Banner / image creative (ADM) load |
| `LoadInterstitialAd` | Interstitial preload |
| `ShowImageAd` | Interstitial show |
| `LoadVideoAd` | Rewarded / video preload |
| `ShowVideoAd` | Rewarded / video show |
| `LoadNativeAd` | Alias → native JSON load |
| `GetNativeAdView` | Native ad JSON load |

Aliases: `LoadImageAd` → `GetImageAdView`; `LoadNativeAd` → `GetNativeAdView`.

## Initialization order

1. **C#** `BidinfluenceSDK.Initialize(...)` early in app lifetime. Pass your app user id so SSP requests include query param **`user_id`** (used for postbacks):

```csharp
var config = new SDKConfig.Builder()
    .EnableLogging(true)
    .UserId(myAppUserId) // optional; omit when unknown
    .Build();
BidinfluenceSDK.Initialize(config);

// Optional: update after login
// BidinfluenceSDK.SetUserId(loggedInUserId);
```

2. On **Android**, the bridge runs a background sync so **`com.bidinfluence.sdk.BidinfluenceSDK`** on the JVM matches the Unity configuration (`BidinfluenceLevelPlayAndroidInterop.SyncJavaBidinfluenceFromUnity`), including **`userId`**. **`BidinfluenceUnityCustomAdapter`** waits for Java init; it does **not** construct a parallel default config.
3. Initialize **LevelPlay** (IronSource) per vendor docs.
4. Request ads **only through LevelPlay**; the custom adapter drives the bridge.

## Supported ad formats

| Format | Unity → native flow |
|--------|---------------------|
| **Banner / image** | `GetImageAdView` → ADM → WebView / banner view in adapter |
| **Interstitial** | `LoadInterstitialAd` / `ShowImageAd` |
| **Rewarded / video** | `LoadVideoAd` / `ShowVideoAd` (iOS / C# path uses **`ShowRewardedVideoAd`** from core) |
| **Native** | `GetNativeAdView` returns JSON for the native path; Android `BidinfluenceLevelPlayBridge` native callbacks for native are reserved until a full native→Unity native adapter is wired |

**TV:** interstitial + rewarded video on **Android TV** (native AAR + Leanback) and **Apple TV** (direct Unity `VideoAdView` + `BidinfluenceTvRemoteDriver`). See **`Documentation~/TV.md`**.

## Callback mapping (bridge → LevelPlay listeners)

Native code invokes static methods on **`com.ironsource.adapters.custom.bidinfluence.BidinfluenceLevelPlayBridge`** (Android) or the iOS bridge, which forward to IronSource listener interfaces. Summary:

| Bridge callback | Typical LevelPlay listener outcome |
|-----------------|--------------------------------------|
| `onImageAdmLoaded` / `onImageAdLoadFailed` | Banner load success / failure |
| `onInterstitialAdLoaded` / `onInterstitialAdLoadFailed` | Interstitial ready / load error |
| `onInterstitialOpened` / `onInterstitialClosed` / `onInterstitialShowFailed` / `onInterstitialClicked` | Interstitial show lifecycle |
| `onVideoAdmLoaded` / `onVideoAdLoadFailed` | Rewarded load (on Android, ADM may be empty when the creative is held inside native `com.bidinfluence.sdk` video pipeline) |
| `onVideoAdOpened` / `onVideoAdClosed` / `onVideoAdShowFailed` / `onVideoAdClicked` / `onVideoAdStarted` / `onVideoAdEnded` / `onVideoAdRewarded` | Rewarded lifecycle |
| `onNativeAdLoaded` / `onNativeAdLoadFailed` | Native JSON path (platform support may vary) |

## Troubleshooting

| Symptom | What to check |
|---------|----------------|
| Unity Package Manager cannot install package | **Invalid `package.json` or malformed JSON** — UPM will fail to parse the manifest. Fix: run `python3 -m json.tool package.json` locally; ensure `description` is one line in the JSON string (no raw newlines inside the string). Re-tag after fixing. |
| No ads; no logs from bridge | **Bridge GameObject missing** — ensure scene loads after `RuntimeInitializeOnLoadMethod` created `BidinfluenceLevelPlayBridge`, or create it manually with the exact name. |
| `UnitySendMessage` does nothing | **Method name mismatch** — must be one of the public methods above (case-sensitive). |
| Android init fails / timeout | **Bidinfluence SDK not initialized in C#** — call `BidinfluenceSDK.Initialize` before LevelPlay drives traffic; check log for Java sync timeout. |
| `Duplicate class` / DEX errors | Duplicate **`implementation`** lines for Bidinfluence core (Maven + **`files('libs/…')`** twice) — keep a single core line; disable Unity merge on bundled AARs if needed. |
| IronSource types missing | **LevelPlay package missing** — add **`com.unity.services.levelplay`** (or native SDK). |
| Android Gradle resolution errors | **Resolver not run** — run EDM / Android Resolver; see **`Editor/ISBidinfluenceCustomAdapterDependencies.xml`** for future Maven entries. |
| iOS link errors | **IronSource / LevelPlay symbols missing** — add iOS LevelPlay SDK to the Xcode project / CocoaPods per Unity export. |

## Version

Adapter / bridge version **1.0.0** is defined in:

- `BidinfluenceLevelPlayBridgeConstants.AdapterVersion`
- `BidinfluenceUnityCustomAdapter.ADAPTER_VERSION` / `SDK_VERSION`
- `kBidinfluenceLP_AdapterVersion` / `kBidinfluenceLP_NetworkSdkVersion` in `BidinfluenceLevelPlayAdapterShared.h`

## Further reading

- **`README.md`** — package overview and `manifest.json` example.
- **`RELEASE.md`** — tagging **v1.0.0**.
