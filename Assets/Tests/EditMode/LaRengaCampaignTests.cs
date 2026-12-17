using System;
using System.Reflection;
using System.Collections.Generic;
using System.IO;
using System.Collections;
using System.Runtime.ExceptionServices;
using NUnit.Framework;
using UnityEngine;

namespace HayChoriYPaty.Tests
{
    public sealed class LaRengaCampaignTests
    {
        private const BindingFlags PublicStatic = BindingFlags.Public | BindingFlags.Static;
        private const BindingFlags NonPublicStatic = BindingFlags.NonPublic | BindingFlags.Static;

        private static Type RuntimeType(string name) => Type.GetType("HayChoriYPaty." + name + ", Assembly-CSharp", true);
        private static void Set(object instance, string name, object value) => instance.GetType().GetField(name).SetValue(instance, value);
        private static object Get(object instance, string name) => instance.GetType().GetField(name).GetValue(instance);
        private static object ReadProperty(object instance, string name) => instance.GetType().GetProperty(name, AnyInstance).GetValue(instance, null);
        private const BindingFlags AnyInstance = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
        private readonly List<GameObject> hosts = new List<GameObject>();
        private int persistedMatchCount;
        private object persistedMatch;
        private string persistedMatchSnapshot;
        private bool rejectNextMatch;
        private string rejectedAttemptId;
        private object durableRepository;
        private static void SetField(object instance, string name, object value) => instance.GetType().GetField(name, AnyInstance).SetValue(instance, value);
        private static object Field(object instance, string name) => instance.GetType().GetField(name, AnyInstance).GetValue(instance);
        private static object Invoke(object instance, string name, params object[] args) => instance.GetType().GetMethod(name, BindingFlags.Instance | BindingFlags.Public).Invoke(instance, args);
        private static object InvokeAny(object instance, string name, params object[] args) => instance.GetType().GetMethod(name, AnyInstance).Invoke(instance, args);
        private bool Persist<T>(string json, T match)
        {
            if (match != null && rejectNextMatch)
            {
                rejectNextMatch = false;
                rejectedAttemptId = (string)Get(match, "attemptId");
                return false;
            }
            if (durableRepository != null && !(bool)RepoType.GetMethod("Commit").Invoke(durableRepository, new object[] { json, match }))
                return false;
            if (match != null)
            {
                persistedMatchCount++;
                persistedMatch = match;
                persistedMatchSnapshot = json;
            }
            return true;
        }
        private Delegate PersistDelegate(Type recordType)
        {
            Type callback = typeof(Func<,,>).MakeGenericType(typeof(string), recordType, typeof(bool));
            MethodInfo generic = GetType().GetMethod(nameof(Persist), BindingFlags.Instance | BindingFlags.NonPublic).MakeGenericMethod(recordType);
            return Delegate.CreateDelegate(callback, this, generic);
        }
        private object NewGame(string json)
        {
            Type type = RuntimeType("StreetGame");
            var host = new GameObject("La Renga campaign test"); hosts.Add(host);
            object game = host.AddComponent(type);
            Assert.IsTrue((bool)Invoke(game, "ActivatePlayer", json, PersistDelegate(RuntimeType("StreetMatchRecord"))));
            return game;
        }
        private static Type RepoType => Type.GetType("HayChoriYPaty.Cloud.PlayerLocalRepository, Assembly-CSharp", true);
        private static object NewRepository(string root, string uid) => Activator.CreateInstance(RepoType, root, uid);
        private static object RepoState(object repo) => RepoType.GetProperty("State").GetValue(repo, null);
        private static IList Pending(object repo) => (IList)Field(RepoState(repo), "pending");
        private static object OperationField(object operation, string name) => operation.GetType().GetField(name).GetValue(operation);
        private static bool Commit(object repo, string snapshot) => (bool)RepoType.GetMethod("Commit").Invoke(repo, new object[] { snapshot, null });
        private static string HashSnapshot(string snapshot) => (string)RepoType.GetMethod("Hash", PublicStatic).Invoke(null, new object[] { snapshot });
        private static void ValidateSnapshot(string json)
        {
            try { RepoType.GetMethod("ValidateSnapshot", PublicStatic).Invoke(null, new object[] { json }); }
            catch (TargetInvocationException error) when (error.InnerException != null)
            { ExceptionDispatchInfo.Capture(error.InnerException).Throw(); }
        }
        [SetUp] public void ResetPersistenceProbe()
        {
            persistedMatchCount = 0;
            persistedMatch = null;
            persistedMatchSnapshot = null;
            rejectNextMatch = false;
            rejectedAttemptId = null;
        }

        [TearDown] public void TearDown()
        {
            ForceFigurita(0);
            durableRepository = null;
            foreach (var host in hosts) if (host != null) UnityEngine.Object.DestroyImmediate(host);
            hosts.Clear();
        }

        [Test]
        public void CampaignOrderAppendsLaRengaBeforeUnchangedTraditionalIds()
        {
            Type simulation = RuntimeType("StreetSimulation");
            Assert.AreEqual(new[] { 0, 1, 9, 2, 12, 3, 13, 11, 4, 5, 10, 6, 7, 14, 8 },
                simulation.GetField("CampaignOrder", PublicStatic).GetValue(null));
            Assert.AreEqual(15, ((string[])simulation.GetField("LevelNames", PublicStatic).GetValue(null)).Length);
            Assert.AreEqual(13, simulation.GetField("LaRengaTowerDefenseCampaignLevelId", PublicStatic).GetRawConstantValue());
            Assert.IsTrue((bool)simulation.GetMethod("IsTowerDefenseLevel", PublicStatic).Invoke(null, new object[] { 13 }));
        }

