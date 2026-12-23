//
// ISBidinfluenceCustomRewardedVideo.m
// Rewarded: preload / show via Unity (BidinfluenceSDK.ShowVideoAd path in C#).
//

#import "BidinfluenceLevelPlayBridge.h"
#import "BidinfluenceLevelPlayISAdapterHelpers.h"

#if BIDINFLUENCE_HAS_IRONSOURCE_LEVELPLAY
#import <IronSource/IronSource.h>

@interface ISBidinfluenceCustomRewardedVideo : ISBaseRewardedVideo
@end

@implementation ISBidinfluenceCustomRewardedVideo

- (void)loadAdWithAdData:(ISAdData *)adData delegate:(id<ISRewardedVideoAdDelegate>)delegate {
    NSString *placementId = BidinfluenceLPPlacementIdFromAdData(adData);
    if (!placementId) {
        BidinfluenceLPNotifyLoadFailedMissingPlacement(delegate);
        return;
    }
    __weak id<ISRewardedVideoAdDelegate> wDelegate = delegate;
    [BidinfluenceLevelPlayBridgeObjC registerVideoForPlacementId:placementId
                                                   onLoaded:^{
        BidinfluenceLPNotifyRewardedLoaded(wDelegate);
    }
                                                  onFailed:^(NSString *error) {
        BidinfluenceLPNotifyLoadFailedNoFill(wDelegate, error);
    }];
    BidinfluenceLevelPlayBridgeSendToUnity("LoadVideoAd", placementId.UTF8String);
}

- (BOOL)isAdAvailableWithAdData:(ISAdData *)adData {
    NSString *placementId = BidinfluenceLPPlacementIdFromAdData(adData);
    return placementId != nil && [BidinfluenceLevelPlayBridgeObjC isVideoLoadedForPlacementId:placementId];
}

- (void)showAdWithViewController:(UIViewController *)viewController
                         adData:(ISAdData *)adData
                       delegate:(id<ISRewardedVideoAdDelegate>)delegate {
    (void)viewController;
    NSString *placementId = BidinfluenceLPPlacementIdFromAdData(adData);
    if (!placementId) {
        BidinfluenceLPNotifyShowFailedMissingPlacement(delegate);
        return;
    }
    __weak id<ISRewardedVideoAdDelegate> wDelegate = delegate;
    [BidinfluenceLevelPlayBridgeObjC registerVideoShowForPlacementId:placementId
                                                        onOpened:^{
        BidinfluenceLPNotifyRewardedOpened(wDelegate);
    }
                                                        onClosed:^{
        BidinfluenceLPNotifyRewardedClosed(wDelegate);
    }
                                                    onShowFailed:^(NSString *error) {
        BidinfluenceLPNotifyShowFailed(wDelegate, error);
    }
                                                       onClicked:^{
        BidinfluenceLPNotifyRewardedClicked(wDelegate);
    }
                                                        onStarted:^{
        BidinfluenceLPNotifyRewardedStarted(wDelegate);
    }
                                                          onEnded:^{
        BidinfluenceLPNotifyRewardedEnded(wDelegate);
    }
                                                       onRewarded:^{
        BidinfluenceLPNotifyRewarded(wDelegate);
    }];
    BidinfluenceLevelPlayBridgeSendToUnity("ShowVideoAd", placementId.UTF8String);
}

@end

#else

@interface ISBidinfluenceCustomRewardedVideo : NSObject
@end
@implementation ISBidinfluenceCustomRewardedVideo
@end

#endif
