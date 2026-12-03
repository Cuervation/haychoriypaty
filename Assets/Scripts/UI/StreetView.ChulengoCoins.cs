using UnityEngine;

namespace HayChoriYPaty
{
    // 2026-12-03 (user request): when MULTIPLICAR stops the needle, coins fly from its tip to the prize amount with a clink
    // each, and the amount counts up from the base prize to the multiplied one. Presentation only: the outcome is already
    // locked and saved before the burst starts, and nothing here touches the payout.
    public sealed partial class StreetView
    {
        public const float ChulengoCoinLaunchGap = .07f, ChulengoCoinFlightSeconds = .55f, ChulengoCoinBounceSeconds = .22f;
        private const float ChulengoCoinClinkVolume = .38f;
        private static readonly Rect ChulengoMeterSlot = new Rect(.0625f, .50f, .875f, .245f);

        private float chulengoCoinBurstStarted = -1f;
        private float chulengoCoinBurstPosition;
        private int chulengoCoinBurstCount, chulengoCoinBurstSounded;
        private long chulengoCoinBurstBaseCents, chulengoCoinBurstFinalCents;
        private AudioClip chulengoCoinClink;

        /// <summary>More coins for a bigger multiplier: ×1.5 → 7, ×2.5 → 9, ×3 → 10, ×4 → 12.</summary>
        public static int ChulengoCoinBurstCount(int numerator) => Mathf.Clamp(numerator + 4, 4, 12);

        public static float ChulengoCoinLandingTime(int index) => index * ChulengoCoinLaunchGap + ChulengoCoinFlightSeconds;

        public static float ChulengoCoinBurstDuration(int count) =>
            count <= 0 ? 0f : ChulengoCoinLandingTime(count - 1) + ChulengoCoinBounceSeconds;

        public static int ChulengoCoinsLanded(float elapsed, int count)
        {
            if (count <= 0 || elapsed < ChulengoCoinFlightSeconds) return 0;
            return Mathf.Min(count, Mathf.FloorToInt((elapsed - ChulengoCoinFlightSeconds) / ChulengoCoinLaunchGap) + 1);
        }

        /// <summary>The amount shown while coins land: the base prize, a step per coin, and exactly the final prize at the end.</summary>
        public static long ChulengoCoinBurstDisplayedCents(long baseCents, long finalCents, float elapsed, int count)
        {
            int landed = ChulengoCoinsLanded(elapsed, count);
            if (count <= 0 || landed >= count) return finalCents;
            return baseCents + (finalCents - baseCents) * landed / count;
        }

        private bool ChulengoCoinBurstActive(float now) =>
            chulengoCoinBurstStarted >= 0f && now - chulengoCoinBurstStarted < ChulengoCoinBurstDuration(chulengoCoinBurstCount);

        private void StartChulengoCoinBurst(float position)
        {
            if (game == null || !game.ChulengoChoiceLocked || game.ChulengoSelectedSector < 0) return;
            chulengoCoinBurstStarted = Time.unscaledTime;
            chulengoCoinBurstPosition = position;
            chulengoCoinBurstCount = ChulengoCoinBurstCount(game.ChulengoSelectedMultiplierNumerator);
            chulengoCoinBurstSounded = 0;
            chulengoCoinBurstBaseCents = game.ChulengoBaseRewardCents;
            chulengoCoinBurstFinalCents = game.ChulengoFinalRewardCents;
        }

        private void StopChulengoCoinBurst() => chulengoCoinBurstStarted = -1f;

        /// <summary>One clink per landed coin; stops as soon as the screen leaves the locked result.</summary>
        private void UpdateChulengoCoinBurst(float now)
        {
            if (chulengoCoinBurstStarted < 0f) return;
            if (game == null || !game.ShowChulengoResult || !game.HasPendingChulengo || !game.ChulengoChoiceLocked ||
                RewardShutterActive || !ChulengoCoinBurstActive(now))
            {
                StopChulengoCoinBurst();
                return;
            }
            int landed = ChulengoCoinsLanded(now - chulengoCoinBurstStarted, chulengoCoinBurstCount);
            if (landed <= chulengoCoinBurstSounded) return;
            chulengoCoinBurstSounded = landed;
            PlayRewardShutterSound(ref chulengoCoinClink, "Audio/coin-appear-classic", ChulengoCoinClinkVolume);
        }

