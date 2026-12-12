using System;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;

namespace HayChoriYPaty.Tests
{
    /// <summary>Persistence and payout regressions for the post-victory Chulengo choice.</summary>
    public sealed class StreetChulengoTests
    {
        private const BindingFlags PublicInstance = BindingFlags.Instance | BindingFlags.Public;
        private const BindingFlags AnyInstance = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
        private const BindingFlags PrivateInstance = BindingFlags.Instance | BindingFlags.NonPublic;
        private const BindingFlags StaticPublic = BindingFlags.Static | BindingFlags.Public;
        private const BindingFlags PrivateStatic = BindingFlags.Static | BindingFlags.NonPublic;

        private Type gameType, matchType;
        private GameObject host;
        private bool oldEditorInitialization;
        private string savedJson;
        private object capturedMatch;
        private bool persistSucceeds = true;
        private int persistCalls, failAtCall = -1, successfulMatchWrites;

        [SetUp]
        public void SetUp()
        {
            gameType = Runtime("StreetGame");
            matchType = Runtime("StreetMatchRecord");
            savedJson = null;
            capturedMatch = null;
            persistSucceeds = true;
            persistCalls = 0;
            failAtCall = -1;
            successfulMatchWrites = 0;
            oldEditorInitialization = (bool)gameType.GetField("AllowEditorTestInitialization", StaticPublic).GetValue(null);
            gameType.GetField("AllowEditorTestInitialization", StaticPublic).SetValue(null, false);
            host = new GameObject("Chulengo acceptance fixture");
        }

        [TearDown]
        public void TearDown()
        {
            if (host != null) UnityEngine.Object.DestroyImmediate(host);
            gameType.GetField("AllowEditorTestInitialization", StaticPublic).SetValue(null, oldEditorInitialization);
        }

        private static Type Runtime(string name) => Type.GetType("HayChoriYPaty." + name + ", Assembly-CSharp", true);
        private static object Read(object instance, string name) => instance.GetType().GetProperty(name, PublicInstance).GetValue(instance, null);
        private static object Field(object instance, string name) => instance.GetType().GetField(name, AnyInstance).GetValue(instance);
        private static void Put(object instance, string name, object value) => instance.GetType().GetField(name, AnyInstance).SetValue(instance, value);
        private static object Invoke(object instance, string name, params object[] args) => instance.GetType().GetMethod(name, PublicInstance).Invoke(instance, args);

        private Delegate PersistDelegate()
        {
            Type callback = typeof(Func<,,>).MakeGenericType(typeof(string), matchType, typeof(bool));
            MethodInfo generic = GetType().GetMethod(nameof(Persist), PrivateInstance).MakeGenericMethod(matchType);
            return Delegate.CreateDelegate(callback, this, generic);
        }

        private bool Persist<T>(string json, T match)
        {
            persistCalls++;
            bool success = persistSucceeds && persistCalls != failAtCall;
            if (success)
            {
                savedJson = json;
                if (match != null) { capturedMatch = match; successfulMatchWrites++; }
            }
            return success;
        }

        private static bool IsAbsentMatch(object match) => (bool)Runtime("StreetMatchRecord")
            .GetMethod("IsAbsent", BindingFlags.Static | BindingFlags.Public).Invoke(null, new[] { match });

        private object NewGame(string json = null)
        {
            object game = host.AddComponent(gameType);
            Assert.IsTrue((bool)gameType.GetMethod("ActivatePlayer", PublicInstance).Invoke(game, new object[] { json, PersistDelegate() }));
            return game;
        }

