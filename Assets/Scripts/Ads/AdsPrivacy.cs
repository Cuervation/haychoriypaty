using UnityEngine;

namespace HayChoriYPaty.Ads
{
    public enum AdsConsentStatus { Unknown, Granted, Denied }

    /// <summary>
    /// Privacy choices passed to LevelPlay BEFORE it initializes (consent, "do not sell", COPPA / child-directed).
    /// Until the player (or a consent form added later) says otherwise the game is conservative: no GDPR consent and
    /// "do not sell" on, so networks only get non-personalized requests. The state is kept in PlayerPrefs.
    /// </summary>
    public static class AdsPrivacy
    {
        private const string ConsentKey = "HayChoriYPaty.Ads.Consent";
        private const string DoNotSellKey = "HayChoriYPaty.Ads.DoNotSell";

        public static AdsConsentStatus Consent
        {
            get => (AdsConsentStatus)Mathf.Clamp(PlayerPrefs.GetInt(ConsentKey, 0), 0, 2);
            set { PlayerPrefs.SetInt(ConsentKey, (int)value); PlayerPrefs.Save(); }
        }

        /// <summary>True if the user opted out of the sale/sharing of personal data (CCPA and US state laws). Defaults to opted out.</summary>
        public static bool DoNotSell
        {
            get => PlayerPrefs.GetInt(DoNotSellKey, 1) != 0;
            set { PlayerPrefs.SetInt(DoNotSellKey, value ? 1 : 0); PlayerPrefs.Save(); }
        }

        public static bool ChildDirected => AdsSettings.ChildDirectedApp;

        /// <summary>Account changes do not affect ads: there is no per-player ad choice to forget.</summary>
        internal static void ResetSession() { }

        /// <summary>GDPR consent as LevelPlay receives it: only an explicit grant, and never for child-directed audiences.</summary>
        public static bool GdprConsentToSend => !ChildDirected && Consent == AdsConsentStatus.Granted;

        /// <summary>"Do not sell" as LevelPlay receives it: opted out unless the user explicitly granted consent and chose to allow it.</summary>
        public static bool DoNotSellToSend => ChildDirected || DoNotSell || Consent != AdsConsentStatus.Granted;
    }
}
