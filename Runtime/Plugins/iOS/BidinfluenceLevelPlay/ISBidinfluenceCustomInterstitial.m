//
// ISBidinfluenceCustomInterstitial.m
// Interstitial: preload / show via Unity BidinfluenceLevelPlayBridge (C#).
//

#import "BidinfluenceLevelPlayBridge.h"
#import "BidinfluenceLevelPlayISAdapterHelpers.h"

#if BIDINFLUENCE_HAS_IRONSOURCE_LEVELPLAY
#import <IronSource/IronSource.h>

@interface ISBidinfluenceCustomInterstitial : ISBaseInterstitial
@end

@implementation ISBidinfluenceCustomInterstitial

- (void)loadAdWithAdData:(ISAdData *)adData delegate:(id<ISInterstitialAdDelegate>)delegate {
    NSString *placementId = BidinfluenceLPPlacementIdFromAdData(adData);
    if (!placementId) {
        BidinfluenceLPNotifyLoadFailedMissingPlacement(delegate);
        return;
    }
    __weak id<ISInterstitialAdDelegate> wDelegate = delegate;
    [BidinfluenceLevelPlayBridgeObjC registerInterstitialForPlacementId:placementId
                                                          onLoaded:^{
        BidinfluenceLPNotifyInterstitialLoaded(wDelegate);
    }
                                                         onFailed:^(NSString *error) {
        BidinfluenceLPNotifyLoadFailedNoFill(wDelegate, error);
    }];
    BidinfluenceLevelPlayBridgeSendToUnity("LoadInterstitialAd", placementId.UTF8String);
}

- (BOOL)isAdAvailableWithAdData:(ISAdData *)adData {
    NSString *placementId = BidinfluenceLPPlacementIdFromAdData(adData);
    return placementId != nil && [BidinfluenceLevelPlayBridgeObjC isInterstitialLoadedForPlacementId:placementId];
}

- (void)showAdWithViewController:(UIViewController *)viewController
                         adData:(ISAdData *)adData
                       delegate:(id<ISInterstitialAdDelegate>)delegate {
    (void)viewController;
    NSString *placementId = BidinfluenceLPPlacementIdFromAdData(adData);
    if (!placementId) {
        BidinfluenceLPNotifyShowFailedMissingPlacement(delegate);
        return;
    }
    __weak id<ISInterstitialAdDelegate> wDelegate = delegate;
    [BidinfluenceLevelPlayBridgeObjC registerInterstitialShowForPlacementId:placementId
                                                               onOpened:^{
        BidinfluenceLPNotifyInterstitialOpened(wDelegate);
    }
                                                               onClosed:^{
        BidinfluenceLPNotifyInterstitialClosed(wDelegate);
    }
                                                           onShowFailed:^(NSString *error) {
        BidinfluenceLPNotifyShowFailed(wDelegate, error);
    }
                                                              onClicked:^{
        BidinfluenceLPNotifyInterstitialClicked(wDelegate);
    }];
    BidinfluenceLevelPlayBridgeSendToUnity("ShowImageAd", placementId.UTF8String);
}

@end

#else

@interface ISBidinfluenceCustomInterstitial : NSObject
@end
@implementation ISBidinfluenceCustomInterstitial
@end

#endif