        // Fixture-only transition: this does not claim to simulate a real player victory.
        private void ForgeWonPhase(object game)
        {
            MarketPermitFixture.Provide(game);
            Assert.IsTrue((bool)Invoke(game, "TryStartRound"), "Start a normal, market-backed attempt before injecting the terminal phase.");
            object sim = Read(game, "Sim");
            Type phaseType = Runtime("RoundPhase");
            sim.GetType().GetProperty("Phase", AnyInstance).SetValue(sim, Enum.Parse(phaseType, "Won"), null);
            sim.GetType().GetProperty("Coins", AnyInstance).SetValue(sim, 10, null);
            sim.GetType().GetProperty("CoinsEarned", AnyInstance).SetValue(sim, 10, null);
            Assert.IsTrue((bool)Invoke(game, "ProcessRoundResult"), "Persist pending choice, not a final match.");
        }

        [Test]
        public void SevenEqualSectorsHaveSpecifiedMultipliersAndClampedBoundaries()
        {
            Type chulengo = Runtime("StreetChulengo");
            Assert.AreEqual(7, chulengo.GetField("SectorCount", StaticPublic).GetValue(null));
            MethodInfo multiplier = chulengo.GetMethod("MultiplierNumerator", StaticPublic);
            MethodInfo label = chulengo.GetMethod("MultiplierLabel", StaticPublic);
            var numerators = new int[7];
            var labels = new string[7];
            for (int i = 0; i < numerators.Length; i++)
            {
                numerators[i] = (int)multiplier.Invoke(null, new object[] { i });
                labels[i] = (string)label.Invoke(null, new object[] { numerators[i] });
            }
            // Plan C (2026-12-05): never below the ×1 of not spinning, at most ×2.
            CollectionAssert.AreEqual(new[] { 2, 2, 3, 4, 3, 2, 2 }, numerators);
            CollectionAssert.AreEqual(new[] { "×1", "×1", "×1.5", "×2", "×1.5", "×1", "×1" }, labels);
            MethodInfo at = chulengo.GetMethod("SectorAtPosition", StaticPublic);
            Assert.AreEqual(0, at.Invoke(null, new object[] { 0f }));
            Assert.AreEqual(0, at.Invoke(null, new object[] { 1f / 7f - .0001f }));
            Assert.AreEqual(1, at.Invoke(null, new object[] { 1f / 7f + .0001f }));
            Assert.AreEqual(6, at.Invoke(null, new object[] { 1f }));
            Assert.AreEqual(0, at.Invoke(null, new object[] { -1f }));
            Assert.AreEqual(6, at.Invoke(null, new object[] { 2f }));
            Assert.AreEqual(-1, at.Invoke(null, new object[] { float.NaN }));
            var scale = (Func<long, int, long>)Delegate.CreateDelegate(typeof(Func<long, int, long>),
                chulengo.GetMethod("ScaleCents", StaticPublic));
            Assert.AreEqual(151L, scale(101L, 3), "Odd cent values use deterministic floor rounding.");
            Assert.AreEqual(252L, scale(101L, 5), "The new half factor floors only a final half cent.");
            Assert.AreEqual(404L, scale(101L, 8));
            Assert.AreEqual(long.MaxValue - 3L, scale(long.MaxValue / 4L, 8));
            Assert.Throws<OverflowException>(() => scale(long.MaxValue / 4L + 1L, 8));
        }

        [Test]
        public void NeedleIsThreeTimesWiderAtBaseAndTapersToItsOriginalTip()
        {
            Type view = Runtime("StreetView");
            MethodInfo halfWidthAt = view.GetMethod("ChulengoNeedleHalfWidthAt", PrivateStatic);
            MethodInfo displayHeight = view.GetMethod("ChulengoNeedleDisplayHeight", PrivateStatic);
            Assert.IsNotNull(halfWidthAt);
            Assert.IsNotNull(displayHeight);

            float meterHeight = 500f;
            float oldDisplayHeight = Mathf.Max(10f, meterHeight * .16f);
            float newDisplayHeight = (float)displayHeight.Invoke(null, new object[] { meterHeight });
            float baseHalfWidth = (float)halfWidthAt.Invoke(null, new object[] { 0f });
            float middleHalfWidth = (float)halfWidthAt.Invoke(null, new object[] { .5f });
            float tipHalfWidth = (float)halfWidthAt.Invoke(null, new object[] { 1f });
            Assert.AreEqual((18f + 1.2f) * 3f, baseHalfWidth, .0001f);
            Assert.AreEqual((baseHalfWidth + 1.2f) * .5f, middleHalfWidth, .0001f);
            Assert.AreEqual(1.2f, tipHalfWidth, .0001f);
            Assert.AreEqual(oldDisplayHeight * 3f, newDisplayHeight, .0001f);
            Assert.AreEqual(19.2f / 64f * oldDisplayHeight * 3f,
                baseHalfWidth / 192f * newDisplayHeight, .0001f, "The base renders three times wider.");
            Assert.AreEqual(1.2f / 64f * oldDisplayHeight,
                tipHalfWidth / 192f * newDisplayHeight, .0001f, "The point keeps its former width.");
        }

