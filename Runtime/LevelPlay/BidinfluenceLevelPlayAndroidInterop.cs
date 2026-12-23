#if UNITY_ANDROID && !UNITY_EDITOR
using System;
using System.Collections;
using System.Reflection;
using UnityEngine;

namespace BidinfluenceSDK
{
    /// <summary>
    /// Keeps the Java <c>com.bidinfluence.sdk.BidinfluenceSDK</c> in sync with the Unity SDK after <see cref="BidinfluenceSDK.Initialize(SDKConfig)"/>,
    /// so LevelPlay Android adapters that call into Java get the same config and Activity binding.
    /// </summary>
    public static class BidinfluenceLevelPlayAndroidInterop
    {
        private const string SdkClass = "com.bidinfluence.sdk.BidinfluenceSDK";
        private const string BuilderClass = "com.bidinfluence.sdk.config.SDKConfig$Builder";
        private const string UnityPlayerClass = "com.unity3d.player.UnityPlayer";

        /// <summary>
        /// Calls <c>BidinfluenceSDK.setDisplayActivity</c> with an explicit <see cref="AndroidJNI"/> signature of
        /// <c>(Landroid/app/Activity;)V</c> so <c>UnityPlayerGameActivity</c> is passed as a base <c>Activity</c>.
        /// Unity's high-level <c>AndroidJavaClass.CallStatic</c> can otherwise pick
        /// <c>(Lcom/unity3d/player/UnityPlayerGameActivity;)V</c>, which does not match Java overloads compiled for <c>Activity</c>.
        /// Android SDK 1.0.0 exposes <c>setDisplayActivity</c>; <c>setActivity</c> is kept as a fallback alias.
        /// </summary>
        static void CallJavaSetActivity(AndroidJavaObject activity)
        {
            if (activity == null)
                return;

            IntPtr sdkClass = IntPtr.Zero;
            try
            {
                sdkClass = AndroidJNI.FindClass("com/bidinfluence/sdk/BidinfluenceSDK");
                if (sdkClass == IntPtr.Zero)
                {
                    Logger.Warning("[BidinfluenceLevelPlay] JNI: BidinfluenceSDK class not found.");
                    return;
                }

                var actPtr = activity.GetRawObject();
                if (actPtr == IntPtr.Zero)
                    return;

                var methodNames = new[] { "setDisplayActivity", "setActivity" };
                var sigs = new[]
                {
                    "(Landroid/app/Activity;)V",
                    "(Landroid/content/Context;)V",
                    "(Lcom/unity3d/player/UnityPlayerActivity;)V",
                    "(Lcom/unity3d/player/UnityPlayerGameActivity;)V"
                };

                foreach (var methodName in methodNames)
                {
                    foreach (var sig in sigs)
                    {
                        var mid = AndroidJNI.GetStaticMethodID(sdkClass, methodName, sig);
                        if (mid == IntPtr.Zero)
                            continue;
                        AndroidJNI.CallStaticVoidMethod(sdkClass, mid, new[] { new jvalue { l = actPtr } });
                        return;
                    }
                }

                Logger.Warning("[BidinfluenceLevelPlay] JNI: no matching BidinfluenceSDK.setDisplayActivity overload found.");
            }
            catch (Exception e)
            {
                Logger.Warning($"[BidinfluenceLevelPlay] JNI setDisplayActivity failed: {e.Message}");
            }
            finally
            {
                if (sdkClass != IntPtr.Zero)
                    AndroidJNI.DeleteLocalRef(sdkClass);
            }
        }

