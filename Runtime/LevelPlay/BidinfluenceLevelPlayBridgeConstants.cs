namespace BidinfluenceSDK
{
    /// <summary>LevelPlay ↔ Unity bridge metadata (companion package <c>com.bidinfluence.levelplay</c>).</summary>
    public static class BidinfluenceLevelPlayBridgeConstants
    {
        /// <summary>Reported to LevelPlay custom adapter dashboards where applicable.</summary>
        public const string AdapterVersion = "1.0.0";

        /// <summary>
        /// GameObject name for <c>UnitySendMessage</c> from native LevelPlay adapters.
        /// Must match <c>BIDINFLUENCE_LP_UNITY_BRIDGE_GAME_OBJECT</c> in iOS native glue.
        /// </summary>
        public const string UnityBridgeGameObjectName = "BidinfluenceLevelPlayBridge";
    }
}