        [Test]
        public void V7MigrationCopiesOldBitsAndUnlocksLaRengaForLaterCampaignAccessOrRedondosVictory()
        {
            Type game = RuntimeType("StreetGame");
            Type saveType = game.GetNestedType("SaveData", BindingFlags.Public);
            Type statsType = RuntimeType("StreetPlayerStatistics");
            MethodInfo migrate = game.GetMethod("MigrateSaveData", NonPublicStatic);

            var later = Activator.CreateInstance(saveType);
            Set(later, "version", 7);
            var priorBits = new bool[13]; priorBits[0] = true; priorBits[4] = true; priorBits[10] = true;
            Set(later, "unlockedLevelIds", priorBits);
            var stats = Activator.CreateInstance(statsType); Set(later, "statistics", stats);
            object migrated = migrate.Invoke(null, new[] { later });
            Assert.AreEqual(9, Get(migrated, "version"));
            var expanded = (bool[])Get(migrated, "unlockedLevelIds");
            Assert.AreEqual(15, expanded.Length);
            Assert.IsTrue(expanded[4]); Assert.IsTrue(expanded[10]); Assert.IsTrue(expanded[13]);
            Assert.IsTrue(ReferenceEquals(migrated, migrate.Invoke(null, new[] { migrated })), "Migration must be idempotent.");

            var won = Activator.CreateInstance(saveType);
            Set(won, "version", 7);
            var noLaterBits = new bool[13]; noLaterBits[0] = true; Set(won, "unlockedLevelIds", noLaterBits);
            var wonStats = Activator.CreateInstance(statsType); var wins = new long[13]; wins[10] = 1;
            Set(wonStats, "winsByLevel", wins); Set(won, "statistics", wonStats);
            migrated = migrate.Invoke(null, new[] { won });
            Assert.IsTrue(((bool[])Get(migrated, "unlockedLevelIds"))[13]);
        }

        [Test]
        public void LegacyPendingTraditionalRedondosResultDoesNotUnlockLaRenga()
        {
            Type game = RuntimeType("StreetGame");
            Type saveType = game.GetNestedType("SaveData", BindingFlags.Public);
            object save = Activator.CreateInstance(saveType);
            Set(save, "version", 7);
            var bits = new bool[13]; bits[0] = true; Set(save, "unlockedLevelIds", bits);
            Set(save, "hasLegacyTraditionalLosRedondosResult", true);
            Set(save, "legacyTraditionalLosRedondosPendingAttemptId", "legacy-token");
            Type recordType = RuntimeType("StreetMatchRecord");
            object pending = Activator.CreateInstance(recordType);
            Set(pending, "level", 10); Set(pending, "won", true); Set(pending, "attemptId", "legacy-token");
            Set(save, "pendingVictoryMatch", pending);
            object migrated = game.GetMethod("MigrateSaveData", NonPublicStatic).Invoke(null, new[] { save });
            Assert.IsFalse(((bool[])Get(migrated, "unlockedLevelIds"))[13]);
        }

        [Test]
        public void LocalSnapshotValidatorAcceptsV7AndV8CampaignArrayShapesWithoutChangingEnvelope()
        {
            Assert.DoesNotThrow(() => ValidateSnapshot("{\"version\":7,\"unlockedLevel\":0,\"unlockedLevelIds\":[true,false,false,false,false,false,false,false,false,false,false,false,false]}"));
            Assert.DoesNotThrow(() => ValidateSnapshot("{\"version\":8,\"unlockedLevel\":0,\"unlockedLevelIds\":[true,false,false,false,false,false,false,false,false,false,false,false,false,false]}"));
            Assert.Throws<InvalidDataException>(() => ValidateSnapshot("{\"version\":7,\"unlockedLevel\":0,\"unlockedLevelIds\":[true,false,false,false,false,false,false,false,false,false,false,false,false,false]}"));
        }

        private static string NewCampaignSave(int unlockedId)
        {
            Type gameType = RuntimeType("StreetGame");
            Type saveType = gameType.GetNestedType("SaveData", BindingFlags.Public);
            object save = Activator.CreateInstance(saveType);
            Set(save, "version", 8); Set(save, "unlockedLevel", 10);
            var unlocked = new bool[14]; unlocked[0] = true; unlocked[unlockedId] = true;
            Set(save, "unlockedLevelIds", unlocked);
            Type ticketsType = RuntimeType("StreetTicketData");
            object tickets = Activator.CreateInstance(ticketsType);
            Set(tickets, "migrationApplied", true); Set(tickets, "balance", 0L);
            Set(tickets, "totalEarned", 0L); Set(tickets, "totalSpent", 0L); Set(save, "tickets", tickets);
            Type marketType = RuntimeType("StreetMarketData");
            object market = Activator.CreateInstance(marketType);
            Set(market, "balanceCents", 1_000_000L); Set(market, "stockUnits", new int[10]);
            Set(market, "kitGranted", true); Set(market, "initializedUnlockedLevel", 10); Set(save, "market", market);
            return JsonUtility.ToJson(save);
        }

