package com.ironsource.adapters.custom.bidinfluence;

import android.app.Activity;
import android.view.Gravity;
import android.view.View;
import android.webkit.WebView;
import android.widget.FrameLayout;

import com.bidinfluence.sdk.view.BannerViewFactory;
import com.ironsource.mediationsdk.ISBannerSize;
import com.ironsource.mediationsdk.adunit.adapter.listener.BannerAdListener;
import com.ironsource.mediationsdk.adunit.adapter.listener.InterstitialAdListener;
import com.ironsource.mediationsdk.adunit.adapter.listener.RewardedVideoAdListener;
import com.ironsource.mediationsdk.adunit.adapter.utility.AdapterErrorType;
import com.ironsource.mediationsdk.adunit.adapter.utility.AdapterErrors;

import java.util.Map;
import java.util.concurrent.ConcurrentHashMap;

/**
 * Receives callbacks from Unity (C# {@code BidinfluenceLevelPlayBridge}) after ADM / load events
 * and forwards them to LevelPlay listeners. Used only for the Unity Player integration path.
 */
public final class BidinfluenceLevelPlayBridge {

    private static final Map<String, BannerPending> sBannerLoads = new ConcurrentHashMap<>();
    private static final Map<String, InterstitialAdListener> sInterstitialLoads = new ConcurrentHashMap<>();
    private static final Map<String, InterstitialShowCtx> sInterstitialShows = new ConcurrentHashMap<>();
    private static final Map<String, RewardedVideoAdListener> sRewardedLoads = new ConcurrentHashMap<>();
    private static final Map<String, RewardedShowCtx> sRewardedShows = new ConcurrentHashMap<>();

    private BidinfluenceLevelPlayBridge() {
    }

    private static final class BannerPending {
        final Activity activity;
        final ISBannerSize bannerSize;
        final BannerAdListener listener;

        BannerPending(Activity activity, ISBannerSize bannerSize, BannerAdListener listener) {
            this.activity = activity;
            this.bannerSize = bannerSize;
            this.listener = listener;
        }
    }

    private static final class InterstitialShowCtx {
        final Activity activity;
        final InterstitialAdListener listener;

        InterstitialShowCtx(Activity activity, InterstitialAdListener listener) {
            this.activity = activity;
            this.listener = listener;
        }
    }

    private static final class RewardedShowCtx {
        final Activity activity;
        final RewardedVideoAdListener listener;

        RewardedShowCtx(Activity activity, RewardedVideoAdListener listener) {
            this.activity = activity;
            this.listener = listener;
        }
    }

    public static void registerBannerLoad(String placementId, Activity activity, ISBannerSize bannerSize, BannerAdListener listener) {
        if (placementId == null || placementId.isEmpty()) return;
        sBannerLoads.put(placementId, new BannerPending(activity, bannerSize, listener));
    }

    public static void registerInterstitialLoad(String placementId, InterstitialAdListener listener) {
        if (placementId == null || placementId.isEmpty()) return;
        sInterstitialLoads.put(placementId, listener);
    }

    public static void registerInterstitialShow(String placementId, Activity activity, InterstitialAdListener listener) {
        if (placementId == null || placementId.isEmpty()) return;
        sInterstitialShows.put(placementId, new InterstitialShowCtx(activity, listener));
    }

    public static void registerRewardedLoad(String placementId, RewardedVideoAdListener listener) {
        if (placementId == null || placementId.isEmpty()) return;
        sRewardedLoads.put(placementId, listener);
    }

    public static void registerRewardedShow(String placementId, Activity activity, RewardedVideoAdListener listener) {
        if (placementId == null || placementId.isEmpty()) return;
        sRewardedShows.put(placementId, new RewardedShowCtx(activity, listener));
    }

