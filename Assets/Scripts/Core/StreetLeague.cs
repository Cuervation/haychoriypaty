using System.Text.RegularExpressions;

namespace HayChoriYPaty
{
    /// <summary>
    /// Puntos de Liga del ranking global. Desde 2026-12-13 (a pedido): cada victoria suma sus estrellas (1 a 3, según el reloj que
    /// sobra) multiplicadas por el número de la cancha en el selector, todas las veces. Lo ganado antes queda como base con la cuenta
    /// anterior (<see cref="LegacyPoints"/>), así nadie baja y la tabla no se reinicia.
    /// </summary>
    public static class StreetLeague
    {
        public const int WinPoints = 100, RepeatWinPoints = 5, MaxRepeatWins = 9;
        /// <summary>Tope que las reglas de Firestore también exigen; los puntos se acumulan sin límite práctico.</summary>
        public const int MaxPoints = 1000000, MaxWonLevels = 14;
        /// <summary>Fracción del reloj que tiene que sobrar para la segunda y la tercera estrella.</summary>
        public const float GoodWinTimeLeft = .10f, ExcellentWinTimeLeft = .20f;
        public const int NicknameMinLength = 3, NicknameMaxLength = 16;
        /// <summary>Misma expresión que <c>firebase/firestore.rules</c>: sin espacios al borde, 3 a 16 caracteres.</summary>
        public const string NicknamePattern = "^[A-Za-z0-9ÁÉÍÓÚÜÑáéíóúüñ_.-][A-Za-z0-9ÁÉÍÓÚÜÑáéíóúüñ _.-]{1,14}[A-Za-z0-9ÁÉÍÓÚÜÑáéíóúüñ_.-]$";
        private static readonly Regex NicknameRule = new Regex(NicknamePattern, RegexOptions.CultureInvariant);

        public static long Points(StreetPlayerStatistics statistics)
        {
            if (statistics == null) return 0;
            return statistics.leaguePointsVersion > 0 ? statistics.leaguePoints : LegacyPoints(statistics);
        }

        /// <summary>Tower Defense no tiene reloj: ganarlo vale tres estrellas.</summary>
        public static int Stars(int levelId, float elapsedSeconds, float durationSeconds)
        {
            if (StreetSimulation.IsTowerDefenseLevel(levelId) || durationSeconds <= 0f) return 3;
            // La décima de tolerancia evita perder una estrella por el redondeo del reloj.
            float left = (durationSeconds - elapsedSeconds + .001f) / durationSeconds;
            return left >= ExcellentWinTimeLeft ? 3 : left >= GoodWinTimeLeft ? 2 : 1;
        }

        /// <summary>Número de la cancha: su posición en el selector, desde 1 (0 si no está).</summary>
        public static int LevelNumber(int levelId) => System.Array.IndexOf(StreetSimulation.CampaignOrder, levelId) + 1;

        /// <summary>Congela una sola vez lo ganado con la cuenta anterior. Llamar antes de registrar la victoria nueva.</summary>
        public static void Seed(StreetPlayerStatistics statistics)
        {
            if (statistics == null || statistics.leaguePointsVersion > 0) return;
            statistics.leaguePoints = LegacyPoints(statistics);
            statistics.leaguePointsVersion = 1;
        }

        public static void AddWin(StreetPlayerStatistics statistics, int levelId, int stars)
        {
            if (statistics == null) return;
            Seed(statistics);
            statistics.leaguePoints = System.Math.Min(MaxPoints, statistics.leaguePoints + (long)stars * LevelNumber(levelId));
        }

        /// <summary>Cuenta anterior (2026-11-25): 100 por cancha ganada y 5 por repetirla hasta nueve veces, sin Huracán.</summary>
        private static long LegacyPoints(StreetPlayerStatistics statistics)
        {
            long points = 0;
            ForEachCountedLevel(statistics, wins => { points += WinPoints + RepeatWinPoints * System.Math.Min(MaxRepeatWins, wins - 1); });
            return points;
        }

        public static int WonLevels(StreetPlayerStatistics statistics)
        {
            int won = 0;
            ForEachCountedLevel(statistics, wins => won++);
            return won;
        }

        private static void ForEachCountedLevel(StreetPlayerStatistics statistics, System.Action<int> won)
        {
            if (statistics == null || statistics.winsByLevel == null) return;
            for (int position = 0; position < StreetSimulation.CampaignOrder.Length; position++)
            {
                int levelId = StreetSimulation.CampaignLevelAt(position);
                if (levelId == StreetSimulation.HuracanBonusLevelId || levelId < 0 || levelId >= statistics.winsByLevel.Length) continue;
                long wins = statistics.winsByLevel[levelId];
                if (wins > 0) won((int)System.Math.Min(wins, int.MaxValue));
            }
        }

        /// <summary>Recorta y valida el apodo; devuelve false si no cumple las reglas del servidor.</summary>
        public static bool TryNormalizeNickname(string raw, out string nickname)
        {
            nickname = raw == null ? "" : Regex.Replace(raw.Trim(), " {2,}", " ");
            return NicknameRule.IsMatch(nickname);
        }
    }
}
