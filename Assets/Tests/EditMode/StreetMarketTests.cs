using System;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
namespace HayChoriYPaty.Tests
{
    // Runtime stays in Assembly-CSharp; EditMode tests bind by reflection.
    public sealed class StreetMarketTests
    {
        const BindingFlags Public = BindingFlags.Public | BindingFlags.Instance;
        Type simType, balanceType, marketType, dataType;
        [SetUp] public void Setup()
        {
            simType=Type.GetType("HayChoriYPaty.StreetSimulation, Assembly-CSharp",true);
            balanceType=Type.GetType("HayChoriYPaty.StreetBalance, Assembly-CSharp",true);
            marketType=Type.GetType("HayChoriYPaty.StreetMarket, Assembly-CSharp",true);
            dataType=Type.GetType("HayChoriYPaty.StreetMarketData, Assembly-CSharp",true);
        }
        object Sim(int level=0) => Activator.CreateInstance(simType,new object[]{Activator.CreateInstance(balanceType),level,5f,0,1,0});
        object Market(object data=null,object balance=null) => Activator.CreateInstance(marketType,new[]{data??Activator.CreateInstance(dataType),balance??Activator.CreateInstance(balanceType)});
        static object Call(object target,string name,params object[] args)
        {
            var methods = target.GetType().GetMethods(Public);
            for (int i = 0; i < methods.Length; i++)
            {
                var parameters = methods[i].GetParameters();
                if (methods[i].Name != name || parameters.Length != args.Length) continue;
                bool compatible = true;
                for (int p = 0; p < parameters.Length; p++)
                    if (args[p] != null && !parameters[p].ParameterType.IsInstanceOfType(args[p])) { compatible = false; break; }
                if (compatible) return methods[i].Invoke(target, args);
            }
            throw new MissingMethodException(target.GetType().FullName, name);
        }
        static object CallStatic(Type target,string name,params object[] args) => target.GetMethod(name,BindingFlags.Public|BindingFlags.Static).Invoke(null,args);
        static object Get(object target,string name) => target.GetType().GetProperty(name,Public).GetValue(target,null);
        [Test] public void JsonKeepsCentsAndNormalizesExistingStock()
        {
            object data=Activator.CreateInstance(dataType); dataType.GetField("balanceCents").SetValue(data,257L);
            dataType.GetField("stockUnits").SetValue(data,new[]{-3,2});
            object restored=JsonUtility.FromJson(JsonUtility.ToJson(data),dataType); object market=Market(restored);
            Assert.AreEqual(257L,Get(market,"BalanceCents")); Assert.AreEqual(0,Call(market,"Units",0)); Assert.AreEqual(2,Call(market,"Units",1));
            Assert.AreEqual(1600,Call(market,"PackPriceCents",8));
            object shortBalance=Activator.CreateInstance(balanceType);
            object marketConfig=balanceType.GetField("market",Public).GetValue(shortBalance);
            marketConfig.GetType().GetField("packPricesCents",Public).SetValue(marketConfig,new[]{999});
            Assert.AreEqual(1600,Call(Market(null,shortBalance),"PackPriceCents",8));
        }
        [Test] public void MunicipalPermitPurchaseChargesExactlyOnceAndIsNotAnIngredient()
        {
            object data=Activator.CreateInstance(dataType);
            dataType.GetField("balanceCents").SetValue(data,56500L);
            dataType.GetField("preparationLevelId").SetValue(data,2);
            object market=Market(data);

            Assert.IsTrue((bool)Call(market,"TryBuyPreparationPermit",0,2));
            Assert.IsFalse((bool)Call(market,"TryBuyPreparationPermit",0,2),"A repeated tap must not charge twice.");
            Assert.AreEqual(28000L,Get(market,"BalanceCents"));
            object saved=Get(market,"Data");
            Assert.IsTrue((bool)dataType.GetField("municipalPermitPurchased").GetValue(saved));
            Assert.IsFalse((bool)dataType.GetField("policeContributionPurchased").GetValue(saved));
            Assert.AreEqual(0L,(long)dataType.GetField("cumulativePurchaseSpendCents").GetValue(saved));
        }
        [Test] public void PolicePermitAndBothPurchasesUseCentralPrice()
        {
            object data=Activator.CreateInstance(dataType);
            dataType.GetField("balanceCents").SetValue(data,56500L);
            dataType.GetField("preparationLevelId").SetValue(data,2);
            object market=Market(data);

            Assert.IsTrue((bool)Call(market,"TryBuyPreparationPermit",1,2));
            Assert.IsTrue((bool)Call(market,"TryBuyPreparationPermit",0,2));
            Assert.IsFalse((bool)Call(market,"TryBuyPreparationPermit",1,2));
            Assert.AreEqual(0L,Get(market,"BalanceCents"));
            object saved=Get(market,"Data");
            Assert.IsTrue((bool)dataType.GetField("municipalPermitPurchased").GetValue(saved));
            Assert.IsTrue((bool)dataType.GetField("policeContributionPurchased").GetValue(saved));
        }
        // Plan D (2026-12-06): habilitación + contribución = ceil5(quota sales × 25 %), Chicago included since 2026-12-09, All Boys and TD free.
        [TestCase(0,0L,0L)] [TestCase(1,25000L,25000L)] [TestCase(9,0L,0L)] [TestCase(2,28500L,28000L)]
        [TestCase(12,44500L,44000L)] [TestCase(3,52500L,52500L)] [TestCase(13,0L,0L)] [TestCase(11,54000L,53500L)]
        [TestCase(4,79500L,79500L)] [TestCase(5,73500L,73500L)] [TestCase(10,0L,0L)] [TestCase(6,104000L,103500L)]
        [TestCase(7,92000L,91500L)] [TestCase(14,0L,0L)] [TestCase(8,101000L,101000L)]
        public void PermitPricesFollowEachLevelsExpectedSales(int level,long municipal,long police)
        {
            object market=Market(Activator.CreateInstance(dataType));
            Assert.AreEqual(municipal,Call(market,"PreparationPermitPriceCents",0,level));
            Assert.AreEqual(police,Call(market,"PreparationPermitPriceCents",1,level));
            Assert.AreEqual(municipal==0L,Call(market,"PreparationPermitsExempt",level));
            Assert.AreEqual(municipal==0L,Call(market,"HasRequiredPreparationPermits",level),"Free levels need no purchase.");
        }
        [Test] public void ExemptLevelsRefusePermitPurchases()
        {
            object data=Activator.CreateInstance(dataType);
            dataType.GetField("balanceCents").SetValue(data,100000L);
            dataType.GetField("preparationLevelId").SetValue(data,0);
            object market=Market(data);
            Assert.IsFalse((bool)Call(market,"TryBuyPreparationPermit",0,0));
            Assert.AreEqual(100000L,Get(market,"BalanceCents"));
        }
        [Test] public void InsufficientBalanceRejectsPermitWithoutMutation()
        {
            object data=Activator.CreateInstance(dataType);
            dataType.GetField("balanceCents").SetValue(data,28499L);
            dataType.GetField("preparationLevelId").SetValue(data,2);
            object market=Market(data);

            Assert.IsFalse((bool)Call(market,"TryBuyPreparationPermit",0,2));
            Assert.AreEqual(28499L,Get(market,"BalanceCents"));
            Assert.IsFalse((bool)dataType.GetField("municipalPermitPurchased").GetValue(Get(market,"Data")));
        }
        [Test] public void PermitPurchasesSurviveSerializationAndClearOnlyForANewPreparation()
        {
            object data=Activator.CreateInstance(dataType);
            dataType.GetField("balanceCents").SetValue(data,56500L);
            dataType.GetField("preparationLevelId").SetValue(data,2);
            object market=Market(data);
            Assert.IsTrue((bool)Call(market,"TryBuyPreparationPermit",0,2));
            object loadedData=JsonUtility.FromJson(JsonUtility.ToJson(Get(market,"Data")),dataType);
            object restored=Market(loadedData);
            Assert.IsTrue((bool)Call(restored,"IsPreparationPermitPurchased",0,2));
            Assert.IsFalse((bool)Call(restored,"SelectPreparationLevel",2));
            Assert.IsTrue((bool)Call(restored,"IsPreparationPermitPurchased",0,2));
            Assert.IsTrue((bool)Call(restored,"SelectPreparationLevel",3));
            Assert.IsFalse((bool)Call(restored,"IsPreparationPermitPurchased",0,3));
            Assert.AreEqual(28000L,Get(restored,"BalanceCents"),"Changing the preparation clears flags without refunding the purchase.");
        }
        [Test] public void ConsumingSuccessfulPreparationClearsFlagsWithoutChangingEconomy()
        {
            object data=Activator.CreateInstance(dataType);
            dataType.GetField("balanceCents").SetValue(data,56500L);
            dataType.GetField("preparationLevelId").SetValue(data,2);
            object market=Market(data);
            Assert.IsTrue((bool)Call(market,"TryBuyPreparationPermit",0,2));
            Assert.IsTrue((bool)Call(market,"TryBuyPreparationPermit",1,2));
            Call(market,"ConsumePreparationPermits",2);
            Assert.IsFalse((bool)Call(market,"IsPreparationPermitPurchased",0,2));
            Assert.IsFalse((bool)Call(market,"IsPreparationPermitPurchased",1,2));
            Assert.AreEqual(0L,Get(market,"BalanceCents"));
        }
        [Test] public void LegacyMarketSaveWithoutPreparationFieldsLoadsWithoutPermits()
        {
            object legacy=JsonUtility.FromJson("{\"balanceCents\":12345}",dataType);
            object market=Market(legacy);
            object restored=Get(market,"Data");

            Assert.AreEqual(12345L,Get(market,"BalanceCents"));
            Assert.IsFalse((bool)dataType.GetField("municipalPermitPurchased").GetValue(restored));
            Assert.IsFalse((bool)dataType.GetField("policeContributionPurchased").GetValue(restored));
            Assert.AreEqual(0,Call(market,"Units",0));
        }
        [Test] public void MarketWatermarksKeepHuracanAndArgentinosInSeparateStableSlots()
        {
            object data = Activator.CreateInstance(dataType);
            object market = Market(data);
            long[] sales = (long[])dataType.GetField("highestRecognizedSalesByLevel").GetValue(Get(market, "Data"));
            bool[] paid = (bool[])dataType.GetField("bonusPaidByLevel").GetValue(Get(market, "Data"));
            Assert.AreEqual(15, sales.Length); Assert.AreEqual(15, paid.Length);
            sales[11] = 1100; sales[12] = 1200; paid[11] = true;
            object restored = Market(JsonUtility.FromJson(JsonUtility.ToJson(Get(market, "Data")), dataType));
            sales = (long[])dataType.GetField("highestRecognizedSalesByLevel").GetValue(Get(restored, "Data"));
            paid = (bool[])dataType.GetField("bonusPaidByLevel").GetValue(Get(restored, "Data"));
            Assert.AreEqual(1100L, sales[11]); Assert.AreEqual(1200L, sales[12]);
            Assert.IsTrue(paid[11]); Assert.IsFalse(paid[12]);
        }
        [Test] public void ArgentinosLegacyProgressionRepairUsesCampaignPredecessor()
        {
            object balance = Activator.CreateInstance(balanceType), data = Activator.CreateInstance(dataType);
            long[] sales = (long[])dataType.GetField("highestRecognizedSalesByLevel").GetValue(data);
            bool[] paid = (bool[])dataType.GetField("bonusPaidByLevel").GetValue(data);
            sales[2] = long.MaxValue; paid[2] = true; // campaign predecessor of Argentinos is level 2 in the 15-level order
            object market = Market(data, balance), argentinos = Sim(12);
            long expected = (long)Call(market, "MinimumPurchaseCostCents", argentinos);

            Assert.Greater(expected, 0L);
            Assert.AreEqual(expected, Call(market, "ReconcileLegacyProgressionBalance", argentinos, 12));
            Assert.AreEqual(expected, Get(market, "BalanceCents"));
            Assert.IsTrue((bool)dataType.GetField("legacyTransitionRepairApplied").GetValue(Get(market, "Data")));
        }
        [Test] public void RecipesUseActualCatalogGoalsAndBreadIsShared()
        {
            object market=Market(), sim=Sim(4); int[] req=(int[])Call(market,"RequiredUnits",sim);
            Assert.AreEqual((int)Call(sim,"GetProductGoal",0)+(int)Call(sim,"GetProductGoal",2)+(int)Call(sim,"GetProductGoal",3),req[1]);
            Assert.AreEqual(Call(sim,"GetProductGoal",1),req[3]);
            Assert.AreEqual(req[1],Call(market,"MissingUnits",sim,1));
            int fernetGoal=(int)Call(sim,"GetProductGoal",5);
            Assert.Greater(fernetGoal,0,"This level sells Fernet.");
            Assert.AreEqual(fernetGoal,req[8],"Fernet ingredients are required to begin a round (2026-12-09).");
            Assert.AreEqual(fernetGoal,req[9],"Large Coca ingredients are required to begin a round (2026-12-09).");
            Assert.AreEqual((fernetGoal+3)/4,Call(market,"MissingPacks",sim,8));
            Assert.AreEqual((fernetGoal+3)/4,Call(market,"MissingPacks",sim,9));
            Assert.IsFalse((bool)Call(market,"IsIngredientUnlocked",8,0));
            Assert.IsTrue((bool)Call(market,"IsIngredientUnlocked",8,4));
        }
        [Test] public void CampaignMarketGateUsesExplicitStableIdUnlocksInsteadOfLegacyFrontier()
        {
            object market = Market();
            bool[] unlocked = new bool[15]; unlocked[0] = true; unlocked[1] = true;
            Assert.IsTrue((bool)Call(market, "IsIngredientUnlocked", 0, unlocked, 10));
            Assert.IsFalse((bool)Call(market, "IsIngredientUnlocked", 8, unlocked, 10),
                "A high legacy frontier must not unlock Fernet ingredients after campaign reorder.");
            Assert.IsFalse((bool)Call(market, "IsIngredientUnlocked", 2, unlocked, 10));
            unlocked[12] = true;
            Assert.IsTrue((bool)Call(market, "IsIngredientUnlocked", 7, unlocked, 0),
                "An explicitly unlocked Argentinos ID exposes its configured catalog (Cerveza).");
            Assert.IsFalse((bool)Call(market, "IsIngredientUnlocked", 4, unlocked, 0),
                "Argentinos (2026-12-09, Chori/Paty/Coca/Cerveza) does not sell Bondiola.");
            Assert.IsFalse((bool)Call(market, "IsIngredientUnlocked", 8, unlocked, 0),
                "Argentinos (2026-12-09) no longer sells Fernet, so it must not expose that ingredient.");
        }
        [Test] public void BothDefenseLevelsStartWithoutLegacyQuotaStockWhileTraditionalGateStaysIntact()
        {
            for (int level = 9; level <= 10; level++)
            {
                object data = Activator.CreateInstance(dataType), market = Market(data), defense = Sim(level);
                CollectionAssert.AreEqual(new int[10], (int[])Call(market, "RequiredUnits", defense));
                Assert.IsTrue((bool)Call(market, "HasRequiredStock", defense));
                Assert.IsTrue((bool)Call(market, "BeginAttempt", defense));
                Assert.AreEqual(0, Call(defense, "GetProductGoal", 0));
                Assert.AreEqual(0, Call(defense, "GetProductGoal", 4));
                Assert.AreEqual(0f, Get(defense, "TimeRemaining"));
                // Los Redondos serves its authored five-product Defense menu; Camioneros keeps the Chori/Coca pair.
                Assert.AreEqual(level == 10 ? 7 : 2, Get(defense, "ProductCount")); // Los Redondos sells Racing's seven products (2026-11-24)
                // 2026-11-24 (a pedido): Camioneros opens with 20 coins (50 until 2026-11-24) and Los Redondos (La Renga's C) with 40.
                Assert.AreEqual(level == 10 ? 40 : 20, CallStatic(simType, "GetStartingCoinsForLevel", Activator.CreateInstance(balanceType), level));
            }
            object ordinaryMarket = Market(), ordinary = Sim(8);
            Assert.IsFalse((bool)Call(ordinaryMarket, "HasRequiredStock", ordinary));
            Assert.Greater((float)Get(ordinary, "TimeRemaining"), 0f);
            Assert.Greater((int)Call(ordinary, "GetProductGoal", 0), 0);
        }