    public static void onImageAdmLoaded(String placementId, String adm) {
        final BannerPending pending = sBannerLoads.remove(placementId);
        if (pending == null) return;
        pending.activity.runOnUiThread(() -> {
            try {
                WebView webView = BannerViewFactory.createBanner(pending.activity, adm != null ? adm : "");
                FrameLayout.LayoutParams params = new FrameLayout.LayoutParams(
                        resolveWidth(pending.activity, pending.bannerSize),
                        resolveHeight(pending.activity, pending.bannerSize));
                params.gravity = Gravity.CENTER;
                pending.listener.onAdLoadSuccess(webView, params);
                pending.listener.onAdOpened();
            } catch (Throwable t) {
                pending.listener.onAdLoadFailed(
                        AdapterErrorType.ADAPTER_ERROR_TYPE_INTERNAL,
                        AdapterErrors.ADAPTER_ERROR_INTERNAL,
                        t.getMessage() != null ? t.getMessage() : "Banner build failed");
            }
        });
    }

    public static void onImageAdLoadFailed(String placementId, String error) {
        final BannerPending pending = sBannerLoads.remove(placementId);
        if (pending == null) return;
        pending.activity.runOnUiThread(() ->
                pending.listener.onAdLoadFailed(
                        AdapterErrorType.ADAPTER_ERROR_TYPE_NO_FILL,
                        AdapterErrors.ADAPTER_ERROR_INTERNAL,
                        error != null ? error : "Load failed"));
    }

    public static void onInterstitialAdLoaded(String placementId) {
        final InterstitialAdListener listener = sInterstitialLoads.remove(placementId);
        if (listener == null) return;
        BidinfluenceLevelPlayState.runOnMain(() -> {
            BidinfluenceLevelPlayState.loadedInterstitialPlacements.add(placementId);
            listener.onAdLoadSuccess();
        });
    }

    public static void onInterstitialAdLoadFailed(String placementId, String error) {
        final InterstitialAdListener listener = sInterstitialLoads.remove(placementId);
        if (listener == null) return;
        BidinfluenceLevelPlayState.runOnMain(() ->
                listener.onAdLoadFailed(
                        AdapterErrorType.ADAPTER_ERROR_TYPE_NO_FILL,
                        AdapterErrors.ADAPTER_ERROR_INTERNAL,
                        error != null ? error : "Load failed"));
    }

    public static void onInterstitialOpened(String placementId) {
        final InterstitialShowCtx ctx = sInterstitialShows.get(placementId);
        if (ctx == null) return;
        BidinfluenceLevelPlayState.runOnMain(ctx.listener::onAdOpened);
    }

    public static void onInterstitialClosed(String placementId) {
        final InterstitialShowCtx ctx = sInterstitialShows.remove(placementId);
        BidinfluenceLevelPlayState.loadedInterstitialPlacements.remove(placementId);
        if (ctx != null) {
            BidinfluenceLevelPlayState.runOnMain(ctx.listener::onAdClosed);
        }
    }

    public static void onInterstitialShowFailed(String placementId, String error) {
        final InterstitialShowCtx ctx = sInterstitialShows.remove(placementId);
        BidinfluenceLevelPlayState.loadedInterstitialPlacements.remove(placementId);
        if (ctx != null) {
            BidinfluenceLevelPlayState.runOnMain(() ->
                    ctx.listener.onAdShowFailed(
                            AdapterErrors.ADAPTER_ERROR_INTERNAL,
                            error != null ? error : "Show failed"));
        }
    }

    public static void onInterstitialClicked(String placementId) {
        final InterstitialShowCtx ctx = sInterstitialShows.get(placementId);
        if (ctx == null) return;
        BidinfluenceLevelPlayState.runOnMain(ctx.listener::onAdClicked);
    }

    public static void onVideoAdmLoaded(String placementId, String adm) {
        final RewardedVideoAdListener listener = sRewardedLoads.remove(placementId);
        if (listener == null) return;
        BidinfluenceLevelPlayState.runOnMain(() -> {
            BidinfluenceLevelPlayState.loadedRewardedPlacements.add(placementId);
            listener.onAdLoadSuccess();
        });
    }

