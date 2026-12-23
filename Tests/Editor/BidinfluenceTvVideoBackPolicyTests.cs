using BidinfluenceSDK.Mediation;
using NUnit.Framework;

namespace BidinfluenceSDK.LevelPlay.Tests
{
    public sealed class BidinfluenceTvVideoBackPolicyTests
    {
        [Test]
        public void RewardedBackBeforeEndAsksToForfeit()
        {
            Assert.AreEqual(
                BidinfluenceTvVideoBackPolicy.Action.ConfirmRewardForfeit,
                BidinfluenceTvVideoBackPolicy.OnMenu(rewarded: true, canClose: false, canSkip: true));
        }

        [Test]
        public void RewardedBackAfterCompleteCloses()
        {
            Assert.AreEqual(
                BidinfluenceTvVideoBackPolicy.Action.Close,
                BidinfluenceTvVideoBackPolicy.OnMenu(rewarded: true, canClose: true, canSkip: false));
        }

        [Test]
        public void InterstitialBackBeforeSkipIsIgnored()
        {
            Assert.AreEqual(
                BidinfluenceTvVideoBackPolicy.Action.Ignore,
                BidinfluenceTvVideoBackPolicy.OnMenu(rewarded: false, canClose: false, canSkip: false));
        }

        [Test]
        public void InterstitialBackSkipsWhenSkipIsArmed()
        {
            Assert.AreEqual(
                BidinfluenceTvVideoBackPolicy.Action.Skip,
                BidinfluenceTvVideoBackPolicy.OnMenu(rewarded: false, canClose: false, canSkip: true));
        }

        [Test]
        public void ImpressionStaysAfterTheFirstFrame()
        {
            Assert.IsFalse(BidinfluenceTvVideoBackPolicy.ImpressionRemains(presentationStarted: false));
            Assert.IsTrue(BidinfluenceTvVideoBackPolicy.ImpressionRemains(presentationStarted: true));
        }

        [Test]
        public void RewardRequiresNaturalCompletion()
        {
            Assert.IsFalse(BidinfluenceTvVideoBackPolicy.ShouldGrantReward(rewarded: true, completedNaturally: false));
            Assert.IsTrue(BidinfluenceTvVideoBackPolicy.ShouldGrantReward(rewarded: true, completedNaturally: true));
            Assert.IsFalse(BidinfluenceTvVideoBackPolicy.ShouldGrantReward(rewarded: false, completedNaturally: true));
        }

        [Test]
        public void BackgroundBeforeFirstFrameAborts()
        {
            Assert.AreEqual(
                BidinfluenceTvVideoBackPolicy.BackgroundAction.AbortBeforePresentation,
                BidinfluenceTvVideoBackPolicy.OnBackground(presentationStarted: false, completedNaturally: false));
        }

        [Test]
        public void BackgroundAfterStartKeepsImpressionAndWithholdsReward()
        {
            Assert.AreEqual(
                BidinfluenceTvVideoBackPolicy.BackgroundAction.PauseWithoutRevokingImpression,
                BidinfluenceTvVideoBackPolicy.OnBackground(presentationStarted: true, completedNaturally: false));
            Assert.IsTrue(BidinfluenceTvVideoBackPolicy.ImpressionRemains(presentationStarted: true));
            Assert.IsFalse(BidinfluenceTvVideoBackPolicy.ShouldGrantReward(rewarded: true, completedNaturally: false));
        }

        [Test]
        public void SelectIsNotBack()
        {
            Assert.IsFalse(BidinfluenceMenuInput.IsBack(new BidinfluenceMenuInput.Sample(escape: false, cancel: false, select: true)));
            Assert.IsTrue(BidinfluenceMenuInput.IsBack(new BidinfluenceMenuInput.Sample(escape: true, cancel: false, select: false)));
            Assert.IsTrue(BidinfluenceMenuInput.IsBack(new BidinfluenceMenuInput.Sample(escape: false, cancel: true, select: true)));
        }
    }
}
