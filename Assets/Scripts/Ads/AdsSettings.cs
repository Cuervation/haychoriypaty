namespace HayChoriYPaty.Ads
{
    /// <summary>How the rewarded ad is served. Chosen once per run by <see cref="AdsSettings.ResolveMode"/>.</summary>
    public enum AdsMode
    {
        /// <summary>No ads at all (unsupported platform in a release build): MULTIPLICAR is simply unavailable.</summary>
        Disabled,
        /// <summary>Unity Editor and development builds on other platforms: a fake ad that rewards after a short delay.</summary>
        Simulated,
        /// <summary>Android development build: the real LevelPlay SDK with the Integration Test Suite and verbose adapter logs.</summary>
        AndroidTest,
        /// <summary>Android release build: the real LevelPlay SDK.</summary>
        Production
    }

    /// <summary>
    /// Fixed configuration of the LevelPlay (Unity Ads Mediation) integration for Hay Chori y Paty.
    /// The App Key and Ad Unit ID are identifiers, not secrets, so they live in code.
    /// </summary>
    public static class AdsSettings
    {
        public const string AndroidAppKey = "2a4dfa165";
        public const string RewardedAdUnitId = "wlx7gqwwfpko8qox";
        /// <summary>Name of the ad unit in the LevelPlay dashboard (informational).</summary>
        public const string RewardedAdUnitName = "MultiplicarMonedas";
        /// <summary>Reward configured in the dashboard (informational: the game never reads it, the multiplier is the existing one).</summary>
        public const string RewardItemName = "Multiplicador";
        public const int RewardAmount = 1;

        /// <summary>
        /// True if the whole app (or this build) is directed at children under 13: LevelPlay then applies COPPA to every
        /// network and the Android Advertising ID is not read. PENDING LEGAL DECISION: it is false until the
        /// publisher confirms the audience (see docs/design/LEVELPLAY_ADS.md).
        /// </summary>
        public const bool ChildDirectedApp = false;

        /// <summary>
        /// Meta Audience Network is mediated by LevelPlay once its adapter is installed from Ads Mediation > Network Manager
        /// and its App ID / Placement ID are set in the LevelPlay dashboard. Nothing in the game code is needed; this flag
        /// only documents and logs the intent, and stays false until the network is activated externally.
        /// </summary>
        public const bool MetaAudienceNetworkEnabled = false;

        // ---- Timings (seconds of unscaled game time) ----
        /// <summary>How long after OnAdClosed a late OnAdRewarded is still honoured.</summary>
        public const float RewardGraceSeconds = 5f;
        /// <summary>The ad must report it was displayed within this time of ShowAd, or the request fails.</summary>
        public const float ShowStartTimeoutSeconds = 12f;
        public static readonly float[] InitRetrySeconds = { 5f, 15f, 30f, 60f, 120f };
        public static readonly float[] LoadRetrySeconds = { 5f, 10f, 20f, 40f, 60f };

        public static AdsMode ResolveMode()
        {
#if UNITY_EDITOR
            return AdsMode.Simulated;
#elif UNITY_ANDROID
            return UnityEngine.Debug.isDebugBuild ? AdsMode.AndroidTest : AdsMode.Production;
#else
            return UnityEngine.Debug.isDebugBuild ? AdsMode.Simulated : AdsMode.Disabled;
#endif
        }
    }
}