        [Test]
        public void NeedleCompletesRoundTripAtTwiceItsCurrentSpeed()
        {
            Type chulengo = Runtime("StreetChulengo");
            MethodInfo atTime = chulengo.GetMethod("PositionAtTime", StaticPublic);

            Assert.AreEqual(0f, atTime.Invoke(null, new object[] { 0f }));
            Assert.AreEqual(.5f, (float)atTime.Invoke(null, new object[] { .35f }), .0001f,
                "The needle reaches the center in half the current sweep time.");
            Assert.AreEqual(1f, (float)atTime.Invoke(null, new object[] { .7f }), .0001f,
                "The left-to-right sweep takes .7 seconds instead of 1.4.");
            Assert.AreEqual(.5f, (float)atTime.Invoke(null, new object[] { 1.05f }), .0001f);
            Assert.AreEqual(0f, (float)atTime.Invoke(null, new object[] { 1.4f }), .0001f,
                "The full left-right-left cycle is 1.4 seconds, half its current duration.");
            Assert.AreEqual(0f, (float)atTime.Invoke(null, new object[] { 2.8f }), .0001f,
                "The faster motion still returns to its starting point after two current cycles.");
        }

        [Test]
        public void VictoryEscrowsRewardUntilCollectAndCannotAdvanceOrBuyDuringChoice()
        {
            object game = NewGame();
            object marketBeforeWin = Read(game, "Market");
            Put(Read(marketBeforeWin, "Data"), "balanceCents", 1_000_000L);
            ForgeWonPhase(game);
            Assert.IsTrue((bool)Read(game, "HasPendingChulengo"));
            Assert.IsTrue((bool)Read(game, "ShowChulengoResult"));
            Assert.IsNotNull(savedJson);
            Assert.IsNull(capturedMatch, "No finalized match may be emitted before the choice.");
            object save = JsonUtility.FromJson(savedJson, gameType.GetNestedType("SaveData", BindingFlags.Public));
            Assert.IsTrue(Field(save, "pendingVictoryMatch") != null);
            Assert.IsTrue(IsAbsentMatch(Field(save, "pendingMatch")), "No final outbox record may exist before choice.");
            object pendingStatistics = Field(save, "statistics");
            Assert.AreEqual(0L, Field(pendingStatistics, "wins"));
            Assert.AreEqual(0L, Field(pendingStatistics, "attemptsFinished"));
            long baseReward = (long)Read(game, "ChulengoBaseRewardCents");
            Assert.Greater(baseReward, 0L);
            object market = Read(game, "Market");
            long balance = (long)Read(market, "BalanceCents");
            Assert.AreEqual(1_000_000L, balance, "Escrowing this turn's reward must leave prior bank untouched.");
            Assert.IsFalse((bool)Read(game, "CanStartRound"));
            Assert.IsFalse((bool)Invoke(game, "TryStartRound"));
            Assert.IsFalse((bool)Invoke(game, "SelectLevel", 0));
            Assert.IsFalse((bool)Invoke(game, "TryBuyIngredient", 0, 1, 999L));

            Assert.IsTrue((bool)Invoke(game, "TryCollectVictoryReward"));
            Assert.IsFalse((bool)Read(game, "HasPendingChulengo"));
            Assert.IsNotNull(capturedMatch);
            Assert.AreEqual(baseReward, Read(game, "ChulengoFinalRewardCents"));
            Assert.IsFalse((bool)Invoke(game, "TryCollectVictoryReward"), "A victory may be claimed once only.");
            Assert.IsFalse((bool)Invoke(game, "TryMultiplyVictoryReward", 3));
        }

