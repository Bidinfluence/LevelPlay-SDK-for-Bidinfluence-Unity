//
// BidinfluenceLevelPlayBridge.mm
// Unity (C#) ↔ native LevelPlay adapters. C exports match BidinfluenceLevelPlayBridge.cs DllImports.
// Versions: see BidinfluenceLevelPlayAdapterShared.h (1.0.0).
//

#import <Foundation/Foundation.h>
#import "BidinfluenceLevelPlayAdapterShared.h"
#import "BidinfluenceLevelPlayBridge.h"

extern "C" void UnitySendMessage(const char *obj, const char *method, const char *msg);

static dispatch_queue_t mainQueue(void) {
    return dispatch_get_main_queue();
}

typedef void (^BidinfluenceBridgeBannerLoaded)(NSString *adm);
typedef void (^BidinfluenceBridgeBannerFailed)(NSString *error);
typedef void (^BidinfluenceBridgeInterstitialLoaded)(void);
typedef void (^BidinfluenceBridgeInterstitialFailed)(NSString *error);
typedef void (^BidinfluenceBridgeVideoLoaded)(void);
typedef void (^BidinfluenceBridgeVideoFailed)(NSString *error);
typedef void (^BidinfluenceBridgeNativeLoaded)(NSString *json);
typedef void (^BidinfluenceBridgeNativeFailed)(NSString *error);

@interface BidinfluenceBridgeInterstitialCallbacks : NSObject
@property (nonatomic, copy) BidinfluenceBridgeInterstitialLoaded onLoaded;
@property (nonatomic, copy) BidinfluenceBridgeInterstitialFailed onFailed;
@property (nonatomic, copy) dispatch_block_t onOpened;
@property (nonatomic, copy) dispatch_block_t onClosed;
@property (nonatomic, copy) BidinfluenceBridgeInterstitialFailed onShowFailed;
@property (nonatomic, copy) dispatch_block_t onClicked;
@end
@implementation BidinfluenceBridgeInterstitialCallbacks
@end

@interface BidinfluenceBridgeVideoCallbacks : NSObject
@property (nonatomic, copy) BidinfluenceBridgeVideoLoaded onLoaded;
@property (nonatomic, copy) BidinfluenceBridgeVideoFailed onFailed;
@property (nonatomic, copy) dispatch_block_t onOpened;
@property (nonatomic, copy) dispatch_block_t onClosed;
@property (nonatomic, copy) BidinfluenceBridgeVideoFailed onShowFailed;
@property (nonatomic, copy) dispatch_block_t onClicked;
@property (nonatomic, copy) dispatch_block_t onStarted;
@property (nonatomic, copy) dispatch_block_t onEnded;
@property (nonatomic, copy) dispatch_block_t onRewarded;
@end
@implementation BidinfluenceBridgeVideoCallbacks
@end

static NSMutableDictionary<NSString *, NSArray *> *s_bannerCallbacks;
static NSMutableDictionary<NSString *, BidinfluenceBridgeInterstitialCallbacks *> *s_interstitialCallbacks;
static NSMutableDictionary<NSString *, BidinfluenceBridgeVideoCallbacks *> *s_videoCallbacks;
static NSMutableDictionary<NSString *, NSArray *> *s_nativeCallbacks;
static NSMutableSet<NSString *> *s_loadedInterstitialPlacements;
static NSMutableSet<NSString *> *s_loadedVideoPlacements;

static void ensureMaps(void) {
    if (!s_bannerCallbacks) s_bannerCallbacks = [NSMutableDictionary dictionary];
    if (!s_interstitialCallbacks) s_interstitialCallbacks = [NSMutableDictionary dictionary];
    if (!s_videoCallbacks) s_videoCallbacks = [NSMutableDictionary dictionary];
    if (!s_nativeCallbacks) s_nativeCallbacks = [NSMutableDictionary dictionary];
    if (!s_loadedInterstitialPlacements) s_loadedInterstitialPlacements = [NSMutableSet set];
    if (!s_loadedVideoPlacements) s_loadedVideoPlacements = [NSMutableSet set];
}

@implementation BidinfluenceLevelPlayBridgeObjC

+ (void)sendToUnity:(NSString *)method value:(NSString *)value {
    const char *obj = BIDINFLUENCE_LP_UNITY_BRIDGE_GAME_OBJECT;
    const char *m = method.UTF8String ?: "";
    const char *v = (value && value.length) ? value.UTF8String : "";
    UnitySendMessage(obj, m, v);
}

