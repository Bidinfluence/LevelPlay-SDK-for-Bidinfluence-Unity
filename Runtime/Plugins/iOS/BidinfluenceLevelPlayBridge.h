//
// BidinfluenceLevelPlayBridge.h
// Unity C# ↔ native LevelPlay adapters. GameObject name: see BIDINFLUENCE_LP_UNITY_BRIDGE_GAME_OBJECT
// in BidinfluenceLevelPlayAdapterShared.h. Adapter / network version: 1.0.0 (same header).
//

#import <Foundation/Foundation.h>

#ifdef __cplusplus
extern "C" {
#endif

void BidinfluenceLevelPlayBridgeSendToUnity(const char *method, const char *value);

#ifdef __cplusplus
}
#endif

// Obj-C: register callbacks before sending to Unity (placementId -> blocks).
@interface BidinfluenceLevelPlayBridgeObjC : NSObject
+ (void)sendToUnity:(NSString *)method value:(NSString *)value;
+ (void)registerBannerForPlacementId:(NSString *)placementId
                           onLoaded:(void (^)(NSString *adm))onLoaded
                           onFailed:(void (^)(NSString *error))onFailed;
+ (void)registerInterstitialForPlacementId:(NSString *)placementId
                                onLoaded:(void (^)(void))onLoaded
                                onFailed:(void (^)(NSString *error))onFailed;
+ (void)registerInterstitialShowForPlacementId:(NSString *)placementId
                                      onOpened:(void (^)(void))onOpened
                                      onClosed:(void (^)(void))onClosed
                                  onShowFailed:(void (^)(NSString *error))onShowFailed
                                     onClicked:(void (^)(void))onClicked;
+ (void)registerVideoForPlacementId:(NSString *)placementId
                          onLoaded:(void (^)(void))onLoaded
                          onFailed:(void (^)(NSString *error))onFailed;
+ (void)registerVideoShowForPlacementId:(NSString *)placementId
                               onOpened:(void (^)(void))onOpened
                               onClosed:(void (^)(void))onClosed
                           onShowFailed:(void (^)(NSString *error))onShowFailed
                              onClicked:(void (^)(void))onClicked
                               onStarted:(void (^)(void))onStarted
                                 onEnded:(void (^)(void))onEnded
                              onRewarded:(void (^)(void))onRewarded;
+ (void)registerNativeForPlacementId:(NSString *)placementId
                           onLoaded:(void (^)(NSString *json))onLoaded
                           onFailed:(void (^)(NSString *error))onFailed;
+ (BOOL)isInterstitialLoadedForPlacementId:(NSString *)placementId;
+ (void)clearInterstitialLoadedForPlacementId:(NSString *)placementId;
+ (BOOL)isVideoLoadedForPlacementId:(NSString *)placementId;
+ (void)clearVideoLoadedForPlacementId:(NSString *)placementId;
@end
