using UnityEngine;

namespace HayChoriYPaty.Ads
{
    public enum AdsConsentStatus { Unknown, Granted, Denied, ParentOrGuardianGranted }
    public enum AdsAudienceStatus { Unknown, VerifiedMinor, VerifiedAdult, Restricted }

    /// <summary>
    /// Session-only decisions for a mixed audience. Age and the corresponding form of consent are independent.
    /// Neither may be inferred from login, legacy preferences or tapping a reward button.
    /// </summary>
    public static class AdsPrivacy
    {
        internal static AdsAudienceStatus Audience { get; private set; }
        internal static AdsConsentStatus Consent { get; private set; }
        internal static int SessionRevision { get; private set; }

        // Main-thread integration point for a reviewed age/consent flow. No current UI grants eligibility.
        internal static void ApplyVerifiedSession(AdsAudienceStatus audience, AdsConsentStatus consent)
        {
            SetSession(audience, consent);
            AdsManager.RefreshVerifiedSession();
        }

        private static void SetSession(AdsAudienceStatus audience, AdsConsentStatus consent)
        {
            Audience = audience;
            Consent = consent;
            SessionRevision = unchecked(SessionRevision + 1);
        }

        internal static void ResetSession() =>
            ApplyVerifiedSession(AdsAudienceStatus.Unknown, AdsConsentStatus.Unknown);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetOnStartup() =>
            SetSession(AdsAudienceStatus.Unknown, AdsConsentStatus.Unknown);
    }
}