        [Test]
        public void MultiplierOutcomeRemainsEscrowedUntilItsFinalCollectAction()
        {
            object game = NewGame();
            object market = Read(game, "Market");
            Put(Read(market, "Data"), "balanceCents", 1_000_000L);
            ForgeWonPhase(game);

            long originalBalance = (long)Read(market, "BalanceCents");
            long baseReward = (long)Read(game, "ChulengoBaseRewardCents");
            const float x4Position = .5f; // center sector: ×2 under Plan C (2026-12-05)
            Assert.IsTrue((bool)Invoke(game, "TrySelectVictoryRewardMultiplierAtPosition", x4Position));
            Assert.IsTrue((bool)Read(game, "HasPendingChulengo"), "Stopping the needle must not pay before the player presses COBRAR.");
            Assert.IsTrue((bool)Read(game, "ChulengoChoiceLocked"));
            Assert.AreEqual(3, Read(game, "ChulengoSelectedSector"));
            Assert.AreEqual(baseReward * 2L, Read(game, "ChulengoFinalRewardCents"));
            Assert.AreEqual(originalBalance, Read(market, "BalanceCents"), "The multiplied amount stays in escrow until collection.");
            Assert.IsNull(capturedMatch, "No finalized match/outbox record is emitted before COBRAR.");

            object persistedSave = JsonUtility.FromJson(savedJson, gameType.GetNestedType("SaveData", BindingFlags.Public));
            object persistedResult = Field(Field(persistedSave, "market"), "lastResult");
            Assert.IsTrue(Field(persistedResult, "chulengoPending") is bool && (bool)Field(persistedResult, "chulengoPending"));
            Assert.AreEqual(x4Position, Field(persistedResult, "chulengoNeedlePosition"));
            Assert.IsTrue((bool)Invoke(game, "TryCollectSelectedVictoryReward"));
            Assert.IsFalse((bool)Read(game, "HasPendingChulengo"));
            Assert.AreEqual(originalBalance + baseReward * 2L, Read(market, "BalanceCents"));
            Assert.IsNotNull(capturedMatch);
            Assert.AreEqual(baseReward * 2L, Field(capturedMatch, "rewardCents"));
        }

        [Test]
        public void EachSectorPaysItsNewMultiplierOnce()
        {
            int[] numerators = { 2, 2, 3, 4, 3, 2, 2 };
            foreach (int sector in new[] { 0, 1, 2, 3, 4, 5, 6 })
            {
                GameObject isolated = new GameObject("Chulengo sector " + sector);
                object game = isolated.AddComponent(gameType);
                Assert.IsTrue((bool)gameType.GetMethod("ActivatePlayer", PublicInstance).Invoke(game,
                    new object[] { null, PersistDelegate() }));
                Put(Read(Read(game, "Market"), "Data"), "balanceCents", 1_000_000L);
                ForgeWonPhase(game);
                long baseReward = (long)Read(game, "ChulengoBaseRewardCents");
                long expected = baseReward * numerators[sector] / 2L;
                object market = Read(game, "Market");
                long oldBank = (long)Read(market, "BalanceCents");
                Assert.IsTrue((bool)Invoke(game, "TryMultiplyVictoryReward", sector));
                Assert.AreEqual(sector, Read(game, "ChulengoSelectedSector"));
                Assert.AreEqual(expected, Read(game, "ChulengoFinalRewardCents"));
                Assert.IsFalse((bool)Invoke(game, "TryMultiplyVictoryReward", (sector + 1) % 7));
                Assert.IsFalse((bool)Invoke(game, "TryCollectVictoryReward"));
                Assert.AreEqual(oldBank + expected, Read(market, "BalanceCents"));
                Assert.AreEqual(expected, Field(capturedMatch, "rewardCents"));
                Assert.AreEqual(expected, (long)Field(capturedMatch, "halfSalesRewardCents") +
                    (long)Field(capturedMatch, "leftoverBonusCents") + (long)Field(capturedMatch, "progressionBonusCents"));
                object statistics = Field(Field(game, "save"), "statistics");
                Assert.AreEqual(1L, (long)Field(statistics, "wins"), "The won match is recorded once after the choice.");
                Assert.AreEqual(1L, ((long[])Field(statistics, "winsByLevel"))[0]);
                UnityEngine.Object.DestroyImmediate(isolated);
            }
        }

