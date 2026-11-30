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

        [Test]
        public void WaitMeanNeedsEveryFanAndCountsOnlyOneCompletionPerFan()
        {
            object waits = New("StreetLevelRankingWaits");
            Call(waits, "AddFan", 1, 110);
            Call(waits, "AddFan", 2, 150);
            Call(waits, "CompleteOrder", 1, 370);
            Call(waits, "CompleteOrder", 1, 900);
            Assert.AreEqual(0, Call(waits, "WinningMean", 2));
            Call(waits, "CompleteOrder", 2, 441);
            Assert.AreEqual(276, Call(waits, "WinningMean", 2));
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
            Assert.AreEqual(132330, Best(11)); Assert.AreEqual(10065, Best(14)); Assert.AreEqual(0, Best(8));
            Set(stats, "levelRankingVersion", version - 1); Call(stats, "Normalize");
            Assert.AreEqual(0, Best(11)); Assert.AreEqual(0, Best(14));
        }
    }
}
