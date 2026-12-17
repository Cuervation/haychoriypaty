using System;
using System.Collections;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;

namespace HayChoriYPaty.Tests
{
    public sealed class StreetMarketIntegrationTests
    {
        private const BindingFlags Public = BindingFlags.Public | BindingFlags.Instance;
        private const BindingFlags Private = BindingFlags.NonPublic | BindingFlags.Instance;
        private static Type Runtime(string name) => Type.GetType("HayChoriYPaty." + name + ", Assembly-CSharp", true);
        private static object Get(object value, string name) => value.GetType().GetProperty(name, Public).GetValue(value);
        private static object Call(object value, string name, params object[] args)
        {
            MethodInfo match = null;
            foreach (MethodInfo method in value.GetType().GetMethods(Public))
            {
                if (method.Name != name) continue;
                ParameterInfo[] parameters = method.GetParameters();
                if (parameters.Length != args.Length) continue;
                bool compatible = true;
                for (int i = 0; i < parameters.Length; i++)
                    if (args[i] == null
                        ? parameters[i].ParameterType.IsValueType && Nullable.GetUnderlyingType(parameters[i].ParameterType) == null
                        : !parameters[i].ParameterType.IsInstanceOfType(args[i]))
                    { compatible = false; break; }
                if (!compatible) continue;
                if (match != null) throw new AmbiguousMatchException(value.GetType().FullName + "." + name);
                match = method;
            }
            if (match == null) throw new MissingMethodException(value.GetType().FullName, name);
            return match.Invoke(value, args);
        }
        private static void Set(object value, string name, object data) => value.GetType()
            .GetField("<" + name + ">k__BackingField", Private).SetValue(value, data);
        private static object NewSim(object balance, int level) => Activator.CreateInstance(Runtime("StreetSimulation"), new[] { balance, (object)level, 5f, 0, 1, 0 });
        private static object NewMarket(object balance, object data = null) => Activator.CreateInstance(Runtime("StreetMarket"),
            new[] { data ?? Activator.CreateInstance(Runtime("StreetMarketData")), balance });

        [TestCase(5, 0)]
        [TestCase(5, 1)]
        public void OnlyBothPermitsForSelectedLevelAllowNormalOrDefenseStart(int level, int firstPermit)
        {
            Type type = Runtime("StreetGame");
            string key = (string)type.GetField("ProgressKey").GetValue(null);
            bool had = PlayerPrefs.HasKey(key); string prior = PlayerPrefs.GetString(key);
            var root = new GameObject("Mandatory preparation test");
            try
            {
                PlayerPrefs.SetString(key, "{\"version\":6,\"unlockedLevel\":10,\"price\":5,\"market\":{\"kitGranted\":true,\"initializedUnlockedLevel\":10}}");
                var game = root.AddComponent(type); type.GetMethod("OnEnable", Private).Invoke(game, null);
                Assert.IsTrue((bool)Call(game, "SelectLevel", level));
                object sim = Get(game, "Sim"), market = Get(game, "Market"), data = Get(market, "Data");
                string start = level == 9 ? "TryStartTowerDefenseRound" : "TryStartRound";
                // Plan D (2026-12-06): Racing's permits cost $735 + $735 (25 % of its quota sales).
                Assert.AreEqual(147000L, Get(market, "BalanceCents"));
                Assert.IsFalse((bool)Call(game, start));
                Assert.IsTrue((bool)Call(game, "TryBuyPreparationPermit", firstPermit));
                Assert.AreEqual(73500L, Get(market, "BalanceCents"));
                Assert.IsFalse((bool)Call(game, start));
                Assert.IsTrue((bool)Call(game, "TryBuyPreparationPermit", 1 - firstPermit));
                Assert.AreEqual(0L, Get(market, "BalanceCents"));
                if (level == 5)
                {
                    Assert.IsFalse((bool)Call(game, start), "Both permits must not bypass a stock shortage.");
                    Assert.IsTrue((bool)Get(game, "HasRequiredPreparationPermits"));
                    int[] need = (int[])Call(market, "RequiredUnits", sim);
                    Array.Copy(need, (int[])data.GetType().GetField("stockUnits").GetValue(data), need.Length);
                }
                var preparationLevel = data.GetType().GetField("preparationLevelId");
                preparationLevel.SetValue(data, 0);
                Assert.IsFalse((bool)Call(game, start), "Permits stored for another stable level must not work.");
                preparationLevel.SetValue(data, level);
                Assert.IsTrue((bool)Get(game, "CanStartRound"));
                Assert.IsTrue((bool)Call(game, start));
                Assert.AreEqual("Playing", Get(sim, "Phase").ToString());
                Assert.IsFalse((bool)Get(game, "HasRequiredPreparationPermits"));
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(root);
                if (had) PlayerPrefs.SetString(key, prior); else PlayerPrefs.DeleteKey(key);
                PlayerPrefs.Save();
            }
        }

