using System;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;

namespace HayChoriYPaty.Tests
{
    public sealed class StreetLevelRankingTests
    {
        private const BindingFlags Instance = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
        private const BindingFlags Static = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
        private static Type Runtime(string name) => Type.GetType("HayChoriYPaty." + name + ", Assembly-CSharp", true);
        private static object Call(object target, string method, params object[] args) =>
            target.GetType().GetMethod(method, Instance).Invoke(target, args);
        private static object Rank(string method, params object[] args) =>
            Runtime("StreetLevelRanking").GetMethod(method, Static).Invoke(null, args);
        private static object New(string type) => Activator.CreateInstance(Runtime(type), true);
        private static void Set(object target, string field, object value) =>
            target.GetType().GetField(field, Instance).SetValue(target, value);

        [Test]
        public void CampaignCaptionsNumberOnlyNormalLevelsWithoutMovingAnyCard()
        {
            var order = (int[])Runtime("StreetSimulation").GetField("CampaignOrder", Static).GetValue(null);
            CollectionAssert.AreEqual(new[] { 0, 1, 9, 2, 12, 3, 13, 11, 4, 5, 10, 6, 7, 14, 8 }, order);
            string[] expected = { "NIVEL 1", "NIVEL 2", "BONUS TRACK", "NIVEL 3", "NIVEL 4", "NIVEL 5",
                "BONUS TRACK", "NIVEL 6", "NIVEL 7", "NIVEL 8", "BONUS TRACK", "NIVEL 9", "NIVEL 10", "BONUS TRACK", "NIVEL 11" };
            Type view = Runtime("StreetView");
            MethodInfo caption = view.GetMethod("CampaignLevelCaption", Static);
            for (int position = 0; position < expected.Length; position++)
                Assert.AreEqual(expected[position], caption.Invoke(null, new object[] { order[position] }));
        }

        [TestCase(132347, "02:12.347")]
        [TestCase(35, "00:00.035")]
        [TestCase(72090, "01:12.090")]
        [TestCase(0, "—")]
        public void MarksShowThreeMillisecondsDigits(int ms, string expected) =>
            Assert.AreEqual(expected, Rank("FormatMilliseconds", (long)ms));

        [TestCase(30)]
        [TestCase(60)]
        [TestCase(120)]
        public void ClockUsesTheSameTenMillisecondStepsAcrossFrameRates(int fps)
        {
            object clock = New("StreetLevelRankingClock");
            int steps = 0;
            for (int frame = 0; frame < 4 * fps; frame++)
            {
                Call(clock, "Accumulate", 1f / fps);
                while ((bool)Call(clock, "TakeStep")) steps++;
            }
            Assert.AreEqual(400, steps);
            Assert.AreEqual(4000, clock.GetType().GetProperty("Milliseconds", Instance).GetValue(clock));
            Assert.IsFalse((bool)Call(clock, "TakeStep"));
        }

        [Test]
        public void FinalHandoffExpiryResolvesMillisecondsWithinASimulationStep()
        {
            object clock = New("StreetLevelRankingClock");
            Call(clock, "Accumulate", .02f);
            Assert.IsTrue((bool)Call(clock, "TakeStep"));
            Assert.IsTrue((bool)Call(clock, "TakeStep"));
            Assert.AreEqual(13, Call(clock, "MarkWithinStep", .003f));
            Assert.AreEqual(17, Call(clock, "MarkWithinStep", .007f));
            Assert.AreEqual(20, Call(clock, "MarkWithinStep", .02f));
        }

        [Test]
        public void ActualQuotaHandoffHasTheSameWinningMarkAtThreeFrameRates()
        {
            int Run(int fps)
            {
                object balance = New("StreetBalance");
                Set(balance, "pickupSeconds", .137f);
                Array levels = (Array)balance.GetType().GetField("levelBalances").GetValue(balance);
                var goals = (int[])levels.GetValue(0).GetType().GetField("goalsByProductId").GetValue(levels.GetValue(0));
                goals[0] = 1;
                Type type = Runtime("StreetSimulation");
                object sim = Activator.CreateInstance(type, new[] { balance, (object)0, 5f, 0, 1, 0 });
                Assert.IsTrue((bool)type.GetMethod("StartRound", new[] { typeof(long[]) }).Invoke(sim, new object[] { new long[5] }));
                Call(sim, "EnableLevelRankingClock");
                for (int frame = 0; frame < 30 * fps &&
                    type.GetProperty("Phase").GetValue(sim).ToString() == "Playing"; frame++) Call(sim, "Step", 1f / fps);
                Assert.AreEqual("Won", type.GetProperty("Phase").GetValue(sim).ToString());
                Assert.AreEqual(1, Call(sim, "GetProductDelivered", 0));
                return (int)type.GetProperty("RankedWinMilliseconds", Instance).GetValue(sim);
            }
            int mark = Run(30);
            Assert.Greater(mark, 0);
            Assert.AreEqual(7, mark % 10, "The expiry, not the step boundary, determines the millisecond digit.");
            Assert.AreEqual(mark, Run(60));
            Assert.AreEqual(mark, Run(120));
        }

