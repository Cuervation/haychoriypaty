using System;
using HayChoriYPaty.Ads;
using UnityEngine;

namespace HayChoriYPaty
{
    /// <summary>
    /// Both MULTIPLICAR buttons (the Chulengo and the Tower Defense tickets) first show a rewarded ad (LevelPlay). The
    /// existing multiplier is applied only when the SDK reports the reward; otherwise the base amount stays as it is
    /// and the player can still collect it. A short message explains why when no ad could be played.
    /// </summary>
    public sealed partial class StreetView
    {
        private string adsMessage;
        private float adsMessageUntil;

        /// <summary>True while an ad request is in progress: MULTIPLICAR is greyed out so it cannot be pressed twice.</summary>
        private bool AdsBusy => AdsManager.Instance != null && AdsManager.Instance.IsBusy;

        /// <summary>
        /// Starts the rewarded ad; <paramref name="onRewarded"/> runs once, on the reward event only (possibly after the ad closed).
        /// Returns whether the ad was started.
        /// </summary>
        private bool StartRewardedMultiplyAd(Action onRewarded)
        {
            AdsManager ads = AdsManager.GetOrCreate();
            if (ads == null) { ShowAdsMessage(AdsManager.MessageFor(RewardedAdOutcome.NotAvailable)); return false; }
            return ads.TryShowRewarded(onRewarded, outcome => ShowAdsMessage(AdsManager.MessageFor(outcome)));
        }

        private Action ChulengoMultiplyRewardAt(float needlePosition) => () =>
        {
            // The reward can arrive after the ad closed (or never): re-check that the choice is still pending, once.
            if (game == null || !game.HasPendingChulengo || game.ChulengoChoiceLocked) return;
            if (game.TrySelectVictoryRewardMultiplierAtPosition(needlePosition)) StartChulengoCoinBurst(game.ChulengoSelectedPosition);
        };

        private void ShowAdsMessage(string message)
        {
            adsMessage = message;
            adsMessageUntil = string.IsNullOrEmpty(message) ? 0f : Time.unscaledTime + 4f;
        }

        /// <summary>Small banner with the reason an ad did not play, over the bottom of the result screens.</summary>
        private void DrawAdsMessage()
        {
            if (string.IsNullOrEmpty(adsMessage) || Time.unscaledTime >= adsMessageUntil) return;
            float alpha = Mathf.Clamp01((adsMessageUntil - Time.unscaledTime) / .4f);
            Rect bounds = new Rect(20f, logicalCanvasHeight * .5f - 28f, W - 40f, 56f);
            FillRect(bounds, new Color(.05f, .03f, .1f, .86f * alpha));
            VictoryText(bounds, adsMessage, 22, new Color(1f, .89f, .48f, alpha), TextAnchor.MiddleCenter, new Color(0f, 0f, 0f, alpha));
        }
    }
}