        /// <summary>Amount shown by the hero card and its size factor (a short bounce once the last coin lands).</summary>
        private long ChulengoDisplayedReward(long reward, out float scale)
        {
            scale = 1f;
            float now = Time.unscaledTime;
            if (!ChulengoCoinBurstActive(now) || reward != chulengoCoinBurstFinalCents) return reward;
            float elapsed = now - chulengoCoinBurstStarted;
            float bounce = (elapsed - ChulengoCoinLandingTime(chulengoCoinBurstCount - 1)) / ChulengoCoinBounceSeconds;
            if (bounce >= 0f && bounce <= 1f) scale = 1f + .14f * Mathf.Sin(bounce * Mathf.PI);
            return ChulengoCoinBurstDisplayedCents(chulengoCoinBurstBaseCents, chulengoCoinBurstFinalCents, elapsed, chulengoCoinBurstCount);
        }

        /// <summary>Tip of the needle drawn by <see cref="DrawChulengoMeter"/> for a needle position.</summary>
        private static Vector2 ChulengoNeedleTip(Rect container, float position)
        {
            Rect bounds = FitChulengoMeter(container);
            Vector2 center = new Vector2(bounds.center.x, bounds.yMax - bounds.height * (30f / 384f));
            float angle = Mathf.PI * (1f - Mathf.Clamp01(position));
            float outerX = bounds.width * (554f / 1152f), outerY = bounds.height * (326f / 384f);
            float length = .96f / Mathf.Sqrt(Mathf.Cos(angle) * Mathf.Cos(angle) / (outerX * outerX)
                + Mathf.Sin(angle) * Mathf.Sin(angle) / (outerY * outerY));
            return new Vector2(center.x + length * Mathf.Cos(angle), center.y - length * Mathf.Sin(angle));
        }

        private void DrawChulengoCoinBurst(Rect frame)
        {
            float now = Time.unscaledTime;
            if (gameCoin == null || !ChulengoCoinBurstActive(now)) return;
            float elapsed = now - chulengoCoinBurstStarted;
            Vector2 start = ChulengoNeedleTip(VictorySlot(frame, ChulengoMeterSlot), chulengoCoinBurstPosition);
            Rect amount = ChulengoPrizeAmountBoundsForFrame(frame);
            float size = frame.width * .075f;
            for (int i = 0; i < chulengoCoinBurstCount; i++)
            {
                float t = (elapsed - i * ChulengoCoinLaunchGap) / ChulengoCoinFlightSeconds;
                if (t <= 0f || t >= 1f) continue;
                // Spread the landings across the amount and arc each coin up, alternating sides.
                float spread = chulengoCoinBurstCount > 1 ? i / (float)(chulengoCoinBurstCount - 1) : .5f;
                Vector2 end = new Vector2(Mathf.Lerp(amount.xMin + amount.width * .2f, amount.xMax - amount.width * .2f, spread), amount.center.y);
                Vector2 control = new Vector2(Mathf.Lerp(start.x, end.x, .5f) + (i % 2 == 0 ? -1f : 1f) * frame.width * .06f,
                    Mathf.Min(start.y, end.y) - frame.height * (.05f + .02f * (i % 3)));
                float eased = 1f - (1f - t) * (1f - t);
                float u = 1f - eased;
                Vector2 point = u * u * start + 2f * u * eased * control + eased * eased * end;
                // Flip the coin while it flies; it shrinks and fades into the amount so the digits stay readable.
                float flip = Mathf.Abs(Mathf.Cos((t * 3f + i * .37f) * Mathf.PI));
                float s = size * Mathf.Lerp(1.05f, .55f, t * t);
                float w = s * Mathf.Max(.18f, flip);
                Color previous = GUI.color;
                GUI.color = new Color(previous.r, previous.g, previous.b, previous.a * Mathf.Clamp01((1f - t) / .25f));
                GUI.DrawTexture(new Rect(point.x - w * .5f, point.y - s * .5f, w, s), gameCoin, ScaleMode.StretchToFill, true);
                GUI.color = previous;
            }
        }
    }
}