        [Test]
        public void TowerDefenseStartsWithoutPermitsOrWalletCredit()
        {
            Type type = Runtime("StreetGame");
            string key = (string)type.GetField("ProgressKey").GetValue(null);
            bool had = PlayerPrefs.HasKey(key); string prior = PlayerPrefs.GetString(key);
            var root = new GameObject("Free Tower Defense start test");
            try
            {
                PlayerPrefs.SetString(key, "{\"version\":6,\"unlockedLevel\":10,\"price\":5,\"market\":{\"kitGranted\":true,\"initializedUnlockedLevel\":10}}");
                var game = root.AddComponent(type); type.GetMethod("OnEnable", Private).Invoke(game, null);
                Assert.IsTrue((bool)Call(game, "SelectLevel", 9));
                object market = Get(game, "Market");
                Assert.AreEqual(0L, Get(market, "BalanceCents"), "A free level bridges no permit money.");
                Assert.IsTrue((bool)Get(game, "PreparationPermitsExempt"));
                Assert.IsTrue((bool)Get(game, "HasRequiredPreparationPermits"));
                Assert.IsFalse((bool)Call(game, "TryBuyPreparationPermit", 0), "There is nothing to buy.");
                Assert.IsTrue((bool)Call(game, "TryStartTowerDefenseRound"));
                Assert.AreEqual(0L, Get(market, "BalanceCents"));
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(root);
                if (had) PlayerPrefs.SetString(key, prior); else PlayerPrefs.DeleteKey(key);
                PlayerPrefs.Save();
            }
        }

        [TestCase(0)]
        [TestCase(5)]
        [TestCase(9)]
        public void WonLevelReplaysWithEmptyWalletAndInventoryWithoutConsumingPreparation(int level)
        {
            Type type = Runtime("StreetGame");
            string key = (string)type.GetField("ProgressKey").GetValue(null);
            bool had = PlayerPrefs.HasKey(key); string prior = PlayerPrefs.GetString(key);
            var root = new GameObject("Already-paid replay test");
            try
            {
                PlayerPrefs.SetString(key, "{\"version\":6,\"unlockedLevel\":10,\"price\":5,\"market\":{\"kitGranted\":true," +
                    "\"initializedUnlockedLevel\":10,\"requiredPermitsCreditApplied\":true}}");
                var game = root.AddComponent(type);
                MethodInfo enable = type.GetMethod("OnEnable", Private);
                enable.Invoke(game, null);
                object stats = Get(game, "PlayerStatistics");
                long[] wins = (long[])stats.GetType().GetField("winsByLevel").GetValue(stats);
                wins[level] = 1;
                Assert.IsTrue((bool)Call(game, "SelectLevel", level));
                enable.Invoke(game, null); // Reload the persisted win, not just the live stats instance.
                Assert.IsTrue((bool)Call(game, "SelectLevel", level));
                object sim = Get(game, "Sim"), market = Get(game, "Market"), data = Get(market, "Data");
                var stock = (int[])data.GetType().GetField("stockUnits").GetValue(data);
                Array.Clear(stock, 0, stock.Length);
                Assert.AreEqual(0L, Get(market, "BalanceCents"));
                Assert.IsTrue((bool)Get(game, "IsReplayingCompletedLevel"));
                Assert.AreEqual(level != 5, (bool)Get(game, "HasRequiredPreparationPermits"), "All Boys and TD are permit-free.");
                Assert.IsFalse((bool)Call(game, "TryBuyMissingIngredients"));
                Assert.IsFalse((bool)Call(game, "TryBuyPreparationPermit", 0));
                Assert.IsTrue((bool)Call(game, level == 9 ? "TryStartTowerDefenseRound" : "TryStartRound"));
                Assert.AreEqual("Playing", Get(sim, "Phase").ToString());
                if (level == 0)
                {
                    for (int i = 0; i < 120; i++) Call(sim, "Step", .25f);
                    Assert.Greater((int)Get(sim, "Delivered"), 0, "Replay can serve real food with no warehouse inventory.");
                }
                CollectionAssert.AreEqual(new int[stock.Length], stock);
                Assert.AreEqual(0L, Get(market, "BalanceCents"));
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(root);
                if (had) PlayerPrefs.SetString(key, prior); else PlayerPrefs.DeleteKey(key);
                PlayerPrefs.Save();
            }
        }

        // 2026-12-09: Chicago pays the common 25% like every paid level: $250 + $250.
        [TestCase(0L, false, 50000L)]
        [TestCase(1000L, true, 25000L)]
        [TestCase(200000L, false, 200000L)]
        public void RequiredPermitCreditCoversOnlyUnpaidCostOnce(long balance, bool boughtMunicipal, long expected)
        {
            object market = NewMarket(Activator.CreateInstance(Runtime("StreetBalance")));
            object data = Get(market, "Data");
            Type type = data.GetType();
            Call(market, "SelectPreparationLevel", 1);
            type.GetField("balanceCents").SetValue(data, balance);
            type.GetField("municipalPermitPurchased").SetValue(data, boughtMunicipal);
            MethodInfo credit = market.GetType().GetMethod("EnsureInitialRequiredPermitsCredit", Private);
            credit.Invoke(market, new object[] { 1, false });
            Assert.AreEqual(expected, Get(market, "BalanceCents"));
            type.GetField("balanceCents").SetValue(data, 0L);
            object reloaded = NewMarket(Activator.CreateInstance(Runtime("StreetBalance")),
                JsonUtility.FromJson(JsonUtility.ToJson(data), type));
            credit.Invoke(reloaded, new object[] { 1, false });
            Assert.AreEqual(0L, Get(reloaded, "BalanceCents"), "Loading again must not reissue the credit.");
            credit.Invoke(reloaded, new object[] { 1, true });
            Assert.AreEqual(boughtMunicipal ? 25000L : 50000L, Get(reloaded, "BalanceCents"),
                "Before the first victory the bridge repeats, still only for the unpaid permits.");
        }