        [TestCase(9, 2, "Camioneros-PlazaDeMayo")]
        [TestCase(13, 11, "LaRenga-AutodromoBuenosAires")]
        [TestCase(10, 6, "LosRedondos-Tandil")]
        public void FinishedTowerDefenseBonusUnlocksNextLevelWithoutVictory(int bonusId, int nextNormalId, string resource)
        {
            object game = NewGame(NewCampaignSave(bonusId));
            Assert.IsFalse((bool)Invoke(game, "IsLevelUnlocked", nextNormalId));
            Assert.IsTrue((bool)Invoke(game, "SelectLevel", bonusId));
            MarketPermitFixture.Provide(game);
            Assert.IsTrue((bool)Invoke(game, "TryStartTowerDefenseRound"));

            var layout = new LosRedondosRightLayoutTests();
            object mode = null;
            try
            {
                mode = layout.CreateLiveTowerDefenseMode(resource, 960f, out _, out _);
                Invoke(mode, "Begin");
                Assert.IsTrue((bool)Invoke(game, "AttachTowerDefenseRuntime", mode));
                // Fund the fixture so each available specialty can take part; the live wave and
                // actual service/escape paths are unchanged. Do not seed scores or force a result.
                SetField(mode, "coins", 1000);
                Type roleType = RuntimeType("StreetWorkerRole");
                foreach (string role in new[] { "Parrillero", "Cocacolero", "ParrilleroPremium", "Fernetero", "Mozo" })
                    Invoke(mode, "TryHireAtPost", Enum.Parse(roleType, role));
                for (int i = 0; i < 12000 && ReadProperty(mode, "Phase").ToString() == "Playing"; i++)
                    Invoke(mode, "Step", .05f);

                Assert.AreEqual("Finished", ReadProperty(mode, "Phase").ToString());
                Assert.IsTrue((bool)ReadProperty(mode, "HasLost"), "The live round must end without victory.");
                int orders = (int)ReadProperty(mode, "OrdersCompleted");
                int milliseconds = (int)ReadProperty(mode, "RankedElapsedMilliseconds");
                Assert.Greater(orders, 0);
                Assert.Greater(milliseconds, 0);

                if (bonusId == 9)
                {
                    object market = ReadProperty(game, "Market");
                    Set(ReadProperty(market, "Data"), "balanceCents", 0L);
                    rejectNextMatch = true;
                    Assert.IsFalse((bool)Invoke(game, "CompleteTowerDefenseRound", mode));
                    Assert.IsFalse((bool)Invoke(game, "IsLevelUnlocked", nextNormalId),
                        "Progression must not escape a rejected terminal save.");
                    Assert.AreEqual(0, persistedMatchCount);
                    Assert.IsNotEmpty(rejectedAttemptId);
                }

                Assert.IsTrue((bool)Invoke(game, "CompleteTowerDefenseRound", mode));
                Assert.IsTrue((bool)Invoke(game, "IsLevelUnlocked", nextNormalId));
                Assert.AreEqual(1, persistedMatchCount);
                Assert.AreEqual("lost", Get(persistedMatch, "result"));
                Assert.AreEqual(orders, Get(persistedMatch, "ordersCompleted"));
                Assert.AreEqual(2, Get(persistedMatch, "levelRankingVersion"));
                Assert.AreEqual(milliseconds, Get(persistedMatch, "levelRankingMilliseconds"));
                if (bonusId == 9)
                {
                    Assert.AreEqual(rejectedAttemptId, Get(persistedMatch, "attemptId"));
                    // Plan D (2026-12-06): a finished TD loss pays no coins and no unlock allowance.
                    Assert.Greater((long)Get(persistedMatch, "grossSalesCents"), 0L);
                    Assert.AreEqual(0L, Get(persistedMatch, "halfSalesRewardCents"));
                    Assert.AreEqual(0L, Get(persistedMatch, "progressionBonusCents"));
                    Assert.AreEqual(0L, Get(persistedMatch, "leftoverBonusCents"));
                    Assert.AreEqual(0L, Get(persistedMatch, "rewardCents"));
                    Assert.AreEqual(0L, ReadProperty(ReadProperty(game, "Market"), "BalanceCents"));
                }
                Assert.IsFalse((bool)ReadProperty(game, "HasPendingChulengo"));
                // Plan D: the finished loss pays tickets for its active time, once, in the same snapshot.
                object ledger = Field(Field(game, "save"), "tickets");
                Assert.AreEqual(Get(persistedMatch, "attemptId"), Get(ledger, "lastTowerDefenseAttemptId"));
                Assert.AreEqual(Get(ledger, "lastTowerDefenseAwardedTickets"), ReadProperty(game, "TicketBalance"));
                Assert.IsFalse((bool)Invoke(game, "ProcessRoundResult"), "A settled bonus cannot publish its receipt again.");
                Assert.AreEqual(1, persistedMatchCount);

                // The same atomic snapshot that contains the ranking must carry the new access bit.
                object restarted = NewGame(persistedMatchSnapshot);
                Assert.IsTrue((bool)Invoke(restarted, "IsLevelUnlocked", nextNormalId));
                object stats = ReadProperty(restarted, "PlayerStatistics");
                Assert.AreEqual(0L, ((long[])Get(stats, "winsByLevel"))[bonusId]);
                Assert.AreEqual(1L, ((long[])Get(stats, "lossesByLevel"))[bonusId]);
                Assert.AreEqual(orders, ((int[])Get(stats, "towerDefenseBestOrdersByLevel"))[bonusId]);
                Assert.AreEqual(milliseconds, ((int[])Get(stats, "towerDefenseBestMillisecondsByLevel"))[bonusId]);
                Assert.AreEqual(Get(ledger, "lastTowerDefenseAwardedTickets"), ReadProperty(restarted, "TicketBalance"),
                    "The tickets of the finished loss are part of the same durable snapshot.");
                Assert.IsTrue((bool)Invoke(game, "ReturnToLevels"));
                Assert.IsTrue((bool)Invoke(game, "SelectLevel", nextNormalId), "The next normal level opens from the selector.");
                Assert.AreEqual(1, persistedMatchCount);
            }
            finally
            {
                if (mode != null) Invoke(mode, "Stop");
                layout.TearDown();
            }
        }