        /// <summary>Call after C# <see cref="BidinfluenceSDK.Initialize(SDKConfig)"/> on Android device builds.</summary>
        public static void SyncJavaBidinfluenceFromUnity()
        {
            try
            {
                using (var unityPlayer = new AndroidJavaClass(UnityPlayerClass))
                {
                    var activity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity");
                    if (activity == null)
                    {
                        Logger.Warning("[BidinfluenceLevelPlay] currentActivity is null; skipping Java SDK init.");
                        return;
                    }

                    var app = activity.Call<AndroidJavaObject>("getApplicationContext");
                    var cfg = TryGetUnitySdkConfiguration();
                    var userId = ResolveUserId(cfg);

                    using (var sdk = new AndroidJavaClass(SdkClass))
                    {
                        if (sdk.CallStatic<bool>("isInitialized"))
                        {
                            CallJavaSetActivity(activity);
                            // Prefer native setUserId when available (Android 1.0.0 bakes userId at init).
                            TryNativeSetUserId(userId);
                            return;
                        }
                    }

                    if (cfg == null)
                        return;

                    // Android SDK 1.0.0 binds fullscreen dialogs to the Context passed to initialize.
                    using (var builder = new AndroidJavaObject(BuilderClass, activity))
                    {
                        builder.Call<AndroidJavaObject>("enableLogging", cfg.EnableLogging);
                        builder.Call<AndroidJavaObject>("enableDebugMode", cfg.EnableDebugMode);
                        builder.Call<AndroidJavaObject>("defaultAdTimeout", cfg.DefaultAdTimeoutMs);
                        builder.Call<AndroidJavaObject>("defaultAdPosition", MapAdPositionToJavaEnumName(cfg.DefaultAdPosition));
                        TryApplyOptionalBuilderMethods(builder, cfg, userId);

                        using (var javaConfig = builder.Call<AndroidJavaObject>("build"))
                        {
                            using (var sdk = new AndroidJavaClass(SdkClass))
                            {
                                sdk.CallStatic("initialize", activity, javaConfig);
                            }
                        }
                    }

                    CallJavaSetActivity(activity);
                }
            }
            catch (Exception e)
            {
                Logger.Warning($"[BidinfluenceLevelPlay] Java init sync failed: {e.Message}");
            }
        }

        internal static IEnumerator WaitUntilJavaReady(float timeoutSeconds = 8f)
        {
            float t = 0f;
            while (t < timeoutSeconds)
            {
                try
                {
                    using (var sdk = new AndroidJavaClass(SdkClass))
                    {
                        if (sdk.CallStatic<bool>("isInitialized"))
                            yield break;
                    }
                }
                catch (Exception e)
                {
                    Logger.Info($"[BidinfluenceLevelPlay] wait init: {e.Message}");
                }

                t += 0.1f;
                yield return new WaitForSeconds(0.1f);
            }

            Logger.Warning("[BidinfluenceLevelPlay] BidinfluenceSDK Java init wait timed out.");
        }

        internal static void SetActivityFromUnity()
        {
            try
            {
                using (var unityPlayer = new AndroidJavaClass(UnityPlayerClass))
                {
                    var activity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity");
                    if (activity == null) return;
                    using (var sdk = new AndroidJavaClass(SdkClass))
                    {
                        if (sdk.CallStatic<bool>("isInitialized"))
                            CallJavaSetActivity(activity);
                    }
                }
            }
            catch (Exception e)
            {
                Logger.Info($"[BidinfluenceLevelPlay] setDisplayActivity: {e.Message}");
            }
        }

        internal static void NativeGetImageAdView(string placementId, AndroidJavaProxy callback)
        {
            SetActivityFromUnity();
            using (var sdk = new AndroidJavaClass(SdkClass))
            {
                sdk.CallStatic<AndroidJavaObject>("getImageAdView", placementId, callback);
            }
        }

        internal static void NativeGetVideoAdView(string placementId, AndroidJavaProxy callback)
        {
            SetActivityFromUnity();
            using (var sdk = new AndroidJavaClass(SdkClass))
            {
                sdk.CallStatic<AndroidJavaObject>("getVideoAdView", placementId, callback);
            }
        }

        internal static void NativeShowImageAd(string placementId, AndroidJavaProxy callback)
        {
            SetActivityFromUnity();
            using (var sdk = new AndroidJavaClass(SdkClass))
            {
                sdk.CallStatic("showImageAd", placementId, callback);
            }
        }

        internal static void NativeShowVideoAd(string placementId, AndroidJavaProxy callback)
        {
            SetActivityFromUnity();
            using (var sdk = new AndroidJavaClass(SdkClass))
            {
                sdk.CallStatic("showVideoAd", placementId, callback);
            }
        }


        static string ResolveUserId(SDKConfig cfg)
        {
            string userId = null;
            if (cfg != null)
            {
                try
                {
                    userId = cfg.UserId;
                }
                catch
                {
                    // older com.bidinfluence.sdk without UserId
                }
            }
            if (string.IsNullOrWhiteSpace(userId))
            {
                try
                {
                    var m = typeof(BidinfluenceSDK).GetMethod("GetUserId", BindingFlags.Public | BindingFlags.Static);
                    userId = m?.Invoke(null, null) as string;
                }
                catch { /* ignore */ }
            }
            return string.IsNullOrWhiteSpace(userId) ? null : userId.Trim();
        }

