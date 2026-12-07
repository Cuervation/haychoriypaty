using System;

namespace HayChoriYPaty
{
    /// <summary>
    /// Plan D (2026-12-06): a finished Tower Defense (won or not) pays one ticket per 2:30 of active play.
    /// The remainder below one ticket is carried to the next finished Tower Defense. A figurita drawn when the
    /// result is settled multiplies the whole tickets of that run (×1, ×1,5 or ×2, rounded up); the carry is
    /// never multiplied. The closing screen only reveals the figurita already drawn and persisted.
    /// </summary>
    public static class StreetTowerDefenseTickets
    {
        public const long MillisecondsPerTicket = 150000L;
        /// <summary>Upper bound for one run's credited play time; a corrupt clock cannot mint tickets.</summary>
        public const long MaximumActiveMillisecondsPerRun = 4L * 60L * 60L * 1000L;
        public const int MultiplierDenominator = 2;
        // Común ×1 (40 %), brillante ×1,5 (40 %), dorada ×2 (20 %): average ×1,4.
        private static readonly int[] FiguritaNumerators = { 2, 3, 4 };
        private static readonly int[] FiguritaWeightsPercent = { 40, 40, 20 };
        private static readonly Random SharedRandom = new Random();

        /// <summary>Tests replace the draw to make the figurita deterministic.</summary>
        internal static Func<int> DrawOverrideForTesting;

        public static int FiguritaCount => FiguritaNumerators.Length;
        public static int FiguritaNumerator(int index) => FiguritaNumerators[index];
        public static int FiguritaWeightPercent(int index) => FiguritaWeightsPercent[index];

        public static bool IsValidNumerator(int numerator) => Array.IndexOf(FiguritaNumerators, numerator) >= 0;

        public static int DrawFiguritaNumerator()
        {
            if (DrawOverrideForTesting != null)
            {
                int forced = DrawOverrideForTesting();
                return IsValidNumerator(forced) ? forced : FiguritaNumerators[0];
            }
            int roll;
            lock (SharedRandom) roll = SharedRandom.Next(100);
            for (int i = 0; i < FiguritaNumerators.Length; i++)
            {
                if (roll < FiguritaWeightsPercent[i]) return FiguritaNumerators[i];
                roll -= FiguritaWeightsPercent[i];
            }
            return FiguritaNumerators[0];
        }

        public static long ActiveMillisecondsFromSeconds(float seconds)
        {
            if (float.IsNaN(seconds) || float.IsInfinity(seconds) || seconds <= 0f) return 0L;
            double milliseconds = Math.Round((double)seconds * 1000d);
            return (long)Math.Min(MaximumActiveMillisecondsPerRun, milliseconds);
        }

        /// <summary>Whole tickets of a run, its multiplied award and the carry left for the next run.</summary>
        public static bool TryCompute(long carryBeforeMilliseconds, long activeMilliseconds, int numerator,
            out long baseTickets, out long awardedTickets, out long carryAfterMilliseconds)
        {
            baseTickets = awardedTickets = carryAfterMilliseconds = 0L;
            if (carryBeforeMilliseconds < 0L || carryBeforeMilliseconds >= MillisecondsPerTicket || activeMilliseconds < 0L ||
                activeMilliseconds > MaximumActiveMillisecondsPerRun || !IsValidNumerator(numerator)) return false;
            long total = carryBeforeMilliseconds + activeMilliseconds;
            baseTickets = total / MillisecondsPerTicket;
            carryAfterMilliseconds = total % MillisecondsPerTicket;
            awardedTickets = (baseTickets * numerator + MultiplierDenominator - 1) / MultiplierDenominator;
            return true;
        }

        public static string FormatMultiplier(int numerator) => numerator == 3 ? "×1,5" : numerator == 4 ? "×2" : "×1";

        public static string FiguritaName(int numerator) => numerator == 3 ? "BRILLANTE" : numerator == 4 ? "DORADA" : "COMÚN";

        public static string FormatClock(long milliseconds)
        {
            long seconds = Math.Max(0L, milliseconds) / 1000L;
            return (seconds / 60L) + ":" + (seconds % 60L).ToString("00");
        }
    }
}

namespace HayChoriYPaty
{
    /// <summary>Read-only view of the tickets one finished Tower Defense credited (Plan D).</summary>
    public readonly struct StreetTowerDefenseTicketAward
    {
        public readonly string AttemptId;
        public readonly int Level, MultiplierNumerator;
        public readonly bool Won;
        public readonly long ActiveMilliseconds, CarryBeforeMilliseconds, CarryAfterMilliseconds, BaseTickets, AwardedTickets;

        public StreetTowerDefenseTicketAward(string attemptId, int level, bool won, long activeMilliseconds,
            long carryBeforeMilliseconds, long carryAfterMilliseconds, long baseTickets, long awardedTickets, int multiplierNumerator)
        {
            AttemptId = attemptId; Level = level; Won = won; ActiveMilliseconds = activeMilliseconds;
            CarryBeforeMilliseconds = carryBeforeMilliseconds; CarryAfterMilliseconds = carryAfterMilliseconds;
            BaseTickets = baseTickets; AwardedTickets = awardedTickets; MultiplierNumerator = multiplierNumerator;
        }
    }
}
