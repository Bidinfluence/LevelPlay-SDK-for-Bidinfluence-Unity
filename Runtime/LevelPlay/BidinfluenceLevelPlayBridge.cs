using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

namespace BidinfluenceSDK
{
    /// <summary>
    /// Bridge for LevelPlay (IronSource) custom adapters when the app is built from Unity.
    /// Android/iOS adapters call Unity via <see cref="BidinfluenceLevelPlayBridgeConstants.UnityBridgeGameObjectName"/>; this bridge runs <see cref="BidinfluenceSDK"/> and calls back to native.
    /// Adapter version: <see cref="BidinfluenceLevelPlayBridgeConstants.AdapterVersion"/>.
    /// </summary>
    internal class BidinfluenceLevelPlayBridge : MonoBehaviour
    {
        private const string BridgeJavaClass = "com.ironsource.adapters.custom.bidinfluence.BidinfluenceLevelPlayBridge";
        private static readonly HashSet<string> LoadedInterstitialPlacements = new HashSet<string>();
        private static readonly HashSet<string> LoadedVideoPlacements = new HashSet<string>();
        private static readonly Dictionary<string, string> CachedInterstitialAdm = new Dictionary<string, string>();
        private static readonly Dictionary<string, string> CachedVideoAdm = new Dictionary<string, string>();

#if UNITY_ANDROID && !UNITY_EDITOR
        private static readonly object AndroidProxyLock = new object();
        private static readonly Dictionary<string, AndroidJavaProxy> AndroidRetainedProxies = new Dictionary<string, AndroidJavaProxy>();

        private static void RetainAndroidProxy(string key, AndroidJavaProxy proxy)
        {
            lock (AndroidProxyLock)
            {
                AndroidRetainedProxies[key] = proxy;
            }
        }

        private static void ReleaseAndroidProxy(string key)
        {
            lock (AndroidProxyLock)
            {
                AndroidRetainedProxies.Remove(key);
            }
        }
#endif

#if UNITY_ANDROID && !UNITY_EDITOR
        private static void CallNative(string method, params object[] args)
        {
            try
            {
                using (var cl = new AndroidJavaClass(BridgeJavaClass))
                {
                    cl.CallStatic(method, args);
                }
            }
            catch (Exception e)
            {
                Logger.Info($"[BidinfluenceLevelPlayBridge] Android call failed: {method}, {e.Message}");
            }
        }
#elif UNITY_IOS && !UNITY_EDITOR
        [System.Runtime.InteropServices.DllImport("__Internal")]
        private static extern void BidinfluenceLevelPlayBridgeOnImageAdmLoaded(string placementId, string adm);
        [System.Runtime.InteropServices.DllImport("__Internal")]
        private static extern void BidinfluenceLevelPlayBridgeOnImageAdLoadFailed(string placementId, string error);
        [System.Runtime.InteropServices.DllImport("__Internal")]
        private static extern void BidinfluenceLevelPlayBridgeOnInterstitialAdLoaded(string placementId);
        [System.Runtime.InteropServices.DllImport("__Internal")]
        private static extern void BidinfluenceLevelPlayBridgeOnInterstitialAdLoadFailed(string placementId, string error);
        [System.Runtime.InteropServices.DllImport("__Internal")]
        private static extern void BidinfluenceLevelPlayBridgeOnInterstitialOpened(string placementId);
        [System.Runtime.InteropServices.DllImport("__Internal")]
        private static extern void BidinfluenceLevelPlayBridgeOnInterstitialClosed(string placementId);
        [System.Runtime.InteropServices.DllImport("__Internal")]
        private static extern void BidinfluenceLevelPlayBridgeOnInterstitialShowFailed(string placementId, string error);
        [System.Runtime.InteropServices.DllImport("__Internal")]
        private static extern void BidinfluenceLevelPlayBridgeOnInterstitialClicked(string placementId);
        [System.Runtime.InteropServices.DllImport("__Internal")]
        private static extern void BidinfluenceLevelPlayBridgeOnVideoAdmLoaded(string placementId, string adm);
        [System.Runtime.InteropServices.DllImport("__Internal")]
        private static extern void BidinfluenceLevelPlayBridgeOnVideoAdLoadFailed(string placementId, string error);
        [System.Runtime.InteropServices.DllImport("__Internal")]
        private static extern void BidinfluenceLevelPlayBridgeOnVideoAdOpened(string placementId);
        [System.Runtime.InteropServices.DllImport("__Internal")]
        private static extern void BidinfluenceLevelPlayBridgeOnVideoAdClosed(string placementId);
        [System.Runtime.InteropServices.DllImport("__Internal")]
        private static extern void BidinfluenceLevelPlayBridgeOnVideoAdShowFailed(string placementId, string error);
        [System.Runtime.InteropServices.DllImport("__Internal")]
        private static extern void BidinfluenceLevelPlayBridgeOnVideoAdClicked(string placementId);
        [System.Runtime.InteropServices.DllImport("__Internal")]
        private static extern void BidinfluenceLevelPlayBridgeOnVideoAdStarted(string placementId);
        [System.Runtime.InteropServices.DllImport("__Internal")]
        private static extern void BidinfluenceLevelPlayBridgeOnVideoAdEnded(string placementId);
        [System.Runtime.InteropServices.DllImport("__Internal")]
        private static extern void BidinfluenceLevelPlayBridgeOnVideoAdRewarded(string placementId);
        [System.Runtime.InteropServices.DllImport("__Internal")]
        private static extern void BidinfluenceLevelPlayBridgeOnNativeAdLoaded(string placementId, string json);
        [System.Runtime.InteropServices.DllImport("__Internal")]
        private static extern void BidinfluenceLevelPlayBridgeOnNativeAdLoadFailed(string placementId, string error);