        [TestCase(0, 0)]
        [TestCase(3, 4)]
        public void OldLockedChoiceKeepsItsSavedMultiplierThroughCollectAndReload(int sector, int oldNumerator)
        {
            object game = NewGame();
            Put(Read(Read(game, "Market"), "Data"), "balanceCents", 1_000_000L);
            ForgeWonPhase(game);
            long oldBank = (long)Read(Read(game, "Market"), "BalanceCents");
            long expected = (long)Read(game, "ChulengoBaseRewardCents") * oldNumerator / 2L;
            float position = (sector + .5f) / 7f;
            Assert.IsTrue((bool)Invoke(game, "TrySelectVictoryRewardMultiplierAtPosition", position));
            object snapshot = JsonUtility.FromJson(savedJson, gameType.GetNestedType("SaveData", BindingFlags.Public));
            Put(Field(Field(snapshot, "market"), "lastResult"), "chulengoMultiplierNumerator", oldNumerator);

            UnityEngine.Object.DestroyImmediate(host);
            host = new GameObject("Previously locked Chulengo");
            game = NewGame(JsonUtility.ToJson(snapshot));
            Assert.IsTrue((bool)Read(game, "ChulengoChoiceLocked"));
            Assert.AreEqual(sector, Read(game, "ChulengoSelectedSector"));
            Assert.AreEqual(oldNumerator, Read(game, "ChulengoSelectedMultiplierNumerator"));
            Assert.AreEqual(expected, Read(game, "ChulengoFinalRewardCents"));
            Assert.IsFalse((bool)Invoke(game, "TrySelectVictoryRewardMultiplierAtPosition", .95f));
            Assert.IsTrue((bool)Invoke(game, "TryCollectSelectedVictoryReward"));
            Assert.AreEqual(expected, Field(capturedMatch, "rewardCents"));
            Assert.AreEqual(0L, Read(game, "TicketBalance"), "Plan D: a normal victory pays only coins.");

            string collected = savedJson;
            UnityEngine.Object.DestroyImmediate(host);
            host = new GameObject("Previously collected Chulengo");
            game = NewGame(collected);
            Assert.AreEqual(oldBank + expected, Read(Read(game, "Market"), "BalanceCents"));
            Assert.IsFalse((bool)Read(game, "HasPendingChulengo"));
            Assert.AreEqual(0L, Read(game, "TicketBalance"));
        }

        [Test]
        public void ExactNeedlePositionIsFrozenInsteadOfSnappingToSectorCenter()
        {
            object game = NewGame();
            ForgeWonPhase(game);
            const float position = .467f;
            Assert.IsTrue((bool)Invoke(game, "TryMultiplyVictoryRewardAtPosition", position));
            Assert.AreEqual(3, Read(game, "ChulengoSelectedSector"));
            Assert.AreEqual(position, (float)Read(game, "ChulengoSelectedPosition"), .000001f);
            string snapshot = savedJson;
            UnityEngine.Object.DestroyImmediate(host);
            host = new GameObject("Chulengo precise needle reload");
            object reloaded = NewGame(snapshot);
            Assert.AreEqual(position, (float)Read(reloaded, "ChulengoSelectedPosition"), .000001f);
            Assert.IsFalse((bool)Invoke(reloaded, "TryMultiplyVictoryRewardAtPosition", .9f));
        }

