using System;
using Unity.Services.LevelPlay;
using UnityEngine;

namespace HayChoriYPaty.Ads
{
    /// <summary>
    /// The real thing: Unity LevelPlay (com.unity.services.levelplay 9.x) with the current LevelPlayRewardedAd API
    /// (not the obsolete IronSource one). Only created on Android; callbacks arrive on the main thread.
    /// </summary>
    public sealed class LevelPlayRewardedProvider : IRewardedAdProvider
    {
        private readonly string appKey, adUnitId;
        private readonly bool testMode;
        private LevelPlayRewardedAd rewardedAd;
        private bool initialized;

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
        }

        public bool IsInitialized => initialized;
        public bool IsAdReady => initialized && rewardedAd != null && SafeIsReady();

        public void Initialize()
        {
            // Privacy and test flags must be set before Init.
            LevelPlayPrivacySettings.SetGDPRConsent(AdsPrivacy.GdprConsentToSend);
            LevelPlayPrivacySettings.SetCCPA(AdsPrivacy.DoNotSellToSend);
            LevelPlayPrivacySettings.SetCOPPA(AdsPrivacy.ChildDirected);
            if (AdsPrivacy.ChildDirected)
            {
                // Google Play Families policy: no Advertising ID and only Families-certified ad SDKs.
                LevelPlay.SetMetaData("is_child_directed", "true");
                LevelPlay.SetMetaData("is_deviceid_optout", "true");
                LevelPlay.SetMetaData("Google_Family_Self_Certified_SDKS", "true");
            }
            if (testMode)
            {
                LevelPlay.SetMetaData("is_test_suite", "enable"); // enables LevelPlay.LaunchTestSuite()
                LevelPlay.SetAdaptersDebug(true);
            }
            LevelPlay.OnInitSuccess -= OnSdkInitSuccess;
            LevelPlay.OnInitFailed -= OnSdkInitFailed;
            LevelPlay.OnInitSuccess += OnSdkInitSuccess;
            LevelPlay.OnInitFailed += OnSdkInitFailed;
            LevelPlay.Init(appKey);
        }

        public void LoadAd()
        {
            if (rewardedAd == null) { AdLoadFailed?.Invoke("rewarded ad not created"); return; }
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
            initialized = true;
            if (rewardedAd == null)
            {
                rewardedAd = new LevelPlayRewardedAd(adUnitId);
                rewardedAd.OnAdLoaded += info => AdLoaded?.Invoke();
                rewardedAd.OnAdLoadFailed += error => AdLoadFailed?.Invoke(Describe(error));
                rewardedAd.OnAdDisplayed += info => AdDisplayed?.Invoke();
                rewardedAd.OnAdDisplayFailed += (info, error) => AdDisplayFailed?.Invoke(Describe(error));
                // OnAdRewarded can arrive after OnAdClosed: the controller keeps the request open for a grace window.
                rewardedAd.OnAdRewarded += (info, reward) => AdRewarded?.Invoke();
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
            if (initialized && testMode) LevelPlay.LaunchTestSuite();
        }
    }
}