        private static void CallNative(string method, params object[] args)
        {
            try
            {
                var pid = args != null && args.Length > 0 ? (args[0]?.ToString() ?? "") : "";
                var msg = args != null && args.Length > 1 ? (args[1]?.ToString() ?? "") : "";
                switch (method)
                {
                    case "onImageAdmLoaded": BidinfluenceLevelPlayBridgeOnImageAdmLoaded(pid, msg); break;
                    case "onImageAdLoadFailed": BidinfluenceLevelPlayBridgeOnImageAdLoadFailed(pid, msg); break;
                    case "onInterstitialAdLoaded": BidinfluenceLevelPlayBridgeOnInterstitialAdLoaded(pid); break;
                    case "onInterstitialAdLoadFailed": BidinfluenceLevelPlayBridgeOnInterstitialAdLoadFailed(pid, msg); break;
                    case "onInterstitialOpened": BidinfluenceLevelPlayBridgeOnInterstitialOpened(pid); break;
                    case "onInterstitialClosed": BidinfluenceLevelPlayBridgeOnInterstitialClosed(pid); break;
                    case "onInterstitialShowFailed": BidinfluenceLevelPlayBridgeOnInterstitialShowFailed(pid, msg); break;
                    case "onInterstitialClicked": BidinfluenceLevelPlayBridgeOnInterstitialClicked(pid); break;
                    case "onVideoAdmLoaded": BidinfluenceLevelPlayBridgeOnVideoAdmLoaded(pid, msg); break;
                    case "onVideoAdLoadFailed": BidinfluenceLevelPlayBridgeOnVideoAdLoadFailed(pid, msg); break;
                    case "onVideoAdOpened": BidinfluenceLevelPlayBridgeOnVideoAdOpened(pid); break;
                    case "onVideoAdClosed": BidinfluenceLevelPlayBridgeOnVideoAdClosed(pid); break;
                    case "onVideoAdShowFailed": BidinfluenceLevelPlayBridgeOnVideoAdShowFailed(pid, msg); break;
                    case "onVideoAdClicked": BidinfluenceLevelPlayBridgeOnVideoAdClicked(pid); break;
                    case "onVideoAdStarted": BidinfluenceLevelPlayBridgeOnVideoAdStarted(pid); break;
                    case "onVideoAdEnded": BidinfluenceLevelPlayBridgeOnVideoAdEnded(pid); break;
                    case "onVideoAdRewarded": BidinfluenceLevelPlayBridgeOnVideoAdRewarded(pid); break;
                    case "onNativeAdLoaded": BidinfluenceLevelPlayBridgeOnNativeAdLoaded(pid, msg); break;
                    case "onNativeAdLoadFailed": BidinfluenceLevelPlayBridgeOnNativeAdLoadFailed(pid, msg); break;
                    default: Logger.Info($"[BidinfluenceLevelPlayBridge] iOS unknown method: {method}"); break;
                }
            }
            catch (Exception e)
            {
                Logger.Info($"[BidinfluenceLevelPlayBridge] iOS call failed: {method}, {e.Message}");
            }
        }
#else
        private static void CallNative(string method, params object[] args) { }
#endif

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureBridgeExists()
        {
            var name = BidinfluenceLevelPlayBridgeConstants.UnityBridgeGameObjectName;
            var existing = GameObject.Find(name);
            if (existing != null) return;
            var go = new GameObject(name);
            go.AddComponent<BidinfluenceLevelPlayBridge>();
            DontDestroyOnLoad(go);
            Logger.Info("[BidinfluenceLevelPlayBridge] Bridge GameObject created.");
        }

#if UNITY_ANDROID && !UNITY_EDITOR
        private void Start()
        {
            StartCoroutine(SyncAndroidJavaSdkLoop());
        }