        [Test]
        public void LosingTheFirstAllBoysAttemptNeverLocksTheProfile()
        {
            Type type = Runtime("StreetGame");
            string key = (string)type.GetField("ProgressKey").GetValue(null);
            bool had = PlayerPrefs.HasKey(key); string prior = PlayerPrefs.GetString(key);
            var root = new GameObject("First loss permit bridge test");
            try
            {
                PlayerPrefs.DeleteKey(key);
                var game = root.AddComponent(type); type.GetMethod("OnEnable", Private).Invoke(game, null);
                object market = Get(game, "Market");
                // Plan C (2026-12-05): a new profile opens with $1.000 and All Boys needs no permits.
                Assert.AreEqual(100000L, Get(market, "BalanceCents"), "A new profile opens the Mercado with $1.000.");
                Assert.IsTrue((bool)Get(game, "HasRequiredPreparationPermits"), "All Boys needs no permits.");
                Assert.IsTrue((bool)Call(game, "TryStartRound"));
                Assert.AreEqual(100000L, Get(market, "BalanceCents"), "Starting All Boys costs nothing.");

                object sim = Get(game, "Sim");
                Set(sim, "CoinsEarned", 40);
                Set(sim, "Phase", Enum.Parse(Runtime("RoundPhase"), "Lost"));
                Assert.IsTrue((bool)Call(game, "ReturnToLevels"));
                Assert.IsTrue((bool)Call(game, "SelectLevel", 0));
                market = Get(game, "Market");
                Assert.AreEqual(100000L, Get(market, "BalanceCents"), "A defeat pays nothing.");
                Assert.IsTrue((bool)Get(game, "CanStartRound"), "The profile can retry All Boys after a loss.");

                // Reloading the same profile grants nothing extra.
                type.GetMethod("OnEnable", Private).Invoke(game, null);
                Assert.AreEqual(100000L, Get(Get(game, "Market"), "BalanceCents"));
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(root);
                if (had) PlayerPrefs.SetString(key, prior); else PlayerPrefs.DeleteKey(key);
                PlayerPrefs.Save();
            }
        }

        [Test]
        public void KitchenReservesButOnlyValidPhysicalConsumeDebitsOnce()
        {
            object balance = Activator.CreateInstance(Runtime("StreetBalance"));
            object sim = NewSim(balance, 0), market = NewMarket(balance);
            Call(market, "Initialize", 0); Assert.IsTrue((bool)Call(market, "BeginAttempt", sim));
            Call(sim, "BindIngredientStock", market); Call(sim, "StartRound");
            Assert.AreEqual(200, Call(market, "Units", 0), "Prepared mise-en-place is only reserved, not spent.");
            object kitchen = Get(sim, "Kitchen"), role = Enum.Parse(Runtime("StreetWorkerRole"), "Parrillero");
            object item = Call(kitchen, "TryTake", 0, role, 1);
            Assert.IsNotNull(item); int id = (int)Get(item, "Id");
            Assert.IsFalse((bool)Call(kitchen, "Consume", id, 0, 2));
            Assert.AreEqual(200, Call(market, "Units", 0));
            Assert.IsTrue((bool)Call(kitchen, "Consume", id, 0, 1));
            Assert.IsFalse((bool)Call(kitchen, "Consume", id, 0, 1));
            Assert.AreEqual(199, Call(market, "Units", 0)); Assert.AreEqual(199, Call(market, "Units", 1));
            Call(market, "AbortAttempt");
            Assert.AreEqual(200, Call(market, "Units", 0)); Assert.AreEqual(200, Call(market, "Units", 1));
        }