        [Test]
        public void AbandoningTowerDefenseBonusDoesNotUnlockNextLevel()
        {
            object game = NewGame(NewCampaignSave(9));
            Assert.IsFalse((bool)Invoke(game, "IsLevelUnlocked", 2));
            Assert.IsTrue((bool)Invoke(game, "SelectLevel", 9));
            MarketPermitFixture.Provide(game);
            Assert.IsTrue((bool)Invoke(game, "TryStartTowerDefenseRound"));

            var layout = new LosRedondosRightLayoutTests();
            object mode = null;
            try
            {
                mode = layout.CreateLiveTowerDefenseMode("Camioneros-PlazaDeMayo", 960f, out _, out _);
                Invoke(mode, "Begin");
                Assert.IsTrue((bool)Invoke(game, "AttachTowerDefenseRuntime", mode));
                Assert.AreEqual("Playing", ReadProperty(mode, "Phase").ToString());

                Assert.IsTrue((bool)Invoke(game, "ExitTowerDefenseRound", mode));
                Assert.IsFalse((bool)Invoke(game, "IsLevelUnlocked", 2));
                Assert.AreEqual(1, persistedMatchCount);
                Assert.AreEqual(true, Get(persistedMatch, "abandoned"));
                Assert.AreEqual(0, Get(persistedMatch, "levelRankingVersion"));
                Assert.AreEqual(0L, ReadProperty(game, "TicketBalance"));
            }
            finally
            {
                if (mode != null) Invoke(mode, "Stop");
                layout.TearDown();
            }
        }

        private void WinDefenseRound(object game, int levelId)
        {
            Assert.IsTrue((bool)Invoke(game, "SelectLevel", levelId));
            MarketPermitFixture.Provide(game);
            Assert.IsTrue((bool)Invoke(game, "TryStartTowerDefenseRound"));
            object sim = ReadProperty(game, "Sim");
            int[] deliveries = levelId == 10 ? new[] { 18, 15, 13, 0, 11, 0, 17 } : new[] { 1, 0, 0, 0, 0, 0, 0 };
            int[] workers = (int[])ReadProperty(sim, "WorkerCountsByRole");
            if (levelId == 10)
            {
                Assert.IsFalse((bool)Invoke(game, "IsLevelUnlocked", 11));
                // 2026-11-24: Los Redondos sells Racing's seven products (Fernet included), so no product is outside its menu any more.
            }
            Assert.IsTrue((bool)InvokeAny(sim, "ImportTowerDefenseState", 240f, 600, 250, 1, workers,
                deliveries, levelId == 10 ? 60 : 8, levelId == 10 ? 60 : 7, true, true));
            Assert.IsTrue((bool)Invoke(game, "ProcessRoundResult"));
            Assert.IsFalse((bool)ReadProperty(game, "HasPendingChulengo"), "Plan D: Tower Defense pays tickets, not a Chulengo.");
        }

        /// <summary>Makes the Tower Defense figurita deterministic (numerator over 2); 0 restores the random draw.</summary>
        private static void ForceFigurita(int numerator) => RuntimeType("StreetTowerDefenseTickets")
            .GetField("DrawOverrideForTesting", NonPublicStatic).SetValue(null, numerator == 0 ? null : (Func<int>)(() => numerator));

        [Test]
        public void CompletingRedondosThenLaRengaUnlocksSuccessorsAndRetriesCannotDuplicateRewards()
        {
            object game = NewGame(NewCampaignSave(10));
            Assert.AreEqual(0L, ReadProperty(game, "TicketBalance"));
            ForceFigurita(2); // común ×1
            WinDefenseRound(game, 10);
            // Current chain: Ferro -> La Renga -> Huracán -> (a star there) -> Independiente -> Racing -> Los Redondos -> San Lorenzo ... Boca -> Peregrinación.
            Assert.IsTrue((bool)Invoke(game, "IsLevelUnlocked", 6), "A settled ID10 victory must unlock San Lorenzo ID6.");
            Assert.IsFalse((bool)Invoke(game, "TryCollectVictoryReward"));
            Assert.IsFalse((bool)Invoke(game, "ProcessRoundResult"));
            // Plan D (2026-12-06): 4:00 of play = 1 ticket, 1:30 carried to the next finished Defense.
            Assert.AreEqual(1L, ReadProperty(game, "TicketBalance"));
            Assert.AreEqual(1, persistedMatchCount);
            Assert.AreEqual(1L, ((long[])Field(Field(Field(game, "save"), "statistics"), "winsByLevel"))[10]);

            ((bool[])Field(Field(game, "save"), "unlockedLevelIds"))[13] = true; // the real route reaches it from Ferro, covered elsewhere
            WinDefenseRound(game, 13);
            Assert.IsTrue((bool)Invoke(game, "IsLevelUnlocked", 11), "A settled ID13 victory must unlock Huracán ID11.");
            Assert.IsFalse((bool)Invoke(game, "TryCollectVictoryReward"));
            Assert.IsFalse((bool)Invoke(game, "ProcessRoundResult"));
            Assert.AreEqual(3L, ReadProperty(game, "TicketBalance"), "1:30 carried + 4:00 = 2 more tickets, paid once.");
            Assert.AreEqual(2, persistedMatchCount);
            var wins = (long[])Field(Field(Field(game, "save"), "statistics"), "winsByLevel");
            Assert.AreEqual(1L, wins[10]); Assert.AreEqual(1L, wins[13]);
        }

