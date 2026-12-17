using System;

namespace HayChoriYPaty.Ads
{
    /// <summary>What the fake ad does, to exercise every branch without a device.</summary>
    public enum SimulatedAdOutcome { Reward, RewardAfterClose, CloseWithoutReward, DisplayFail, NoFill, InitFail }

    /// <summary>
    /// Fake ad for the Unity Editor (and tests). Init and load finish after a short delay; showing it "plays" for
    /// <see cref="WatchSeconds"/> and then rewards. With <see cref="Instant"/> everything is synchronous.
    /// </summary>
    public sealed class SimulatedRewardedProvider : IRewardedAdProvider
    {
        public SimulatedAdOutcome Outcome = SimulatedAdOutcome.Reward;
        public bool Instant;
        public float InitSeconds = .3f, LoadSeconds = .4f, WatchSeconds = .9f;

        private bool initialized, loaded, displayed;
        private float initLeft = -1f, loadLeft = -1f, watchLeft = -1f;

        public event Action InitSucceeded;
        public event Action<string> InitFailed;
        public event Action AdLoaded;
        public event Action<string> AdLoadFailed;
        public event Action AdDisplayed;
        public event Action<string> AdDisplayFailed;
        public event Action AdRewarded;
        public event Action AdClosed;

        public bool IsInitialized => initialized;
        public bool IsAdReady => initialized && loaded && !displayed;

        public void Initialize()
        {
            if (Instant) FinishInit(); else initLeft = InitSeconds;
        }

        public void LoadAd()
        {
            loaded = false;
            if (Instant) FinishLoad(); else loadLeft = LoadSeconds;
        }

        public bool ShowAd()
        {
            if (!IsAdReady) return false;
            loaded = false;
            if (Outcome == SimulatedAdOutcome.DisplayFail) { AdDisplayFailed?.Invoke("simulated display failure"); return true; }
            displayed = true;
            AdDisplayed?.Invoke();
            if (Instant) FinishWatching(); else watchLeft = WatchSeconds;
            return true;
        }

        public void Tick(float deltaSeconds)
        {
            if (initLeft >= 0f && (initLeft -= deltaSeconds) <= 0f) { initLeft = -1f; FinishInit(); }
            if (loadLeft >= 0f && (loadLeft -= deltaSeconds) <= 0f) { loadLeft = -1f; FinishLoad(); }
            if (watchLeft >= 0f && (watchLeft -= deltaSeconds) <= 0f) { watchLeft = -1f; FinishWatching(); }
        }

        private void FinishInit()
        {
            if (Outcome == SimulatedAdOutcome.InitFail) { InitFailed?.Invoke("simulated init failure"); return; }
            initialized = true;
            InitSucceeded?.Invoke();
        }

        private void FinishLoad()
        {
            if (Outcome == SimulatedAdOutcome.NoFill) { AdLoadFailed?.Invoke("simulated no fill"); return; }
            loaded = true;
            AdLoaded?.Invoke();
        }

        private void FinishWatching()
        {
            if (!displayed) return;
            displayed = false;
            bool reward = Outcome == SimulatedAdOutcome.Reward || Outcome == SimulatedAdOutcome.RewardAfterClose;
            if (Outcome == SimulatedAdOutcome.RewardAfterClose) { AdClosed?.Invoke(); AdRewarded?.Invoke(); return; }
            if (reward) AdRewarded?.Invoke();
            AdClosed?.Invoke();
        }
    }
}
