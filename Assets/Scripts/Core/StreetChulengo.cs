using System;

namespace HayChoriYPaty
{
    /// <summary>Deterministic seven-sector victory reward; no random or wall-clock payout selection.</summary>
    public static class StreetChulengo
    {
        public const int SectorCount = 7;
        public const int BaseMultiplierNumerator = 2;
        private const int MaxMultiplierNumerator = 8;
        private const double NeedleHalfSweepSeconds = .7d;
        // Plan C (2026-12-05): ×1 / ×1 / ×1,5 / ×2 / ×1,5 / ×1 / ×1. Never below the ×1 of not spinning.
        private static readonly int[] Numerators = { 2, 2, 3, 4, 3, 2, 2 };
        private static readonly string[] LabelsByNumerator = { "×0", "×0.5", "×1", "×1.5", "×2", "×2.5", "×3", "×3.5", "×4" };
        public static int MultiplierNumerator(int sector)
        {
            if (sector < 0 || sector >= SectorCount) throw new ArgumentOutOfRangeException(nameof(sector));
            return Numerators[sector];
        }
        public static string MultiplierLabel(int numerator) => LabelsByNumerator[numerator];
        public static int SectorAtPosition(float position)
        {
            if (float.IsNaN(position) || float.IsInfinity(position)) return -1;
            return Math.Min(SectorCount - 1, (int)(Math.Max(0f, Math.Min(1f, position)) * SectorCount));
        }
        public static float PositionAtTime(float seconds)
        {
            if (float.IsNaN(seconds) || float.IsInfinity(seconds)) return 0f;
            double phase = Math.Max(0d, seconds) % (2d * NeedleHalfSweepSeconds) / NeedleHalfSweepSeconds;
            return (float)(phase <= 1d ? phase : 2d - phase);
        }
        internal static long NeedleEdgeIndexAtTime(float seconds)
        {
            if (float.IsNaN(seconds) || float.IsInfinity(seconds)) return -1;
            double index = Math.Floor(Math.Max(0d, seconds) / NeedleHalfSweepSeconds);
            return index >= long.MaxValue ? long.MaxValue : (long)index;
        }

        public static long ScaleCents(long cents, int numerator)
        {
            if (cents < 0 || numerator < 0 || numerator > MaxMultiplierNumerator) throw new ArgumentOutOfRangeException();
            return checked((cents / 2L) * numerator + (cents % 2L) * numerator / 2L);
        }
    }
}
