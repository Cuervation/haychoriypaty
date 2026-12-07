using System;

namespace HayChoriYPaty.Ads
{
    /// <summary>The platform ad SDK seen by the controller: LevelPlay on Android, a fake one in the Editor and in tests.</summary>
    public interface IRewardedAdProvider
    {
        bool IsInitialized { get; }
        /// <summary>True when an ad is loaded and can be shown right now.</summary>
        bool IsAdReady { get; }
        void Initialize();
        void LoadAd();
        /// <summary>Starts showing the loaded ad; false if it could not even be started.</summary>
        bool ShowAd();
        /// <summary>Advances fake providers; real ones do nothing.</summary>
        void Tick(float deltaSeconds);

        event Action InitSucceeded;
        event Action<string> InitFailed;
        event Action AdLoaded;
        event Action<string> AdLoadFailed;
        event Action AdDisplayed;
        event Action<string> AdDisplayFailed;
        /// <summary>The user earned the reward. It may arrive after <see cref="AdClosed"/>.</summary>
        event Action AdRewarded;
        event Action AdClosed;
    }

    public enum RewardedAdOutcome
    {
        /// <summary>OnAdRewarded was received: the multiplier may be applied (already done through onRewarded).</summary>
        Rewarded,
        /// <summary>The ad was closed and no reward arrived within the grace window.</summary>
        ClosedWithoutReward,
        /// <summary>The ad was started but could not be displayed.</summary>
        DisplayFailed,
        /// <summary>Not initialized, offline, nothing loaded or the SDK refused to start it.</summary>
        NotAvailable,
        /// <summary>Another request is still in progress; this one was ignored.</summary>
        Busy
    }

    /// <summary>
    /// Platform-independent rewarded ad flow. One request at a time; the reward callback runs at most once per
    /// request and only when the SDK reports the reward, even if that happens after the ad was closed.
    /// Initialization and loading retry with backoff; nothing here ever blocks the game.
    /// </summary>
    public sealed class AdsController
    {
        public enum InitStatus { NotStarted, Initializing, Initialized, Failed }
        public enum LoadStatus { None, Loading, Loaded, Failed }

        private sealed class Request
        {
            public Action OnRewarded;
            public Action<RewardedAdOutcome> OnCompleted;
            public bool Displayed, Rewarded, Closed;
            public float GraceLeft = -1f;
            public float StartTimeoutLeft = AdsSettings.ShowStartTimeoutSeconds;
        }

        private readonly IRewardedAdProvider provider;
        private readonly Func<bool> isOnline;
        private Request request;
        private float initRetryIn = -1f, loadRetryIn = -1f;
        private int initFailures, loadFailures;

        public InitStatus Init { get; private set; }
        public LoadStatus Load { get; private set; }
        public string LastError { get; private set; }
        public int RequestsStarted { get; private set; }
        public int RewardsGranted { get; private set; }
        public bool IsBusy => request != null;
        /// <summary>True while the ad is on screen, so the game can mute itself.</summary>
        public bool AdIsShowing => request != null && request.Displayed && !request.Closed;
        public bool IsRewardedAdReady => request == null && Init == InitStatus.Initialized && provider.IsAdReady;

        public event Action<string> Log;
        public event Action<bool> VisibilityChanged;

        public AdsController(IRewardedAdProvider provider, Func<bool> isOnline)
        {
            this.provider = provider ?? throw new ArgumentNullException(nameof(provider));
            this.isOnline = isOnline ?? (() => true);
            provider.InitSucceeded += OnInitSucceeded;
            provider.InitFailed += OnInitFailed;
            provider.AdLoaded += OnAdLoaded;
            provider.AdLoadFailed += OnAdLoadFailed;
            provider.AdDisplayed += OnAdDisplayed;
            provider.AdDisplayFailed += OnAdDisplayFailed;
            provider.AdRewarded += OnAdRewarded;
            provider.AdClosed += OnAdClosed;
        }

        public void Dispose()
        {
            provider.InitSucceeded -= OnInitSucceeded;
            provider.InitFailed -= OnInitFailed;
            provider.AdLoaded -= OnAdLoaded;
            provider.AdLoadFailed -= OnAdLoadFailed;
            provider.AdDisplayed -= OnAdDisplayed;
            provider.AdDisplayFailed -= OnAdDisplayFailed;
            provider.AdRewarded -= OnAdRewarded;
            provider.AdClosed -= OnAdClosed;
        }

        // ------------------------------------------------------------------ lifecycle
        /// <summary>Starts initialization (idempotent). Offline starts are deferred and retried.</summary>
        public void Begin()
        {
            if (Init == InitStatus.Initializing || Init == InitStatus.Initialized) return;
            if (!isOnline())
            {
                Init = InitStatus.Failed;
                LastError = "offline";
                ScheduleInitRetry();
                return;
            }
            Init = InitStatus.Initializing;
            initRetryIn = -1f;
            Write("Initializing LevelPlay");
            provider.Initialize();
        }

        public void Tick(float deltaSeconds)
        {
            provider.Tick(deltaSeconds);
            if (deltaSeconds <= 0f) return;
            if (Init == InitStatus.Failed && initRetryIn >= 0f && (initRetryIn -= deltaSeconds) <= 0f) { initRetryIn = -1f; Begin(); }
            if (Init == InitStatus.Initialized && request == null && Load == LoadStatus.Failed && loadRetryIn >= 0f &&
                (loadRetryIn -= deltaSeconds) <= 0f) { loadRetryIn = -1f; StartLoad(); }
            if (request == null) return;
            if (!request.Displayed && (request.StartTimeoutLeft -= deltaSeconds) <= 0f) { Write("Show timed out"); Finish(RewardedAdOutcome.NotAvailable); return; }
            if (request.GraceLeft >= 0f && (request.GraceLeft -= deltaSeconds) <= 0f) Finish(RewardedAdOutcome.ClosedWithoutReward);
        }