        /// <summary>
        /// Pushes C# <see cref="BidinfluenceSDK.Initialize(SDKConfig)"/> into Java <c>com.bidinfluence.sdk.BidinfluenceSDK</c> so LevelPlay adapters and <see cref="BidinfluenceLevelPlayAndroidInterop"/> share one native config.
        /// </summary>
        private IEnumerator SyncAndroidJavaSdkLoop()
        {
            const float maxSeconds = 90f;
            float elapsed = 0f;
            while (elapsed < maxSeconds)
            {
                if (BidinfluenceSDK.IsInitialized())
                    BidinfluenceLevelPlayAndroidInterop.SyncJavaBidinfluenceFromUnity();
                try
                {
                    using (var sdk = new AndroidJavaClass("com.bidinfluence.sdk.BidinfluenceSDK"))
                    {
                        if (sdk.CallStatic<bool>("isInitialized"))
                            yield break;
                    }
                }
                catch (Exception e)
                {
                    Logger.Info($"[BidinfluenceLevelPlayBridge] Android Java sync check: {e.Message}");
                }

                elapsed += 0.25f;
                yield return new WaitForSeconds(0.25f);
            }

            Logger.Warning("[BidinfluenceLevelPlayBridge] Android: Java BidinfluenceSDK did not initialize in time; ensure com.bidinfluence.sdk is initialized from C# early.");
        }
#endif

        public void GetImageAdView(string placementId)
        {
            if (string.IsNullOrEmpty(placementId))
            {
                CallNative("onImageAdLoadFailed", placementId ?? "", "Missing placement id");
                return;
            }
            StartCoroutine(LoadImageAdCoroutine(placementId));
        }

        public void LoadInterstitialAd(string placementId)
        {
            if (string.IsNullOrEmpty(placementId))
            {
                CallNative("onInterstitialAdLoadFailed", placementId ?? "", "Missing placement id");
                return;
            }
            StartCoroutine(LoadInterstitialAdCoroutine(placementId));
        }

