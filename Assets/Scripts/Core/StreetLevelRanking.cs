using System;
using System.Globalization;

namespace HayChoriYPaty
{
    /// <summary>Public per-court records are scoped to this balance, never imported from older personal stats.</summary>
    public static class StreetLevelRanking
    {
        public const int BalanceVersion = 1;
        public const int TowerDefenseRankingVersion = 2;
        public const int LevelCount = 15;
        public const int MaximumMilliseconds = 3600000;

        public static bool IsValidLevel(int levelId) => levelId >= 0 && levelId < LevelCount;
        public static bool IsValidMark(long milliseconds) => milliseconds > 0 && milliseconds <= MaximumMilliseconds;

        public static bool IsTowerDefenseLevel(int levelId) => StreetSimulation.IsTowerDefenseLevel(levelId);

        public static bool IsValidTowerDefenseMark(int levelId, long customers, long milliseconds)
        {
            if (!IsTowerDefenseLevel(levelId) || customers < 0 || customers > (levelId == TowerDefenseLevelConfig.CamionerosCampaignLevelId ? TowerDefenseLevelConfig.CamionerosFansToServe : levelId == TowerDefenseLevelConfig.LosRedondosCampaignLevelId ? 560 : 440) ||
                !IsValidMark(milliseconds)) return false;
            return true;
        }

        public static bool IsBetterTowerDefenseMark(long customers, long milliseconds, long incumbentCustomers, long incumbentMilliseconds) =>
            customers > incumbentCustomers || (customers == incumbentCustomers && milliseconds < incumbentMilliseconds);

        public static bool TryGetTowerDefenseBest(StreetPlayerStatistics stats, int levelId, out int customers, out int milliseconds)
        {
            customers = milliseconds = 0;
            if (stats == null || !IsTowerDefenseLevel(levelId) || stats.towerDefenseRankingVersion != TowerDefenseRankingVersion ||
                stats.towerDefenseBestOrdersByLevel == null || stats.towerDefenseBestMillisecondsByLevel == null ||
                levelId >= stats.towerDefenseBestOrdersByLevel.Length || levelId >= stats.towerDefenseBestMillisecondsByLevel.Length) return false;
            int savedCustomers = stats.towerDefenseBestOrdersByLevel[levelId];
            int savedMilliseconds = stats.towerDefenseBestMillisecondsByLevel[levelId];
            if (!IsValidTowerDefenseMark(levelId, savedCustomers, savedMilliseconds)) return false;
            customers = savedCustomers;
            milliseconds = savedMilliseconds;
            return true;
        }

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

}
