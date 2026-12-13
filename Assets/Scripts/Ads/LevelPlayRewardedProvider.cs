using System;
using Unity.Services.LevelPlay;
using UnityEngine;

namespace HayChoriYPaty.Ads
{
    /// <summary>
    /// The real thing: Unity LevelPlay (com.unity.services.levelplay 9.x) with the current LevelPlayRewardedAd API
    /// (not the obsolete IronSource one). Only created on Android; callbacks arrive on the main thread.
    /// </summary>
    public sealed class LevelPlayRewardedProvider : IRewardedAdProvider, IDisposable
    {
        private readonly string appKey, adUnitId;
        private readonly bool testMode;
        private readonly int sessionRevision;
        private LevelPlayRewardedAd rewardedAd;
        private bool initialized, subscribed;

        public event Action InitSucceeded;
        public event Action<string> InitFailed;
        public event Action AdLoaded;
        public event Action<string> AdLoadFailed;
        public event Action AdDisplayed;
        public event Action<string> AdDisplayFailed;
        public event Action AdRewarded;
        public event Action AdClosed;

        public LevelPlayRewardedProvider(string appKey, string adUnitId, bool testMode)
        {
            this.appKey = appKey;
            this.adUnitId = adUnitId;
            this.testMode = testMode;
            sessionRevision = AdsPrivacy.SessionRevision;
        }

        public bool IsInitialized => Eligible && initialized;
        public bool IsAdReady => Eligible && initialized && rewardedAd != null && SafeIsReady();
        private bool Eligible => sessionRevision == AdsPrivacy.SessionRevision && AdsSettings.ResolveMode() == AdsMode.LevelPlay;

        public void Initialize()
        {
            if (!Eligible) { InitFailed?.Invoke("rewarded ads not permitted"); return; }
            // The same restrictive configuration is used for all eligible ages. Dashboard and network
            // certification still have to be verified separately; these switches do not approve a network.
            LevelPlay.SetMetaData("is_deviceid_optout", "true");
            LevelPlay.SetMetaData("is_child_directed", "true");
            LevelPlay.SetMetaData("Google_Family_Self_Certified_SDKS", "true");
            // Set the per-network nonbehavioral signal before initialization as well.
            LevelPlay.SetMetaData("UnityAds_coppa", "true");
            LevelPlayPrivacySettings.SetCOPPA(true);
            LevelPlayPrivacySettings.SetGDPRConsent(AdsPrivacy.Consent == AdsConsentStatus.Granted);
            LevelPlayPrivacySettings.SetCCPA(true);
            if (testMode)
            {
                LevelPlay.SetMetaData("is_test_suite", "enable"); // enables LevelPlay.LaunchTestSuite()
                LevelPlay.SetAdaptersDebug(true);
            }
            LevelPlay.OnInitSuccess -= OnSdkInitSuccess;
            LevelPlay.OnInitFailed -= OnSdkInitFailed;
            LevelPlay.OnInitSuccess += OnSdkInitSuccess;
            LevelPlay.OnInitFailed += OnSdkInitFailed;
            subscribed = true;
            LevelPlay.Init(appKey);
        }

        public void LoadAd()
        {
            if (!Eligible || rewardedAd == null) { AdLoadFailed?.Invoke("rewarded ad not available"); return; }
            rewardedAd.LoadAd();
        }

        public bool ShowAd()
        {
            if (!IsAdReady) return false;
            rewardedAd.ShowAd();
            return true;
        }

        public void Tick(float deltaSeconds) { }

        private bool SafeIsReady()
        {
            try { return rewardedAd.IsAdReady(); }
            catch (Exception exception) { Debug.LogWarning("[Ads] IsAdReady threw: " + exception.Message); return false; }
        }

        private void OnSdkInitSuccess(LevelPlayConfiguration configuration)
        {
            if (!Eligible) { InitFailed?.Invoke("rewarded ads no longer permitted"); return; }
            initialized = true;
            if (rewardedAd == null)
            {
                rewardedAd = new LevelPlayRewardedAd(adUnitId);
                rewardedAd.OnAdLoaded += info => AdLoaded?.Invoke();
                rewardedAd.OnAdLoadFailed += error => AdLoadFailed?.Invoke(Describe(error));
                rewardedAd.OnAdDisplayed += info => AdDisplayed?.Invoke();
                rewardedAd.OnAdDisplayFailed += (info, error) => AdDisplayFailed?.Invoke(Describe(error));
                // OnAdRewarded can arrive after OnAdClosed: the controller keeps the request open for a grace window.
                rewardedAd.OnAdRewarded += (info, reward) => { if (Eligible) AdRewarded?.Invoke(); };
                rewardedAd.OnAdClosed += info => AdClosed?.Invoke();
            }
#if HCYP_LEVELPLAY_TEST_SUITE
            if (testMode) LevelPlay.LaunchTestSuite();
#endif
            InitSucceeded?.Invoke();
        }

        private void OnSdkInitFailed(LevelPlayInitError error) =>
            InitFailed?.Invoke(error == null ? "unknown" : error.ErrorCode + ": " + error.ErrorMessage);

        private static string Describe(LevelPlayAdError error) =>
            error == null ? "unknown" : error.ErrorCode + ": " + error.ErrorMessage;

        /// <summary>Opens the LevelPlay Integration Test Suite (development builds only, after a successful init).</summary>
        public void LaunchTestSuite()
        {
            if (Eligible && initialized && testMode) LevelPlay.LaunchTestSuite();
        }

        public void Dispose()
        {
            initialized = false;
            if (subscribed)
            {
                LevelPlay.OnInitSuccess -= OnSdkInitSuccess;
                LevelPlay.OnInitFailed -= OnSdkInitFailed;
                subscribed = false;
            }
            rewardedAd?.Dispose();
            rewardedAd = null;
        }
    }
}