        [TestCase(true, 174L, 192457L, "174 · 03:12.457")]
        [TestCase(true, 0L, 1050L, "0 · 00:01.050")]
        [TestCase(false, 174L, 192457L, "03:12.457")]
        public void LevelRankingRowsOnlyShowCustomerCountForTowerDefense(bool defense, long customers, long milliseconds, string expected)
        {
            MethodInfo text = Runtime("StreetView").GetMethod("LevelRankingMarkText", Static);
            Assert.AreEqual(expected, text.Invoke(null, new object[] { defense, customers, milliseconds }));
        }

        [Test]
        public void TowerDefenseBestCountsTerminalLossesAndPrioritizesCompletedOrders()
        {
            object stats = New("StreetPlayerStatistics");
            const int level = 13;
            void Apply(string attempt, int orders, int ms, string result = "lost", bool abandoned = false)
            {
                object match = New("StreetMatchRecord");
                Set(match, "attemptId", attempt); Set(match, "level", level);
                Set(match, "result", result); Set(match, "abandoned", abandoned);
                Set(match, "ordersCompleted", (long)orders);
                Set(match, "levelRankingVersion", 2); Set(match, "levelRankingMilliseconds", ms);
                Assert.IsTrue((bool)Call(stats, "ApplyMatch", match));
                Assert.IsFalse((bool)Call(stats, "ApplyMatch", match), "Retry uses the same attempt token.");
            }
            void Best(int customers, int milliseconds)
            {
                object[] args = { stats, level, 0, 0 };
                Assert.IsTrue((bool)Rank("TryGetTowerDefenseBest", args));
                Assert.AreEqual(customers, args[2]);
                Assert.AreEqual(milliseconds, args[3]);
            }
            Apply("abandoned", 440, 1, "abandoned", true);
            Apply("inconsistent", 440, 1, "won");
            Assert.IsFalse((bool)Rank("TryGetTowerDefenseBest", stats, level, 0, 0));
            Apply("zero", 0, 1290); Best(0, 1290);
            Apply("more", 174, 192450); Best(174, 192450);
            Apply("fewer-but-faster", 173, 180000); Best(174, 192450);
            Apply("same-but-faster", 174, 191990); Best(174, 191990);
            Apply("over-cap", 441, 10); Best(174, 191990);
        }

        [Test]
        public void TowerDefenseWinDoesNotChangeLegacyRecordCountLimit()
        {
            object stats = New("StreetPlayerStatistics"), match = New("StreetMatchRecord");
            Set(match, "attemptId", "first-win"); Set(match, "level", 14);
            Set(match, "result", "won"); Set(match, "won", true);
            Set(match, "ordersCompleted", 440L); Set(match, "elapsedSeconds", 300f);
            Set(match, "grossSalesCents", 500L); Set(match, "salesByProduct", new long[] { 440, 0, 0, 0, 0, 0, 0 });
            Set(match, "levelRankingVersion", 2); Set(match, "levelRankingMilliseconds", 300000);
            Assert.IsTrue((bool)Call(stats, "ApplyMatch", match));
            Assert.AreEqual(3, match.GetType().GetField("recordsReached", Instance).GetValue(match),
                "Adding a fourth legacy record type would make Firestore reject the save.");
            object[] args = { stats, 14, 0, 0 };
            Assert.IsTrue((bool)Rank("TryGetTowerDefenseBest", args));
            Assert.AreEqual(440, args[2]); Assert.AreEqual(300000, args[3]);
        }

