using System;

namespace HayChoriYPaty
{
    /// <summary>
    /// Plan D (2026-12-06): a finished Tower Defense (won or not) pays one ticket per 2:30 of active play.
    /// The remainder below one ticket is carried to the next finished Tower Defense. The result credits the whole
    /// tickets of that run (×1: "cobrar"); only if the player presses MULTIPLICAR on the closing screen a figurita is
    /// drawn (×2, ×3 or ×4; 2026-12-07, a pedido; before it was ×1, ×2, ×3) and the difference is credited once and persisted. The carry is never multiplied.
    /// The multiplier is stored as a numerator over <see cref="MultiplierDenominator"/> (2, 4, 6) so a result
    /// saved by the previous ×1 / ×1,5 / ×2 build (2, 3, 4) still loads and shows its own multiplier.
    /// </summary>
    public static class StreetTowerDefenseTickets
    {
        public const long MillisecondsPerTicket = 150000L;
        /// <summary>Upper bound for one run's credited play time; a corrupt clock cannot mint tickets.</summary>
        public const long MaximumActiveMillisecondsPerRun = 4L * 60L * 60L * 1000L;
        public const int MultiplierDenominator = 2;
        /// <summary>×1: what a result credits before MULTIPLICAR is pressed.</summary>
        public const int NoMultiplierNumerator = 2;
        // Común ×2 (70 %), brillante ×3 (20 %), dorada ×4 (10 %): the same odds as before, one whole step higher (average ×2,4).
        private static readonly int[] FiguritaNumerators = { 4, 6, 8 };
        private static readonly int[] FiguritaWeightsPercent = { 70, 20, 10 };
        /// <summary>Numerator 3 (×1,5) was drawn by the 2026-12-06 build; it is never drawn now but still valid in a saved result.</summary>
        private const int LegacyHalfStepNumerator = 3;
        private static readonly Random SharedRandom = new Random();

        /// <summary>Tests replace the draw to make the figurita deterministic.</summary>
        internal static Func<int> DrawOverrideForTesting;

        public static int FiguritaCount => FiguritaNumerators.Length;
        public static int FiguritaNumerator(int index) => FiguritaNumerators[index];
        public static int FiguritaWeightPercent(int index) => FiguritaWeightsPercent[index];

        public static bool IsValidNumerator(int numerator) =>
            numerator == NoMultiplierNumerator || numerator == LegacyHalfStepNumerator || Array.IndexOf(FiguritaNumerators, numerator) >= 0;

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

        /// <summary>The multiplier without the sign: "1", "2", "3" (or "1,5" for a result saved by the previous build).</summary>
        public static string FormatMultiplierValue(int numerator) =>
            numerator == LegacyHalfStepNumerator ? "1,5" : (Math.Max(MultiplierDenominator, numerator) / MultiplierDenominator).ToString();

        public static string FormatMultiplier(int numerator) => "×" + FormatMultiplierValue(numerator);

        public static string FiguritaName(int numerator) => numerator >= 8 ? "DORADA" : numerator >= 6 ? "BRILLANTE" : "COMÚN";

        /// <summary>The two figuritas the unpicked cards would have shown, in ascending order.</summary>
        public static int[] OtherFiguritaNumerators(int picked)
        {
            int[] others = new int[2];
            int count = 0;
            for (int i = 0; i < FiguritaNumerators.Length && count < others.Length; i++)
                if (FiguritaNumerators[i] != picked) others[count++] = FiguritaNumerators[i];
            return others;
        }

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
        public readonly bool Won, Multiplied;
        public readonly long ActiveMilliseconds, CarryBeforeMilliseconds, CarryAfterMilliseconds, BaseTickets, AwardedTickets;

        public StreetTowerDefenseTicketAward(string attemptId, int level, bool won, long activeMilliseconds,
            long carryBeforeMilliseconds, long carryAfterMilliseconds, long baseTickets, long awardedTickets, int multiplierNumerator, bool multiplied = false)
        {
            AttemptId = attemptId; Level = level; Won = won; ActiveMilliseconds = activeMilliseconds;
            CarryBeforeMilliseconds = carryBeforeMilliseconds; CarryAfterMilliseconds = carryAfterMilliseconds;
            BaseTickets = baseTickets; AwardedTickets = awardedTickets; MultiplierNumerator = multiplierNumerator; Multiplied = multiplied;
        }
    }
}