        public void ShowImageAd(string placementId)
        {
            if (!BidinfluenceSDK.IsInitialized())
            {
                CallNative("onInterstitialShowFailed", placementId ?? "", "SDK not initialized");
                return;
            }
            if (string.IsNullOrEmpty(placementId) || !LoadedInterstitialPlacements.Contains(placementId))
            {
                CallNative("onInterstitialShowFailed", placementId ?? "", "Interstitial ad is not loaded");
                return;
            }
#if UNITY_ANDROID && !UNITY_EDITOR
            BidinfluenceLevelPlayAndroidInterop.SetActivityFromUnity();
            var ishow = new InterstitialNativeShowProxy(placementId);
            RetainAndroidProxy("ishow:" + placementId, ishow);
            BidinfluenceLevelPlayAndroidInterop.NativeShowImageAd(placementId, ishow);
#else
            BidinfluenceSDK.ShowImageAd(placementId, new LevelPlayInterstitialCallback(placementId));
#endif
        }

        public void LoadVideoAd(string placementId)
        {
            if (string.IsNullOrEmpty(placementId))
            {
                CallNative("onVideoAdLoadFailed", placementId ?? "", "Missing placement id");
                return;
            }
            StartCoroutine(LoadVideoAdCoroutine(placementId));
        }

        public void ShowVideoAd(string placementId)
        {
            if (!BidinfluenceSDK.IsInitialized())
            {
                CallNative("onVideoAdShowFailed", placementId ?? "", "SDK not initialized");
                return;
            }
            if (string.IsNullOrEmpty(placementId) || !LoadedVideoPlacements.Contains(placementId))
            {
                CallNative("onVideoAdShowFailed", placementId ?? "", "Video ad is not loaded");
                return;
            }
#if UNITY_ANDROID && !UNITY_EDITOR
            BidinfluenceLevelPlayAndroidInterop.SetActivityFromUnity();
            var vshow = new VideoNativeShowProxy(placementId);
            RetainAndroidProxy("vshow:" + placementId, vshow);
            BidinfluenceLevelPlayAndroidInterop.NativeShowVideoAd(placementId, vshow);
#else
            // Rewarded LevelPlay placements map to core rewarded API (com.bidinfluence.sdk ≥ 1.2.x).
            BidinfluenceSDK.ShowRewardedVideoAd(placementId, new LevelPlayVideoCallback(placementId));
#endif
        }

        public void GetNativeAdView(string placementId)
        {
            if (string.IsNullOrEmpty(placementId))
            {
                CallNative("onNativeAdLoadFailed", placementId ?? "", "Missing placement id");
                return;
            }
            StartCoroutine(LoadNativeAdCoroutine(placementId));
        }

        public void LoadImageAd(string placementId) => GetImageAdView(placementId);

        public void LoadNativeAd(string placementId) => GetNativeAdView(placementId);

        private sealed class FetchResult
        {
            public bool Success;
            public string Text = string.Empty;
        }

        private IEnumerator FetchUrl(string url, FetchResult result)
        {
            using (var request = UnityWebRequest.Get(url))
            {
                request.SetRequestHeader("User-Agent", DeviceInfo.UserAgent);
                yield return request.SendWebRequest();
                result.Success = request.result == UnityWebRequest.Result.Success;
                result.Text = request.downloadHandler?.text?.Trim() ?? string.Empty;
                if (!result.Success && string.IsNullOrEmpty(result.Text))
                    result.Text = request.error ?? "Network error";
            }
        }

        private static string ExtractAdmFromJson(string text)
        {
            if (string.IsNullOrEmpty(text)) return string.Empty;
            if (!text.TrimStart().StartsWith("{")) return text;
            try
            {
                var json = JsonUtility.FromJson<AdResponse>(text);
                if (json != null && !string.IsNullOrEmpty(json.GetAdmString()))
                    return json.GetAdmString();
            }
            catch { }
            return text;
        }

        private static string ExtractNativeAdmFromJson(string text)
        {
            if (string.IsNullOrEmpty(text)) return string.Empty;
            var adm = ExtractAdmFromJson(text);
            return !string.IsNullOrEmpty(adm) ? adm : text;
        }

