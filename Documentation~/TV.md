# Android TV and Apple TV (`com.bidinfluence.levelplay`)

LevelPlay companion wires TV behavior for interstitial and rewarded video. Core creatives live in **`com.bidinfluence.sdk`**; this package adds detection, remote chrome, and Leanback manifest merges.

## Android TV

Bundled core AARs **1.0.0** follow the Bidinfluence Android TV rules (Leanback / Fire TV / `AFT*`):

- Native Java LevelPlay video (`NativeShowVideoAd` / interstitial) uses fullscreen + D-pad focus inside the AAR.
- Direct Unity `VideoAdView` (if used) is driven by **`BidinfluenceTvRemoteDriver`**: larger Skip/Close, D-pad focus, rewarded leave confirm on Back.
- This package merges `touchscreen` and `leanback` as **`required="false"`** via `Runtime/Plugins/Android/AndroidManifest.xml`.

The game still needs Player Settings **Android TV Compatibility**, a TV banner, and `LEANBACK_LAUNCHER`.

```csharp
BidinfluenceSDK.Initialize(new SDKConfig.Builder().EnableLogging(true).Build());
// then LevelPlay init + load/show through IronSource / LevelPlay APIs
```

Use **FullWithVideo** (or another video-capable Android feature set) for rewarded/video on TV.

## Apple TV

Build target **tvOS**. LevelPlay iOS IronSource adapters are phone-oriented; for Apple TV prefer **direct** core video APIs after `BidinfluenceSDK.Initialize`:

```csharp
BidinfluenceSDK.ShowInterstitialVideoAd(placementId, callback);
BidinfluenceSDK.ShowRewardedVideoAd(rewardedPlacementId, rewardedCallback);
```

**`BidinfluenceTvRemoteDriver`** starts automatically on tvOS:

- **Select** activates the focused button (Skip when armed, then Close).
- **Menu** matches Android TV Back (skip / close / leave-reward confirm). Leave does **not** grant a reward.

## APIs

| Type | Role |
|------|------|
| `BidinfluenceTvPlatform` | `IsAndroidTv` / `IsAppleTv` / `IsTelevision`, Menu/Back poll |
| `BidinfluenceTvVideoBackPolicy` | Back + background impression/reward rules |
| `BidinfluenceTvRemoteDriver` | Auto-installed MonoBehaviour for Unity `VideoAdView` |
| `BidinfluenceMenuInput` | Select is never treated as Back |
