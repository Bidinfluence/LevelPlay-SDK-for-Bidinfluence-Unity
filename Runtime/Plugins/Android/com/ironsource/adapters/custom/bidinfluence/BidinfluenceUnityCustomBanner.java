package com.ironsource.adapters.custom.bidinfluence;

import android.app.Activity;

import com.ironsource.mediationsdk.ISBannerSize;
import com.ironsource.mediationsdk.adunit.adapter.BaseBanner;
import com.ironsource.mediationsdk.adunit.adapter.listener.BannerAdListener;
import com.ironsource.mediationsdk.adunit.adapter.utility.AdData;
import com.ironsource.mediationsdk.adunit.adapter.utility.AdapterErrorType;
import com.ironsource.mediationsdk.adunit.adapter.utility.AdapterErrors;
import com.ironsource.mediationsdk.model.NetworkSettings;
import com.unity3d.player.UnityPlayer;

import org.jetbrains.annotations.NotNull;

/**
 * Banner adapter that requests ADM from Unity ({@code BidinfluenceLevelPlayBridge}) and renders via
 * {@link com.ironsource.adapters.custom.bidinfluence.BidinfluenceLevelPlayBridge#onImageAdmLoaded}.
 */
public class BidinfluenceUnityCustomBanner extends BaseBanner<BidinfluenceUnityCustomAdapter> {

    private static final String KEY_PLACEMENT = "placementId";
    private static final String UNITY_BRIDGE_OBJECT = "BidinfluenceLevelPlayBridge";

    public BidinfluenceUnityCustomBanner(NetworkSettings networkSettings) {
        super(networkSettings);
    }

    @Override
    public void loadAd(@NotNull AdData adData, @NotNull Activity activity, @NotNull ISBannerSize bannerSize, @NotNull BannerAdListener listener) {
        String placementId = adData.getString(KEY_PLACEMENT);
        if (placementId == null || placementId.isEmpty()) {
            listener.onAdLoadFailed(AdapterErrorType.ADAPTER_ERROR_TYPE_INTERNAL, AdapterErrors.ADAPTER_ERROR_MISSING_PARAMS, "Missing placementId");
            return;
        }

        BidinfluenceLevelPlayBridge.registerBannerLoad(placementId, activity, bannerSize, listener);
        UnityPlayer.UnitySendMessage(UNITY_BRIDGE_OBJECT, "GetImageAdView", placementId);
    }

    @Override
    public void destroyAd(@NotNull AdData adData) {
    }
}