        // 2026-12-09: the old Vélez exception (inexhaustible Chori/Paty, no Mercado gate) was removed; every level works the same.
        [Test] public void VelezRequiresSandwichIngredientsBeforeStartingLikeEveryOtherLevel()
        {
            object sim = Sim(2), data = Activator.CreateInstance(dataType), market = Market(data);
            int[] required = (int[])Call(market, "RequiredUnits", sim);
            for (int ingredient = 0; ingredient <= 3; ingredient++)
                Assert.Greater(required[ingredient], 0, "Vélez's Chori/Paty need Mercado stock, ingredient " + ingredient + ".");
            Assert.Greater(required[6], 0, "Vélez's Coca keeps its gate.");
            Assert.IsFalse((bool)Call(market, "HasRequiredStock", sim), "An empty Mercado cannot start Vélez.");
            dataType.GetField("stockUnits").SetValue(data, (int[])required.Clone());
            market = Market(data);
            Assert.IsTrue((bool)Call(market, "HasRequiredStock", sim), "Buying the required stock lets Vélez start.");
            Assert.IsTrue((bool)Call(market, "BeginAttempt", sim));
        }
        // 2026-12-09 (user): Fernet is gated like every other product; one serving costs the same as a Vacío sandwich.
        [Test] public void FernetIngredientsAreRequiredWhenItsProductIsAvailableAndCostLikeVacio()
        {
            object sim = Sim(4), data = Activator.CreateInstance(dataType), market = Market(data);
            for (int level = 0; level < 11; level++)
            {
                object levelSim = Sim(level);
                int goal = (int)Call(levelSim, "GetProductGoal", 5);
                int[] levelRequirements = (int[])Call(market, "RequiredUnits", levelSim);
                Assert.AreEqual(goal, levelRequirements[8], "Fernet ingredient follows the Fernet goal at level " + (level + 1) + ".");
                Assert.AreEqual(goal, levelRequirements[9], "Large Coca ingredient follows the Fernet goal at level " + (level + 1) + ".");
            }
            int[] required = (int[])Call(market, "RequiredUnits", sim);
            Assert.Greater(required[8], 0);
            dataType.GetField("stockUnits").SetValue(data, (int[])required.Clone());
            market = Market(data);
            Assert.IsTrue((bool)Call(market, "HasRequiredStock", sim), "Full stock lets the round start.");
            var short8 = (int[])required.Clone(); short8[8]--;
            dataType.GetField("stockUnits").SetValue(data, short8);
            market = Market(data);
            Assert.IsFalse((bool)Call(market, "HasRequiredStock", sim), "One missing Fernet unit blocks the market gate.");
            int[] cents = { (int)Call(market, "PackPriceCents", 8), (int)Call(market, "PackPriceCents", 9),
                (int)Call(market, "PackPriceCents", 5), (int)Call(market, "PackPriceCents", 1) };
            Assert.AreEqual(cents[2] + cents[3], cents[0] / 4 + cents[1] / 4, "A Fernet serving (4-portion packs) costs the same as a Vacío serving (Vacío + bread).");
        }
        [Test] public void NewGameKitUsesExactLevelOneRecipeGoalsAndAddsOnlyRequiredIngredients()
        {
            object balance=Activator.CreateInstance(balanceType), data=Activator.CreateInstance(dataType), market=Market(data,balance);
            Call(market,"InitializeNewGameKit");
            Assert.AreEqual(200,Call(market,"Units",0)); Assert.AreEqual(200,Call(market,"Units",1));
            for(int i=2;i<10;i++) Assert.AreEqual(0,Call(market,"Units",i),"No optional ingredient should be included.");
            // The first-level recipe goal remains the authority if its configured amount changes.
            Array levels=(Array)balanceType.GetField("levelBalances",Public).GetValue(balance);
            object first=levels.GetValue(0); int[] goals=(int[])first.GetType().GetField("goalsByProductId",Public).GetValue(first); goals[0]=201;
            data=Activator.CreateInstance(dataType); market=Market(data,balance); Call(market,"InitializeNewGameKit");
            Assert.AreEqual(201,Call(market,"Units",0)); Assert.AreEqual(201,Call(market,"Units",1));
        }

