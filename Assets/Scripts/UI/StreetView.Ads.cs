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
        private Texture2D videoCameraIcon;

        /// <summary>Dark video-camera icon at the left of MULTIPLICAR: it tells the player an ad plays first.</summary>
        private Texture2D VideoCameraIcon => videoCameraIcon != null ? videoCameraIcon : (videoCameraIcon = CreateVideoCameraIcon());

        private static Texture2D CreateVideoCameraIcon()
        {
            const int size = 64, samples = 4;
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                name = "Video camera icon", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear
            };
            Color ink = new Color(.17f, .09f, 0f);
            var pixels = new Color[size * size];
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                int covered = 0;
                for (int sy = 0; sy < samples; sy++)
                for (int sx = 0; sx < samples; sx++)
                    if (InsideVideoCamera(x + (sx + .5f) / samples, y + (sy + .5f) / samples)) covered++;
                pixels[y * size + x] = new Color(ink.r, ink.g, ink.b, covered / (float)(samples * samples));
            }
            texture.SetPixels(pixels);
            texture.Apply(false, true);
            return texture;
        }

        private static bool InsideVideoCamera(float x, float y)
        {
            // Lens: a hole in the body.
            float lx = x - 22f, ly = y - 32f;
            if (lx * lx + ly * ly <= 6.4f * 6.4f) return false;
            // Body: rounded rectangle x 3..41, y 17..47, radius 7.
            float qx = Mathf.Abs(x - 22f) - (19f - 7f), qy = Mathf.Abs(y - 32f) - (15f - 7f);
            float outside = Mathf.Sqrt(Mathf.Max(qx, 0f) * Mathf.Max(qx, 0f) + Mathf.Max(qy, 0f) * Mathf.Max(qy, 0f));
            if (outside + Mathf.Min(Mathf.Max(qx, qy), 0f) <= 7f) return true;
            // Viewfinder cone: trapezoid x 45..62 opening to the right.
            if (x < 45f || x > 62f) return false;
            float half = 4f + (x - 45f) / 17f * 9f;
            return Mathf.Abs(y - 32f) <= half;
        }

        /// <summary>True while an ad request is in progress: MULTIPLICAR is greyed out so it cannot be pressed twice.</summary>
        private bool AdsBusy => AdsManager.Instance != null && AdsManager.Instance.IsBusy;

        private bool CanRequestRewardedAd()
        {
            if (AdsSettings.ResolveMode() != AdsMode.Disabled) return true;
            ShowAdsMessage("ANUNCIO NO DISPONIBLE");
            return false;
        }

        /// <summary>
        /// Starts the rewarded ad; <paramref name="onRewarded"/> runs once, on the reward event only (possibly after the ad closed).
        /// Returns whether the ad was started.
        /// </summary>
        private bool StartRewardedMultiplyAd(Action onRewarded)
        {
            if (!CanRequestRewardedAd()) return false;
            AdsManager ads = AdsManager.GetOrCreate();
            if (ads == null) { ShowAdsMessage(AdsManager.MessageFor(RewardedAdOutcome.NotAvailable)); return false; }
            return ads.TryShowRewarded(onRewarded, outcome => ShowAdsMessage(AdsManager.MessageFor(outcome)));
        }

        /// <summary>How long the Chulengo needle waits, frozen, after MULTIPLICAR before the ad starts (tests set 0).</summary>
        internal static float ChulengoAdHoldSeconds = .5f;
        private float chulengoAdHoldUntil = -1f;      // >= 0 only during the short wait before the ad starts
        private float chulengoAdHoldPosition;
        private bool chulengoNeedleFrozen;            // from the press until the result is locked or the ad ends without reward
        private bool chulengoAdLaunched;

        /// <summary>The needle stays where the player stopped it, through the wait, the ad and the delivery of its reward.</summary>
        private bool ChulengoAdHoldActive => chulengoNeedleFrozen;
        /// <summary>Only the 0.5 s before the ad: COBRAR is also blocked then.</summary>
        private bool ChulengoHoldingBeforeAd => chulengoAdHoldUntil >= 0f;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetChulengoAdHoldSeconds() => ChulengoAdHoldSeconds = .5f;

        private bool BeginChulengoAdHold(float needlePosition)
        {
            if (!CanRequestRewardedAd()) return false;
            chulengoAdHoldPosition = needlePosition;
            chulengoNeedleFrozen = true;
            chulengoAdLaunched = false;
            if (ChulengoAdHoldSeconds <= 0f)
            {
                chulengoAdHoldUntil = -1f;
                chulengoAdLaunched = StartRewardedMultiplyAd(ChulengoMultiplyRewardAt(needlePosition));
                if (!chulengoAdLaunched) chulengoNeedleFrozen = false;
                return chulengoAdLaunched;
            }
            chulengoAdHoldUntil = Time.unscaledTime + ChulengoAdHoldSeconds;
            return true;
        }

        private void UpdateChulengoAdHold(float seconds)
        {
            if (!chulengoNeedleFrozen) return;
            // Result locked (the reward arrived) or nothing pending any more: the normal rendering takes over.
            if (game == null || !game.HasPendingChulengo || game.ChulengoChoiceLocked)
            {
                chulengoNeedleFrozen = false; chulengoAdHoldUntil = -1f; return;
            }
            if (chulengoAdHoldUntil >= 0f)
            {
                if (seconds < chulengoAdHoldUntil) return;
                chulengoAdHoldUntil = -1f;
                chulengoAdLaunched = StartRewardedMultiplyAd(ChulengoMultiplyRewardAt(chulengoAdHoldPosition));
                if (!chulengoAdLaunched) chulengoNeedleFrozen = false;
                return;
            }
            // The ad flow ended without a reward (closed early, failed, no fill): the needle moves again.
            if (chulengoAdLaunched && !AdsBusy) chulengoNeedleFrozen = false;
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
