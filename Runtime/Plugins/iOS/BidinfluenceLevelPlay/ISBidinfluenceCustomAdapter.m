//
// ISBidinfluenceCustomAdapter.m
// LevelPlay base adapter — versions from BidinfluenceLevelPlayAdapterShared.h (1.0.0).
//

#import "BidinfluenceLevelPlayBridge.h"
#import "../BidinfluenceLevelPlayAdapterShared.h"

#if BIDINFLUENCE_HAS_IRONSOURCE_LEVELPLAY
#import <IronSource/IronSource.h>

@interface ISBidinfluenceCustomAdapter : ISBaseNetworkAdapter
@end

@implementation ISBidinfluenceCustomAdapter

- (void)initWithAdData:(ISAdData *)adData delegate:(id<ISNetworkInitializationDelegate>)delegate {
    (void)adData;
    if (delegate && [delegate respondsToSelector:@selector(onInitDidSucceed)]) {
        [delegate onInitDidSucceed];
    }
}

- (NSString *)networkSDKVersion {
    return kBidinfluenceLP_NetworkSdkVersion;
}

- (NSString *)adapterVersion {
    return kBidinfluenceLP_AdapterVersion;
}

@end

#else

@interface ISBidinfluenceCustomAdapter : NSObject
@end
@implementation ISBidinfluenceCustomAdapter
@end

#endif