+ (void)registerBannerForPlacementId:(NSString *)placementId onLoaded:(BidinfluenceBridgeBannerLoaded)onLoaded onFailed:(BidinfluenceBridgeBannerFailed)onFailed {
    ensureMaps();
    if (placementId && onLoaded && onFailed)
        s_bannerCallbacks[placementId] = @[ onLoaded, onFailed ];
}

+ (void)registerInterstitialForPlacementId:(NSString *)placementId onLoaded:(BidinfluenceBridgeInterstitialLoaded)onLoaded onFailed:(BidinfluenceBridgeInterstitialFailed)onFailed {
    ensureMaps();
    if (!placementId.length) return;
    BidinfluenceBridgeInterstitialCallbacks *callbacks = s_interstitialCallbacks[placementId] ?: [BidinfluenceBridgeInterstitialCallbacks new];
    callbacks.onLoaded = onLoaded;
    callbacks.onFailed = onFailed;
    s_interstitialCallbacks[placementId] = callbacks;
}

+ (void)registerInterstitialShowForPlacementId:(NSString *)placementId onOpened:(dispatch_block_t)onOpened onClosed:(dispatch_block_t)onClosed onShowFailed:(BidinfluenceBridgeInterstitialFailed)onShowFailed onClicked:(dispatch_block_t)onClicked {
    ensureMaps();
    if (!placementId.length) return;
    BidinfluenceBridgeInterstitialCallbacks *callbacks = s_interstitialCallbacks[placementId] ?: [BidinfluenceBridgeInterstitialCallbacks new];
    callbacks.onOpened = onOpened;
    callbacks.onClosed = onClosed;
    callbacks.onShowFailed = onShowFailed;
    callbacks.onClicked = onClicked;
    s_interstitialCallbacks[placementId] = callbacks;
}

+ (void)registerVideoForPlacementId:(NSString *)placementId onLoaded:(BidinfluenceBridgeVideoLoaded)onLoaded onFailed:(BidinfluenceBridgeVideoFailed)onFailed {
    ensureMaps();
    if (!placementId.length) return;
    BidinfluenceBridgeVideoCallbacks *callbacks = s_videoCallbacks[placementId] ?: [BidinfluenceBridgeVideoCallbacks new];
    callbacks.onLoaded = onLoaded;
    callbacks.onFailed = onFailed;
    s_videoCallbacks[placementId] = callbacks;
}

+ (void)registerVideoShowForPlacementId:(NSString *)placementId onOpened:(dispatch_block_t)onOpened onClosed:(dispatch_block_t)onClosed onShowFailed:(BidinfluenceBridgeVideoFailed)onShowFailed onClicked:(dispatch_block_t)onClicked onStarted:(dispatch_block_t)onStarted onEnded:(dispatch_block_t)onEnded onRewarded:(dispatch_block_t)onRewarded {
    ensureMaps();
    if (!placementId.length) return;
    BidinfluenceBridgeVideoCallbacks *callbacks = s_videoCallbacks[placementId] ?: [BidinfluenceBridgeVideoCallbacks new];
    callbacks.onOpened = onOpened;
    callbacks.onClosed = onClosed;
    callbacks.onShowFailed = onShowFailed;
    callbacks.onClicked = onClicked;
    callbacks.onStarted = onStarted;
    callbacks.onEnded = onEnded;
    callbacks.onRewarded = onRewarded;
    s_videoCallbacks[placementId] = callbacks;
}

+ (void)registerNativeForPlacementId:(NSString *)placementId onLoaded:(BidinfluenceBridgeNativeLoaded)onLoaded onFailed:(BidinfluenceBridgeNativeFailed)onFailed {
    ensureMaps();
    if (placementId && onLoaded && onFailed)
        s_nativeCallbacks[placementId] = @[ onLoaded, onFailed ];
}

+ (BOOL)isInterstitialLoadedForPlacementId:(NSString *)placementId {
    ensureMaps();
    return placementId && [s_loadedInterstitialPlacements containsObject:placementId];
}

+ (void)clearInterstitialLoadedForPlacementId:(NSString *)placementId {
    [s_loadedInterstitialPlacements removeObject:placementId];
}

+ (BOOL)isVideoLoadedForPlacementId:(NSString *)placementId {
    ensureMaps();
    return placementId && [s_loadedVideoPlacements containsObject:placementId];
}

+ (void)clearVideoLoadedForPlacementId:(NSString *)placementId {
    [s_loadedVideoPlacements removeObject:placementId];
}

@end

static void safeNSString(const char *cPlacement, const char *cPayload, void (^block)(NSString *placementId, NSString *payload)) {
    NSString *pid = cPlacement ? [NSString stringWithUTF8String:cPlacement] : @"";
    NSString *payload = cPayload ? [NSString stringWithUTF8String:cPayload] : @"";
    dispatch_async(mainQueue(), ^{
        block(pid, payload);
    });
}

