package com.ironsource.adapters.custom.bidinfluence;

import android.os.Handler;
import android.os.Looper;

import java.util.Collections;
import java.util.Set;
import java.util.concurrent.ConcurrentHashMap;

/**
 * Shared placement state for LevelPlay Bidinfluence adapters (native or Unity Player path).
 * Keep in sync with {@link com.ironsource.adapters.custom.bidinfluence.BidinfluenceLevelPlayBridge} usage.
 */
final class BidinfluenceLevelPlayState {
    static final Set<String> loadedInterstitialPlacements = Collections.newSetFromMap(new ConcurrentHashMap<String, Boolean>());
    static final Set<String> loadedRewardedPlacements = Collections.newSetFromMap(new ConcurrentHashMap<String, Boolean>());

    private static final Handler MAIN_HANDLER = new Handler(Looper.getMainLooper());

    private BidinfluenceLevelPlayState() {
    }

    static void runOnMain(Runnable runnable) {
        if (Looper.myLooper() == Looper.getMainLooper()) {
            runnable.run();
        } else {
            MAIN_HANDLER.post(runnable);
        }
    }
}