        private IEnumerator LoadImageAdCoroutine(string placementId)
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            yield return BidinfluenceLevelPlayAndroidInterop.WaitUntilJavaReady();
            BidinfluenceLevelPlayAndroidInterop.SetActivityFromUnity();
#endif
            if (!BidinfluenceSDK.IsInitialized())
            {
                CallNative("onImageAdLoadFailed", placementId, "SDK not initialized");
                yield break;
            }
            var url = BidinfluenceSDK.BuildRequestURL(placementId, AdType.Image);
            if (string.IsNullOrEmpty(url))
            {
                CallNative("onImageAdLoadFailed", placementId, "Failed to build URL");
                yield break;
            }
            var result = new FetchResult();
            yield return FetchUrl(url, result);
            if (!result.Success)
            {
                CallNative("onImageAdLoadFailed", placementId, result.Text);
                yield break;
            }
            if (string.IsNullOrEmpty(result.Text))
            {
                CallNative("onImageAdLoadFailed", placementId, "Empty response");
                yield break;
            }
            var adm = UnwrapDocumentWrite(ExtractAdmFromJson(result.Text));
            CallNative("onImageAdmLoaded", placementId, adm ?? string.Empty);
        }

        private IEnumerator LoadInterstitialAdCoroutine(string placementId)
        {
            if (!BidinfluenceSDK.IsInitialized())
            {
                CallNative("onInterstitialAdLoadFailed", placementId, "SDK not initialized");
                yield break;
            }
#if UNITY_ANDROID && !UNITY_EDITOR
            yield return BidinfluenceLevelPlayAndroidInterop.WaitUntilJavaReady();
            var iload = new InterstitialNativeLoadProxy(placementId);
            RetainAndroidProxy("iload:" + placementId, iload);
            BidinfluenceLevelPlayAndroidInterop.NativeGetImageAdView(placementId, iload);
#else
            var url = BidinfluenceSDK.BuildRequestURL(placementId, AdType.Image);
            if (string.IsNullOrEmpty(url))
            {
                CallNative("onInterstitialAdLoadFailed", placementId, "Failed to build URL");
                yield break;
            }
            var result = new FetchResult();
            yield return FetchUrl(url, result);
            if (!result.Success)
            {
                CallNative("onInterstitialAdLoadFailed", placementId, result.Text);
                yield break;
            }
            if (string.IsNullOrEmpty(result.Text))
            {
                CallNative("onInterstitialAdLoadFailed", placementId, "Empty response");
                yield break;
            }
            var adm = UnwrapDocumentWrite(ExtractAdmFromJson(result.Text));
            LoadedInterstitialPlacements.Add(placementId);
            CachedInterstitialAdm[placementId] = adm ?? string.Empty;
            CallNative("onInterstitialAdLoaded", placementId);
#endif
        }

        private IEnumerator LoadVideoAdCoroutine(string placementId)
        {
            if (!BidinfluenceSDK.IsInitialized())
            {
                CallNative("onVideoAdLoadFailed", placementId, "SDK not initialized");
                yield break;
            }
#if UNITY_ANDROID && !UNITY_EDITOR
            yield return BidinfluenceLevelPlayAndroidInterop.WaitUntilJavaReady();
            var vload = new VideoNativeLoadProxy(placementId);
            RetainAndroidProxy("vload:" + placementId, vload);
            BidinfluenceLevelPlayAndroidInterop.NativeGetVideoAdView(placementId, vload);
#else
            var url = BidinfluenceSDK.BuildRequestURL(placementId, AdType.Video);
            if (string.IsNullOrEmpty(url))
            {
                CallNative("onVideoAdLoadFailed", placementId, "Failed to build URL");
                yield break;
            }
            var result = new FetchResult();
            yield return FetchUrl(url, result);
            if (!result.Success)
            {
                CallNative("onVideoAdLoadFailed", placementId, result.Text);
                yield break;
            }
            if (string.IsNullOrEmpty(result.Text))
            {
                CallNative("onVideoAdLoadFailed", placementId, "Empty response");
                yield break;
            }
            var adm = ExtractAdmFromJson(result.Text);
            LoadedVideoPlacements.Add(placementId);
            CachedVideoAdm[placementId] = adm ?? string.Empty;
            CallNative("onVideoAdmLoaded", placementId, adm ?? string.Empty);
#endif
        }