        [Test]
        public void ExistingLevelTwoSaveRecoversOnlyItsUnpaidMinimumStockTransitionCost()
        {
            Type gameType = Runtime("StreetGame"); string key = (string)gameType.GetField("ProgressKey").GetValue(null);
            bool had = PlayerPrefs.HasKey(key); string prior = had ? PlayerPrefs.GetString(key) : null;
            GameObject root = null;
            try
            {
                string migrated = "{\"version\":4,\"unlockedLevel\":1,\"price\":5,\"market\":{" +
                    "\"requiredPermitsCreditApplied\":true,\"balanceCents\":0,\"cumulativePurchaseSpendCents\":0," +
                    "\"stockUnits\":[0,235,0,0,0,0,85,0,0,0]," +
                    "\"highestRecognizedSalesByLevel\":[50000],\"bonusPaidByLevel\":[true]," +
                    "\"lastResult\":{" +
                    "\"won\":true,\"level\":0,\"halfSalesCents\":50000," +
                    "\"recognizedSalesCents\":0,\"bonusCents\":0,\"earnedCents\":0,\"totalBalanceCents\":0}," +
                    "\"kitGranted\":true,\"initializedUnlockedLevel\":1}}";
                PlayerPrefs.SetString(key, migrated); PlayerPrefs.Save();
                root = new GameObject("Legacy Level 2 reward repair test"); Component game = root.AddComponent(gameType);
                gameType.GetMethod("OnEnable", Private).Invoke(game, null);
                object market = Get(game, "Market");
                Assert.AreEqual(58750L, Get(market, "BalanceCents"));
                Assert.AreEqual(0, Call(market, "Units", 0)); Assert.AreEqual(235, Call(market, "Units", 1)); Assert.AreEqual(85, Call(market, "Units", 6));
                Assert.IsTrue(PlayerPrefs.GetString(key).Contains("legacyTransitionRepairApplied\":true"));

                // Reopening the save must keep the one-time amount and never grant it again.
                gameType.GetMethod("OnEnable", Private).Invoke(game, null);
                market = Get(game, "Market"); Assert.AreEqual(58750L, Get(market, "BalanceCents"));
                Assert.IsTrue((bool)Call(game, "SelectLevel", 1));
                Assert.AreEqual(58750L, Call(market, "MinimumPurchaseCostCents", Get(game, "Sim")));
                Assert.IsTrue((bool)Call(game, "TryBuyIngredient", 0, 200, 1L));
                Assert.IsTrue((bool)Call(game, "TryBuyIngredient", 6, 115, 2L));
                Assert.AreEqual(0L, Get(Get(game, "Market"), "BalanceCents"));
                Assert.IsTrue((bool)Call(Get(game, "Market"), "HasRequiredStock", Get(game, "Sim")));
            }
            finally
            {
                if (root != null) UnityEngine.Object.DestroyImmediate(root);
                if (had) PlayerPrefs.SetString(key, prior); else PlayerPrefs.DeleteKey(key);
                PlayerPrefs.Save();
            }
        }

        [Test]
        public void WatermarkedLevelOneWinRepairsUnpaidBalanceBeforeSameSessionLevelTwoMarket()
        {
            Type gameType = Runtime("StreetGame"); string key = (string)gameType.GetField("ProgressKey").GetValue(null);
            bool had = PlayerPrefs.HasKey(key); string prior = had ? PlayerPrefs.GetString(key) : null;
            GameObject root = null;
            try
            {
                // Migrated paid flags must no longer suppress a real victory. Plan C (2026-12-05) removed the
                // first-unlock grant; Plan D (2026-12-06): the victory pays 50 % of $1.000 and the player shops with that.
                string migrated = "{\"version\":4,\"unlockedLevel\":0,\"price\":5,\"market\":{" +
                    "\"requiredPermitsCreditApplied\":true,\"balanceCents\":0,\"cumulativePurchaseSpendCents\":0," +
                    "\"stockUnits\":[200,200,0,0,0,0,85,0,0,0]," +
                    "\"highestRecognizedSalesByLevel\":[50000],\"bonusPaidByLevel\":[true]," +
                    "\"kitGranted\":true,\"initializedUnlockedLevel\":0}}";
                PlayerPrefs.SetString(key, migrated); PlayerPrefs.Save();
                root = new GameObject("Same-session unpaid Level 1 transition repair test");
                Component game = root.AddComponent(gameType); gameType.GetMethod("OnEnable", Private).Invoke(game, null);
                MarketPermitFixture.Provide(game);
                Assert.IsTrue((bool)Call(game, "TryStartRound"));

                object sim = Get(game, "Sim"), market = Get(game, "Market");
                object data = Get(market, "Data");
                int[] stock = (int[])data.GetType().GetField("stockUnits").GetValue(data);
                stock[0] = 0; stock[1] = 0; // Consumed by the completed Level 1 match; retain 85 Coca.
                Set(sim, "CoinsEarned", 1000);
                Set(sim, "Coins", 0);
                Set(sim, "Elapsed", 90f); Set(sim, "Phase", Enum.Parse(Runtime("RoundPhase"), "Won"));

                Assert.IsTrue((bool)Call(game, "ProcessRoundResult"));
                if ((bool)Get(game, "HasPendingChulengo")) Assert.IsTrue((bool)Call(game, "TryCollectVictoryReward"), "Explicit normal reward claim preserves legacy payout assertions.");
                market = Get(game, "Market");
                Assert.AreEqual(1, Get(game, "UnlockedLevel"));
                Assert.AreEqual(34000L, Get(market, "BalanceCents"), "Only the victory's own 30 % and time prize, no unlock allowance.");
                data = Get(market, "Data");
                Assert.IsFalse((bool)data.GetType().GetField("legacyTransitionRepairApplied").GetValue(data), "A paid victory never triggers the legacy zero-payout repair.");

                // Reload and navigate as the game does; the transition amount must persist once.
                gameType.GetMethod("OnEnable", Private).Invoke(game, null);
                market = Get(game, "Market"); Assert.AreEqual(34000L, Get(market, "BalanceCents"));
                Assert.IsTrue((bool)Call(game, "SelectLevel", 1));
                Assert.AreEqual(100000L, Call(market, "MinimumPurchaseCostCents", Get(game, "Sim")), "2026-12-09: the won attempt discarded the leftover stock, so the next level needs its full purchase.");
                Assert.IsFalse((bool)Call(market, "HasRequiredStock", Get(game, "Sim")),
                    "Without the unlock allowance, Chicago's stock must be earned, e.g. by replaying All Boys.");
                MarketPermitFixture.Provide(game);
                Assert.IsFalse((bool)Get(game, "CanStartRound"), "Permits alone cannot start Chicago without its stock.");
            }
            finally
            {
                if (root != null) UnityEngine.Object.DestroyImmediate(root);
                if (had) PlayerPrefs.SetString(key, prior); else PlayerPrefs.DeleteKey(key);
                PlayerPrefs.Save();
            }
        }

