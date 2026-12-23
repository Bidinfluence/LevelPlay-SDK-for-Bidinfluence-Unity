//
// ISBidinfluenceCustomBanner.m
// Banner: Unity loads ADM → WKWebView → LevelPlay delegate.
//

#import "BidinfluenceLevelPlayBridge.h"
#import "BidinfluenceLevelPlayISAdapterHelpers.h"
#import <UIKit/UIKit.h>
#import <WebKit/WebKit.h>

#if BIDINFLUENCE_HAS_IRONSOURCE_LEVELPLAY
#import <IronSource/IronSource.h>

@interface ISBidinfluenceCustomBanner : ISBaseBanner
@end

@implementation ISBidinfluenceCustomBanner

- (void)loadAdWithAdData:(ISAdData *)adData
          viewController:(UIViewController *)viewController
                    size:(ISBannerSize *)size
                delegate:(id<ISBannerAdDelegate>)delegate {
    (void)viewController;
    (void)size;
    NSString *placementId = BidinfluenceLPPlacementIdFromAdData(adData);
    if (!placementId) {
        BidinfluenceLPNotifyLoadFailedMissingPlacement(delegate);
        return;
    }
    __weak id<ISBannerAdDelegate> wDelegate = delegate;
    [BidinfluenceLevelPlayBridgeObjC registerBannerForPlacementId:placementId
                                                     onLoaded:^(NSString *adm) {
        BidinfluenceLPRunOnMain(^{
            WKWebView *webView = [[WKWebView alloc] initWithFrame:CGRectZero configuration:[WKWebViewConfiguration new]];
            NSString *html = [NSString stringWithFormat:@"<!DOCTYPE html><html><head><meta charset='UTF-8'><meta name='viewport' content='width=device-width,initial-scale=1'></head><body style='margin:0;padding:0'>%@</body></html>", adm ?: @""];
            [webView loadHTMLString:html baseURL:nil];
            if ([wDelegate respondsToSelector:@selector(adDidLoadWithView:)]) {
                [wDelegate adDidLoadWithView:webView];
            }
            if ([wDelegate respondsToSelector:@selector(adDidOpen)]) {
                [wDelegate adDidOpen];
            }
        });
    }
                                                    onFailed:^(NSString *error) {
        BidinfluenceLPNotifyLoadFailedNoFill(wDelegate, error);
    }];
    BidinfluenceLevelPlayBridgeSendToUnity("GetImageAdView", placementId.UTF8String);
}

- (void)destroyAdWithAdData:(ISAdData *)adData {
    (void)adData;
}

@end

#else

@interface ISBidinfluenceCustomBanner : NSObject
@end
@implementation ISBidinfluenceCustomBanner
@end

#endif