        [Test] public void LevelOneStockFloorFillsOnlyShortagesAndNeverAppliesToLaterLevels()
        {
            object data=Activator.CreateInstance(dataType), market=Market(data), levelOne=Sim(0);
            int[] stock=(int[])dataType.GetField("stockUnits").GetValue(data); stock[0]=145; stock[1]=435;
            Assert.IsTrue((bool)Call(market,"CanMeetRequiredStockWithLevelOneFloor",levelOne));
            Assert.IsFalse((bool)Call(market,"HasRequiredStock",levelOne));
            Assert.IsTrue((bool)Call(market,"EnsureLevelOneStartingStock",levelOne));
            Assert.AreEqual(200,Call(market,"Units",0)); Assert.AreEqual(435,Call(market,"Units",1));
            Assert.IsFalse((bool)Call(market,"EnsureLevelOneStartingStock",levelOne),"A repeat entry must not grant beyond the floor.");
            stock[0]=199; stock[1]=50;
            Assert.IsTrue((bool)Call(market,"EnsureLevelOneStartingStock",levelOne));
            Assert.AreEqual(200,Call(market,"Units",0)); Assert.AreEqual(200,Call(market,"Units",1));
            object levelTwo=Sim(1); stock[0]=145; stock[1]=150;
            Assert.IsFalse((bool)Call(market,"CanMeetRequiredStockWithLevelOneFloor",levelTwo));
            Assert.IsFalse((bool)Call(market,"EnsureLevelOneStartingStock",levelTwo));
            Assert.AreEqual(145,Call(market,"Units",0)); Assert.AreEqual(150,Call(market,"Units",1));
        }
        [Test] public void PurchaseRejectsDuplicateFutureIngredientAndNumericOverflow()
        {
            object data=Activator.CreateInstance(dataType), market=Market(data), sim=Sim(); Call(market,"Initialize",0);
            dataType.GetField("balanceCents").SetValue(Get(market,"Data"),100000L);
            int before=(int)Call(market,"Units",0);
            Assert.IsFalse((bool)Call(market,"TryBuy",sim,8,1,0,1L));
            Assert.IsFalse((bool)Call(market,"TryBuy",sim,0,int.MaxValue,0,1L));
            Assert.IsTrue((bool)Call(market,"TryBuy",sim,0,1,0,1L));
            Assert.IsFalse((bool)Call(market,"TryBuy",sim,0,1,0,1L));
            Assert.AreEqual(before+1,Call(market,"Units",0));
        }
        [Test] public void ReservationsRequireAttemptAndReleaseOnAbort()
        {
            object market=Market(), sim=Sim(); Call(market,"Initialize",0);
            Assert.IsFalse((bool)Call(market,"TryReserveFood",11,0));
            Assert.IsTrue((bool)Call(market,"BeginAttempt",sim)); int before=(int)Call(market,"Units",0);
            Assert.IsTrue((bool)Call(market,"TryReserveFood",11,0)); Assert.IsFalse((bool)Call(market,"TryReserveFood",11,0));
            Assert.IsFalse((bool)Call(market,"ConsumeReservedFood",11,1));
            Assert.IsTrue((bool)Call(market,"ConsumeReservedFood",11,0)); Assert.IsFalse((bool)Call(market,"ConsumeReservedFood",11,0));
            Call(market,"AbortAttempt"); Assert.AreEqual(before,Call(market,"Units",0));
        }
        static void Set(object target,string field,object value)
        {
            FieldInfo backing=target.GetType().GetField("<"+field+">k__BackingField",BindingFlags.Instance|BindingFlags.NonPublic);
            Assert.IsNotNull(backing,field+" backing field"); backing.SetValue(target,value);
        }
        // 2026-12-09 (a pedido): finishing a normal-level attempt, won or lost, discards ALL the purchased stock; a free replay of an
        // already-won level leaves the stock alone. Abandoning mid-round is a defeat and discards it too.
        [Test] public void FinishingOrAbandoningANormalAttemptDiscardsAllPurchasedStock()
        {
            Type phase=Type.GetType("HayChoriYPaty.RoundPhase, Assembly-CSharp",true);
            int[] Stock(object market)=>(int[])dataType.GetField("stockUnits").GetValue(Get(market,"Data"));
            object market=Market(), sim=Sim(); Call(market,"Initialize",0);
            Assert.Greater(Stock(market)[0],0,"The starter kit leaves stock to discard.");
            Assert.IsTrue((bool)Call(market,"BeginAttempt",sim));
            Set(sim,"CoinsEarned",40); Set(sim,"Phase",Enum.Parse(phase,"Lost"));
            Call(market,"SettleAttempt",sim);
            CollectionAssert.AreEqual(new int[10],Stock(market),"A defeat discards every purchased unit, not only the delivered ones.");

            market=Market(); sim=Sim(); Call(market,"Initialize",0);
            Assert.IsTrue((bool)Call(market,"BeginAttempt",sim));
            Set(sim,"CoinsEarned",40); Set(sim,"Phase",Enum.Parse(phase,"Won"));
            Call(market,"SettleAttempt",sim);
            CollectionAssert.AreEqual(new int[10],Stock(market),"A victory discards the leftover stock too.");

            market=Market(); sim=Sim(); Call(market,"Initialize",0);
            Assert.IsTrue((bool)Call(market,"BeginAttempt",sim));
            Call(market,"AbandonAttempt");
            CollectionAssert.AreEqual(new int[10],Stock(market),"Abandoning a normal level is a defeat: the stock is not returned.");

            market=Market(); sim=Sim(); Call(market,"Initialize",0);
            int[] before=(int[])Stock(market).Clone();
            Assert.IsTrue((bool)marketType.GetMethod("BeginReplayAttempt",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(market,new[]{sim}));
            Set(sim,"CoinsEarned",40); Set(sim,"Phase",Enum.Parse(phase,"Won"));
            Call(market,"SettleAttempt",sim);
            CollectionAssert.AreEqual(before,Stock(market),"A free replay of a won level never touches the stock.");
        }
        // 2026-12-15: defeat pays nothing; every victory 30 % + 1 × leftover + seconds left × $2 × level number;
        // Tower Defense pays no coins, won or lost (its reward is tickets).
        [Test] public void SettlementPaysSalesLeftoverAndTimeOnlyOnVictory()
        {
            Type phase=Type.GetType("HayChoriYPaty.RoundPhase, Assembly-CSharp",true);
            object market=Market(), sim=Sim(); Call(market,"Initialize",0);
            int[] before=(int[])((int[])dataType.GetField("stockUnits").GetValue(Get(market,"Data"))).Clone();
            Assert.IsTrue((bool)Call(market,"BeginAttempt",sim));
            Assert.IsTrue((bool)Call(market,"TryReserveFood",11,0)); Assert.IsTrue((bool)Call(market,"ConsumeReservedFood",11,0));
            Set(sim,"CoinsEarned",40); Set(sim,"Coins",3); Set(sim,"Phase",Enum.Parse(phase,"Lost"));
            object result=Call(market,"SettleAttempt",sim);
            Assert.AreEqual(0L,result.GetType().GetField("recognizedSalesCents",Public).GetValue(result));
            Assert.AreEqual(0L,result.GetType().GetField("bonusCents",Public).GetValue(result));
            Assert.AreEqual(0L,result.GetType().GetField("earnedCents",Public).GetValue(result));
            Assert.AreEqual(0,Call(market,"Units",0),"2026-12-09: a defeat discards all the purchased stock.");
            Assert.AreSame(result,Call(market,"SettleAttempt",sim));
            object persisted=JsonUtility.FromJson(JsonUtility.ToJson(Get(market,"Data")),dataType);
            Assert.IsNotNull(dataType.GetField("lastResult").GetValue(persisted));
            Array.Copy(before,(int[])dataType.GetField("stockUnits").GetValue(Get(market,"Data")),before.Length); // the player re-buys the whole stock the defeat discarded
            object first=Sim(); Assert.IsTrue((bool)Call(market,"BeginAttempt",first));
            Set(first,"CoinsEarned",60); Set(first,"Coins",4); Set(first,"Elapsed",80f); Set(first,"Phase",Enum.Parse(phase,"Won"));
            object win=Call(market,"SettleAttempt",first);
            // All Boys (level 1): 110 s clock, so 30 s are left and each one is worth $2.
            Assert.AreEqual(1800L,win.GetType().GetField("recognizedSalesCents",Public).GetValue(win));
            Assert.AreEqual(30,win.GetType().GetField("timeLeftSeconds",Public).GetValue(win));
            Assert.AreEqual(6000L,win.GetType().GetField("timeBonusCents",Public).GetValue(win));
            Assert.AreEqual(6400L,win.GetType().GetField("bonusCents",Public).GetValue(win));
            Assert.AreEqual(8200L,win.GetType().GetField("earnedCents",Public).GetValue(win));
            Assert.IsFalse((bool)win.GetType().GetField("replay",Public).GetValue(win));
            Assert.AreSame(win,Call(market,"SettleAttempt",first));
            object replay=Sim();
            Assert.IsTrue((bool)marketType.GetMethod("BeginReplayAttempt",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(market,new[]{replay}));
            Set(replay,"CoinsEarned",80); Set(replay,"Coins",9); Set(replay,"Elapsed",110f); Set(replay,"Phase",Enum.Parse(phase,"Won"));
            object replayWin=Call(market,"SettleAttempt",replay);
            Assert.AreEqual(2400L,replayWin.GetType().GetField("recognizedSalesCents",Public).GetValue(replayWin));
            Assert.AreEqual(0L,replayWin.GetType().GetField("timeBonusCents",Public).GetValue(replayWin),"No time left, no time prize.");
            Assert.AreEqual(900L,replayWin.GetType().GetField("bonusCents",Public).GetValue(replayWin));
            Assert.IsTrue((bool)replayWin.GetType().GetField("replay",Public).GetValue(replayWin));
            foreach (bool won in new[]{false,true})
            {
                object defense=Sim(9); Assert.IsTrue((bool)Call(market,"BeginAttempt",defense));
                Set(defense,"CoinsEarned",101); Set(defense,"Coins",7); Set(defense,"Phase",Enum.Parse(phase,won?"Won":"Lost"));
                object td=Call(market,"SettleAttempt",defense);
                Assert.AreEqual(0L,td.GetType().GetField("recognizedSalesCents",Public).GetValue(td),"Tower Defense pays no share of sales.");
                Assert.AreEqual(0L,td.GetType().GetField("bonusCents",Public).GetValue(td),"Tower Defense pays no leftover bonus.");
                Assert.AreEqual(0L,td.GetType().GetField("earnedCents",Public).GetValue(td));
            }
        }
        [Test] public void AttemptsRequireReadyAndAllElevenCostsStayFinite()
        {
            object market=Market();
            for(int level=0;level<11;level++)
            {
                object sim=Sim(level); long cost=(long)Call(market,"MinimumPurchaseCostCents",sim);
                if (level == 9 || level == 10) Assert.AreEqual(0L, cost, "Defense has no legacy quota stock requirement.");
                else Assert.Greater(cost,0L, "Traditional level " + level);
                Assert.Less(cost,long.MaxValue);
            }
            object ready=Sim(); Call(market,"Initialize",0); Assert.IsTrue((bool)Call(market,"BeginAttempt",ready));
            Assert.IsFalse((bool)Call(market,"BeginAttempt",ready)); Call(market,"AbortAttempt");
        }
        [Test] public void ReadyCannotSettleAndUnaffordablePurchaseRejectsAtomically()
        {
            object data=Activator.CreateInstance(dataType), market=Market(data), sim=Sim(); Call(market,"Initialize",0);
            Assert.IsTrue((bool)Call(market,"BeginAttempt",sim)); Assert.IsNull(Call(market,"SettleAttempt",sim));
            Assert.IsTrue((bool)dataType.GetField("attemptActive").GetValue(Get(market,"Data"))); Call(market,"AbortAttempt");
            market=Market(); Call(market,"Initialize",1); sim=Sim(1);
            int[] stock=(int[])dataType.GetField("stockUnits").GetValue(Get(market,"Data")); Array.Clear(stock,0,stock.Length);
            dataType.GetField("balanceCents").SetValue(Get(market,"Data"),0L);
            long op=(long)Get(market,"NextPurchaseId");
            Assert.IsFalse((bool)Call(market,"TryBuy",sim,0,1,1,op));
            Assert.AreEqual(0L,Get(market,"BalanceCents")); Assert.AreEqual(0,Call(market,"Units",0));
            Assert.AreEqual(op,Get(market,"NextPurchaseId"));
            Assert.IsFalse((bool)Call(market,"HasRequiredStock",sim));
        }
        [Test] public void ReservationsCannotSpendOtherProductsSharedBreadQuota()
        {
            object balance=Activator.CreateInstance(balanceType);
            Array levels=(Array)balanceType.GetField("levelBalances",Public).GetValue(balance);
            object level=levels.GetValue(3); int[] goals=(int[])level.GetType().GetField("goalsByProductId",Public).GetValue(level);
            Array.Clear(goals,0,goals.Length);
            object sim=Activator.CreateInstance(simType,new object[]{balance,3,5f,0,1,0});
            int count=(int)simType.GetProperty("ProductCount",Public).GetValue(sim,null);
            for(int slot=0;slot<count;slot++){int product=(int)simType.GetMethod("GetAvailableProduct",Public).Invoke(sim,new object[]{slot});goals[product]=1;}
            sim=Activator.CreateInstance(simType,new object[]{balance,3,5f,0,1,0});
            object data=Activator.CreateInstance(dataType), market=Market(data,balance);
            int[] required=(int[])Call(market,"RequiredUnits",sim); dataType.GetField("stockUnits").SetValue(data,required);
            market=Market(data,balance); Assert.IsTrue((bool)Call(market,"BeginAttempt",sim));
            Assert.IsTrue((bool)Call(market,"TryReserveFood",51,0));
            Assert.IsTrue((bool)Call(market,"TryReserveFood",52,2)); // Bondiola still has its shared pan portion.
            Assert.IsFalse((bool)Call(market,"TryReserveFood",53,0)); // No surplus pan can be tied up by extra Chori.
            ((int[])dataType.GetField("stockUnits").GetValue(Get(market,"Data")))[0]++;
            ((int[])dataType.GetField("stockUnits").GetValue(Get(market,"Data")))[1]++;
            Assert.IsTrue((bool)Call(market,"TryReserveFood",53,0)); // Extra sales are allowed once other quotas are protected.
            Assert.IsFalse((bool)Call(market,"TryReserveFood",54,0));
        }
        [Test] public void FernetIngredientsArePurchasableFiniteStockAndAbortRestoresIt()
        {
            object sim=Sim(4), market=Market(); Call(market,"Initialize",4);
            object data=Get(market,"Data"); dataType.GetField("balanceCents").SetValue(data,800L);
            int[] stock=(int[])dataType.GetField("stockUnits").GetValue(data);
            int[] required=(int[])Call(market,"RequiredUnits",sim);
            Assert.Greater(required[8],3); Assert.AreEqual(required[8],required[9]);
            stock[8]=3; stock[9]=2;
            Assert.AreEqual((required[8]-3+3)/4,Call(market,"MissingPacks",sim,8));
            Assert.AreEqual(required[9]-2,Call(market,"MissingUnits",sim,9));
            Assert.AreEqual((required[9]-2+3)/4,Call(market,"MissingPacks",sim,9));
            Assert.IsTrue((bool)Call(market,"TryBuy",sim,9,1,4,1L));
            Assert.AreEqual(6,Call(market,"Units",9),"Buying a pack of large Coca adds its four portions.");
            stock=(int[])dataType.GetField("stockUnits").GetValue(Get(market,"Data"));
            stock[0]++; stock[1]++; // one actual finite Chori serving beyond its protected minimum
            stock[8]=required[8]; stock[9]=required[9]; // the gate now needs the full Fernet requirement
            int stock0Before=stock[0], stock1Before=stock[1];
            Assert.IsTrue((bool)Call(market,"BeginAttempt",sim));
            Assert.IsTrue((bool)Call(market,"TryReserveFood",91,0));
            Assert.IsTrue((bool)Call(market,"ConsumeReservedFood",91,0));
            Assert.AreEqual(stock0Before-1,Call(market,"Units",0));
            Assert.AreEqual(stock1Before-1,Call(market,"Units",1));
            Assert.AreEqual(required[8],Call(market,"Units",8));
            Assert.AreEqual(required[9],Call(market,"Units",9));
            object restored=Market(JsonUtility.FromJson(JsonUtility.ToJson(Get(market,"Data")),dataType));
            Assert.IsTrue((bool)Call(restored,"RecoverAbandonedAttempt"));
            Assert.AreEqual(stock0Before,Call(restored,"Units",0));
            Assert.AreEqual(stock1Before,Call(restored,"Units",1));
            Assert.AreEqual(required[8],Call(restored,"Units",8));
            Assert.AreEqual(required[9],Call(restored,"Units",9));
            Assert.IsFalse((bool)Call(restored,"RecoverAbandonedAttempt"));
        }

        [Test] public void LegacyMigrationUsesHighestUnlockAndGrantsKitOnlyOnce()
        {
            object market=Market(); Call(market,"Initialize",3); object data=Get(market,"Data");
            long watermark=(long)((Array)dataType.GetField("highestRecognizedSalesByLevel").GetValue(data)).GetValue(0);
            Assert.Greater(watermark,0L);
            object highest=Sim(3); int[] required=(int[])Call(market,"RequiredUnits",highest);
            for(int i=0;i<10;i++) Assert.GreaterOrEqual((int)Call(market,"Units",i),required[i]);
            int before=(int)Call(market,"Units",0); ((int[])dataType.GetField("stockUnits").GetValue(data))[0]=0;
            Call(market,"Initialize",3); Assert.AreEqual(0,Call(market,"Units",0)); Assert.Greater(before,0);
        }
        [Test] public void LegacyProgressionRepairPaysOnlyTheExactNextLevelStockShortageOnce()
        {
            object balance=Activator.CreateInstance(balanceType), data=Activator.CreateInstance(dataType);
            dataType.GetField("balanceCents").SetValue(data,0L);
            dataType.GetField("cumulativePurchaseSpendCents").SetValue(data,0L);
            dataType.GetField("kitGranted").SetValue(data,true);
            dataType.GetField("initializedUnlockedLevel").SetValue(data,1);
            dataType.GetField("stockUnits").SetValue(data,new[]{0,235,0,0,0,0,85,0,0,0});
            ((long[])dataType.GetField("highestRecognizedSalesByLevel").GetValue(data))[0]=50000L;
            ((bool[])dataType.GetField("bonusPaidByLevel").GetValue(data))[0]=true;
            object market=Market(data,balance), levelTwo=Sim(1);

            Assert.AreEqual(58750L,Call(market,"ReconcileLegacyProgressionBalance",levelTwo,1));
            Assert.AreEqual(58750L,Get(market,"BalanceCents"));
            Assert.AreEqual(0,Call(market,"Units",0)); Assert.AreEqual(235,Call(market,"Units",1)); Assert.AreEqual(85,Call(market,"Units",6));
            Assert.AreEqual(0L,Call(market,"ReconcileLegacyProgressionBalance",levelTwo,1),"Persisted migration marker must prevent a second grant.");
            Assert.AreEqual(58750L,Get(market,"BalanceCents"));
            Assert.IsTrue((bool)Call(market,"TryBuy",levelTwo,0,200,1,1L));
            Assert.IsTrue((bool)Call(market,"TryBuy",levelTwo,6,115,1,2L));
            Assert.AreEqual(0L,Get(market,"BalanceCents")); Assert.IsTrue((bool)Call(market,"HasRequiredStock",levelTwo));
            object persisted=JsonUtility.FromJson(JsonUtility.ToJson(Get(market,"Data")),dataType);
            Assert.IsTrue((bool)dataType.GetField("legacyTransitionRepairApplied").GetValue(persisted));
        }

        [Test] public void LegacyProgressionRepairSkipsCurrentCashAndAnyPriorMarketSpend()
        {
            object data=Activator.CreateInstance(dataType), market=Market(data), levelTwo=Sim(1);
            dataType.GetField("kitGranted").SetValue(data,true); dataType.GetField("initializedUnlockedLevel").SetValue(data,1);
            ((long[])dataType.GetField("highestRecognizedSalesByLevel").GetValue(data))[0]=50000L;
            ((bool[])dataType.GetField("bonusPaidByLevel").GetValue(data))[0]=true;
            dataType.GetField("balanceCents").SetValue(data,1L);
            Assert.AreEqual(0L,Call(market,"ReconcileLegacyProgressionBalance",levelTwo,1));
            dataType.GetField("balanceCents").SetValue(data,0L);
            dataType.GetField("cumulativePurchaseSpendCents").SetValue(data,150L);
            Assert.AreEqual(0L,Call(market,"ReconcileLegacyProgressionBalance",levelTwo,1));
            Assert.IsFalse((bool)dataType.GetField("legacyTransitionRepairApplied").GetValue(data));
        }

        [Test] public void LegacyDebtJsonIsIgnoredAndNotWrittenBack()
        {
            string legacy="{\"balanceCents\":1234,\"debtCents\":987654,\"stockUnits\":[0,0,0,0,0,0,0,0,0,0]}";
            object data=JsonUtility.FromJson(legacy,dataType); object market=Market(data);
            Assert.AreEqual(1234L,Get(market,"BalanceCents"));
            Assert.IsNull(dataType.GetField("debtCents"));
            Assert.IsNull(marketType.GetProperty("DebtCents",Public));
            Assert.IsNull(marketType.GetMethod("FinancingNeededCents",Public));
            Assert.IsFalse(JsonUtility.ToJson(Get(market,"Data")).Contains("debtCents"));
        }
    }
}
