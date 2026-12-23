package com.ironsource.adapters.custom.bidinfluence;

import android.app.Activity;
import android.content.Context;

import com.ironsource.mediationsdk.adunit.adapter.BaseRewardedVideo;
import com.ironsource.mediationsdk.adunit.adapter.listener.RewardedVideoAdListener;
import com.ironsource.mediationsdk.adunit.adapter.utility.AdData;
import com.ironsource.mediationsdk.adunit.adapter.utility.AdapterErrorType;
import com.ironsource.mediationsdk.adunit.adapter.utility.AdapterErrors;
import com.ironsource.mediationsdk.model.NetworkSettings;
import com.unity3d.player.UnityPlayer;

import org.jetbrains.annotations.NotNull;

/**
 * Rewarded video: preload/show via Unity C# (same contract as iOS {@code ISBidinfluenceCustomRewardedVideo}).
 */
public class BidinfluenceUnityCustomRewardedVideo extends BaseRewardedVideo<BidinfluenceUnityCustomAdapter> {

    private static final String KEY_PLACEMENT = "placementId";
    private static final String UNITY_BRIDGE_OBJECT = "BidinfluenceLevelPlayBridge";

    public BidinfluenceUnityCustomRewardedVideo(NetworkSettings networkSettings) {
        super(networkSettings);
    }

    @Override
    public void loadAd(@NotNull AdData adData, @NotNull Context context, @NotNull RewardedVideoAdListener listener) {
        String placementId = adData.getString(KEY_PLACEMENT);
        if (placementId == null || placementId.isEmpty()) {
            listener.onAdLoadFailed(AdapterErrorType.ADAPTER_ERROR_TYPE_INTERNAL, AdapterErrors.ADAPTER_ERROR_MISSING_PARAMS, "Missing placementId");
            return;
        }

        BidinfluenceLevelPlayBridge.registerRewardedLoad(placementId, listener);
        UnityPlayer.UnitySendMessage(UNITY_BRIDGE_OBJECT, "LoadVideoAd", placementId);
    }

    @Override
    public boolean isAdAvailable(@NotNull AdData adData) {
        String placementId = adData.getString(KEY_PLACEMENT);
        return placementId != null && BidinfluenceLevelPlayState.loadedRewardedPlacements.contains(placementId);
    }

    @Override
    public void showAd(@NotNull AdData adData, @NotNull Activity activity, @NotNull RewardedVideoAdListener listener) {
        String placementId = adData.getString(KEY_PLACEMENT);
        if (placementId == null || placementId.isEmpty()) {
            listener.onAdShowFailed(AdapterErrors.ADAPTER_ERROR_MISSING_PARAMS, "Missing placementId");
            return;
        }
        if (!BidinfluenceLevelPlayState.loadedRewardedPlacements.contains(placementId)) {
            listener.onAdShowFailed(AdapterErrors.ADAPTER_ERROR_AD_EXPIRED, "Rewarded ad is not ready");
            return;
        }

        BidinfluenceLevelPlayBridge.registerRewardedShow(placementId, activity, listener);
        UnityPlayer.UnitySendMessage(UNITY_BRIDGE_OBJECT, "ShowVideoAd", placementId);
    }

    @Override
    public void destroyAd(@NotNull AdData adData) {
        String placementId = adData.getString(KEY_PLACEMENT);
        if (placementId != null) {
            BidinfluenceLevelPlayState.loadedRewardedPlacements.remove(placementId);
        }
    }
}
