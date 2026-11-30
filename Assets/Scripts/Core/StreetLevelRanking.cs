using System;
using System.Globalization;
using System.Collections.Generic;

namespace HayChoriYPaty
{
    /// <summary>Public per-court records are scoped to this balance, never imported from older personal stats.</summary>
    public static class StreetLevelRanking
    {
        public const int BalanceVersion = 1;
        public const int LevelCount = 15;
        public const int MaximumMilliseconds = 3600000;

        public static bool IsValidLevel(int levelId) => levelId >= 0 && levelId < LevelCount;
        public static bool IsValidMark(long milliseconds) => milliseconds > 0 && milliseconds <= MaximumMilliseconds;

        public static int BestMilliseconds(StreetPlayerStatistics stats, int levelId)
        {
            int[] marks = stats?.levelRankingBestMilliseconds;
            if (stats == null || stats.levelRankingVersion != BalanceVersion || !IsValidLevel(levelId) ||
                marks == null || levelId >= marks.Length || !IsValidMark(marks[levelId])) return 0;
            return marks[levelId];
        }

        public static string FormatMilliseconds(long milliseconds)
        {
            if (!IsValidMark(milliseconds)) return "—";
            return string.Format(CultureInfo.InvariantCulture, "{0:00}:{1:00}.{2:000}",
                milliseconds / 60000L, milliseconds / 1000L % 60L, milliseconds % 1000L);
        }
    }

    /// <summary>Fixed simulation steps: rendering frequency cannot round a winning handoff to a different frame.</summary>
    internal sealed class StreetLevelRankingClock
    {
        internal const int StepMilliseconds = 10;
        internal const float StepSeconds = StepMilliseconds / 1000f;
        private double pendingMilliseconds;
        internal int Milliseconds { get; private set; }

        internal void Accumulate(float seconds)
        {
            if (seconds > 0f && !float.IsInfinity(seconds)) pendingMilliseconds += (double)seconds * 1000d;
        }

        internal bool TakeStep()
        {
            // Absorb the single-precision boundary error of frame deltas, not meaningful time.
            if (pendingMilliseconds < StepMilliseconds - .0001d) return false;
            pendingMilliseconds -= StepMilliseconds;
            Milliseconds += StepMilliseconds;
            return true;
        }

        internal int MarkWithinStep(float delaySeconds)
        {
            int offset = (int)Math.Round(Math.Max(0d, Math.Min(StepMilliseconds, (double)delaySeconds * 1000d)),
                MidpointRounding.AwayFromZero);
            return Math.Max(1, Milliseconds - StepMilliseconds + offset);
        }
    }

    /// <summary>One sample per fan, ending with the final physical delivery, not when the fan walks offscreen.</summary>
    internal sealed class StreetLevelRankingWaits
    {
        private readonly Dictionary<int, int> arrivals = new Dictionary<int, int>();
        private long total;
        private int completed;

        internal void AddFan(int fanId, int milliseconds) => arrivals.Add(fanId, milliseconds);

        internal void CompleteOrder(int fanId, int milliseconds)
        {
            if (!arrivals.TryGetValue(fanId, out int arrival) || milliseconds < arrival) return;
            arrivals.Remove(fanId);
            total += milliseconds - arrival;
            completed++;
        }

        internal int WinningMean(int expectedFans)
        {
            if (expectedFans <= 0 || completed != expectedFans || arrivals.Count != 0) return 0;
            long mean = (total + expectedFans / 2) / expectedFans;
            return StreetLevelRanking.IsValidMark(mean) ? (int)mean : 0;
        }
    }
}
