//
// BidinfluenceLevelPlayISAdapterHelpers.h
// IronSource-specific helpers (only compiled when <IronSource/IronSource.h> is available).
//

#ifndef BidinfluenceLevelPlayISAdapterHelpers_h
#define BidinfluenceLevelPlayISAdapterHelpers_h

#import "../BidinfluenceLevelPlayAdapterShared.h"

#if BIDINFLUENCE_HAS_IRONSOURCE_LEVELPLAY

#import <IronSource/IronSource.h>

NS_ASSUME_NONNULL_BEGIN

static inline NSString * _Nullable BidinfluenceLPPlacementIdFromAdData(ISAdData *adData) {
    NSString *p = adData.configuration[kBidinfluenceLP_PlacementIdKey];
    return p.length ? p : nil;
}

static inline void BidinfluenceLPNotifyLoadFailedMissingPlacement(id delegate) {
    BidinfluenceLPRunOnMain(^{
        if ([delegate respondsToSelector:@selector(adDidFailToLoadWithErrorType:errorCode:errorMessage:)]) {
            [delegate adDidFailToLoadWithErrorType:ISAdapterErrorTypeInternal
                                         errorCode:ISAdapterErrorMissingParams
                                      errorMessage:@"Missing placementId"];
        }
    });
}

static inline void BidinfluenceLPNotifyLoadFailedNoFill(id delegate, NSString *_Nullable message) {
    BidinfluenceLPRunOnMain(^{
        if ([delegate respondsToSelector:@selector(adDidFailToLoadWithErrorType:errorCode:errorMessage:)]) {
            [delegate adDidFailToLoadWithErrorType:ISAdapterErrorTypeNoFill
                                         errorCode:ISAdapterErrorInternal
                                      errorMessage:message ?: @""];
        }
    });
}

static inline void BidinfluenceLPNotifyShowFailedMissingPlacement(id delegate) {
    BidinfluenceLPRunOnMain(^{
        if ([delegate respondsToSelector:@selector(adDidFailToShowWithErrorCode:errorMessage:)]) {
            [delegate adDidFailToShowWithErrorCode:ISAdapterErrorMissingParams errorMessage:@"Missing placementId"];
        }
    });
}

static inline void BidinfluenceLPNotifyShowFailed(id delegate, NSString *_Nullable message) {
    BidinfluenceLPRunOnMain(^{
        if ([delegate respondsToSelector:@selector(adDidFailToShowWithErrorCode:errorMessage:)]) {
            [delegate adDidFailToShowWithErrorCode:ISAdapterErrorInternal errorMessage:message ?: @"Unknown error"];
        }
    });
}

static inline void BidinfluenceLPNotifyInterstitialLoaded(id<ISInterstitialAdDelegate> delegate) {
    BidinfluenceLPRunOnMain(^{
        if ([delegate respondsToSelector:@selector(adDidLoad)]) {
            [delegate adDidLoad];
        }
    });
}

static inline void BidinfluenceLPNotifyRewardedLoaded(id<ISRewardedVideoAdDelegate> delegate) {
    BidinfluenceLPRunOnMain(^{
        if ([delegate respondsToSelector:@selector(adDidLoad)]) {
            [delegate adDidLoad];
        }
    });
}

static inline void BidinfluenceLPNotifyInterstitialOpened(id<ISInterstitialAdDelegate> delegate) {
    BidinfluenceLPRunOnMain(^{
        if ([delegate respondsToSelector:@selector(adDidOpen)]) {
            [delegate adDidOpen];
        }
    });
}

static inline void BidinfluenceLPNotifyInterstitialClosed(id<ISInterstitialAdDelegate> delegate) {
    BidinfluenceLPRunOnMain(^{
        if ([delegate respondsToSelector:@selector(adDidClose)]) {
            [delegate adDidClose];
        }
    });
}

static inline void BidinfluenceLPNotifyInterstitialClicked(id<ISInterstitialAdDelegate> delegate) {
    BidinfluenceLPRunOnMain(^{
        if ([delegate respondsToSelector:@selector(adDidClick)]) {
            [delegate adDidClick];
        }
    });
}

static inline void BidinfluenceLPNotifyRewardedOpened(id<ISRewardedVideoAdDelegate> delegate) {
    BidinfluenceLPRunOnMain(^{
        if ([delegate respondsToSelector:@selector(adDidOpen)]) {
            [delegate adDidOpen];
        }
    });
}

static inline void BidinfluenceLPNotifyRewardedClosed(id<ISRewardedVideoAdDelegate> delegate) {
    BidinfluenceLPRunOnMain(^{
        if ([delegate respondsToSelector:@selector(adDidClose)]) {
            [delegate adDidClose];
        }
    });
}

static inline void BidinfluenceLPNotifyRewardedClicked(id<ISRewardedVideoAdDelegate> delegate) {
    BidinfluenceLPRunOnMain(^{
        if ([delegate respondsToSelector:@selector(adDidClick)]) {
            [delegate adDidClick];
        }
    });
}

static inline void BidinfluenceLPNotifyRewardedStarted(id<ISRewardedVideoAdDelegate> delegate) {
    BidinfluenceLPRunOnMain(^{
        if ([delegate respondsToSelector:@selector(adDidStart)]) {
            [delegate adDidStart];
        }
    });
}

static inline void BidinfluenceLPNotifyRewardedEnded(id<ISRewardedVideoAdDelegate> delegate) {
    BidinfluenceLPRunOnMain(^{
        if ([delegate respondsToSelector:@selector(adDidEnd)]) {
            [delegate adDidEnd];
        }
    });
}

static inline void BidinfluenceLPNotifyRewarded(id<ISRewardedVideoAdDelegate> delegate) {
    BidinfluenceLPRunOnMain(^{
        if ([delegate respondsToSelector:@selector(adRewarded)]) {
            [delegate adRewarded];
        }
    });
}

NS_ASSUME_NONNULL_END

#endif /* BIDINFLUENCE_HAS_IRONSOURCE_LEVELPLAY */

#endif /* BidinfluenceLevelPlayISAdapterHelpers_h */