        /// <summary>Parity with core <c>BidinfluenceAndroidSdkInterop</c>: baseURL, autoClose, userId (best-effort aliases).</summary>
        static void TryApplyOptionalBuilderMethods(AndroidJavaObject builder, SDKConfig cfg, string userId)
        {
            try
            {
                var baseUrl = cfg.BaseURL?.Trim();
                if (!string.IsNullOrEmpty(baseUrl) &&
                    !TryInvokeBuilderReturnsBuilder(builder, new[] { "baseURL", "setBaseUrl", "setBaseURL" }, baseUrl))
                {
                    Logger.Warning("[BidinfluenceLevelPlay] SDKConfig.Builder has no baseURL setter on this native AAR.");
                }
            }
            catch
            {
                // older SDKConfig without BaseURL
            }

            try
            {
                if (!TryInvokeBuilderReturnsBuilder(builder, new[] { "autoClose" }, cfg.AutoClose))
                {
                    Logger.Warning("[BidinfluenceLevelPlay] SDKConfig.Builder has no autoClose setter; upgrade native AAR for fullscreen autoClose.");
                }
            }
            catch
            {
                // older SDKConfig without AutoClose
            }

            if (!TryInvokeBuilderReturnsBuilder(builder, new[] { "videoAdsEnabled" }, true))
            {
                Logger.Warning("[BidinfluenceLevelPlay] SDKConfig.Builder has no videoAdsEnabled setter; LevelPlay video may fail on Android SDK 1.0.0.");
            }

            if (string.IsNullOrWhiteSpace(userId))
                return;
            if (!TryInvokeBuilderReturnsBuilder(builder, new[] { "userId", "setUserId" }, userId.Trim()))
            {
                Logger.Warning("[BidinfluenceLevelPlay] native SDKConfig.Builder has no userId setter; upgrade bundled Android AAR for user_id postbacks.");
            }
        }

        static bool TryInvokeBuilderReturnsBuilder(AndroidJavaObject builder, string[] methodNames, string arg)
        {
            foreach (var name in methodNames)
            {
                try
                {
                    builder.Call(name, arg);
                    return true;
                }
                catch
                {
                    // try next
                }
            }

            return false;
        }

        static bool TryInvokeBuilderReturnsBuilder(AndroidJavaObject builder, string[] methodNames, bool arg)
        {
            foreach (var name in methodNames)
            {
                try
                {
                    builder.Call(name, arg);
                    return true;
                }
                catch
                {
                    // try next
                }
            }

            return false;
        }

        static void TryNativeSetUserId(string userId)
        {
            if (string.IsNullOrWhiteSpace(userId))
                return;
            try
            {
                using (var sdk = new AndroidJavaClass(SdkClass))
                {
                    if (!sdk.CallStatic<bool>("isInitialized"))
                        return;
                    sdk.CallStatic("setUserId", userId);
                }
            }
            catch (Exception e)
            {
                // Android 1.0.0 ships userId on Builder only; setUserId may be absent.
                Logger.Info($"[BidinfluenceLevelPlay] native setUserId skipped: {e.Message}");
            }
        }

        static SDKConfig TryGetUnitySdkConfiguration()
        {
            try
            {
                var f = typeof(BidinfluenceSDK).GetField("_configuration", BindingFlags.NonPublic | BindingFlags.Static);
                return f?.GetValue(null) as SDKConfig;
            }
            catch
            {
                return null;
            }
        }

        static string MapAdPositionToJavaEnumName(AdPosition p)
        {
            switch (p)
            {
                case AdPosition.AboveTheFold: return "ABOVE_THE_FOLD";
                case AdPosition.DependOnScreenSize: return "MAYBE_DEPENDING_ON_SCREEN_SIZE";
                case AdPosition.BelowTheFold: return "BELOW_THE_FOLD";
                case AdPosition.Header: return "HEADER";
                case AdPosition.Footer: return "FOOTER";
                case AdPosition.Sidebar: return "SIDEBAR";
                case AdPosition.FullScreen: return "FULL_SCREEN";
                default: return "UNKNOWN";
            }
        }
    }
}
#endif