        [Test]
        public void LegacyZeroPayoutSaveWithPriorPurchasesGetsOneIdempotentRestockRecovery()
        {
            Type gameType = Runtime("StreetGame"); string key = (string)gameType.GetField("ProgressKey").GetValue(null);
            bool had = PlayerPrefs.HasKey(key); string prior = had ? PlayerPrefs.GetString(key) : null;
            GameObject root = null;
            try
            {
                string migrated = "{\"version\":4,\"unlockedLevel\":10,\"price\":5,\"market\":{" +
                    "\"requiredPermitsCreditApplied\":true,\"balanceCents\":0,\"cumulativePurchaseSpendCents\":78750," +
                    "\"stockUnits\":[0,235,0,0,0,0,85,0,0,0]," +
                    "\"highestRecognizedSalesByLevel\":[50000],\"bonusPaidByLevel\":[true]," +
                    "\"lastResult\":{" +
                    "\"won\":true,\"level\":0,\"grossSalesCents\":100000,\"halfSalesCents\":50000," +
                    "\"recognizedSalesCents\":0,\"bonusCents\":0,\"earnedCents\":0,\"totalBalanceCents\":0}," +
                    "\"kitGranted\":true,\"initializedUnlockedLevel\":10,\"legacyTransitionRepairApplied\":true}}";
                PlayerPrefs.SetString(key, migrated); PlayerPrefs.Save();
                root = new GameObject("Legacy zero-payout balance recovery test");
                Component game = root.AddComponent(gameType); gameType.GetMethod("OnEnable", Private).Invoke(game, null);
                object market = Get(game, "Market"), data = Get(market, "Data"), result = Get(market, "LastResult");
                Assert.AreEqual(58750L, Get(market, "BalanceCents"), "Only the actual Level 2 stock shortage is restored.");
                Assert.AreEqual(78750L, data.GetType().GetField("cumulativePurchaseSpendCents").GetValue(data));
                Assert.AreEqual(0, Call(market, "Units", 0)); Assert.AreEqual(235, Call(market, "Units", 1)); Assert.AreEqual(85, Call(market, "Units", 6));
                Assert.IsTrue((bool)data.GetType().GetField("legacyZeroBalanceRecoveryApplied").GetValue(data));
                Assert.AreEqual(58750L, result.GetType().GetField("progressionBonusCents").GetValue(result));

                gameType.GetMethod("OnEnable", Private).Invoke(game, null);
                market = Get(game, "Market"); Assert.AreEqual(58750L, Get(market, "BalanceCents"), "Reload must not pay recovery twice.");
                Assert.IsTrue((bool)Call(game, "SelectLevel", 1));
                Assert.IsTrue((bool)Call(game, "TryBuyIngredient", 0, 200, 1L));
                Assert.IsTrue((bool)Call(game, "TryBuyIngredient", 6, 115, 2L));
                market = Get(game, "Market");
                Assert.AreEqual(0L, Get(market, "BalanceCents"));
                Assert.IsTrue((bool)Call(market, "HasRequiredStock", Get(game, "Sim")));
                MarketPermitFixture.Provide(game);
                Assert.IsTrue((bool)Get(game, "CanStartRound"));
            }
            finally
            {
                if (root != null) UnityEngine.Object.DestroyImmediate(root);
                if (had) PlayerPrefs.SetString(key, prior); else PlayerPrefs.DeleteKey(key);
                PlayerPrefs.Save();
            }
        }

