using System;
using System.IO;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;

namespace HayChoriYPaty.Tests
{
    /// <summary>Liga points and apodo rules of the ranking (2026-11-25).</summary>
    public sealed class StreetLeagueTests
    {
        private static Type League => Type.GetType("HayChoriYPaty.StreetLeague, Assembly-CSharp", true);
        private static Type Statistics => Type.GetType("HayChoriYPaty.StreetPlayerStatistics, Assembly-CSharp", true);
        private static object Stats(params (int level, long wins)[] wins)
        {
            object stats = Activator.CreateInstance(Statistics);
            var array = (long[])Statistics.GetField("winsByLevel").GetValue(stats);
            foreach (var (level, count) in wins) array[level] = count;
            return stats;
        }
        private static long Points(object stats) => (long)League.GetMethod("Points").Invoke(null, new[] { stats });
        private static int Won(object stats) => (int)League.GetMethod("WonLevels").Invoke(null, new[] { stats });
        private static bool Nick(string raw, out string clean)
        {
            object[] args = { raw, null };
            bool ok = (bool)League.GetMethod("TryNormalizeNickname").Invoke(null, args);
            clean = (string)args[1]; return ok;
        }

        [Test] public void NoStatisticsMeansNoPoints()
        {
            Assert.AreEqual(0L, Points(null)); Assert.AreEqual(0, Won(null));
            Assert.AreEqual(0L, Points(Stats())); Assert.AreEqual(0, Won(Stats()));
        }

        [Test] public void AFirstWinIsWorthAHundredAndEachRepeatFivePointsUpToNine()
        {
            Assert.AreEqual(100L, Points(Stats((0, 1))));
            Assert.AreEqual(110L, Points(Stats((0, 3))));
            Assert.AreEqual(145L, Points(Stats((0, 10))));
            Assert.AreEqual(145L, Points(Stats((0, 5000))), "Repeats stop counting after nine.");
            Assert.AreEqual(245L, Points(Stats((0, 1), (1, 10))));
            Assert.AreEqual(2, Won(Stats((0, 1), (1, 10))));
        }

        private static T Call<T>(string method, params object[] args) => (T)League.GetMethod(method).Invoke(null, args);
        private static void AddWin(object stats, int level, int stars) =>
            League.GetMethod("AddWin").Invoke(null, new[] { stats, level, (object)stars });

        [Test] public void StarsDependOnTheClockLeftAndTowerDefenseAlwaysGivesThree()
        {
            Assert.AreEqual(1, Call<int>("Stars", 0, 110f, 110f));
            Assert.AreEqual(1, Call<int>("Stars", 0, 99.5f, 110f));
            Assert.AreEqual(2, Call<int>("Stars", 0, 99f, 110f), "Exactly 10 % left.");
            Assert.AreEqual(3, Call<int>("Stars", 0, 88f, 110f), "Exactly 20 % left.");
            int towerDefense = (int)Type.GetType("HayChoriYPaty.StreetSimulation, Assembly-CSharp", true)
                .GetField("TowerDefenseCampaignLevelId").GetValue(null);
            Assert.AreEqual(3, Call<int>("Stars", towerDefense, 400f, 0f));
        }

        [Test] public void EveryWinAddsStarsTimesTheSelectorNumberOnTopOfWhatWasAlreadyEarned()
        {
            Assert.AreEqual(1, Call<int>("LevelNumber", 0));
            Assert.AreEqual(15, Call<int>("LevelNumber", 8), "Boca closes the selector.");
            object stats = Stats((0, 3));
            Call<object>("Seed", stats);
            Assert.AreEqual(110L, Points(stats), "The old total is the starting point.");
            AddWin(stats, 8, 3);
            AddWin(stats, 8, 3);
            Assert.AreEqual(110L + 45L + 45L, Points(stats), "Repeating a court keeps adding.");
            AddWin(stats, 0, 2);
            Assert.AreEqual(202L, Points(stats));
            ((long[])Statistics.GetField("winsByLevel").GetValue(stats))[1] = 5;
            Assert.AreEqual(202L, Points(stats), "Once seeded, win counts no longer change the total.");
        }