    public static void onVideoAdLoadFailed(String placementId, String error) {
        final RewardedVideoAdListener listener = sRewardedLoads.remove(placementId);
        if (listener == null) return;
        BidinfluenceLevelPlayState.runOnMain(() ->
                listener.onAdLoadFailed(
                        AdapterErrorType.ADAPTER_ERROR_TYPE_NO_FILL,
                        AdapterErrors.ADAPTER_ERROR_INTERNAL,
                        error != null ? error : "Load failed"));
    }

    public static void onVideoAdOpened(String placementId) {
        final RewardedShowCtx ctx = sRewardedShows.get(placementId);
        if (ctx == null) return;
        BidinfluenceLevelPlayState.runOnMain(() -> {
            ctx.listener.onAdOpened();
            try {
                ctx.listener.onAdVisible();
            } catch (Throwable ignored) {
            }
        });
    }

    public static void onVideoAdClosed(String placementId) {
        final RewardedShowCtx ctx = sRewardedShows.remove(placementId);
        BidinfluenceLevelPlayState.loadedRewardedPlacements.remove(placementId);
        if (ctx == null) return;
        BidinfluenceLevelPlayState.runOnMain(ctx.listener::onAdClosed);
    }

    public static void onVideoAdShowFailed(String placementId, String error) {
        final RewardedShowCtx ctx = sRewardedShows.remove(placementId);
        BidinfluenceLevelPlayState.loadedRewardedPlacements.remove(placementId);
        if (ctx != null) {
            BidinfluenceLevelPlayState.runOnMain(() ->
                    ctx.listener.onAdShowFailed(
                            AdapterErrors.ADAPTER_ERROR_INTERNAL,
                            error != null ? error : "Show failed"));
        }
    }

    public static void onVideoAdClicked(String placementId) {
        final RewardedShowCtx ctx = sRewardedShows.get(placementId);
        if (ctx == null) return;
        BidinfluenceLevelPlayState.runOnMain(ctx.listener::onAdClicked);
    }

    public static void onVideoAdStarted(String placementId) {
        final RewardedShowCtx ctx = sRewardedShows.get(placementId);
        if (ctx == null) return;
        BidinfluenceLevelPlayState.runOnMain(ctx.listener::onAdStarted);
    }

    public static void onVideoAdEnded(String placementId) {
        final RewardedShowCtx ctx = sRewardedShows.get(placementId);
        if (ctx == null) return;
        BidinfluenceLevelPlayState.runOnMain(ctx.listener::onAdEnded);
    }

    public static void onVideoAdRewarded(String placementId) {
        final RewardedShowCtx ctx = sRewardedShows.get(placementId);
        if (ctx == null) return;
        BidinfluenceLevelPlayState.runOnMain(ctx.listener::onAdRewarded);
    }

    public static void onNativeAdLoaded(String placementId, String json) {
        // Reserved for a future Unity-Android native custom adapter; no-op until registered.
    }

    public static void onNativeAdLoadFailed(String placementId, String error) {
    }

    private static int resolveWidth(Activity activity, ISBannerSize bannerSize) {
        String description = bannerSize != null ? bannerSize.getDescription() : "";
        if ("RECTANGLE".equalsIgnoreCase(description)) return dp(activity, 300);
        return dp(activity, 320);
    }

    private static int resolveHeight(Activity activity, ISBannerSize bannerSize) {
        String description = bannerSize != null ? bannerSize.getDescription() : "";
        if ("LARGE".equalsIgnoreCase(description)) return dp(activity, 90);
        if ("RECTANGLE".equalsIgnoreCase(description)) return dp(activity, 250);
        if ("SMART".equalsIgnoreCase(description)) {
            int screenWidth = activity.getResources().getConfiguration().screenWidthDp;
            return dp(activity, screenWidth > 720 ? 90 : 50);
        }
        return dp(activity, 50);
    }

    private static int dp(Activity activity, int value) {
        float density = activity.getResources().getDisplayMetrics().density;
        return (int) (value * density + 0.5f);
    }
}