        [Test]
        public void FirstWinAndReplayPayThirtyPercentPlusTimeNoTicketAndNoUnlockAllowance()
        {
            Type gameType = Runtime("StreetGame"); string key = (string)gameType.GetField("ProgressKey").GetValue(null);
            bool had = PlayerPrefs.HasKey(key); string prior = had ? PlayerPrefs.GetString(key) : null;
            GameObject root = null;
            try
            {
                PlayerPrefs.DeleteKey(key); PlayerPrefs.Save();
                root = new GameObject("First-unlock reward and replay test");
                Component game = root.AddComponent(gameType); gameType.GetMethod("OnEnable", Private).Invoke(game, null);
                MarketPermitFixture.Provide(game);
                Assert.IsTrue((bool)Call(game, "TryStartRound"));
                object sim = Get(game, "Sim"), market = Get(game, "Market"), balance = Get(game, "Balance");
                int[] stock = (int[])Get(market, "Data").GetType().GetField("stockUnits").GetValue(Get(market, "Data"));
                stock[0] = 0; stock[1] = 0;
                Set(sim, "CoinsEarned", 1000); Set(sim, "Coins", 0);
                Set(sim, "Elapsed", 90f); Set(sim, "Phase", Enum.Parse(Runtime("RoundPhase"), "Won"));
                Assert.IsTrue((bool)Call(game, "ProcessRoundResult"));
                if ((bool)Get(game, "HasPendingChulengo")) Assert.IsTrue((bool)Call(game, "TryCollectVictoryReward"), "Explicit normal reward claim preserves legacy payout assertions.");
                market = Get(game, "Market");
                // Plan D (2026-12-06): $1.000 opening wallet + 50 % of $1.000; no unlock allowance.
                long firstUnlockBalance = (long)Get(market, "BalanceCents");
                Assert.AreEqual(100000L + 30000L + 4000L, firstUnlockBalance);
                Assert.AreEqual(0L, (long)Get(market, "LastResult").GetType().GetField("progressionBonusCents").GetValue(Get(market, "LastResult")));
                Assert.AreEqual(0L, Get(game, "TicketBalance"), "Plan D: a normal level pays only coins, never a ticket.");

                Assert.IsTrue((bool)Call(game, "SelectLevel", 0));
                MarketPermitFixture.Provide(game);
                Assert.IsTrue((bool)Call(game, "TryStartRound"));
                sim = Get(game, "Sim"); market = Get(game, "Market");
                stock = (int[])Get(market, "Data").GetType().GetField("stockUnits").GetValue(Get(market, "Data"));
                stock[0] = 0; stock[1] = 0;
                Set(sim, "CoinsEarned", 1000); Set(sim, "Coins", 0);
                Set(sim, "Elapsed", 90f); Set(sim, "Phase", Enum.Parse(Runtime("RoundPhase"), "Won"));
                Assert.IsTrue((bool)Call(game, "ProcessRoundResult"));
                if ((bool)Get(game, "HasPendingChulengo")) Assert.IsTrue((bool)Call(game, "TryCollectVictoryReward"), "Explicit normal reward claim preserves legacy payout assertions.");
                Assert.AreEqual(firstUnlockBalance + 30000L + 4000L, Get(Get(game, "Market"), "BalanceCents"), "A replay pays the same 30 % plus its time prize.");
                Assert.AreEqual(0L, Get(game, "TicketBalance"), "A replay earns no ticket.");
                Assert.AreEqual(0L, Get(Get(game, "Market"), "LastResult").GetType().GetField("progressionBonusCents").GetValue(Get(Get(game, "Market"), "LastResult")));
            }
            finally
            {
                if (root != null) UnityEngine.Object.DestroyImmediate(root);
                if (had) PlayerPrefs.SetString(key, prior); else PlayerPrefs.DeleteKey(key);
                PlayerPrefs.Save();
            }
        }

        [Test]
        public void VersionFourSaveIgnoresFormerDebtFieldAndWritesCashOnly()
        {
            Type gameType = Runtime("StreetGame");
            string key = (string)gameType.GetField("ProgressKey").GetValue(null);
            bool had = PlayerPrefs.HasKey(key); string prior = had ? PlayerPrefs.GetString(key) : null;
            GameObject root = null;
            try
            {
                string legacy = "{\"version\":4,\"unlockedLevel\":0,\"price\":5,\"market\":{\"requiredPermitsCreditApplied\":true,\"balanceCents\":1234,\"debtCents\":987654,\"stockUnits\":[200,200,0,0,0,0,0,0,0,0],\"kitGranted\":true,\"initializedUnlockedLevel\":0}}";
                PlayerPrefs.SetString(key, legacy); PlayerPrefs.Save();
                root = new GameObject("Legacy debt save test");
                Component game = root.AddComponent(gameType);
                gameType.GetMethod("OnEnable", Private).Invoke(game, null);
                object market = Get(game, "Market");
                Assert.AreEqual(1234L, Get(market, "BalanceCents"));
                Assert.IsFalse(PlayerPrefs.GetString(key).Contains("debtCents"), "Saving should drop the legacy-only field.");
                Assert.AreEqual(1234L, Get(Get(game, "Market"), "BalanceCents"));
            }
            finally
            {
                if (root != null) UnityEngine.Object.DestroyImmediate(root);
                if (had) PlayerPrefs.SetString(key, prior); else PlayerPrefs.DeleteKey(key);
                PlayerPrefs.Save();
            }
        }