        [Test] public void HuracanBonusTrackNeverCountsAndTheMaximumMatchesTheServerCap()
        {
            int huracan = (int)Type.GetType("HayChoriYPaty.StreetSimulation, Assembly-CSharp", true).GetField("HuracanBonusLevelId").GetValue(null);
            Assert.AreEqual(0L, Points(Stats((huracan, 99))));
            var all = new System.Collections.Generic.List<(int, long)>();
            for (int i = 0; i < 15; i++) all.Add((i, 99));
            object stats = Stats(all.ToArray());
            Assert.AreEqual(14 * 145L, Points(stats));
            Assert.AreEqual(14, Won(stats));
            Assert.LessOrEqual(Points(stats), (long)(int)League.GetField("MaxPoints").GetRawConstantValue());
            StringAssert.Contains("d.points <= " + League.GetField("MaxPoints").GetRawConstantValue(),
                File.ReadAllText(Path.GetFullPath(Path.Combine(Application.dataPath, "../firebase/firestore.rules"))));
            Assert.AreEqual(14, (int)League.GetField("MaxWonLevels").GetRawConstantValue());
        }

        [TestCase("El Negro", "El Negro")] [TestCase("  Chori_10  ", "Chori_10")] [TestCase("Ñandú", "Ñandú")]
        [TestCase("El    Negro", "El Negro")] [TestCase("Paty.Doble-2", "Paty.Doble-2")] [TestCase("abc", "abc")]
        [TestCase("1234567890123456", "1234567890123456")]
        public void ValidApodosAreAccepted(string raw, string expected)
        {
            Assert.IsTrue(Nick(raw, out string clean)); Assert.AreEqual(expected, clean);
        }

        [TestCase(null)] [TestCase("")] [TestCase("ab")] [TestCase("   ")] [TestCase("12345678901234567")]
        [TestCase("a<b>c")] [TestCase("hola!")] [TestCase("a@b.com")] [TestCase("😀😀😀")]
        public void InvalidApodosAreRejected(string raw) => Assert.IsFalse(Nick(raw, out _));

        // 2026-12-12 (firebase-player.md, «Reapertura del ranking comunitario»): Google players read the rankings and each one
        // writes only their own row; nobody deletes, and everything else stays closed. Replaces the 2026-12-11 "deny all" check.
        [Test] public void PublicRankingRulesAllowGoogleReadsAndOnlyOwnWrites()
        {
            string rules = File.ReadAllText(Path.GetFullPath(Path.Combine(Application.dataPath, "../firebase/firestore.rules")));
            StringAssert.IsMatch(@"function signedIn\(\)\s*\{\s*return request\.auth != null && request\.auth\.token\.firebase\.sign_in_provider == 'google\.com';", rules);
            foreach (string path in new[] { "/leaderboard/{uid}", "/levelLeaderboards/{board}/scores/{uid}" })
            {
                string block = System.Text.RegularExpressions.Regex.Match(rules,
                    "match " + System.Text.RegularExpressions.Regex.Escape(path) + @"\s*\{(.*?)\n    \}",
                    System.Text.RegularExpressions.RegexOptions.Singleline).Groups[1].Value;
                Assert.IsNotEmpty(block, path);
                StringAssert.IsMatch(@"allow read: if signedIn\(\)", block, path);
                StringAssert.IsMatch(@"allow create: if owner\(uid\)", block, path);
                StringAssert.IsMatch(@"allow update: if owner\(uid\)", block, path);
                StringAssert.Contains("allow delete: if false;", block, path);
                StringAssert.DoesNotContain("allow write", block, path);
            }
            StringAssert.IsMatch(@"request\.resource\.data\.points >= resource\.data\.points", rules);
            StringAssert.IsMatch(@"match /\{document=\*\*\} \{ allow read, write: if false; \}", rules);
        }
    }
}