        /// <summary>The player came back online or resumed the app: do not wait for the backoff.</summary>
        public void Nudge()
        {
            if (Init == InitStatus.Failed) { initRetryIn = -1f; Begin(); }
            else if (Init == InitStatus.Initialized && request == null && Load == LoadStatus.Failed) { loadRetryIn = -1f; StartLoad(); }
        }

        // ------------------------------------------------------------------ show
        /// <summary>
        /// Shows the rewarded ad. <paramref name="onRewarded"/> runs at most once, only when the reward is received.
        /// <paramref name="onCompleted"/> runs exactly once with the final outcome (possibly synchronously when the ad cannot start).
        /// Returns true when the ad was started.
        /// </summary>
        public bool TryShowRewarded(Action onRewarded, Action<RewardedAdOutcome> onCompleted)
        {
            if (request != null) { Safe(() => onCompleted?.Invoke(RewardedAdOutcome.Busy)); return false; }
            if (Init != InitStatus.Initialized || !isOnline() || !provider.IsAdReady)
            {
                Nudge();
                if (Init == InitStatus.Initialized && Load != LoadStatus.Loading && Load != LoadStatus.Loaded) StartLoad();
                Safe(() => onCompleted?.Invoke(RewardedAdOutcome.NotAvailable));
                return false;
            }
            RequestsStarted++;
            var current = new Request { OnRewarded = onRewarded, OnCompleted = onCompleted };
            request = current;
            Load = LoadStatus.None; // the loaded ad is consumed by this show
            if (!provider.ShowAd())
            {
                if (request == current) Finish(RewardedAdOutcome.NotAvailable);
                return false;
            }
            return request == current || current.Rewarded;
        }

        // ------------------------------------------------------------------ provider events
        private void OnInitSucceeded()
        {
            Init = InitStatus.Initialized;
            initFailures = 0;
            LastError = null;
            Write("LevelPlay initialized");
            if (request == null) StartLoad();
        }

        private void OnInitFailed(string error)
        {
            Init = InitStatus.Failed;
            LastError = error;
            Write("Init failed: " + error);
            ScheduleInitRetry();
        }

        private void OnAdLoaded()
        {
            Load = LoadStatus.Loaded;
            loadFailures = 0;
            Write("Rewarded ad loaded");
        }

        private void OnAdLoadFailed(string error)
        {
            Load = LoadStatus.Failed;
            LastError = error;
            Write("Load failed: " + error);
            float[] steps = AdsSettings.LoadRetrySeconds;
            loadRetryIn = steps[Math.Min(loadFailures, steps.Length - 1)];
            loadFailures++;
        }

        private void OnAdDisplayed()
        {
            if (request == null) { Write("Ad displayed with no active request"); return; }
            Write("Ad displayed");
            request.Displayed = true;
            VisibilityChanged?.Invoke(true);
        }

        private void OnAdDisplayFailed(string error)
        {
            if (request == null) return;
            LastError = error;
            Write("Display failed: " + error);
            Finish(RewardedAdOutcome.DisplayFailed);
        }

        private void OnAdRewarded()
        {
            if (request == null) { Write("Reward ignored: no active request (late or duplicated)"); return; }
            if (request.Rewarded) { Write("Duplicated reward ignored"); return; }
            request.Rewarded = true;
            RewardsGranted++;
            Write("Reward received" + (request.Closed ? " after the ad closed" : ""));
            Action grant = request.OnRewarded;
            request.OnRewarded = null;
            Safe(() => grant?.Invoke());
            // A reward that arrives after the close completes the request right away.
            if (request != null && request.Closed) Finish(RewardedAdOutcome.Rewarded);
        }

        private void OnAdClosed()
        {
            if (request == null) { Write("Ad closed with no active request"); return; }
            Write("Ad closed (reward " + (request.Rewarded ? "already received" : "pending") + ")");
            request.Closed = true;
            if (request.Displayed) VisibilityChanged?.Invoke(false);
            if (request.Rewarded) Finish(RewardedAdOutcome.Rewarded);
            else request.GraceLeft = AdsSettings.RewardGraceSeconds; // OnAdRewarded can still come after OnAdClosed
        }

        // ------------------------------------------------------------------ helpers
        private void Finish(RewardedAdOutcome outcome)
        {
            Request finished = request;
            if (finished == null) return;
            request = null;
            if (finished.Displayed && !finished.Closed) VisibilityChanged?.Invoke(false);
            Write("Request finished: " + outcome);
            // Preload the next ad right away.
            if (Init == InitStatus.Initialized) StartLoad();
            Safe(() => finished.OnCompleted?.Invoke(outcome));
        }

        private void StartLoad()
        {
            if (Load == LoadStatus.Loading) return;
            Load = LoadStatus.Loading;
            loadRetryIn = -1f;
            provider.LoadAd();
        }

        private void ScheduleInitRetry()
        {
            float[] steps = AdsSettings.InitRetrySeconds;
            initRetryIn = steps[Math.Min(initFailures, steps.Length - 1)];
            initFailures++;
        }

        private void Write(string message) => Log?.Invoke(message);

        private void Safe(Action action)
        {
            try { action(); }
            catch (Exception exception) { Write("Callback threw: " + exception); }
        }
    }
}
