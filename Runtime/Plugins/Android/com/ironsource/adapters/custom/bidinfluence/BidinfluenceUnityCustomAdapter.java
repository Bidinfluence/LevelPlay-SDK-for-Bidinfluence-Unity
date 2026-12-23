package com.ironsource.adapters.custom.bidinfluence;

import android.content.Context;
import android.os.Handler;
import android.os.Looper;

import com.bidinfluence.sdk.BidinfluenceSDK;
import com.ironsource.mediationsdk.adunit.adapter.BaseAdapter;
import com.ironsource.mediationsdk.adunit.adapter.listener.NetworkInitializationListener;
import com.ironsource.mediationsdk.adunit.adapter.utility.AdData;
import com.ironsource.mediationsdk.adunit.adapter.utility.AdapterErrors;
import com.ironsource.mediationsdk.model.NetworkSettings;

import org.jetbrains.annotations.NotNull;
import org.jetbrains.annotations.Nullable;

/**
 * LevelPlay base adapter for Unity-exported games: network init succeeds once {@link BidinfluenceSDK#isInitialized()} is true
 * (Unity C# calls {@code BidinfluenceSDK.Initialize} and the bridge syncs the JVM SDK).
 * In the dashboard use this class name when the app loads ads via Unity C#.
 */
public class BidinfluenceUnityCustomAdapter extends BaseAdapter {

    private static final String ADAPTER_VERSION = "1.0.0";
    private static final String SDK_VERSION = "1.0.0";
    private static final long INIT_TIMEOUT_MS = 60000L;
    private static final long INIT_POLL_INTERVAL_MS = 100L;

    public BidinfluenceUnityCustomAdapter(NetworkSettings networkSettings) {
        super();
    }

    @Override
    public void init(@NotNull AdData adData, @NotNull Context context, @Nullable NetworkInitializationListener listener) {
        if (listener == null) return;

        try {
            // Java BidinfluenceSDK is synced from Unity C# after BidinfluenceSDK.Initialize() — see BidinfluenceLevelPlayAndroidInterop.SyncJavaBidinfluenceFromUnity.
            notifyWhenInitialized(listener);
        } catch (Throwable throwable) {
            listener.onInitFailed(AdapterErrors.ADAPTER_ERROR_INTERNAL, throwable.getMessage());
        }
    }

    private void notifyWhenInitialized(@NotNull NetworkInitializationListener listener) {
        Handler handler = new Handler(Looper.getMainLooper());
        long startedAt = System.currentTimeMillis();
        Runnable[] poll = new Runnable[1];
        poll[0] = () -> {
            if (BidinfluenceSDK.isInitialized()) {
                listener.onInitSuccess();
            } else if (System.currentTimeMillis() - startedAt >= INIT_TIMEOUT_MS) {
                listener.onInitFailed(AdapterErrors.ADAPTER_ERROR_INTERNAL,
                        "BidinfluenceSDK not ready: initialize com.bidinfluence.sdk from Unity (C#) before LevelPlay finishes network init");
            } else {
                handler.postDelayed(poll[0], INIT_POLL_INTERVAL_MS);
            }
        };
        handler.post(poll[0]);
    }

    @Nullable
    @Override
    public String getNetworkSDKVersion() {
        return SDK_VERSION;
    }

    @NotNull
    @Override
    public String getAdapterVersion() {
        return ADAPTER_VERSION;
    }
}