        [Test]
        public void V7MigrationPreservesProgressAndEconomyAndDoesNotInferUnlockFromLegacyFrontierAlone()
        {
            Type gameType = RuntimeType("StreetGame");
            Type saveType = gameType.GetNestedType("SaveData", BindingFlags.Public);
            object save = Activator.CreateInstance(saveType);
            Set(save, "version", 7); Set(save, "unlockedLevel", 10); Set(save, "coins", 731); Set(save, "staff", 4);
            Set(save, "speed", 3); Set(save, "price", 8.5f); Set(save, "prices", new[] { 8f, 9f, 10f, 11f, 12f, 13f, 14f });
            var prior = new bool[13]; prior[0] = true; prior[3] = true; Set(save, "unlockedLevelIds", prior);
            object market = Activator.CreateInstance(RuntimeType("StreetMarketData"));
            Set(market, "balanceCents", 987654L); Set(market, "stockUnits", new[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 });
            var sales = new long[13]; sales[3] = 654321L; Set(market, "highestRecognizedSalesByLevel", sales);
            var bonuses = new bool[13]; bonuses[3] = true; Set(market, "bonusPaidByLevel", bonuses); Set(save, "market", market);
            object tickets = Activator.CreateInstance(RuntimeType("StreetTicketData"));
            Set(tickets, "balance", 14L); Set(tickets, "totalEarned", 20L); Set(tickets, "totalSpent", 6L);
            Set(tickets, "pendingWorkersByRole", new long[] { 1, 2, 0, 0, 0 }); Set(tickets, "migrationApplied", true); Set(save, "tickets", tickets);
            object stats = Activator.CreateInstance(RuntimeType("StreetPlayerStatistics"));
            var oldWins = new long[13]; oldWins[3] = 2; Set(stats, "winsByLevel", oldWins);
            var oldLosses = new long[13]; oldLosses[3] = 4; Set(stats, "lossesByLevel", oldLosses);
            var oldTimes = new float[13]; oldTimes[3] = 45.5f; Set(stats, "bestWinTimeByLevel", oldTimes);
            var oldGross = new long[13]; oldGross[3] = 12345L; Set(stats, "bestGrossCentsByLevel", oldGross);
            var oldUnits = new long[13]; oldUnits[3] = 77; Set(stats, "bestUnitsSoldByLevel", oldUnits); Set(stats, "wins", 12L);
            Set(save, "statistics", stats);

            MethodInfo migrate = gameType.GetMethod("MigrateSaveData", NonPublicStatic);
            object migrated = migrate.Invoke(null, new[] { save });
            var unlocked = (bool[])Get(migrated, "unlockedLevelIds");
            Assert.IsTrue(unlocked[0]); Assert.IsTrue(unlocked[3]); Assert.IsFalse(unlocked[13], "Legacy frontier=10 alone is not a valid ID10 TD win.");
            var copiedBits = new bool[13]; Array.Copy(unlocked, copiedBits, copiedBits.Length);
            CollectionAssert.AreEqual(prior, copiedBits, "Every v7 stable-ID unlock bit must survive unchanged.");
            Assert.AreEqual(10, Get(migrated, "unlockedLevel"));
            Assert.AreEqual(731, Get(migrated, "coins")); Assert.AreEqual(4, Get(migrated, "staff")); Assert.AreEqual(3, Get(migrated, "speed"));
            Assert.AreEqual(8.5f, Get(migrated, "price")); CollectionAssert.AreEqual(new[] { 8f, 9f, 10f, 11f, 12f, 13f, 14f }, (float[])Get(migrated, "prices"));
            object migratedMarket = Get(migrated, "market"); Assert.AreEqual(987654L, Get(migratedMarket, "balanceCents"));
            CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 }, (int[])Get(migratedMarket, "stockUnits"));
            object migratedTickets = Get(migrated, "tickets"); Assert.AreEqual(14L, Get(migratedTickets, "balance")); Assert.AreEqual(20L, Get(migratedTickets, "totalEarned"));
            CollectionAssert.AreEqual(new long[] { 1, 2, 0, 0, 0 }, (long[])Get(migratedTickets, "pendingWorkersByRole"));

