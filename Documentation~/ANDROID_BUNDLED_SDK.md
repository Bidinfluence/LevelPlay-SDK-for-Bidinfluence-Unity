# Android: bundled Bidinfluence core AARs (`com.bidinfluence.levelplay`)

> **Why local AARs (not EDM4U yet):** feature-set selection (Lite / WebView / LegacyMedia / Full) happens at Gradle export via **`BidinfluenceAndroidExportSettings`**. EDM4U would pull a fixed Maven coordinate for every build and cannot pick one flavor. Keep PluginImporter **Android disabled** and let the postprocessor copy exactly one AAR. When a Unity-flavored, feature-set-aware Maven resolution exists, migrate pins into `Editor/ISBidinfluenceCustomAdapterDependencies.xml` and remove the bundled copies.

This LevelPlay companion package ships the Bidinfluence Android core flavor AARs expected by **`com.bidinfluence.sdk`** (`BidinfluenceAndroidFeatureSet` + `BidinfluenceAndroidGradleProjectPatcher`).

Android SDK **1.0.0** publishes **lite-no-video** and **full-video** only ([bidinfluence-sdk-android v1.0.0](https://github.com/Bidinfluence/bidinfluence-sdk-android/releases/tag/v1.0.0)). WebView / LegacyMedia feature sets reuse the full-video AAR.

| Mode | File | Notes |
|------|------|--------|
| **LiteNoVideo** | `bidinfluence-sdk-lite-no-video-1.0.0.aar` | No Media3/IMA; smaller graph |
| **WebViewVideoNoDesugar** | `bidinfluence-sdk-full-video-1.0.0.aar` | Reuses full-video AAR |
| **LegacyMediaVideoNoDesugar** | `bidinfluence-sdk-full-video-1.0.0.aar` | Reuses full-video AAR |
| **FullWithVideo** | `bidinfluence-sdk-full-video-1.0.0.aar` | IMA / Media3 — use for LevelPlay **rewarded/video** |

Both keep **PluginImporter → Android disabled**. On Gradle export, **`BidinfluenceLevelPlayAndroidGradlePostprocessor`** copies **exactly one** into **`unityLibrary/libs/`** and injects:

```gradle
implementation files('libs/bidinfluence-sdk-….aar')
```

Configure mode via **`BidinfluenceAndroidExportSettings`** (from **`com.bidinfluence.sdk` 1.0.0**) or **Tools → Bidinfluence SDK → Android Build Features**.

Refresh bundled files with `./tools/fetch-android-sdk-aars.sh 1.0.0`.

This package does **not** inject:

- `com.applovin:applovin-sdk`
- IronSource / LevelPlay Maven coordinates (publisher installs LevelPlay separately)

It may add **`com.google.android.material:material`** when missing so AAR resources link.

**Peer:** install **`com.bidinfluence.sdk` 1.0.0** first.

Publisher **`SDKConfig.UserId`** / **`BidinfluenceSDK.SetUserId`** is forwarded into native Java init by **`BidinfluenceLevelPlayAndroidInterop`** (and by core’s own Android sync on `Initialize`). Native Android SDK 1.0.0 bakes `userId` on `SDKConfig.Builder`.

**R8 / ProGuard:** `Runtime/Plugins/Android/proguard-user.txt` keeps only LevelPlay reflection entry points (`BidinfluenceUnityCustom*`). The Gradle postprocessor writes `proguard-bidinfluence-levelplay.txt` into `unityLibrary` — no broad `-keep class com.bidinfluence.**`.