        [Test]
        public void FailedFinalPersistenceRetriesSameLockedChoiceOnly()
        {
            object game = NewGame();
            ForgeWonPhase(game);
            failAtCall = persistCalls + 2; // Lock save succeeds; only the final claim commit fails.
            Assert.IsFalse((bool)Invoke(game, "TryMultiplyVictoryReward", 3));
            Assert.IsTrue((bool)Read(game, "ChulengoChoiceLocked"));
            Assert.AreEqual(3, Read(game, "ChulengoSelectedSector"));
            long frozen = (long)Read(game, "ChulengoFinalRewardCents");
            Assert.IsFalse((bool)Invoke(game, "TryMultiplyVictoryReward", 0));
            Assert.AreEqual(frozen, Read(game, "ChulengoFinalRewardCents"));
            Assert.AreEqual(0, successfulMatchWrites, "Rejected final persistence must not acknowledge a match.");
            failAtCall = -1;
            Assert.IsTrue((bool)Invoke(game, "TryMultiplyVictoryReward", 3));
            Assert.IsFalse((bool)Read(game, "HasPendingChulengo"));
            Assert.IsNotNull(capturedMatch);
            Assert.AreEqual(1, successfulMatchWrites, "Retry may acknowledge the final match only once.");
        }

        [Test]
        public void PendingChoiceSurvivesReloadAndLatestLevelHasNoNextLevel()
        {
            object game = NewGame();
            ForgeWonPhase(game);
            string pending = savedJson;
            UnityEngine.Object.DestroyImmediate(host);
            host = new GameObject("Chulengo reload fixture");
            object reloaded = NewGame(pending);
            Assert.IsTrue((bool)Read(reloaded, "ShowChulengoResult"));
            Assert.IsFalse((bool)Read(reloaded, "CanStartRound"));
            Assert.IsFalse((bool)Invoke(reloaded, "TryStartRound"));
            Assert.IsTrue((bool)Invoke(reloaded, "TryCollectVictoryReward"));
            Assert.IsFalse((bool)Read(reloaded, "HasPendingChulengo"));

            UnityEngine.Object.DestroyImmediate(host);
            host = new GameObject("Chulengo latest level fixture");
            object latest = NewGame();
            object save = Field(latest, "save");
            Type simulationType = Runtime("StreetSimulation");
            int[] campaignOrder = (int[])simulationType.GetField("CampaignOrder", StaticPublic).GetValue(null);
            // The campaign now closes with Peregrinación (a Tower Defense run that is not market-backed), so the
            // latest market-backed level is the last traditional one; its successor stays locked in this fixture.
            int latestCampaignLevel = -1;
            for (int position = campaignOrder.Length - 1; position >= 0 && latestCampaignLevel < 0; position--)
                if (!(bool)simulationType.GetMethod("IsTowerDefenseLevel", StaticPublic).Invoke(null, new object[] { campaignOrder[position] }))
                    latestCampaignLevel = campaignOrder[position];
            ((bool[])Field(save, "unlockedLevelIds"))[latestCampaignLevel] = true;
            Assert.IsTrue((bool)Invoke(latest, "SelectLevel", latestCampaignLevel));
            object latestData = Read(Read(latest, "Market"), "Data");
            // Test-only inventory fixture satisfies the last level's shared-recipe stock gate.
            Put(latestData, "stockUnits", new int[] { 10000, 10000, 10000, 10000, 10000, 10000, 10000, 10000, 10000, 10000 });
            ForgeWonPhase(latest);
            Assert.AreEqual(latestCampaignLevel, Read(latest, "SelectedLevel"));
            Assert.IsFalse((bool)Invoke(latest, "NextLevel"));
            Assert.IsTrue((bool)Invoke(latest, "TryCollectVictoryReward"));
        }
    }
}