        private IEnumerator LoadNativeAdCoroutine(string placementId)
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            yield return BidinfluenceLevelPlayAndroidInterop.WaitUntilJavaReady();
#endif
            if (!BidinfluenceSDK.IsInitialized())
            {
                CallNative("onNativeAdLoadFailed", placementId, "SDK not initialized");
                yield break;
            }
            var url = BidinfluenceSDK.BuildRequestURL(placementId, AdType.Native);
            if (string.IsNullOrEmpty(url))
            {
                CallNative("onNativeAdLoadFailed", placementId, "Failed to build URL");
                yield break;
            }
            var result = new FetchResult();
            yield return FetchUrl(url, result);
            if (!result.Success)
            {
                CallNative("onNativeAdLoadFailed", placementId, result.Text);
                yield break;
            }
            if (string.IsNullOrEmpty(result.Text))
            {
                CallNative("onNativeAdLoadFailed", placementId, "Empty response");
                yield break;
            }
            var admJson = ExtractNativeAdmFromJson(result.Text);
            CallNative("onNativeAdLoaded", placementId, admJson ?? string.Empty);
        }

        private static string UnwrapDocumentWrite(string content)
        {
            if (string.IsNullOrEmpty(content)) return content;
            var t = content.Trim();
            if (!t.StartsWith("document.write(", StringComparison.OrdinalIgnoreCase)) return content;
            int open = t.IndexOf('(');
            if (open < 0) return content;
            var inner = t.Substring(open + 1).TrimStart();
            if (inner.EndsWith(");")) inner = inner.Substring(0, inner.Length - 2).TrimEnd();
            else if (inner.EndsWith(")")) inner = inner.Substring(0, inner.Length - 1).TrimEnd();
            if ((inner.StartsWith("\"") && inner.EndsWith("\"")) || (inner.StartsWith("'") && inner.EndsWith("'")))
                inner = inner.Substring(1, inner.Length - 2);
            return inner.Replace("\\\"", "\"").Replace("\\'", "'").Replace("\\n", "").Replace("\\r", "").Replace("\\t", "").Replace("\\/", "/");
        }

        private class LevelPlayInterstitialCallback : IAdCallback
        {
            private readonly string _placementId;

            public LevelPlayInterstitialCallback(string placementId) { _placementId = placementId; }

            public void OnAdLoading(string placementId) { }
            public void OnAdLoaded(string placementId) { }
            public void OnAdDisplayed(string placementId) => CallNative("onInterstitialOpened", _placementId);
            public void OnAdFailed(string placementId, int code, string message)
            {
                LoadedInterstitialPlacements.Remove(_placementId);
                CachedInterstitialAdm.Remove(_placementId);
                CallNative("onInterstitialShowFailed", _placementId, message ?? "");
            }
            public void OnAdClosed(string placementId)
            {
                LoadedInterstitialPlacements.Remove(_placementId);
                CachedInterstitialAdm.Remove(_placementId);
                CallNative("onInterstitialClosed", _placementId);
            }
            public void OnAdClicked(string placementId) => CallNative("onInterstitialClicked", _placementId);
            public void OnVideoAdStarted(string placementId) { }
            public void OnVideoAdCompleted(string placementId) { }
            public void OnVideoAdSkipped(string placementId) { }
            public void OnVideoAdSkippable(string placementId) { }
            public void OnInstallButtonClicked(string placementId, string buttonText) { }
        }

        private class LevelPlayVideoCallback : IAdCallback
        {
            private readonly string _placementId;

            public LevelPlayVideoCallback(string placementId) { _placementId = placementId; }

            public void OnAdLoading(string placementId) { }
            public void OnAdLoaded(string placementId) { }
            public void OnAdDisplayed(string placementId) => CallNative("onVideoAdOpened", _placementId);
            public void OnAdFailed(string placementId, int code, string message)
            {
                LoadedVideoPlacements.Remove(_placementId);
                CachedVideoAdm.Remove(_placementId);
                CallNative("onVideoAdShowFailed", _placementId, message ?? "");
            }
            public void OnAdClosed(string placementId)
            {
                LoadedVideoPlacements.Remove(_placementId);
                CachedVideoAdm.Remove(_placementId);
                CallNative("onVideoAdClosed", _placementId);
            }
            public void OnAdClicked(string placementId) => CallNative("onVideoAdClicked", _placementId);
            public void OnVideoAdStarted(string placementId) => CallNative("onVideoAdStarted", _placementId);
            public void OnVideoAdCompleted(string placementId)
            {
                CallNative("onVideoAdEnded", _placementId);
                CallNative("onVideoAdRewarded", _placementId);
            }
            public void OnVideoAdSkipped(string placementId) { }
            public void OnVideoAdSkippable(string placementId) { }
            public void OnInstallButtonClicked(string placementId, string buttonText) { }
        }