            object migratedStats = Get(migrated, "statistics");
            InvokeAny(migratedStats, "Normalize");
            Assert.AreEqual(15, ((long[])Get(migratedStats, "winsByLevel")).Length);
            Assert.AreEqual(2L, ((long[])Get(migratedStats, "winsByLevel"))[3]); Assert.AreEqual(12L, Get(migratedStats, "wins"));
            Assert.AreEqual(4L, ((long[])Get(migratedStats, "lossesByLevel"))[3]); Assert.AreEqual(45.5f, ((float[])Get(migratedStats, "bestWinTimeByLevel"))[3]);
            Assert.AreEqual(12345L, ((long[])Get(migratedStats, "bestGrossCentsByLevel"))[3]); Assert.AreEqual(77L, ((long[])Get(migratedStats, "bestUnitsSoldByLevel"))[3]);
            var marketRuntime = Activator.CreateInstance(RuntimeType("StreetMarket"), new[] { migratedMarket, Activator.CreateInstance(RuntimeType("StreetBalance")) });
            migratedMarket = ReadProperty(marketRuntime, "Data"); Set(migrated, "market", migratedMarket);
            Assert.AreEqual(15, ((long[])Get(migratedMarket, "highestRecognizedSalesByLevel")).Length);
            Assert.AreEqual(654321L, ((long[])Get(migratedMarket, "highestRecognizedSalesByLevel"))[3]);
            Assert.IsTrue(((bool[])Get(migratedMarket, "bonusPaidByLevel"))[3]);
            string once = JsonUtility.ToJson(migrated);
            object repeated = migrate.Invoke(null, new[] { migrated });
            Assert.AreSame(migrated, repeated); Assert.AreEqual(once, JsonUtility.ToJson(repeated));
        }

        [Test]
        public void V7OutboxOperationIsByteStableAcrossV8LiveSnapshotAndRestart()
        {
            string root = Path.Combine(Path.GetTempPath(), "hcyp-la-renga-outbox-" + Guid.NewGuid().ToString("N"));
            try
            {
                const string oldSnapshot = "{\"version\":7,\"unlockedLevel\":0,\"unlockedLevelIds\":[true,false,false,false,false,false,false,false,false,false,false,false,false]}";
                object repo = NewRepository(root, "campaign-upgrade-uid");
                Assert.IsTrue(Commit(repo, oldSnapshot));
                object original = Pending(repo)[0];
                string originalId = (string)OperationField(original, "id");
                string originalBytes = (string)OperationField(original, "snapshot");
                string originalHash = (string)OperationField(original, "payloadHash");
                long originalRevision = (long)OperationField(original, "expectedRevision");
                durableRepository = repo;
                object liveGame = NewGame(oldSnapshot); // ActivatePlayer loads v7 and commits its migrated v8 state.
                Assert.NotNull(liveGame);
                string upgraded = (string)OperationField(Pending(repo)[1], "snapshot");
                Assert.IsTrue(upgraded.Contains("\"version\":9"));
                durableRepository = null;
                Assert.AreEqual(2, Pending(repo).Count);
                object oldOperation = Pending(repo)[0];
                Assert.AreEqual(originalId, OperationField(oldOperation, "id")); Assert.AreEqual(originalBytes, OperationField(oldOperation, "snapshot"));
                Assert.AreEqual(originalHash, OperationField(oldOperation, "payloadHash")); Assert.AreEqual(originalRevision, OperationField(oldOperation, "expectedRevision"));
                Assert.AreEqual(HashSnapshot(originalBytes), originalHash);
                repo = NewRepository(root, "campaign-upgrade-uid");
                oldOperation = Pending(repo)[0];
                Assert.AreEqual(originalId, OperationField(oldOperation, "id")); Assert.AreEqual(originalBytes, OperationField(oldOperation, "snapshot"));
                Assert.AreEqual(originalHash, OperationField(oldOperation, "payloadHash")); Assert.AreEqual(originalRevision, OperationField(oldOperation, "expectedRevision"));
                Assert.AreEqual(1L, OperationField(Pending(repo)[1], "expectedRevision"));
                Assert.AreEqual(upgraded, OperationField(Pending(repo)[1], "snapshot"));
            }
            finally { if (Directory.Exists(root)) Directory.Delete(root, true); }
        }

        [Test]
        public void CamionerosGetsHarderEveryTwentyFansOverFourHundredFansWithOrdersOfUpToTwelveUnits()
        {
            Type configType = RuntimeType("TowerDefenseLevelConfig");
            string path = configType.GetMethod("ResourcesPathForCampaignLevel", PublicStatic).Invoke(null, new object[] { 9 }) as string;
            var config = Resources.Load(path, configType);
            Assert.NotNull(config);
            // 2026-12-14 (a pedido): one tier every 20 fans over 240. 2026-12-16 (a pedido): 400 fans, twenty tiers, speed x1.20 to x3.70 and
            // orders of 6, 8, 10 and 12 units after the 240th fan; 20 starting coins and no cap of workers per role.
            Assert.AreEqual(400, configType.GetProperty("TotalFanCount").GetValue(config, null));
            Assert.AreEqual(true, configType.GetProperty("HasDifficultyRamp").GetValue(config, null));
            var tierFor = configType.GetMethod("DifficultyTierForFan");
            float[] speed = { 1.2f, 1.35f, 1.5f, 1.65f, 1.8f, 1.95f, 2.1f, 2.25f, 2.4f, 2.55f, 2.7f, 2.85f, 3f, 3.1f, 3.2f, 3.3f, 3.4f, 3.5f, 3.6f, 3.7f };
            // Percent of lines that ask for 2, 3, 4, 5, 6, 8, 10 and 12 units; the rest ask for 1.
            int[][] units =
            {
                new[] { 20, 0, 0, 0, 0, 0, 0, 0 }, new[] { 45, 15, 0, 0, 0, 0, 0, 0 }, new[] { 45, 35, 5, 0, 0, 0, 0, 0 }, new[] { 35, 45, 15, 0, 0, 0, 0, 0 },
                new[] { 25, 50, 20, 5, 0, 0, 0, 0 }, new[] { 15, 50, 25, 10, 0, 0, 0, 0 }, new[] { 10, 45, 30, 15, 0, 0, 0, 0 }, new[] { 5, 40, 35, 20, 0, 0, 0, 0 },
                new[] { 0, 35, 40, 25, 0, 0, 0, 0 }, new[] { 0, 25, 45, 30, 0, 0, 0, 0 }, new[] { 0, 15, 45, 40, 0, 0, 0, 0 }, new[] { 0, 0, 50, 50, 0, 0, 0, 0 },
                new[] { 0, 0, 25, 40, 35, 0, 0, 0 }, new[] { 0, 0, 10, 35, 45, 10, 0, 0 }, new[] { 0, 0, 0, 25, 45, 30, 0, 0 }, new[] { 0, 0, 0, 10, 35, 55, 0, 0 },
                new[] { 0, 0, 0, 0, 25, 50, 25, 0 }, new[] { 0, 0, 0, 0, 10, 40, 50, 0 }, new[] { 0, 0, 0, 0, 0, 30, 45, 25 }, new[] { 0, 0, 0, 0, 0, 0, 30, 70 }
            };
            int[] second = { 20, 60, 70, 75, 80, 85, 90, 95, 100, 100, 100, 100, 100, 100, 100, 100, 100, 100, 100, 100 };
            string[] fields = { "Quantity2Percent", "Quantity3Percent", "Quantity4Percent", "Quantity5Percent", "Quantity6Percent",
                "Quantity8Percent", "Quantity10Percent", "Quantity12Percent" };
            int[] size = { 2, 3, 4, 5, 6, 8, 10, 12 };
            float previousSpeed = 0f, previousUnits = 0f;
            for (int fan = 0; fan < 400; fan++)
            {
                int i = fan / 20;
                object tier = tierFor.Invoke(config, new object[] { fan });
                Assert.AreEqual(i * 20, Get(tier, "FromFan"), "fan " + (fan + 1));
                Assert.AreEqual(speed[i], (float)Get(tier, "SpeedMultiplier"), .0001f, "speed at fan " + (fan + 1));
                Assert.AreEqual(second[i], Get(tier, "SecondProductPercent"), "second product at fan " + (fan + 1));
                int sum = 0; float average = 0f;
                for (int k = 0; k < fields.Length; k++)
                {
                    Assert.AreEqual(units[i][k], Get(tier, fields[k]), fields[k] + " at fan " + (fan + 1));
                    sum += units[i][k]; average += size[k] * units[i][k] / 100f;
                }
                Assert.LessOrEqual(sum, 100, "quantity chances of tier " + i);
                average += (100 - sum) / 100f;
                if (fan % 20 == 0)
                {
                    if (i > 0) { Assert.Greater(speed[i], previousSpeed); Assert.Greater(average, previousUnits, "average units per line grow from tier " + i); }
                    previousSpeed = speed[i]; previousUnits = average;
                }
            }
            object last = tierFor.Invoke(config, new object[] { 399 });
            Assert.AreEqual(3.7f, (float)Get(last, "SpeedMultiplier"), .0001f);
            Assert.AreEqual(70, Get(last, "Quantity12Percent"));
            Assert.AreEqual(100, Get(last, "SecondProductPercent"));
            Assert.AreEqual(20, configType.GetProperty("StartingCoins").GetValue(config, null), "Camioneros starts with 20 coins.");
            Assert.AreEqual(int.MaxValue, ReadProperty(config, "MaximumWorkersPerRole"), "No cap of workers per role in the CGT.");
            Assert.AreEqual(1, ReadProperty(config, "HirePricingCampaignLevelId"), "Hires still follow Nueva Chicago.");
            Assert.AreEqual(0, ReadProperty(config, "SpeedPricingCampaignLevelId"), "Only speed reads the All Boys row.");
        }

        [Test]
        public void LaRengaConfigUsesFerroMenuOnTheCShapedFence()
        {
            string path = RuntimeType("TowerDefenseLevelConfig").GetMethod("ResourcesPathForCampaignLevel", PublicStatic)
                .Invoke(null, new object[] { 13 }) as string;
            Assert.AreEqual("TowerDefense/LaRenga-AutodromoBuenosAires", path);
            Type configType = RuntimeType("TowerDefenseLevelConfig");
            var config = Resources.Load(path, configType);
            Assert.NotNull(config);
            Assert.AreEqual(13, configType.GetProperty("SourceCampaignLevelId").GetValue(config, null));
            Assert.AreEqual(520, ReadProperty(config, "TotalFanCount"));
            Assert.AreEqual(0.1875f, (float)ReadProperty(config, "FanSpeed"), 0.00001f);
            Assert.AreEqual(70f, ReadProperty(config, "MinimumEntrySpacingLogical"));
            Assert.AreEqual(int.MaxValue, ReadProperty(config, "MaximumWorkersPerRole"));
            Assert.AreEqual(2, Convert.ToInt32(ReadProperty(config, "RouteKind")));
            CollectionAssert.AreEqual(new[] { 0, 1, 2, 4, 6 }, (int[])configType.GetProperty("AvailableProducts").GetValue(config, null));
        }

        [Test]
        public void LaRengaRampHas26TiersOfTwentyFansUpToXThreeWithFourAndFiveUnitOrders()
        {
            Type configType = RuntimeType("TowerDefenseLevelConfig");
            var config = Resources.Load("TowerDefense/LaRenga-AutodromoBuenosAires", configType);
            Assert.NotNull(config);
            Assert.AreEqual(520, ReadProperty(config, "TotalFanCount"));
            var tierFor = configType.GetMethod("DifficultyTierForFan");
            float[] speed = { 1f, 1.08f, 1.16f, 1.24f, 1.32f, 1.4f, 1.48f, 1.56f, 1.64f, 1.72f, 1.8f, 1.88f, 1.96f, 2.04f, 2.12f, 2.2f, 2.28f, 2.36f, 2.44f, 2.52f, 2.6f, 2.68f, 2.8f, 2.9f, 3f, 3f };
            int[] two = { 0, 15, 35, 45, 50, 50, 45, 40, 35, 25, 15, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 };
            int[] three = { 0, 0, 5, 15, 20, 25, 30, 35, 40, 45, 45, 45, 64, 57, 50, 43, 36, 29, 22, 15, 0, 0, 0, 0, 0, 0 };
            int[] four = { 0, 0, 0, 0, 5, 10, 15, 20, 25, 30, 40, 50, 26, 28, 30, 32, 34, 36, 38, 40, 50, 45, 40, 35, 30, 25 };
            int[] five = { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 5, 10, 15, 20, 25, 30, 35, 40, 45, 50, 55, 60, 65, 70, 75 };
            int[] second = { 20, 20, 25, 25, 30, 30, 35, 35, 40, 45, 50, 55, 60, 65, 70, 75, 80, 85, 90, 95, 100, 100, 100, 100, 100, 100 };
            int[] third = { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 5, 5, 5, 10, 10, 10, 20, 30, 40, 50, 60, 70, 80, 90, 100, 100 };
            for (int fan = 0; fan < 520; fan++)
            {
                int i = fan / 20;
                object tier = tierFor.Invoke(config, new object[] { fan });
                Assert.AreEqual(i * 20, Get(tier, "FromFan"), "fan " + (fan + 1));
                Assert.AreEqual(speed[i], (float)Get(tier, "SpeedMultiplier"), .0001f, "fan " + (fan + 1));
                Assert.AreEqual(two[i], Get(tier, "Quantity2Percent"), "fan " + (fan + 1));
                Assert.AreEqual(three[i], Get(tier, "Quantity3Percent"), "fan " + (fan + 1));
                Assert.AreEqual(four[i], Get(tier, "Quantity4Percent"), "fan " + (fan + 1));
                Assert.AreEqual(five[i], Get(tier, "Quantity5Percent"), "fan " + (fan + 1));
                Assert.AreEqual(second[i], Get(tier, "SecondProductPercent"), "fan " + (fan + 1));
                Assert.AreEqual(third[i], Get(tier, "ThirdProductPercent"), "fan " + (fan + 1));
                Assert.AreEqual(0, Get(tier, "FourthProductPercent"));
            }
        }

        [TestCase(10, .1535625f)]
        public void RengaAndRedondosUseTheirOwnCurrentDifficultyRamps(int level, float baseSpeed)
        {
            Type configType = RuntimeType("TowerDefenseLevelConfig");
            string path = (string)configType.GetMethod("ResourcesPathForCampaignLevel", PublicStatic)
                .Invoke(null, new object[] { level });
            var config = Resources.Load(path, configType);
            Assert.NotNull(config);
            bool laRenga = false;
            int fanCount = 560;
            Assert.AreEqual(fanCount, ReadProperty(config, "TotalFanCount"));
            Assert.AreEqual(70f, ReadProperty(config, "MinimumEntrySpacingLogical"));
            Assert.AreEqual(baseSpeed, (float)ReadProperty(config, "FanSpeed"), .00001f);
            Assert.AreEqual(true, ReadProperty(config, "ThirdProductChanceOfAllOrders"));
            Assert.AreEqual(false, ReadProperty(config, "Quantity2ChanceIncludesLargerOrders"));
            var tierFor = configType.GetMethod("DifficultyTierForFan");
            int[] two = laRenga
                ? new[] { 0, 30, 40, 40, 40, 40, 40, 40, 40, 40, 40, 35, 25, 20, 15, 10, 5, 5, 0, 0, 0, 0 }
                : new[] { 0, 30, 40, 40, 40, 40, 40, 40, 40, 40, 40, 35, 25, 20, 15, 10, 5, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 };
            int[] three = laRenga
                ? new[] { 0, 0, 20, 25, 30, 35, 40, 45, 50, 55, 60, 65, 70, 75, 80, 85, 90, 95, 100, 100, 100, 100 }
                : new[] { 0, 0, 20, 25, 30, 35, 40, 45, 50, 55, 60, 63, 66, 69, 72, 75, 78, 81, 84, 87, 90, 93, 96, 99, 100, 100, 100, 100 };
            int[] second = laRenga
                ? new[] { 20, 20, 25, 25, 30, 30, 35, 35, 40, 45, 50, 55, 60, 65, 70, 75, 80, 85, 90, 95, 100, 100 }
                : new[] { 20, 20, 25, 25, 30, 30, 35, 35, 40, 45, 50, 55, 60, 65, 68, 71, 74, 77, 80, 83, 86, 89, 92, 95, 98, 100, 100, 100 };
            int[] third = laRenga
                ? new[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 5, 5, 5, 10, 10, 10, 20, 30, 40, 50, 60, 70 }
                : new[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 5, 5, 10, 15, 20, 25, 30, 40, 45, 50, 55, 60, 65, 70, 75, 85, 95, 100 };
            for (int fan = 0; fan < fanCount; fan++)
            {
                int i = fan / 20;
                object tier = tierFor.Invoke(config, new object[] { fan });
                Assert.AreEqual(i * 20, Get(tier, "FromFan"), "fan " + (fan + 1));
                float speed = laRenga || i < 26 ? 1f + .08f * i : i == 26 ? 3.15f : 3.25f;
                Assert.AreEqual(speed, (float)Get(tier, "SpeedMultiplier"), .0001f);
                Assert.AreEqual(two[i], Get(tier, "Quantity2Percent"));
                Assert.AreEqual(three[i], Get(tier, "Quantity3Percent"));
                Assert.AreEqual(0, Get(tier, "Quantity4Percent"));
                Assert.AreEqual(0, Get(tier, "Quantity5Percent"));
                Assert.AreEqual(second[i], Get(tier, "SecondProductPercent"));
                Assert.AreEqual(third[i], Get(tier, "ThirdProductPercent"));
                Assert.AreEqual(0, Get(tier, "FourthProductPercent"));
            }
        }
    }
}