        [Test]
        public void ExistingPersistedInventoryIsNeverReplacedByTheNewGameKit()
        {
            Type gameType = Runtime("StreetGame"); string key = (string)gameType.GetField("ProgressKey").GetValue(null);
            bool had = PlayerPrefs.HasKey(key); string prior = had ? PlayerPrefs.GetString(key) : null;
            GameObject root = null;
            try
            {
                // Observed quantities are persisted inventory, even if an older save lacks the kit marker.
                PlayerPrefs.SetString(key, "{\"version\":4,\"unlockedLevel\":0,\"price\":5,\"market\":{\"stockUnits\":[145,435,0,0,0,0,0,0,0,0],\"kitGranted\":false,\"initializedUnlockedLevel\":-1}}");
                PlayerPrefs.Save(); root = new GameObject("Existing stock preservation test");
                Component game = root.AddComponent(gameType); gameType.GetMethod("OnEnable", Private).Invoke(game, null);
                object market = Get(game, "Market");
                Assert.AreEqual(145, Call(market, "Units", 0)); Assert.AreEqual(435, Call(market, "Units", 1));
                gameType.GetMethod("OnEnable", Private).Invoke(game, null);
                market = Get(game, "Market");
                Assert.AreEqual(145, Call(market, "Units", 0), "Reopening must preserve saved stock.");
                Assert.AreEqual(435, Call(market, "Units", 1), "Reopening must not add the new-game kit.");
            }
            finally
            {
                if (root != null) UnityEngine.Object.DestroyImmediate(root);
                if (had) PlayerPrefs.SetString(key, prior); else PlayerPrefs.DeleteKey(key);
                PlayerPrefs.Save();
            }
        }

        [Test]
        public void LevelOneStartGrantsOnlyMissingStockBeforeSnapshotAndKeepsItOnLoss()
        {
            Type gameType = Runtime("StreetGame"); string key = (string)gameType.GetField("ProgressKey").GetValue(null);
            bool had = PlayerPrefs.HasKey(key); string prior = had ? PlayerPrefs.GetString(key) : null;
            GameObject root = null;
            try
            {
                PlayerPrefs.SetString(key, "{\"version\":4,\"unlockedLevel\":0,\"price\":5,\"market\":{\"stockUnits\":[145,435,0,0,0,0,0,0,0,0],\"kitGranted\":true,\"initializedUnlockedLevel\":0}}");
                PlayerPrefs.Save(); root = new GameObject("Level one starter stock floor test");
                Component game = root.AddComponent(gameType); gameType.GetMethod("OnEnable", Private).Invoke(game, null);
                object market = Get(game, "Market");
                Assert.AreEqual(145, Call(market, "Units", 0), "Loading alone must not mutate persisted inventory.");
                Assert.AreEqual(435, Call(market, "Units", 1));
                MarketPermitFixture.Provide(game);
                Assert.IsTrue((bool)Get(game, "CanStartRound"), "The level-one button should allow its safe top-up.");
                MarketPermitFixture.Provide(game);
                Assert.IsTrue((bool)Call(game, "TryStartRound"));
                market = Get(game, "Market"); Assert.AreEqual(200, Call(market, "Units", 0)); Assert.AreEqual(435, Call(market, "Units", 1));
                int[] snapshot = (int[])market.GetType().GetProperty("Data", Public).GetValue(market).GetType().GetField("attemptStock").GetValue(market.GetType().GetProperty("Data", Public).GetValue(market));
                Assert.AreEqual(200, snapshot[0]); Assert.AreEqual(435, snapshot[1]);
                object sim = Get(game, "Sim"); Set(sim, "Phase", Enum.Parse(Runtime("RoundPhase"), "Lost"));
                Assert.IsTrue((bool)Call(game, "ProcessRoundResult"));
                if ((bool)Get(game, "HasPendingChulengo")) Assert.IsTrue((bool)Call(game, "TryCollectVictoryReward"), "Explicit normal reward claim preserves legacy payout assertions.");
                Assert.AreEqual(0, Call(Get(game, "Market"), "Units", 0)); Assert.AreEqual(0, Call(Get(game, "Market"), "Units", 1), "2026-12-09: a defeat discards all the purchased stock.");
                Assert.IsTrue((bool)Call(game, "SelectLevel", 0));
                market = Get(game, "Market"); int[] current = (int[])market.GetType().GetProperty("Data", Public).GetValue(market).GetType().GetField("stockUnits").GetValue(market.GetType().GetProperty("Data", Public).GetValue(market));
                current[0] = 199; current[1] = 100; gameType.GetMethod("Save", Private).Invoke(game, null);
                MarketPermitFixture.Provide(game);
                Assert.IsTrue((bool)Call(game, "TryStartRound"), "A partial shortage must be granted before the next first-level attempt.");
                Assert.AreEqual(200, Call(Get(game, "Market"), "Units", 0)); Assert.AreEqual(200, Call(Get(game, "Market"), "Units", 1));
            }
            finally
            {
                if (root != null) UnityEngine.Object.DestroyImmediate(root);
                if (had) PlayerPrefs.SetString(key, prior); else PlayerPrefs.DeleteKey(key);
                PlayerPrefs.Save();
            }
        }

