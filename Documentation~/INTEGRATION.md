# Bidinfluence Unity SDK Integration Guide

If you are integrating through Unity LevelPlay custom adapters, use `Documentation~/LEVELPLAY.md` as the primary integration contract. This guide documents the core Unity SDK itself.

This guide will help you integrate the Bidinfluence Unity SDK into your Unity project and start showing ads.

## Table of Contents

1. [Installation](#installation)
2. [Initialization](#initialization)
3. [Configuration](#configuration)
4. [Showing Ads](#showing-ads)
5. [Ad Callbacks](#ad-callbacks)
6. [Ad Positioning](#ad-positioning)
7. [Consent Management](#consent-management)
8. [Examples](#examples)
9. [SDK Test Scene](#sdk-test-scene)

---

## Installation

The Bidinfluence Unity SDK can be installed in two ways:

### Unity Package Manager

1. In Unity Editor, open the Package Manager (`Window` → `Package Manager`)
2. Click the `+` button in the top-left corner
3. Select `Add package from git URL...`
4. Enter the repository URL for the **core** SDK: `https://github.com/Bidinfluence/bidinfluence-sdk-unity.git`
5. Optionally, specify a version tag: `https://github.com/Bidinfluence/bidinfluence-sdk-unity.git#v1.0.0`
6. Click `Add`
7. Add this LevelPlay adapter: `https://github.com/Bidinfluence/LevelPlay-SDK-for-Bidinfluence-Unity.git#v1.0.0` (Unity **2022.3+**)

**Note:** For Git import, you may need to add the packages to your `Packages/manifest.json`:

```json
{
  "dependencies": {
    "com.bidinfluence.sdk": "https://github.com/Bidinfluence/bidinfluence-sdk-unity.git#v1.0.0",
    "com.bidinfluence.levelplay": "https://github.com/Bidinfluence/LevelPlay-SDK-for-Bidinfluence-Unity.git#v1.0.0"
  }
}
```

---

## Initialization

Before using the SDK, you must initialize it. The best place to do this is in your game's startup script (e.g., in a `GameManager` or `SDKInitializer` script).

### Basic Initialization

```csharp
using BidinfluenceSDK;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    void Start()
    {
        // Initialize with default settings
        BidinfluenceSDK.BidinfluenceSDK.Initialize();
    }
}
```

### Advanced Initialization with Configuration

```csharp
using BidinfluenceSDK;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    void Start()
    {
        // Create custom configuration
        var config = new SDKConfig.Builder()
            .EnableLogging(true)                    // Enable SDK logging
            .EnableDebugMode(false)                  // Disable debug mode for production
            .DefaultAdTimeout(30000)                  // 30 second timeout
            .DefaultAdPosition(AdPosition.Unknown)    // Default position (centered)
            .BaseURL("https://ssp-bcc-ads.com/sdk")  // Base URL for ad requests
            .UserId("your-app-user-id")              // Sent as user_id for SSP postbacks
            .Build();

        // Initialize with configuration
        BidinfluenceSDK.BidinfluenceSDK.Initialize(config);

        // Optional: update after login
        // BidinfluenceSDK.BidinfluenceSDK.SetUserId(loggedInUserId);
    }
}
```

### Check if SDK is Initialized

```csharp
if (BidinfluenceSDK.BidinfluenceSDK.IsInitialized())
{
    // SDK is ready to use
}
```

### Android: native SDK from `com.bidinfluence.sdk`

- **Android:** `com.bidinfluence.levelplay` bundles **split** core AARs (**`bidinfluence-sdk-lite-no-video-1.0.0`** / **`bidinfluence-sdk-full-video-1.0.0`**) from [bidinfluence-sdk-android](https://github.com/Bidinfluence/bidinfluence-sdk-android) and injects Gradle via **`BidinfluenceLevelPlayAndroidGradlePostprocessor`**. Do not add a second `implementation` for the same core from another path.
- Follow the core package README for **Minimum API Level**, ProGuard, and resolver steps.
- **LevelPlay**: custom adapter `.java` files reference **IronSource** types — add **`com.unity.services.levelplay`** (or your LevelPlay distribution). See `Documentation~/LEVELPLAY.md` and `Documentation~/ANDROID_BUNDLED_SDK.md`.

---

## Configuration

### SDK Configuration Options

The `SDKConfig` class allows you to configure various aspects of the SDK:

| Option | Type | Default | Description |
|--------|------|---------|-------------|
| `EnableLogging` | `bool` | `true` | Enable/disable SDK logging |
| `EnableDebugMode` | `bool` | `false` | Enable/disable debug mode |
| `DefaultAdTimeout` | `int` | `30000` | Default ad loading timeout in milliseconds |
| `DefaultAdPosition` | `AdPosition` | `Unknown` | Default ad position (centered) |
| `BaseURL` | `string` | `https://ssp-bcc-ads.com/sdk` | Base URL for ad requests |
| `UserId` | `string` | `null` | Integrator user id; sent as query `user_id` on every ad request for SSP postbacks. Can also be set/updated via `BidinfluenceSDK.SetUserId(...)` after init. |

### Configuration Builder Pattern

```csharp
var config = new SDKConfig.Builder()
    .EnableLogging(true)
    .EnableDebugMode(false)
    .DefaultAdTimeout(30000)
    .DefaultAdPosition(AdPosition.Header)
    .BaseURL("https://your-custom-url.com/sdk")
    .Build();

BidinfluenceSDK.BidinfluenceSDK.Initialize(config);
```

---

## Showing Ads

The SDK supports three types of ads: **Image/Banner**, **Video**, and **Native**.

### Image/Banner Ads

Image ads are static banner advertisements that can be displayed at various positions on the screen.

#### Basic Image Ad

```csharp
using BidinfluenceSDK;

// Show image ad with default position (centered)
BidinfluenceSDK.BidinfluenceSDK.ShowImageAd("your-placement-id", new MyAdCallback());
```

#### Positioned Banner Ads

```csharp
// Show header banner (top of screen)
BidinfluenceSDK.BidinfluenceSDK.ShowHeaderBanner("your-placement-id", new MyAdCallback());

// Show footer banner (bottom of screen)
BidinfluenceSDK.BidinfluenceSDK.ShowFooterBanner("your-placement-id", new MyAdCallback());

// Show sidebar banner (right side)
BidinfluenceSDK.BidinfluenceSDK.ShowSidebarBanner("your-placement-id", new MyAdCallback());
```

#### Custom Position Banner

```csharp
// Show banner at custom position with specific dimensions
BidinfluenceSDK.BidinfluenceSDK.ShowCustomBanner(
    "your-placement-id",
    AdPosition.Header,  // Position
    320,                 // Width in pixels
    50,                  // Height in pixels
    new MyAdCallback()
);
```

### Video Ads

Video ads are full-screen video advertisements that play automatically.

#### Basic Video Ad

```csharp
// Show video ad
BidinfluenceSDK.BidinfluenceSDK.ShowVideoAd("your-placement-id", new MyAdCallback());
```

#### Skippable Video Ad

```csharp
// Show skippable video ad with custom skip button text
BidinfluenceSDK.BidinfluenceSDK.ShowSkippableVideoAd(
    "your-placement-id",
    "Skip Ad",           // Skip button text
    new MyAdCallback()
);
```

**Note:** Video ads are always displayed in full-screen mode regardless of position settings.

### Native Ads

Native ads are customizable advertisements that match your app's design.

```csharp
// Show native ad
BidinfluenceSDK.BidinfluenceSDK.ShowNativeAd("your-placement-id", new MyAdCallback());
```

---

## Ad Callbacks

Implement the `IAdCallback` interface to receive ad events, or extend the `AdCallback` base class for convenience.

### Using IAdCallback Interface

```csharp
using BidinfluenceSDK;

public class MyAdHandler : MonoBehaviour, IAdCallback
{
    public void OnAdLoading(string placementId)
    {
        Debug.Log($"Ad is loading: {placementId}");
    }

    public void OnAdLoaded(string placementId)
    {
        Debug.Log($"Ad loaded: {placementId}");
    }

    public void OnAdDisplayed(string placementId)
    {
        Debug.Log($"Ad displayed: {placementId}");
    }

    public void OnAdClicked(string placementId)
    {
        Debug.Log($"Ad clicked: {placementId}");
    }

    public void OnAdClosed(string placementId)
    {
        Debug.Log($"Ad closed: {placementId}");
    }

    public void OnAdFailed(string placementId, int errorCode, string errorMessage)
    {
        Debug.LogError($"Ad failed: {placementId}, Error: {errorCode} - {errorMessage}");
    }

    // Video-specific callbacks
    public void OnVideoAdStarted(string placementId)
    {
        Debug.Log($"Video ad started: {placementId}");
    }

    public void OnVideoAdCompleted(string placementId)
    {
        Debug.Log($"Video ad completed: {placementId}");
    }

    public void OnVideoAdSkipped(string placementId)
    {
        Debug.Log($"Video ad skipped: {placementId}");
    }

    public void OnVideoAdSkippable(string placementId)
    {
        Debug.Log($"Video ad is now skippable: {placementId}");
    }

    public void OnInstallButtonClicked(string placementId, string buttonText)
    {
        Debug.Log($"Install button clicked: {placementId}, Text: {buttonText}");
    }
}
```

### Using AdCallback Base Class

```csharp
using BidinfluenceSDK;

public class MyAdHandler : AdCallback
{
    public override void OnAdLoaded(string placementId)
    {
        Debug.Log($"Ad loaded: {placementId}");
        // Only override methods you need
    }

    public override void OnAdFailed(string placementId, int errorCode, string errorMessage)
    {
        Debug.LogError($"Ad failed: {errorMessage}");
    }
}
```

### Using Callbacks

```csharp
// Create callback instance
var callback = new MyAdHandler();

// Show ad with callback
BidinfluenceSDK.BidinfluenceSDK.ShowImageAd("your-placement-id", callback);
```

---

## Ad Positioning

Ads can be positioned at various locations on the screen. The SDK supports both manual positioning and server-determined positioning.

### Ad Position Enum

```csharp
public enum AdPosition
{
    Unknown = 0,           // Centered (default)
    AboveTheFold = 1,      // Above the fold
    BelowTheFold = 3,      // Below the fold
    Header = 4,            // Top of screen
    Footer = 5,            // Bottom of screen
    Sidebar = 6,           // Right side
    FullScreen = 7         // Full screen (video ads only)
}
```

### Manual Position Override

You can manually set the ad position, which will override the server response:

```csharp
// Set manual position
BidinfluenceSDK.BidinfluenceSDK.SetAdPosition(AdPosition.Header);

// Show ad (will use Header position)
BidinfluenceSDK.BidinfluenceSDK.ShowImageAd("your-placement-id", callback);
```

### Get Current Position

```csharp
// Get manual position
AdPosition manualPosition = BidinfluenceSDK.BidinfluenceSDK.GetAdPosition();

// Get server response position
AdPosition serverPosition = BidinfluenceSDK.BidinfluenceSDK.GetResponseAdPosition();

// Get effective position (manual override takes priority)
AdPosition effectivePosition = BidinfluenceSDK.BidinfluenceSDK.GetEffectiveAdPosition();
```

### Position Priority

The SDK uses the following priority order for ad positioning:

1. **Manual Position** (if set via `SetAdPosition()`) - Highest priority
2. **Server Response Position** (from ad response) - Medium priority
3. **Default Position** (Unknown/Centered) - Lowest priority

---

## Consent Management

The SDK includes built-in consent management for GDPR and CCPA compliance.

### Request Consent Info

```csharp
using BidinfluenceSDK;

public class ConsentManager : MonoBehaviour, IConsentCallback
{
    void Start()
    {
        // Request consent info update
        BidinfluenceSDK.BidinfluenceSDK.RequestConsentInfoUpdate(this);
    }

    public void OnConsentInfoUpdated()
    {
        Debug.Log("Consent info updated");
        // Check if consent form is required
        // Show consent form if needed
    }

    public void OnConsentInfoUpdateFailed(Exception error)
    {
        Debug.LogError($"Consent info update failed: {error.Message}");
    }

    public void OnConsentFormShown()
    {
        Debug.Log("Consent form shown");
    }

    public void OnConsentFormError(Exception error)
    {
        Debug.LogError($"Consent form error: {error.Message}");
    }

    public void OnConsentGranted()
    {
        Debug.Log("Consent granted");
        // User granted consent, can now show ads
    }

    public void OnConsentDenied()
    {
        Debug.Log("Consent denied");
        // User denied consent, handle accordingly
    }

    public void OnConsentNotRequired()
    {
        Debug.Log("Consent not required");
        // Consent not required for this user
    }

    public void OnConsentStatusChanged(bool hasConsent)
    {
        Debug.Log($"Consent status changed: {hasConsent}");
    }
}
```

### Show Consent Form

```csharp
// Show consent form
BidinfluenceSDK.BidinfluenceSDK.ShowConsentForm(new MyConsentCallback());
```

---

## Examples

### Complete Integration Example

```csharp
using BidinfluenceSDK;
using UnityEngine;

public class AdManager : MonoBehaviour, IAdCallback
{
    [Header("Ad Configuration")]
    public string placementId = "your-placement-id";
    public AdPosition adPosition = AdPosition.Header;

    void Start()
    {
        // Initialize SDK
        var config = new SDKConfig.Builder()
            .EnableLogging(true)
            .DefaultAdTimeout(30000)
            .Build();
        
        BidinfluenceSDK.BidinfluenceSDK.Initialize(config);

        // Set ad position
        BidinfluenceSDK.BidinfluenceSDK.SetAdPosition(adPosition);

        // Show ad after a delay
        Invoke(nameof(ShowAd), 2f);
    }

    void ShowAd()
    {
        BidinfluenceSDK.BidinfluenceSDK.ShowImageAd(placementId, this);
    }

    // IAdCallback implementation
    public void OnAdLoading(string placementId)
    {
        Debug.Log("Loading ad...");
    }

    public void OnAdLoaded(string placementId)
    {
        Debug.Log("Ad loaded successfully");
    }

    public void OnAdDisplayed(string placementId)
    {
        Debug.Log("Ad displayed");
    }

    public void OnAdClicked(string placementId)
    {
        Debug.Log("Ad clicked");
    }

    public void OnAdClosed(string placementId)
    {
        Debug.Log("Ad closed");
    }

    public void OnAdFailed(string placementId, int errorCode, string errorMessage)
    {
        Debug.LogError($"Ad failed: {errorMessage}");
    }

    // Video callbacks (optional)
    public void OnVideoAdStarted(string placementId) { }
    public void OnVideoAdCompleted(string placementId) { }
    public void OnVideoAdSkipped(string placementId) { }
    public void OnVideoAdSkippable(string placementId) { }
    public void OnInstallButtonClicked(string placementId, string buttonText) { }
}
```

### Show Different Ad Types

```csharp
using BidinfluenceSDK;

public class AdExamples : MonoBehaviour
{
    public string imagePlacementId = "image-placement-id";
    public string videoPlacementId = "video-placement-id";
    public string nativePlacementId = "native-placement-id";

    void Start()
    {
        BidinfluenceSDK.BidinfluenceSDK.Initialize();
    }

    public void ShowImageAd()
    {
        BidinfluenceSDK.BidinfluenceSDK.ShowImageAd(imagePlacementId, new MyAdCallback());
    }

    public void ShowVideoAd()
    {
        BidinfluenceSDK.BidinfluenceSDK.ShowVideoAd(videoPlacementId, new MyAdCallback());
    }

    public void ShowNativeAd()
    {
        BidinfluenceSDK.BidinfluenceSDK.ShowNativeAd(nativePlacementId, new MyAdCallback());
    }
}
```

### Cleanup

When your app closes or you want to clean up SDK resources:

```csharp
void OnDestroy()
{
    BidinfluenceSDK.BidinfluenceSDK.Cleanup();
}
```

---

## SDK Test Scene

The SDK includes a comprehensive test scene (`SDKTestScene`) that demonstrates all SDK features and provides a working example of integration.

### Accessing the Test Scene

1. Open the package sample from `Samples/SDK Demo`
2. Open `SDK Test Scene.unity`
3. The scene contains:
   - UI buttons to test different ad types
   - Position selection dropdown
   - Manual position toggle
   - Log output display
   - All callback implementations

### Using the Test Scene

1. Open the test scene in Unity Editor
2. Configure your placement IDs in the `SDKTestScene` component
3. Press Play
4. Initialize SDK with Initialize SDK (Button)
 Then Use the UI buttons to test:
   - Image/Banner ads
   - Video ads
   - Native ads
   - Manual position override
   - Clean Up SDK to destroy adObjects

The test scene serves as both a testing tool and a reference implementation for integrating the SDK into your project.

---

## Additional Resources

- **GitHub:** `https://github.com/Bidinfluence/LevelPlay-SDK-for-Bidinfluence-Unity`
- **Releases / issues:** use the same repository on GitHub.

---

## Support

For support, please open an issue on the GitHub repository or contact the Bidinfluence support team.

---

## License

See `LICENSE.md` in the repository for license information.

