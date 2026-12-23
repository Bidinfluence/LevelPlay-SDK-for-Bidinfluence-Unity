namespace BidinfluenceSDK.Mediation
{
    /// <summary>
    /// Back / Menu and early-exit rules for direct Unity video.
    /// Matches Android <c>FullscreenBackPolicy</c> for the remote; impression vs reward stay separate.
    /// </summary>
    public static class BidinfluenceTvVideoBackPolicy
    {
        public enum Action
        {
            Ignore,
            Skip,
            Close,
            ConfirmRewardForfeit
        }

        public enum BackgroundAction
        {
            None,
            /// <summary>No frame has been presented. End the session. Impression stays 0.</summary>
            AbortBeforePresentation,
            /// <summary>Playback already started. Keep the impression. Do not grant a reward yet.</summary>
            PauseWithoutRevokingImpression
        }

        public static Action OnMenu(bool rewarded, bool canClose, bool canSkip)
        {
            if (canClose)
                return Action.Close;
            if (rewarded)
                return Action.ConfirmRewardForfeit;
            if (canSkip)
                return Action.Skip;
            return Action.Ignore;
        }

        public static bool ImpressionRemains(bool presentationStarted) => presentationStarted;

        public static bool ShouldGrantReward(bool rewarded, bool completedNaturally) =>
            rewarded && completedNaturally;

        public static BackgroundAction OnBackground(bool presentationStarted, bool completedNaturally)
        {
            if (completedNaturally)
                return BackgroundAction.None;
            if (!presentationStarted)
                return BackgroundAction.AbortBeforePresentation;
            return BackgroundAction.PauseWithoutRevokingImpression;
        }
    }
}