        [Test]
        public void LifecyclePersistsKitRecoversAbandonmentAndSettlesLossOnce()
        {
            Type gameType = Runtime("StreetGame"); string key = (string)gameType.GetField("ProgressKey").GetValue(null);
            bool had = PlayerPrefs.HasKey(key); string prior = had ? PlayerPrefs.GetString(key) : null;
            GameObject root = null;
            try
            {
                PlayerPrefs.DeleteKey(key);
                root = new GameObject("Market lifecycle temporary test"); Component game = root.AddComponent(gameType);
                gameType.GetMethod("OnEnable", Private).Invoke(game, null);
                Component sound = root.GetComponent(Runtime("OrderDeliverySound"));
                if (sound != null) sound.GetType().GetMethod("OnDisable", Private).Invoke(sound, null); // No audible/AudioSource lifecycle in this EditMode fixture.
                object market = Get(game, "Market"); Assert.AreEqual(200, Call(market, "Units", 0)); Assert.AreEqual(200, Call(market, "Units", 1));
                Assert.AreEqual(100000L, Get(market, "BalanceCents"), "Plan C (2026-12-05): a new profile opens with $1.000.");
                Assert.IsTrue((bool)Call(game, "TryStartRound"), "All Boys needs no permits.");
                object sim = Get(game, "Sim"); for (int i = 0; i < 60; i++) Call(sim, "Step", .25f);
                Assert.Greater((int)Get(sim, "Delivered"), 0);
                Assert.AreEqual(200 - (int)Get(sim, "Delivered"), Call(market, "Units", 0));
                gameType.GetMethod("OnApplicationPause", Private).Invoke(game, new object[] { true });
                gameType.GetMethod("OnEnable", Private).Invoke(game, null); // Simulated process recovery of an active snapshot.
                if (sound != null) sound.GetType().GetMethod("OnDisable", Private).Invoke(sound, null);
                market = Get(game, "Market"); Assert.AreEqual(200, Call(market, "Units", 0)); Assert.AreEqual(200, Call(market, "Units", 1));
                // An interrupted attempt (process recovery) still returns its stock and charges nothing.
                Assert.AreEqual(100000L, Get(market, "BalanceCents"));
                Assert.IsTrue((bool)Call(game, "TryStartRound")); sim = Get(game, "Sim");
                for (int i = 0; i < 60; i++) Call(sim, "Step", .25f);
                int gross = (int)Get(sim, "CoinsEarned"); Assert.Greater(gross, 0);
                Set(sim, "Phase", Enum.Parse(Runtime("RoundPhase"), "Lost"));
                Assert.IsTrue((bool)Call(game, "ProcessRoundResult"));
                if ((bool)Get(game, "HasPendingChulengo")) Assert.IsTrue((bool)Call(game, "TryCollectVictoryReward"), "Explicit normal reward claim preserves legacy payout assertions.");
                int delivered = (int)Get(sim, "Delivered");
                Assert.AreEqual(100000L, Get(market, "BalanceCents"), "Plan C: a defeat pays nothing.");
                Assert.AreEqual(0, Call(market, "Units", 0), "2026-12-09: a defeat discards all the purchased stock.");
                Assert.AreEqual(0, Call(market, "Units", 1));
                Assert.IsFalse((bool)Call(game, "ProcessRoundResult")); Assert.IsFalse((bool)Call(game, "Retry"));
                Assert.AreEqual(0, Get(game, "UnlockedLevel")); Assert.IsTrue((bool)Call(game, "ReturnToLevels"));
                Assert.AreEqual("Ready", Get(Get(game, "Sim"), "Phase").ToString());
                ((int[])Get(market, "Data").GetType().GetField("stockUnits").GetValue(Get(market, "Data")))[0] = 0;
                gameType.GetMethod("Save", Private).Invoke(game, null);
                gameType.GetMethod("OnEnable", Private).Invoke(game, null);
                Assert.AreEqual(0, Call(Get(game, "Market"), "Units", 0), "Loading a save alone must not top up stock.");
                MarketPermitFixture.Provide(game);
                Assert.IsTrue((bool)Get(game, "CanStartRound"));
                MarketPermitFixture.Provide(game);
                Assert.IsTrue((bool)Call(game, "TryStartRound"));
                Assert.AreEqual(200, Call(Get(game, "Market"), "Units", 0), "The missing starter amount is granted on level entry.");
                Assert.AreEqual(200, Call(Get(game, "Market"), "Units", 1));
            }
            finally
            {
                if (root != null) UnityEngine.Object.DestroyImmediate(root);
                if (had) PlayerPrefs.SetString(key, prior); else PlayerPrefs.DeleteKey(key);
                PlayerPrefs.Save();
            }
        }
    }
    // Fixtures exercising unrelated gameplay seed the paid preparation, without altering their cash/persistence assertions.
    internal static class MarketPermitFixture
    {
        internal static void Provide(object game, int? levelId = null)
        {
            var market = game.GetType().GetProperty("Market").GetValue(game);
            var data = market.GetType().GetProperty("Data").GetValue(market);
            var type = data.GetType();
            type.GetField("preparationLevelId").SetValue(data, levelId ?? (int)game.GetType().GetProperty("SelectedLevel").GetValue(game));
            type.GetField("municipalPermitPurchased").SetValue(data, true);
            type.GetField("policeContributionPurchased").SetValue(data, true);
        }
    }

}