#if UNITY_ANDROID && !UNITY_EDITOR
        private sealed class InterstitialNativeLoadProxy : AndroidJavaProxy
        {
            private readonly string _placementId;
            private bool _done;

            public InterstitialNativeLoadProxy(string placementId) : base("com.bidinfluence.sdk.interfaces.AdCallback")
            {
                _placementId = placementId;
            }

            public void onAdLoading(string placementId) { }

            public void onAdLoaded(string placementId)
            {
                if (_done) return;
                _done = true;
                LoadedInterstitialPlacements.Add(_placementId);
                CallNative("onInterstitialAdLoaded", _placementId);
                ReleaseAndroidProxy("iload:" + _placementId);
            }

            public void onAdDisplayed(string placementId) { }
            public void onAdClicked(string placementId) { }
            public void onAdClosed(string placementId) { }

            public void onAdFailed(string placementId, int errorCode, string errorMessage)
            {
                if (_done) return;
                _done = true;
                CallNative("onInterstitialAdLoadFailed", _placementId, errorMessage ?? "Load failed");
                ReleaseAndroidProxy("iload:" + _placementId);
            }

            public bool onAdRenderOverride(AndroidJavaObject context) => false;

            public void onVideoAdStarted(string placementId) { }
            public void onVideoAdCompleted(string placementId) { }
            public void onVideoAdSkipped(string placementId) { }
            public void onVideoAdSkippable(string placementId) { }
            public void onInstallButtonClicked(string placementId, string buttonText) { }
        }

        private sealed class VideoNativeLoadProxy : AndroidJavaProxy
        {
            private readonly string _placementId;
            private bool _done;

            public VideoNativeLoadProxy(string placementId) : base("com.bidinfluence.sdk.interfaces.AdCallback")
            {
                _placementId = placementId;
            }

            public void onAdLoading(string placementId) { }

            public void onAdLoaded(string placementId)
            {
                if (_done) return;
                _done = true;
                LoadedVideoPlacements.Add(_placementId);
                // ADM is consumed inside native com.bidinfluence.sdk video pipeline; LevelPlay only needs load success.
                CallNative("onVideoAdmLoaded", _placementId, "");
                ReleaseAndroidProxy("vload:" + _placementId);
            }

            public void onAdDisplayed(string placementId) { }
            public void onAdClicked(string placementId) { }
            public void onAdClosed(string placementId) { }

            public void onAdFailed(string placementId, int errorCode, string errorMessage)
            {
                if (_done) return;
                _done = true;
                CallNative("onVideoAdLoadFailed", _placementId, errorMessage ?? "Load failed");
                ReleaseAndroidProxy("vload:" + _placementId);
            }

            public bool onAdRenderOverride(AndroidJavaObject context) => false;

            public void onVideoAdStarted(string placementId) { }
            public void onVideoAdCompleted(string placementId) { }
            public void onVideoAdSkipped(string placementId) { }
            public void onVideoAdSkippable(string placementId) { }
            public void onInstallButtonClicked(string placementId, string buttonText) { }
        }

        private sealed class InterstitialNativeShowProxy : AndroidJavaProxy
        {
            private readonly string _placementId;
            private bool _finished;

            public InterstitialNativeShowProxy(string placementId) : base("com.bidinfluence.sdk.interfaces.AdCallback")
            {
                _placementId = placementId;
            }

            private void Finish()
            {
                if (_finished) return;
                _finished = true;
                ReleaseAndroidProxy("ishow:" + _placementId);
            }

            public void onAdLoading(string placementId) { }
            public void onAdLoaded(string placementId) { }

            public void onAdDisplayed(string placementId)
            {
                CallNative("onInterstitialOpened", _placementId);
            }

            public void onAdClicked(string placementId) => CallNative("onInterstitialClicked", _placementId);

            public void onAdClosed(string placementId)
            {
                LoadedInterstitialPlacements.Remove(_placementId);
                CachedInterstitialAdm.Remove(_placementId);
                CallNative("onInterstitialClosed", _placementId);
                Finish();
            }

            public void onAdFailed(string placementId, int errorCode, string errorMessage)
            {
                LoadedInterstitialPlacements.Remove(_placementId);
                CachedInterstitialAdm.Remove(_placementId);
                CallNative("onInterstitialShowFailed", _placementId, errorMessage ?? "");
                Finish();
            }

            public bool onAdRenderOverride(AndroidJavaObject context) => false;

            public void onVideoAdStarted(string placementId) { }
            public void onVideoAdCompleted(string placementId) { }
            public void onVideoAdSkipped(string placementId) { }
            public void onVideoAdSkippable(string placementId) { }
            public void onInstallButtonClicked(string placementId, string buttonText) { }
        }

        private sealed class VideoNativeShowProxy : AndroidJavaProxy
        {
            private readonly string _placementId;
            private bool _finished;

            public VideoNativeShowProxy(string placementId) : base("com.bidinfluence.sdk.interfaces.AdCallback")
            {
                _placementId = placementId;
            }

            private void Finish()
            {
                if (_finished) return;
                _finished = true;
                ReleaseAndroidProxy("vshow:" + _placementId);
            }

            public void onAdLoading(string placementId) { }
            public void onAdLoaded(string placementId) { }

            public void onAdDisplayed(string placementId) => CallNative("onVideoAdOpened", _placementId);

            public void onAdClicked(string placementId) => CallNative("onVideoAdClicked", _placementId);

            public void onAdClosed(string placementId)
            {
                LoadedVideoPlacements.Remove(_placementId);
                CachedVideoAdm.Remove(_placementId);
                CallNative("onVideoAdClosed", _placementId);
                Finish();
            }

            public void onAdFailed(string placementId, int errorCode, string errorMessage)
            {
                LoadedVideoPlacements.Remove(_placementId);
                CachedVideoAdm.Remove(_placementId);
                CallNative("onVideoAdShowFailed", _placementId, errorMessage ?? "");
                Finish();
            }

            public bool onAdRenderOverride(AndroidJavaObject context) => false;

            public void onVideoAdStarted(string placementId) => CallNative("onVideoAdStarted", _placementId);

            public void onVideoAdCompleted(string placementId)
            {
                CallNative("onVideoAdEnded", _placementId);
                CallNative("onVideoAdRewarded", _placementId);
            }

            public void onVideoAdSkipped(string placementId) { }
            public void onVideoAdSkippable(string placementId) { }
            public void onInstallButtonClicked(string placementId, string buttonText) { }
        }
#endif
    }
}
