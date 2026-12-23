namespace BidinfluenceSDK
{
    /// <summary>
    /// Version metadata for <c>com.bidinfluence.levelplay</c>. Keep aligned with <c>package.json</c>,
    /// <see cref="BidinfluenceLevelPlayBridgeConstants.AdapterVersion"/>, and release tooling.
    /// Native Android core AAR filenames must match files under <c>Runtime/Plugins/Android/</c>
    /// and the <see cref="BidinfluenceSDK.Android.BidinfluenceAndroidFeatureSet"/> modes in <c>com.bidinfluence.sdk</c>.
    /// Android SDK 1.0.0 publishes lite-no-video and full-video only; WebView / legacy feature sets reuse full-video.
    /// </summary>
    public static class LevelPlayAdapterPackageInfo
    {
        public const string UpmVersion = "1.0.0";

        /// <summary>Native Bidinfluence Android SDK semver for bundled core AARs (Gradle / Maven pin).</summary>
        public const string NativeAndroidBidinfluenceSdkVersion = "1.0.0";

        public static string NativeAndroidBundledCoreAarLiteFileName =>
            $"bidinfluence-sdk-lite-no-video-{NativeAndroidBidinfluenceSdkVersion}.aar";

        /// <summary>
        /// Android SDK 1.0.0 publishes lite-no-video and full-video only.
        /// WebView / legacy feature sets reuse the full-video AAR.
        /// </summary>
        public static string NativeAndroidBundledCoreAarWebViewVideoFileName =>
            NativeAndroidBundledCoreAarFullFileName;

        public static string NativeAndroidBundledCoreAarLegacyMediaVideoFileName =>
            NativeAndroidBundledCoreAarFullFileName;

        public static string NativeAndroidBundledCoreAarFullFileName =>
            $"bidinfluence-sdk-full-video-{NativeAndroidBidinfluenceSdkVersion}.aar";
    }
}
