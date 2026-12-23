//
// BidinfluenceLevelPlayAdapterShared.h
// Shared constants and utilities for LevelPlay (IronSource) custom adapters + Unity bridge.
// Package version 1.0.0 — keep in sync with BidinfluenceLevelPlayBridgeConstants.AdapterVersion (C#) and Android ADAPTER_VERSION / SDK_VERSION.
//
// Autonomy: this folder ships complete bridge + adapter sources; only IronSource/LevelPlay iOS SDK
// is external (same as industry standard for mediation).
//

#ifndef BidinfluenceLevelPlayAdapterShared_h
#define BidinfluenceLevelPlayAdapterShared_h

#import <Foundation/Foundation.h>
#import <dispatch/dispatch.h>

/// Reported in LevelPlay dashboard as custom adapter version (C#: Constants.LevelPlayAdapterVersion).
static NSString * const kBidinfluenceLP_AdapterVersion = @"1.0.0";
/// Reported as network SDK version (C#: Constants.SdkVersion).
static NSString * const kBidinfluenceLP_NetworkSdkVersion = @"1.0.0";

/// Instance / ad data key configured in LevelPlay dashboard.
static NSString * const kBidinfluenceLP_PlacementIdKey = @"placementId";

/// Unity GameObject receiving UnitySendMessage from native code.
#define BIDINFLUENCE_LP_UNITY_BRIDGE_GAME_OBJECT "BidinfluenceLevelPlayBridge"

#if defined(__has_include) && __has_include(<IronSource/IronSource.h>)
#define BIDINFLUENCE_HAS_IRONSOURCE_LEVELPLAY 1
#else
#define BIDINFLUENCE_HAS_IRONSOURCE_LEVELPLAY 0
#endif

/// Always hop to main queue for UI / IronSource delegate callbacks.
static inline void BidinfluenceLPRunOnMain(dispatch_block_t block) {
    if (!block) {
        return;
    }
    if ([NSThread isMainThread]) {
        block();
    } else {
        dispatch_async(dispatch_get_main_queue(), block);
    }
}

#endif /* BidinfluenceLevelPlayAdapterShared_h */