extern "C" {

void BidinfluenceLevelPlayBridgeOnImageAdmLoaded(const char *placementId, const char *adm) {
    safeNSString(placementId, adm, ^(NSString *pid, NSString *admStr) {
        ensureMaps();
        NSArray *arr = s_bannerCallbacks[pid];
        [s_bannerCallbacks removeObjectForKey:pid];
        BidinfluenceBridgeBannerLoaded onLoaded = arr.count >= 1 ? arr[0] : nil;
        if (onLoaded) onLoaded(admStr);
    });
}

void BidinfluenceLevelPlayBridgeOnImageAdLoadFailed(const char *placementId, const char *error) {
    safeNSString(placementId, error, ^(NSString *pid, NSString *err) {
        ensureMaps();
        NSArray *arr = s_bannerCallbacks[pid];
        [s_bannerCallbacks removeObjectForKey:pid];
        BidinfluenceBridgeBannerFailed onFailed = arr.count >= 2 ? arr[1] : nil;
        if (onFailed) onFailed(err ?: @"Unknown error");
    });
}

void BidinfluenceLevelPlayBridgeOnInterstitialAdLoaded(const char *placementId) {
    safeNSString(placementId, NULL, ^(NSString *pid, NSString *_) {
        ensureMaps();
        [s_loadedInterstitialPlacements addObject:pid];
        BidinfluenceBridgeInterstitialCallbacks *callbacks = s_interstitialCallbacks[pid];
        if (callbacks.onLoaded) callbacks.onLoaded();
    });
}

void BidinfluenceLevelPlayBridgeOnInterstitialAdLoadFailed(const char *placementId, const char *error) {
    safeNSString(placementId, error, ^(NSString *pid, NSString *err) {
        ensureMaps();
        BidinfluenceBridgeInterstitialCallbacks *callbacks = s_interstitialCallbacks[pid];
        [s_interstitialCallbacks removeObjectForKey:pid];
        if (callbacks.onFailed) callbacks.onFailed(err ?: @"Unknown error");
    });
}

void BidinfluenceLevelPlayBridgeOnInterstitialOpened(const char *placementId) {
    safeNSString(placementId, NULL, ^(NSString *pid, NSString *_) {
        BidinfluenceBridgeInterstitialCallbacks *callbacks = s_interstitialCallbacks[pid];
        if (callbacks.onOpened) callbacks.onOpened();
    });
}

void BidinfluenceLevelPlayBridgeOnInterstitialClosed(const char *placementId) {
    safeNSString(placementId, NULL, ^(NSString *pid, NSString *_) {
        [BidinfluenceLevelPlayBridgeObjC clearInterstitialLoadedForPlacementId:pid];
        BidinfluenceBridgeInterstitialCallbacks *callbacks = s_interstitialCallbacks[pid];
        if (callbacks.onClosed) callbacks.onClosed();
        [s_interstitialCallbacks removeObjectForKey:pid];
    });
}

void BidinfluenceLevelPlayBridgeOnInterstitialShowFailed(const char *placementId, const char *error) {
    safeNSString(placementId, error, ^(NSString *pid, NSString *err) {
        [BidinfluenceLevelPlayBridgeObjC clearInterstitialLoadedForPlacementId:pid];
        BidinfluenceBridgeInterstitialCallbacks *callbacks = s_interstitialCallbacks[pid];
        if (callbacks.onShowFailed) callbacks.onShowFailed(err ?: @"Unknown error");
        [s_interstitialCallbacks removeObjectForKey:pid];
    });
}

void BidinfluenceLevelPlayBridgeOnInterstitialClicked(const char *placementId) {
    safeNSString(placementId, NULL, ^(NSString *pid, NSString *_) {
        BidinfluenceBridgeInterstitialCallbacks *callbacks = s_interstitialCallbacks[pid];
        if (callbacks.onClicked) callbacks.onClicked();
    });
}

void BidinfluenceLevelPlayBridgeOnVideoAdmLoaded(const char *placementId, const char *adm) {
    (void)adm;
    safeNSString(placementId, NULL, ^(NSString *pid, NSString *_) {
        ensureMaps();
        [s_loadedVideoPlacements addObject:pid];
        BidinfluenceBridgeVideoCallbacks *callbacks = s_videoCallbacks[pid];
        if (callbacks.onLoaded) callbacks.onLoaded();
    });
}

void BidinfluenceLevelPlayBridgeOnVideoAdLoadFailed(const char *placementId, const char *error) {
    safeNSString(placementId, error, ^(NSString *pid, NSString *err) {
        ensureMaps();
        BidinfluenceBridgeVideoCallbacks *callbacks = s_videoCallbacks[pid];
        [s_videoCallbacks removeObjectForKey:pid];
        if (callbacks.onFailed) callbacks.onFailed(err ?: @"Unknown error");
    });
}

void BidinfluenceLevelPlayBridgeOnVideoAdOpened(const char *placementId) {
    safeNSString(placementId, NULL, ^(NSString *pid, NSString *_) {
        BidinfluenceBridgeVideoCallbacks *callbacks = s_videoCallbacks[pid];
        if (callbacks.onOpened) callbacks.onOpened();
    });
}

void BidinfluenceLevelPlayBridgeOnVideoAdClosed(const char *placementId) {
    safeNSString(placementId, NULL, ^(NSString *pid, NSString *_) {
        [BidinfluenceLevelPlayBridgeObjC clearVideoLoadedForPlacementId:pid];
        BidinfluenceBridgeVideoCallbacks *callbacks = s_videoCallbacks[pid];
        if (callbacks.onClosed) callbacks.onClosed();
        [s_videoCallbacks removeObjectForKey:pid];
    });
}

void BidinfluenceLevelPlayBridgeOnVideoAdShowFailed(const char *placementId, const char *error) {
    safeNSString(placementId, error, ^(NSString *pid, NSString *err) {
        [BidinfluenceLevelPlayBridgeObjC clearVideoLoadedForPlacementId:pid];
        BidinfluenceBridgeVideoCallbacks *callbacks = s_videoCallbacks[pid];
        if (callbacks.onShowFailed) callbacks.onShowFailed(err ?: @"Unknown error");
        [s_videoCallbacks removeObjectForKey:pid];
    });
}

void BidinfluenceLevelPlayBridgeOnVideoAdClicked(const char *placementId) {
    safeNSString(placementId, NULL, ^(NSString *pid, NSString *_) {
        BidinfluenceBridgeVideoCallbacks *callbacks = s_videoCallbacks[pid];
        if (callbacks.onClicked) callbacks.onClicked();
    });
}

void BidinfluenceLevelPlayBridgeOnVideoAdStarted(const char *placementId) {
    safeNSString(placementId, NULL, ^(NSString *pid, NSString *_) {
        BidinfluenceBridgeVideoCallbacks *callbacks = s_videoCallbacks[pid];
        if (callbacks.onStarted) callbacks.onStarted();
    });
}

void BidinfluenceLevelPlayBridgeOnVideoAdEnded(const char *placementId) {
    safeNSString(placementId, NULL, ^(NSString *pid, NSString *_) {
        BidinfluenceBridgeVideoCallbacks *callbacks = s_videoCallbacks[pid];
        if (callbacks.onEnded) callbacks.onEnded();
    });
}

void BidinfluenceLevelPlayBridgeOnVideoAdRewarded(const char *placementId) {
    safeNSString(placementId, NULL, ^(NSString *pid, NSString *_) {
        BidinfluenceBridgeVideoCallbacks *callbacks = s_videoCallbacks[pid];
        if (callbacks.onRewarded) callbacks.onRewarded();
    });
}

void BidinfluenceLevelPlayBridgeOnNativeAdLoaded(const char *placementId, const char *json) {
    safeNSString(placementId, json, ^(NSString *pid, NSString *jsonStr) {
        ensureMaps();
        NSArray *arr = s_nativeCallbacks[pid];
        [s_nativeCallbacks removeObjectForKey:pid];
        BidinfluenceBridgeNativeLoaded onLoaded = arr.count >= 1 ? arr[0] : nil;
        if (onLoaded) onLoaded(jsonStr ?: @"{}");
    });
}

void BidinfluenceLevelPlayBridgeOnNativeAdLoadFailed(const char *placementId, const char *error) {
    safeNSString(placementId, error, ^(NSString *pid, NSString *err) {
        ensureMaps();
        NSArray *arr = s_nativeCallbacks[pid];
        [s_nativeCallbacks removeObjectForKey:pid];
        BidinfluenceBridgeNativeFailed onFailed = arr.count >= 2 ? arr[1] : nil;
        if (onFailed) onFailed(err ?: @"Unknown error");
    });
}

} /* extern "C" */

void BidinfluenceLevelPlayBridgeSendToUnity(const char *method, const char *value) {
    NSString *m = method ? [NSString stringWithUTF8String:method] : @"";
    NSString *v = value ? [NSString stringWithUTF8String:value] : @"";
    [BidinfluenceLevelPlayBridgeObjC sendToUnity:m value:v];
}