        [TestCase(540f)]
        [TestCase(810f)]
        [TestCase(960f)]
        [TestCase(1356f)]
        public void TopTenAndOwnRowFitWithinTheBoard(float height)
        {
            Rect Bounds(string name, params object[] args) =>
                (Rect)Runtime("StreetView").GetMethod(name, Static).Invoke(null, args);
            Rect panel = Bounds("RankingBoardBounds", height);
            Rect own = Bounds("RankingLevelOwnBounds", panel);
            Assert.Less(own.yMax, Bounds("RankingBackBounds", height).y);
            var rows = new Rect[10];
            for (int rank = 0; rank < rows.Length; rank++)
            {
                Rect row = rows[rank] = Bounds("RankingLevelRowBounds", panel, rank);
                Assert.GreaterOrEqual(row.xMin, panel.xMin);
                Assert.LessOrEqual(row.xMax, panel.xMax);
                Assert.LessOrEqual(row.yMax, own.y - 24f);
                for (int earlier = 0; earlier < rank; earlier++) Assert.IsFalse(row.Overlaps(rows[earlier]));
            }
        }

        [TestCase(600f, 5, false)]
        [TestCase(600f, 5, true)]
        [TestCase(1200f, 10, false)]
        [TestCase(1200f, 10, true)]
        public void LevelRankingColumnHeadingsAlignWithNamesAndMarks(float height, int perColumn, bool towerDefense)
        {
            object Layout(string method, params object[] args) =>
                Runtime("StreetView").GetMethod(method, Static).Invoke(null, args);
            Rect panel = (Rect)Layout("RankingBoardBounds", height);
            Assert.AreEqual(perColumn, Layout("RankingLevelRowsPerColumn", panel));
            for (int column = 0; column < 10 / perColumn; column++)
            {
                Rect row = (Rect)Layout("RankingLevelRowBounds", panel, column * perColumn);
                Rect header = (Rect)Layout("RankingLevelColumnHeaderBounds", panel, column);
                Rect selector = (Rect)Layout("RankingLevelHeaderBounds", panel);
                var rowColumns = ((Rect place, Rect name, Rect metric))Layout("RankingLevelRowColumns", row, towerDefense, 2);
                var headerColumns = ((Rect place, Rect name, Rect metric))Layout("RankingLevelRowColumns", header, towerDefense, 1);

                Assert.GreaterOrEqual(header.yMin, selector.yMax);
                Assert.LessOrEqual(header.yMax, row.yMin);
                Assert.AreEqual(rowColumns.name.xMin, headerColumns.name.xMin);
                Assert.AreEqual(rowColumns.metric.xMax, headerColumns.metric.xMax);
                Assert.Less(headerColumns.name.xMax, headerColumns.metric.xMin);
                Assert.Less(headerColumns.metric.xMax, header.xMax);
            }
        }

        [Test]
        public void BestMarkRequiresCurrentVersionAndAWinAndNeverImportsHistory()
        {
            object stats = New("StreetPlayerStatistics");
            int version = (int)Runtime("StreetLevelRanking").GetField("BalanceVersion").GetRawConstantValue();
            int Best(int id) => (int)Rank("BestMilliseconds", stats, id);
            void Result(string attempt, int level, int ms, int balanceVersion, bool won, bool abandoned)
            {
                object match = New("StreetMatchRecord");
                Set(match, "attemptId", attempt); Set(match, "level", level);
                Set(match, "elapsedSeconds", 10f); Set(match, "won", won); Set(match, "abandoned", abandoned);
                Set(match, "levelRankingMilliseconds", ms); Set(match, "levelRankingVersion", balanceVersion);
                Call(stats, "ApplyMatch", match);
            }
            Result("historic-win", 11, 0, 0, true, false);
            Result("older-balance", 11, 60000, version - 1, true, false);
            Result("abandoned", 11, 61000, version, true, true);
            Result("loss", 11, 61000, version, false, false);
            Assert.AreEqual(0, Best(11));
            Result("current-win", 11, 132340, version, true, false);
            Result("worse-win", 11, 132350, version, true, false);
            Result("better-win", 11, 132330, version, true, false);
            Result("defense-win", 14, 10065, version, true, false);
            Assert.AreEqual(132330, Best(11)); Assert.AreEqual(0, Best(8));
            Assert.IsFalse((bool)Rank("TryGetTowerDefenseBest", stats, 14, 0, 0), "A v1 average is not a v2 duration.");
            Set(stats, "levelRankingVersion", version - 1); Call(stats, "Normalize");
            Assert.AreEqual(0, Best(11));
        }
    }
}
