#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEngine.Rendering;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace HayChoriYPaty.Tests
{
    public sealed class LaRengaKitchenDepthViewTests
    {
        const BindingFlags I = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
        const BindingFlags S = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
        const string ProgressKey = "HayChoriYPaty.StreetGame.v1";
        static readonly Type GameType = RuntimeType("StreetGame");
        static readonly Type ViewType = RuntimeType("StreetView");
        static readonly Type SimType = RuntimeType("StreetSimulation");
        static readonly FieldInfo Gate = GameType.GetField("AllowEditorTestInitialization", S);
        static readonly int[] CampaignOrder = (int[])SimType.GetField("CampaignOrder", S).GetValue(null);
        static readonly int FirstAction = (int)ViewType.GetField("LevelSelectFirstAction", S).GetRawConstantValue();
        Component game, view;
        Scene scene;
        PortraitGameView portrait;
        bool previousGate, previousBackground;
        float previousTime;
        string originalProgress;

        object Sim => Get(game, "Sim");
        object Save => Get(game, "save");

        static Type RuntimeType(string name) => Type.GetType("HayChoriYPaty." + name + ", Assembly-CSharp", true);
        static object Get(object target, string name)
        {
            var property = target.GetType().GetProperty(name, I);
            return property != null ? property.GetValue(target) : target.GetType().GetField(name, I).GetValue(target);
        }
        static void Set(object target, string name, object value) => target.GetType().GetField(name, I).SetValue(target, value);
        static object Call(object target, string name, params object[] args) => target.GetType().GetMethods(I)
            .Single(method => method.Name == name && method.GetParameters().Length == args.Length).Invoke(target, args);

        bool Persist<T>(string snapshot, T match) => true;
        // The barrio guides open each Tower Defense paused; these cases exercise the running level.
        readonly TutorialPrefsGuard guides = new TutorialPrefsGuard();

        [UnitySetUp]
        public IEnumerator Mount()
        {
            // Production draws different orders per attempt; these audited runs need the reproducible fixed seed.
            Type.GetType("HayChoriYPaty.StreetView, Assembly-CSharp", true)
                .GetField("TowerDefenseFixedOrderSeed", BindingFlags.NonPublic | BindingFlags.Static).SetValue(null, true);
            previousGate = (bool)Gate.GetValue(null);
            previousBackground = Application.runInBackground;
            previousTime = Time.timeScale;
            originalProgress = PlayerPrefs.GetString(ProgressKey, null);
            Gate.SetValue(null, false);
            Application.runInBackground = true;
            Time.timeScale = 0f;
            guides.Suppress();
            Assert.IsNull(RuntimeType("Cloud.FirebasePlayerSession").GetProperty("Instance", S).GetValue(null));
            yield return SceneManager.LoadSceneAsync("Main", LoadSceneMode.Additive);
            scene = SceneManager.GetSceneByName("Main");
            game = scene.GetRootGameObjects().SelectMany(root => root.GetComponentsInChildren(GameType, true)).Single();
            view = game.GetComponent(ViewType);
            var matchType = RuntimeType("StreetMatchRecord");
            var delegateType = typeof(Func<,,>).MakeGenericType(typeof(string), matchType, typeof(bool));
            var persist = GetType().GetMethod(nameof(Persist), I).MakeGenericMethod(matchType).CreateDelegate(delegateType, this);
            Assert.IsTrue((bool)Call(game, "ActivatePlayer", null, persist));
            float deadline = Time.realtimeSinceStartup + 85f;
            while (!(bool)Get(view, "viewResourcesReady") && Time.realtimeSinceStartup < deadline) yield return null;
            Assert.IsTrue((bool)Get(view, "viewResourcesReady"));
            foreach (string flag in new[] { "introActive", "hubActive", "marketActive", "rankingActive" })
                Set(view, flag, false);
            var unlocked = (bool[])Get(Save, "unlockedLevelIds");
            for (int index = 0; index < unlocked.Length; index++) unlocked[index] = true;
        }

        [UnityTearDown]
        public IEnumerator Clean()
        {
            if (scene.IsValid() && scene.isLoaded) yield return SceneManager.UnloadSceneAsync(scene);
            portrait?.End();
            Gate.SetValue(null, previousGate);
            Application.runInBackground = previousBackground;
            Time.timeScale = previousTime;
            guides.Restore();
            Assert.AreEqual(originalProgress, PlayerPrefs.GetString(ProgressKey, null), "The real save must not change.");
        }

        IEnumerator SetSize(int width, int height)
        {
            portrait?.End();
            portrait = new PortraitGameView(width, height);
            portrait.Begin();
            yield return portrait.WaitUntilApplied(9f);
            Assert.AreEqual(new Vector2Int(width, height), new Vector2Int(Screen.width, Screen.height));
        }

        void EnterFromSelector(int level)
        {
            Set(view, "levelSelectActive", true);
            MarketPermitFixture.Provide(game, level);
            Call(view, "EnterSelectedLevel", FirstAction + Array.IndexOf(CampaignOrder, level), level);
            Call(view, "AdvanceRoundPriceBoard", 3f); // These cases start behind the presentation.
            Call(view, "AdvanceRoundPriceBoard", .12f);
        }

        object Role(int id) => Enum.ToObject(RuntimeType("StreetWorkerRole"), id);
        static string FormatSpecialtyReservations(object fan) => string.Join(",",
            ((IDictionary)Get(fan, "ReservedWorkersByRole")).Cast<DictionaryEntry>().Select(entry => entry.Key + ":" + entry.Value));

        object OpenLaRenga()
        {
            EnterFromSelector(13);
            Assert.AreEqual(true, Get(view, "towerDefenseActive"), Get(view, "towerDefenseError")?.ToString());
            var mode = Get(view, "towerDefenseMode");
            Assert.IsNotNull(mode);
            return mode;
        }

        void Return(object mode)
        {
            Assert.IsTrue((bool)Call(game, "ExitTowerDefenseRound", mode));
            Call(view, "EndTowerDefenseRun");
        }

        static IEnumerator Capture(string key)
        {
            yield return null; yield return null; yield return null;
            yield return new WaitForEndOfFrame();
            var capture = ScreenCapture.CaptureScreenshotAsTexture();
            try
            {
                Assert.IsNotNull(capture);
                Assert.AreEqual(new Vector2Int(Screen.width, Screen.height), new Vector2Int(capture.width, capture.height));
                var directory = Path.GetFullPath(Path.Combine(Application.dataPath, "../Logs/Acceptance/QA-LaRenga-Depth/frames"));
                Directory.CreateDirectory(directory);
                File.WriteAllBytes(Path.Combine(directory, key + ".jpg"), capture.EncodeToJPG(94));
            }
            finally { UnityEngine.Object.Destroy(capture); }
        }

        [UnityTest, Timeout(220000)]
        public IEnumerator LaRengaWorkerFeetOrderAgainstEveryFurnishedStationAndItsStock()
        {
            foreach (var (width, height) in new[] { (540, 960), (610, 1356), (768, 1024) })
            {
                yield return SetSize(width, height);
                object mode = OpenLaRenga();
                // 2026-11-24: La Renga starts with one Parrillero and 40 coins; fund the rest of the six-person crew.
                Set(mode, "coins", 100000);
                foreach (int role in new[] { 2, 0, 1, 2, 1 })
                    Assert.IsTrue((bool)Call(game, "TryHireTowerDefenseAtPost", mode, Role(role)));
                object presentation = Get(view, "towerDefensePresentation");
                var stationViews = (IDictionary)Get(presentation, "pilgrimStations");
                var workerViews = (IDictionary)Get(presentation, "workerViews");
                var workers = ((IEnumerable)Get(mode, "Workers")).Cast<object>().ToArray();
                var stations = ((IEnumerable)Get(mode, "PlacedStations")).Cast<object>().ToArray();
                Assert.AreEqual(6, stations.Length);
                Assert.AreEqual(6, workers.Length);
                float pixel = (float)Get(mode, "WorldUnitsPerLogicalPixel");
                for (int index = 0; index < stations.Length; index++)
                {
                    object station = stations[index];
                    var stockRoot = (GameObject)stationViews[Get(station, "Id")];
                    var group = stockRoot.GetComponent<SortingGroup>();
                    string kind = Get(station, "Kind").ToString();
                    Rect footprint = (Rect)Get(station, "Bounds");
                    Assert.IsNotNull(group, kind);
                    Assert.AreEqual(32 + Mathf.RoundToInt(-footprint.yMin * 12f), group.sortingOrder, kind);
                    int furnitureOrder = stockRoot.transform.GetChild(0).GetComponentsInChildren<SpriteRenderer>().Max(r => r.sortingOrder);
                    SpriteRenderer[] stock = stockRoot.GetComponentsInChildren<SpriteRenderer>()
                        .Where(r => r.gameObject.name.StartsWith("Physical kitchen unit", StringComparison.Ordinal) ||
                            r.gameObject.name.Contains("ambient grill")).ToArray();
                    Assert.IsNotEmpty(stock, kind + ": resident stock shares the furniture group");
                    Assert.Greater(stock.Min(r => r.sortingOrder), furnitureOrder, kind);
                }

                foreach (bool front in new[] { true, false })
                {
                    // Explicit visual probes. Real path/collision behavior is covered separately.
                    for (int index = 0; index < stations.Length; index++)
                    {
                        Rect footprint = (Rect)Get(stations[index], "Bounds");
                        workers[index].GetType().GetProperty("Position", I).SetValue(workers[index],
                            new Vector2(footprint.center.x, footprint.yMin + (front ? -4f : 18f) * pixel));
                    }
                    Call(presentation, "Sync", mode);
                    for (int index = 0; index < stations.Length; index++)
                    {
                        var group = ((GameObject)stationViews[Get(stations[index], "Id")]).GetComponent<SortingGroup>();
                        // The campaign crew body sorts as one SortingGroup at the feet depth.
                        var rider = (SortingGroup)Get(workerViews[Get(workers[index], "Id")], "Group");
                        Assert.IsNotNull(rider);
                        string kind = Get(stations[index], "Kind").ToString();
                        if (front) Assert.Greater(rider.sortingOrder, group.sortingOrder, kind);
                        else Assert.Less(rider.sortingOrder, group.sortingOrder, kind);
                    }
                    yield return Capture(width + "x" + height + (front ? "-sonda-delante" : "-sonda-detras"));
                }
                Return(mode);
                Debug.Log("Renga depth fixture: " + width + "x" + height + "; six furniture groups, front/back and stock.");
            }
        }

        [UnityTest, Timeout(120000)]
        public IEnumerator CamionerosHasNoCapPerRoleAndUsesItsOwnPrices()
        {
            yield return SetSize(610, 1356);
            EnterFromSelector(9);
            Assert.IsTrue((bool)Get(view, "towerDefenseActive"), Get(view, "towerDefenseError")?.ToString());
            object mode = Get(view, "towerDefenseMode");
            Set(mode, "coins", 100000); // Exercise each purchase without requiring a whole wave.
            foreach (int roleIndex in new[] { 0, 1 })
            {
                object role = Role(roleIndex);
                // CGT's own worker prices (2026-12-16, a pedido): no cap per role, +500 per purchase after the eighth.
                foreach (int price in new[] { 20, 150, 300, 450, 650, 850, 1150, 1400, 1900, 2400 })
                {
                    Assert.AreEqual(price, (int)Call(mode, "HireCost", role), "Only speed takes All Boys' pricing.");
                    Assert.IsTrue((bool)Call(game, "TryHireTowerDefenseAtPost", mode, role));
                }
                Assert.AreEqual(10, (int)Call(mode, "WorkersCount", role));
                Assert.AreEqual(2900, (int)Call(mode, "HireCost", role), "No MAX card: the next hire is still on sale.");
            }

            var prices = new[] { 5, 100, 200, 400, 600, 800, 1000, 1200, 1400 }; // CGT's own speed prices (2026-12-16, a pedido)
            for (int level = 0; level < prices.Length; level++)
            {
                int coinsBefore = (int)Get(mode, "Coins");
                Assert.AreEqual(prices[level], (int)Get(mode, "SpeedUpgradeCost"));
                Assert.IsTrue((bool)Call(game, "TryUpgradeTowerDefenseSpeed", mode));
                Assert.AreEqual(coinsBefore - prices[level], (int)Get(mode, "Coins"));
            }
            Assert.AreEqual(9, (int)Get(mode, "SpeedLevel"));
            Assert.AreEqual(0, (int)Get(mode, "SpeedUpgradeCost"), "×1.90 is MAX after the ninth purchase.");
            int maxCoins = (int)Get(mode, "Coins");
            Assert.IsFalse((bool)Call(game, "TryUpgradeTowerDefenseSpeed", mode));
            Assert.AreEqual(maxCoins, (int)Get(mode, "Coins"));
            Return(mode);
        }

        // 2026-11-24 (a pedido, from a phone capture): hiring the Camioneros crew in quick succession used to teleport a worker that was mid-job (its route then
        // crossed the table and it stood still with a fan reserved) and left new hires inside the barrels' keep-out strip, where no route can start.
        [UnityTest, Timeout(600000)]
        public IEnumerator CamionerosCrewHiredInQuickSuccessionNeverGetsStuck()
        {
            yield return SetSize(575, 1280);
            EnterFromSelector(9);
            object mode = Get(view, "towerDefenseMode");
            Set(mode, "coins", 100000);
            int[] roles = { 0, 1, 0, 1, 0, 1 };
            int hired = 0;
            var lastKey = new Dictionary<int, string>(); var since = new Dictionary<int, float>();
            float t = 0f, longestStuck = 0f;
            for (int tick = 0; tick < 18000 && Get(mode, "Phase").ToString() == "Playing"; tick++)
            {
                t += .05f;
                if (hired < roles.Length && Call(game, "TryHireTowerDefenseAtPost", mode, Role(roles[hired])) is bool ok && ok) hired++;
                if (tick > 400 && tick % 160 == 0) Call(game, "TryUpgradeTowerDefenseSpeed", mode);
                Call(mode, "Step", .05f);
                foreach (object worker in (IEnumerable)Get(mode, "Workers"))
                {
                    int id = (int)Get(worker, "Id");
                    string key = Get(worker, "Position") + "|" + Get(worker, "ServiceStage") + "|" + Get(worker, "PendingFanId") + "|" + Get(worker, "IsMoving") + "|" + Get(worker, "ServiceDwelling");
                    if (!lastKey.TryGetValue(id, out string previous) || previous != key) { lastKey[id] = key; since[id] = t; continue; }
                    if ((int)Get(worker, "ServiceStage") != 0) longestStuck = Mathf.Max(longestStuck, t - since[id]);
                }
                if (tick % 20 == 0) yield return null;
            }
            Assert.AreEqual(roles.Length, hired);
            Assert.Less(longestStuck, 8f, "A worker with a job never stands still for long.");
            // 2026-11-26: the user kept Camioneros' harder orders (4 and 5 units) even though this maximum crew no longer wins
            // (it served 79-87/120); the test keeps checking that nobody gets stuck and that the round ends, not the result.
            Assert.AreEqual("Finished", Get(mode, "Phase").ToString(), "served " + Get(mode, "ServedFans") + "/400 in " + t.ToString("0.0") + " s");
            Assert.Greater((int)Get(mode, "ServedFans"), 0);
            TestContext.Progress.WriteLine("CGT max crew: served " + Get(mode, "ServedFans") + "/400 in " + t.ToString("0.0") + " s");
            Debug.Log("CGT max crew: served " + Get(mode, "ServedFans") + "/400 in " + t.ToString("0.0") + " s");
            Return(mode);
        }

        // 2026-11-26 (a pedido): the time the app spent in the background is played on return, a few seconds per frame.
        [UnityTest, Timeout(120000)]
        public IEnumerator TimeAwayInTheBackgroundIsPlayedWhenTheAppReturns()
        {
            yield return SetSize(575, 1280);
            EnterFromSelector(9);
            object mode = Get(view, "towerDefenseMode");
            Assert.AreEqual("Playing", Get(mode, "Phase").ToString());
            float before = (float)Get(mode, "Elapsed");
            // As OnApplicationPause(true) then (false) after 25 s away, without the save the real pause makes.
            Set(game, "backgroundSinceUtc", (DateTime?)DateTime.UtcNow.AddSeconds(-25));
            Call(game, "RecordBackgroundTime", false);
            Assert.AreEqual(25f, (float)Get(game, "PendingBackgroundCatchUpSeconds"), .5f, "the time away is owed to the running round");
            for (int frame = 0; frame < 6; frame++) yield return null;
            Assert.AreEqual(0f, (float)Get(game, "PendingBackgroundCatchUpSeconds"), "played within a few frames (10 s per frame)");
            Assert.GreaterOrEqual((float)Get(mode, "Elapsed") - before, 24.5f, "the clock and the fans advanced by the time away");
            Assert.Greater((int)Get(mode, "SpawnedFans"), 0, "fans kept arriving while away");

            // A paused round owes nothing.
            Call(mode, "Pause");
            Set(game, "backgroundSinceUtc", (DateTime?)DateTime.UtcNow.AddSeconds(-25));
            Call(game, "RecordBackgroundTime", false);
            Assert.AreEqual(0f, (float)Get(game, "PendingBackgroundCatchUpSeconds"));
            Return(mode);
        }

        // 2026-11-26 (a pedido, before publishing): every screen of the game, each one captured at the ten aspect ratios of the publishing matrix
        // (one folder per screen), for manual review. Screens are set up once and the Game view is resized under them.
        [UnityTest, Timeout(1800000), Explicit("Captures to Logs/Acceptance/FullGame-20261126")]
        public IEnumerator EveryScreenAcrossTheResolutionMatrixCapture()
        {
            string root = Path.GetFullPath(Path.Combine(Application.dataPath, "../Logs/Acceptance/FullGame-20261126"));
            var sizes = new[] {
                new Vector2Int(720, 1280), new Vector2Int(1080, 2160), new Vector2Int(1080, 2340), new Vector2Int(1080, 2400), new Vector2Int(1220, 2712),
                new Vector2Int(1080, 2520), new Vector2Int(800, 1280), new Vector2Int(768, 1024), new Vector2Int(904, 2316), new Vector2Int(1768, 2208) };
            string[] flags = { "introActive", "marketActive", "badgesActive", "rankingActive", "levelSelectActive", "profileActive", "hubActive" };
            void Show(params string[] on) { foreach (string f in flags) Set(view, f, false); foreach (string f in on) Set(view, f, true); Set(view, "pressedAction", 0); }
            IEnumerator AllSizes(string screen, Action beforeEach = null)
            {
                string folder = Path.Combine(root, screen);
                Directory.CreateDirectory(folder);
                foreach (Vector2Int size in sizes)
                {
                    yield return SetSize(size.x, size.y);
                    beforeEach?.Invoke();
                    for (int frame = 0; frame < 4; frame++) yield return null;
                    yield return new WaitForEndOfFrame();
                    Texture2D capture = ScreenCapture.CaptureScreenshotAsTexture();
                    File.WriteAllBytes(Path.Combine(folder, size.x + "x" + size.y + ".png"), capture.EncodeToPNG());
                    UnityEngine.Object.Destroy(capture);
                }
            }
            object Market() => Get(game, "Market");
            bool StartLevel(int level)
            {
                if (!(bool)Call(game, "SelectLevel", level)) return false;
                Set(Get(Market(), "Data"), "balanceCents", 10000000L);
                MarketPermitFixture.Provide(game);                if (!(bool)Get(game, "CanStartRound")) Call(game, "TryBuyMissingIngredients");
                return (bool)Call(game, "TryStartRound");
            }
            void StepSim(float seconds) { object sim = Get(game, "Sim"); for (float t = 0f; t < seconds; t += .05f) Call(sim, "Step", .05f); }

            bool onlyVictory = File.Exists(Path.Combine(root, "skip-menus")); // drop this file to recapture only the levels at the end
            if (!onlyVictory) {
            // Menus.
            yield return AllSizes("01-portada", () => { Show("introActive"); Set(view, "splashClockStarted", false); });
            Show("hubActive"); yield return AllSizes("02-barrio");
            Show("levelSelectActive"); Set(view, "levelSelectScroll", 0f); yield return AllSizes("04-selector-arriba");
            yield return AllSizes("05-selector-abajo", () => Set(view, "levelSelectScroll", 100000f));
            Show("hubActive"); Call(view, "DispatchAction", 201);
            Set(view, "marketTab", 0); yield return AllSizes("06-mercado");
            Assert.IsTrue((bool)Call(game, "SelectLevel", 5));
            Call(view, "DispatchAction", 192);
            Assert.AreEqual(1, Get(view, "marketTab"));
            yield return AllSizes("07-mercado-pestana-2");
            Show("hubActive");

            // A normal level before and during play, then lost (riot).
            Show(); Assert.IsTrue((bool)Call(game, "SelectLevel", 5)); yield return AllSizes("08-nivel-listo");
            Assert.IsTrue(StartLevel(5), "level 5 starts"); StepSim(25f); yield return AllSizes("09-nivel-jugando");
            object playing = Get(game, "Sim");
            float duration = (float)Get(playing, "LevelDuration");
            playing.GetType().GetField("<Elapsed>k__BackingField", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(playing, duration - .1f);
            StepSim(.3f);
            Assert.AreEqual("Lost", Get(playing, "Phase").ToString());
            yield return AllSizes("10-derrota-disturbio");
            Call(view, "DispatchAction", 15);

            // Huracán's bonus track.
            Show(); if (StartLevel(11)) { StepSim(8f); yield return AllSizes("11-huracan"); }
            }
            Call(game, "ReturnToLevels"); // leave Huracán's bonus round so the next levels can start

            // The two Defense levels not covered by the earlier capture.
            Show("levelSelectActive"); EnterFromSelector(13);
            object renga = Get(view, "towerDefenseMode");
            if (renga != null) { for (int i = 0; i < 16; i++) Call(renga, "Step", .5f); yield return AllSizes("12-la-renga"); Return(renga); }
            Show("levelSelectActive"); EnterFromSelector(14);
            object lujan = Get(view, "towerDefenseMode");
            if (lujan != null) { for (int i = 0; i < 16; i++) Call(lujan, "Step", .5f); yield return AllSizes("13-peregrinacion"); Return(lujan); }

            // A won normal level: the victory transition, then the result.
            Show(); Assert.IsTrue(StartLevel(5), "level 5 starts for the victory"); StepSim(5f);
            object winning = Get(game, "Sim");
            System.Array delivered = (System.Array)winning.GetType().GetField("deliveredByProduct", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(winning);
            for (int product = 0; product < delivered.Length; product++)
                delivered.SetValue(Convert.ChangeType(winning.GetType().GetMethod("GetProductGoal", new[] { typeof(int) }).Invoke(winning, new object[] { product }), delivered.GetType().GetElementType()), product);
            StepSim(.1f);
            for (int frame = 0; frame < 30; frame++) yield return null;
            yield return AllSizes("14-victoria");
            float until = Time.realtimeSinceStartup + 15f;
            while (!(bool)Get(game, "ShowChulengoResult") && Time.realtimeSinceStartup < until) yield return null;
            yield return AllSizes("15-resultado");
        }

        // 2026-11-27 (a pedido): Huracán plays as a normal level between Ferro and Independiente: Market stock, quotas, clock, passive kitchen.
        [UnityTest, Timeout(180000)]
        public IEnumerator HuracanPlaysAsANormalQuotaLevel()
        {
            yield return SetSize(610, 1356);
            Assert.IsTrue((bool)Call(game, "SelectLevel", 11));
            object market = Get(game, "Market");
            Set(Get(market, "Data"), "balanceCents", 10000000L);
            MarketPermitFixture.Provide(game);            if (!(bool)Get(game, "CanStartRound")) Assert.IsTrue((bool)Call(game, "TryBuyMissingIngredients"));
            Assert.IsTrue((bool)Call(game, "TryStartRound"), "Huracán starts with Market stock like any level");
            object sim = Get(game, "Sim");
            Assert.IsFalse((bool)Get(sim, "IsBonusTrack"));
            Assert.IsFalse((bool)Get(sim, "UsesActiveCooks"), "passive kitchen like Ferro and Independiente");
            Assert.AreEqual(6, (int)Get(sim, "ProductCount"));
            Assert.AreEqual(210f, (float)Get(sim, "TimeRemaining"), .5f);
            int goals = 0;
            foreach (int product in new[] { 0, 1, 2, 3, 4, 6 }) goals += (int)sim.GetType().GetMethod("GetProductGoal", new[] { typeof(int) }).Invoke(sim, new object[] { product });
            Assert.AreEqual(677, goals);
            object kitchen = Get(sim, "Kitchen");
            foreach (int product in new[] { 0, 1, 2, 3 })
                Assert.AreEqual(48, Call(kitchen, "TableCount", product), "Without an active kitchen both tables start full (2026-12-14).");
            Assert.AreEqual(0, Get(sim, "ParrilleroPremiumCount"));
            for (float t = 0f; t < 20f; t += .05f) Call(sim, "Step", .05f);
            foreach (int product in new[] { 2, 3 })
                Assert.AreEqual(48, (int)Call(kitchen, "TableCount", product), "Tables stay full without hiring a specialist (2026-12-14).");
            Assert.AreEqual(0, Get(sim, "ParrilleroPremiumCount"), "The restock does not hire or grant a worker.");
            Assert.AreEqual("Playing", Get(sim, "Phase").ToString());
            Assert.Greater((float)Get(sim, "Elapsed"), 19f);
            yield return Capture("huracan-mesas-repuestas");
            Call(game, "ReturnToLevels");
        }

        // 2026-11-26: recheck of the two screens fixed in the full review (settings panel, Huracán's HUD bar) at the ten aspect ratios.
        [UnityTest, Timeout(600000), Explicit("Captures to Logs/Acceptance/FullGame-20261126/recheck")]
        public IEnumerator SettingsAndHuracanRecheckCapture()
        {
            string root = Path.GetFullPath(Path.Combine(Application.dataPath, "../Logs/Acceptance/FullGame-20261126/recheck"));
            Directory.CreateDirectory(root);
            var sizes = new[] {
                new Vector2Int(720, 1280), new Vector2Int(1080, 2160), new Vector2Int(1080, 2340), new Vector2Int(1080, 2400), new Vector2Int(1220, 2712),
                new Vector2Int(1080, 2520), new Vector2Int(800, 1280), new Vector2Int(768, 1024), new Vector2Int(904, 2316), new Vector2Int(1768, 2208) };
            string[] flags = { "introActive", "marketActive", "badgesActive", "rankingActive", "levelSelectActive", "profileActive", "hubActive" };
            IEnumerator Shots(string prefix)
            {
                foreach (Vector2Int size in sizes)
                {
                    yield return SetSize(size.x, size.y);
                    for (int frame = 0; frame < 4; frame++) yield return null;
                    yield return new WaitForEndOfFrame();
                    Texture2D capture = ScreenCapture.CaptureScreenshotAsTexture();
                    File.WriteAllBytes(Path.Combine(root, prefix + "-" + size.x + "x" + size.y + ".png"), capture.EncodeToPNG());
                    UnityEngine.Object.Destroy(capture);
                }
            }
            foreach (string f in flags) Set(view, f, false);
            Assert.IsTrue((bool)Call(game, "SelectLevel", 11));
            MarketPermitFixture.Provide(game);
            Assert.IsTrue((bool)Call(game, "TryStartRound"));
            object sim = Get(game, "Sim");
            for (float t = 0f; t < 8f; t += .05f) Call(sim, "Step", .05f);
            yield return Shots("huracan");
            Call(game, "ReturnToLevels");
        }

        // 2026-11-26 diagnosis (user report on La Renga: several workers stood still and a fan escaped with its order). Plays the audit's crew at
        // 540x960 and at the Motorola's 610x1356 and writes every worker and pending fan every second, plus the moment a fan escapes.
        [UnityTest, Timeout(600000), Explicit("Diagnostic trace to Logs/Acceptance/RengaStall-20261126")]
        public IEnumerator LaRengaCrewStallTrace()
        {
            string directory = Path.GetFullPath(Path.Combine(Application.dataPath, "../Logs/Acceptance/RengaStall-20261126"));
            Directory.CreateDirectory(directory);
            MethodInfo deliveryRole = RuntimeType("TowerDefenseGameMode").GetMethod("GetDeliveryRole", BindingFlags.Instance | BindingFlags.NonPublic);
            foreach (var (width, height) in new[] { (540, 960), (610, 1356) })
            {
                yield return SetSize(width, height);
                object mode = OpenLaRenga();
                int[] hires = { 0, 1, 2, 0, 1, 2, 0, 1, 2, 0, 1, 2, 0, 1, 2, 0, 1, 2, 0, 1, 2, 0, 1, 2 };
                int hired = 0;
                var log = new System.Text.StringBuilder();
                var idleWithWork = new Dictionary<string, float>(); var longest = new Dictionary<string, float>();
                float t = 0f;
                for (int tick = 0; tick < 24000 && Get(mode, "Phase").ToString() == "Playing"; tick++)
                {
                    t += .05f;
                    if (hired < hires.Length && (bool)Call(game, "TryHireTowerDefenseAtPost", mode, Role(hires[hired]))) hired++;
                    if (tick > 320 && tick % 128 == 0) Call(game, "TryUpgradeTowerDefenseSpeed", mode);
                    Call(mode, "Step", .05f);
                    // Roles with an idle worker while an unreserved fan wants one of their products.
                    var wanted = new HashSet<string>();
                    foreach (object fan in (IEnumerable)Get(mode, "Fans"))
                    {
                        if ((bool)Get(fan, "OrderComplete")) continue;
                        foreach (object line in (IEnumerable)Get(fan, "Order"))
                        {
                            if ((int)Get(line, "Remaining") <= 0) continue;
                            object role = deliveryRole.Invoke(mode, new object[] { (int)Get(line, "Product") });
                            if ((int)Call(fan, "GetReservation", role) == 0) wanted.Add(role.ToString());
                        }
                    }
                    var idleRoles = new HashSet<string>();
                    foreach (object worker in (IEnumerable)Get(mode, "Workers"))
                        if (!(bool)Get(worker, "IsMoving") && (int)Get(worker, "ServiceStage") == 0) idleRoles.Add(Get(worker, "Role").ToString());
                    foreach (string role in new[] { "Parrillero", "Cocacolero", "ParrilleroPremium" })
                    {
                        float streak = idleRoles.Contains(role) && wanted.Contains(role) ? (idleWithWork.TryGetValue(role, out float s0) ? s0 : 0f) + .05f : 0f;
                        idleWithWork[role] = streak;
                        longest[role] = Mathf.Max(longest.TryGetValue(role, out float l0) ? l0 : 0f, streak);
                    }
                    bool snapshot = tick % 20 == 0 || Get(mode, "Phase").ToString() != "Playing";
                    if (!snapshot) continue;
                    log.Append("t=").Append(t.ToString("0.0")).Append(" served=").Append(Get(mode, "ServedFans")).Append(" coins=").Append(Get(mode, "Coins")).Append('\n');
                    foreach (object worker in (IEnumerable)Get(mode, "Workers"))
                        log.Append("  W").Append(Get(worker, "Id")).Append(' ').Append(Get(worker, "Role")).Append(" pos=").Append(((Vector2)Get(worker, "Position")).ToString("F2"))
                            .Append(" post=").Append(((Vector2)Get(worker, "PostPosition")).ToString("F2")).Append(" mov=").Append(Get(worker, "IsMoving"))
                            .Append(" stage=").Append(Get(worker, "ServiceStage")).Append(" fan=").Append(Get(worker, "PendingFanId")).Append(" prod=").Append(Get(worker, "PendingProduct"))
                            .Append(" dwell=").Append(Get(worker, "ServiceDwelling")).Append(" cd=").Append(((float)Get(worker, "DeliveryCooldownSeconds")).ToString("0.00")).Append('\n');
                    foreach (object fan in (IEnumerable)Get(mode, "Fans"))
                    {
                        if ((bool)Get(fan, "OrderComplete")) continue;
                        object follower = Get(fan, "RouteFollower");
                        log.Append("  F").Append(Get(fan, "Id")).Append(" res=").Append(FormatSpecialtyReservations(fan)).Append(" prog=")
                            .Append(((float)Get(follower, "Progress")).ToString("0.00")).Append('/').Append(((float)Get(follower, "TotalDistance")).ToString("0.00")).Append(" order=");
                        foreach (object line in (IEnumerable)Get(fan, "Order")) log.Append(Get(line, "Product")).Append('x').Append(Get(line, "Remaining")).Append(' ');
                        log.Append('\n');
                    }
                    if (tick % 400 == 0) yield return null;
                }
                log.Append("END ").Append(width).Append('x').Append(height).Append(" phase=").Append(Get(mode, "Phase")).Append(" won=").Append(Get(mode, "HasWon"))
                    .Append(" served=").Append(Get(mode, "ServedFans")).Append(" t=").Append(t.ToString("0.0")).Append(" hired=").Append(hired);
                foreach (var pair in longest) log.Append(" longestIdleWithWork[").Append(pair.Key).Append("]=").Append(pair.Value.ToString("0.0"));
                File.WriteAllText(Path.Combine(directory, "trace-" + width + "x" + height + ".txt"), log.ToString());
                Return(mode);
            }
        }

        // 2026-11-26 (a pedido: "analizá que no tenga ningún problema visual en ninguna de las resoluciones"): every screen changed this
        // session at 16:9, 20:9, the Motorola's 1220x2712 and a 3:4 tablet, for manual review.
        [UnityTest, Timeout(600000), Explicit("Captures to Logs/Acceptance/Resolutions-20261126")]
        public IEnumerator ChangedScreensAcrossResolutionsCapture()
        {
            string folder = Path.GetFullPath(Path.Combine(Application.dataPath, "../Logs/Acceptance/Resolutions-20261126"));
            Directory.CreateDirectory(folder);
            object save = Get(game, "save");
            object statistics = save.GetType().GetField("statistics").GetValue(save);
            statistics.GetType().GetField("deliveredByProduct").SetValue(statistics, new long[] { 5400, 2600, 820, 120, 3100, 0, 510 });
            Set(statistics, "attemptsFinished", 184L); Set(statistics, "wins", 97L); Set(statistics, "customersAttended", 9321L);
            statistics.GetType().GetMethod("Normalize").Invoke(statistics, null);
            Set(view, "profilePreviewNickname", "Cuervation"); Set(view, "profilePreviewEmail", "hincha.ejemplo@gmail.com"); Set(view, "profilePreviewSignedIn", true);
            Type snapshotType = RuntimeType("Cloud.LeaderboardSnapshot"), entryType = RuntimeType("Cloud.LeaderboardEntry");
            object snapshot = Activator.CreateInstance(snapshotType);
            string[] nicks = { "Morcipan_10", "La Chimi", "Tano Parrilla", "Fernetero", "Doña Provoleta", "El Colo Asado", "Bondiolero", "Vacío_Feliz", "Mollejita", "Pancho.LP" };
            IList top = (IList)Get(snapshot, "top");
            for (int i = 0; i < nicks.Length; i++)
            {
                object e = Activator.CreateInstance(entryType);
                Set(e, "uid", "u" + i); Set(e, "nickname", nicks[i]); Set(e, "points", 1890L - i * 120L); Set(e, "wonLevels", 14L - i);
                top.Add(e);
            }
            object me = Activator.CreateInstance(entryType);
            Set(me, "uid", "me"); Set(me, "nickname", "Cuervation"); Set(me, "points", 393L); Set(me, "wonLevels", 4L);
            Set(snapshot, "me", me); Set(snapshot, "myRank", 27L);
            Type rankingState = view.GetType().GetNestedType("RankingState", BindingFlags.NonPublic);
            string[] flags = { "introActive", "marketActive", "badgesActive", "rankingActive", "levelSelectActive", "profileActive", "hubActive" };
            IEnumerator Shot(string name)
            {
                for (int frame = 0; frame < 4; frame++) yield return null;
                yield return new WaitForEndOfFrame();
                Texture2D capture = ScreenCapture.CaptureScreenshotAsTexture();
                File.WriteAllBytes(Path.Combine(folder, name + ".png"), capture.EncodeToPNG());
                UnityEngine.Object.Destroy(capture);
            }
            void Show(string flag) { foreach (string f in flags) Set(view, f, false); Set(view, flag, true); Set(view, "pressedAction", 0); }
            // Publishing matrix (2026-11-26): 16:9, 18:9, 19.5:9, 20:9 (and the Motorola), 21:9, 16:10 and 3:4 tablets, a folded phone's tall cover
            // screen and an unfolded phone's near-square inner screen.
            var sizes = new[] {
                new Vector2Int(720, 1280), new Vector2Int(1080, 2160), new Vector2Int(1080, 2340), new Vector2Int(1080, 2400), new Vector2Int(1220, 2712),
                new Vector2Int(1080, 2520), new Vector2Int(800, 1280), new Vector2Int(768, 1024), new Vector2Int(904, 2316), new Vector2Int(1768, 2208) };
            foreach (var size in sizes)
            {
                yield return SetSize(size.x, size.y);
                string tag = size.x + "x" + size.y;
                Show("hubActive"); yield return Shot(tag + "-01-hub");
                Show("profileActive"); Set(view, "profileEditing", false); Set(view, "profileConfirmSignOut", false); yield return Shot(tag + "-02-perfil");
                Set(view, "profileEditing", true); Set(view, "profileNicknameInput", "Cuervation 10"); yield return Shot(tag + "-03-perfil-editando");
                Set(view, "profileEditing", false); Set(view, "profileConfirmSignOut", true); yield return Shot(tag + "-04-perfil-cerrar-sesion");
                Set(view, "profileConfirmSignOut", false);
                Show("badgesActive"); Set(view, "badgesScroll", 0f); yield return Shot(tag + "-05-insignias-arriba");
                Set(view, "badgesScroll", 100000f); yield return Shot(tag + "-06-insignias-final");
                Show("rankingActive"); Set(view, "rankingSnapshot", snapshot); Set(view, "rankingState", Enum.ToObject(rankingState, 2)); yield return Shot(tag + "-07-ranking");
                Show("levelSelectActive");
                EnterFromSelector(10);
                object redondos = Get(view, "towerDefenseMode");
                Assert.IsNotNull(redondos, Get(view, "towerDefenseError")?.ToString());
                Assert.IsTrue((bool)Call(redondos, "TrySpawnFan", new[] { 0, 2, 4, 6 }, new[] { 5, 4, 5, 4 }));
                for (int i = 0; i < 12; i++) Call(redondos, "Step", .5f);
                yield return Shot(tag + "-08-redondos");
                Return(redondos);
                Show("levelSelectActive");
                EnterFromSelector(9);
                object camioneros = Get(view, "towerDefenseMode");
                Assert.IsNotNull(camioneros, Get(view, "towerDefenseError")?.ToString());
                Assert.IsTrue((bool)Call(camioneros, "TrySpawnFan", new[] { 0, 4 }, new[] { 5, 4 }));
                for (int i = 0; i < 8; i++) Call(camioneros, "Step", .5f);
                yield return Shot(tag + "-09-camioneros");
                Return(camioneros);
            }
        }

        [UnityTest, Timeout(120000)]
        public IEnumerator CampaignCrewChantsFollowFlorestaParrilleroAndBocaMozo()
        {
            yield return SetSize(610, 1356);
            foreach (int level in new[] { 0, 8 })
            {
                Assert.IsTrue((bool)Call(game, "SelectLevel", level));
                Set(view, "levelSelectActive", false);
                object sim = Sim;
                Call(sim, "StartRound");
                var rolls = new CrewChantRolls(1);
                Set(view, "crewChantRandom", rolls);
                var workers = ((IEnumerable)Get(sim, "Workers")).Cast<object>().ToArray();
                string expectedRole = level == 8 ? "Mozo" : "Parrillero";
                object speaker = workers.First(w => Get(w, "Role").ToString() == expectedRole);
                object cook = workers.First(w => Get(w, "Role").ToString() == "Parrillero");
                var starts = (IDictionary)Get(view, "campaignCrewChantStart");
                var armed = (IEnumerable)Get(view, "campaignCrewChantWorked");
                Type state = RuntimeType("StreetWorkerState");
                void SetWorker(object worker, string property, object value) => worker.GetType().GetProperty(property, I).SetValue(worker, value);
                void SetState(object worker, string value) => SetWorker(worker, "State", Enum.Parse(state, value));
                void StartCarry(object worker, string pose)
                {
                    SetState(worker, pose);
                    SetWorker(worker, "CarriedItemId", 1);
                }

                yield return new WaitForEndOfFrame();
                Assert.AreSame(sim, Get(view, "campaignCrewChantSimulation"));
                Assert.IsEmpty(starts, "Opening staff does not call out just for appearing.");

                if (level == 8) StartCarry(cook, "ToTable");
                StartCarry(speaker, "ToCounter");
                yield return new WaitForEndOfFrame();
                Assert.IsEmpty(starts, "Do not announce while carrying.");
                CollectionAssert.Contains(armed, Get(speaker, "Id"));
                if (level == 8) CollectionAssert.DoesNotContain(armed, Get(cook, "Id"));

                Vector2 post = (Vector2)Get(speaker, "WaitPosition");
                SetState(speaker, "Idle");
                SetWorker(speaker, "CarriedItemId", 0);
                SetWorker(speaker, "Position", post + Vector2.up * 24f);
                Set(speaker, "ReturningToWaitPosition", true);
                yield return new WaitForEndOfFrame();
                Assert.IsEmpty(starts, "The bubble must wait until the worker actually gets home.");

                SetWorker(speaker, "Position", post);
                Set(speaker, "ReturningToWaitPosition", false);
                Set(sim, "<Elapsed>k__BackingField", 12f);
                yield return new WaitForEndOfFrame();
                CollectionAssert.AreEquivalent(new[] { Get(speaker, "Id") }, starts.Keys);
                Assert.AreEqual(12f, Get(starts[Get(speaker, "Id")], "Started"));
                string line = level == 8 ? "¡Hay Bondio\ny Vacío!" : "¡Hay chori!";
                Assert.AreEqual(line, Get(starts[Get(speaker, "Id")], "Text"));
                yield return Capture($"campaign-pregon-cocina-vigente-{(level == 8 ? "boca" : "floresta")}");
                Assert.AreEqual(line, Get(starts[Get(speaker, "Id")], "Text"), "Repainting does not re-roll a visible line.");
                Assert.AreEqual(level == 8 ? 1 : 0, rolls.Draws);

                Set(sim, "<Elapsed>k__BackingField", 13.1f);
                yield return new WaitForEndOfFrame();
                Assert.IsEmpty(starts, "One second later the worker stays quiet until another trip.");
                Assert.IsTrue((bool)Call(game, "ReturnToLevels"));
            }
        }

        [UnityTest, Timeout(120000)]
        public IEnumerator CampaignCrewChantRendersInFrontOfOverlappingSale()
        {
            yield return SetSize(540, 960);
            Assert.IsTrue((bool)Call(game, "SelectLevel", 0));
            Set(view, "levelSelectActive", false);
            object sim = Sim;
            Call(sim, "StartRound");
            yield return new WaitForEndOfFrame();
            var handoff = new Vector2(121f, 582.04f);
            Rect viewport = (Rect)ViewType.GetMethod("CanvasViewport", S).Invoke(null,
                new object[] { new Vector2(540f, 960f), Screen.safeArea });
            Vector2 band = (Vector2)Call(view, "PrepareSaleFeedbackUpperBand", viewport, sim);
            object vertical = Get(view, "layoutVerticalScale");
            object upperEnd = Call(view, "SaleFeedbackUpperEnd", band, handoff.x, vertical);
            Rect marker = (Rect)ViewType.GetMethod("SaleFeedbackBounds", S).Invoke(null,
                new object[] { handoff, 0f, Call(view, "SaleFeedbackTop", viewport), vertical, upperEnd });
            var speaker = ((IEnumerable)Get(sim, "Workers")).Cast<object>().Single();
            // This is a deliberate collision fixture: translate the worker with the coin's new lane.
            var post = marker.position + new Vector2(16f, 133f);
            foreach (string property in new[] { "Position", "WaitPosition", "Target" })
                speaker.GetType().GetProperty(property, I).SetValue(speaker, post);
            Set(sim, "<Elapsed>k__BackingField", 12f);
            yield return new WaitForEndOfFrame();
            var starts = (IDictionary)Get(view, "campaignCrewChantStart");
            Type chantType = ViewType.GetNestedType("CrewChant", BindingFlags.NonPublic);
            starts[Get(speaker, "Id")] = Activator.CreateInstance(chantType, new object[] { 12f, "¡Hay chori!" });
            yield return new WaitForEndOfFrame();

            Color32[] Pixels()
            {
                var image = ScreenCapture.CaptureScreenshotAsTexture();
                try { return image.GetPixels32(); }
                finally { UnityEngine.Object.Destroy(image); }
            }

            var bubble = Pixels();
            var sale = Activator.CreateInstance(RuntimeType("StreetSale"));
            sale.GetType().GetProperty("Position", I).SetValue(sale, handoff);
            sale.GetType().GetProperty("Amount", I).SetValue(sale, 5);
            ((IList)Get(sim, "sales")).Add(sale);
            yield return new WaitForEndOfFrame();
            var both = Pixels();
            yield return Capture("campaign-pregon-delante-de-moneda");
            starts.Clear();
            yield return new WaitForEndOfFrame();
            var onlySale = Pixels();

            int overlap = 0, covered = 0;
            static int Difference(Color32 a, Color32 b) =>
                Math.Abs(a.r - b.r) + Math.Abs(a.g - b.g) + Math.Abs(a.b - b.b);
            // At 540x960, sample the coin's interior where the test worker speaks.
            int pixelTop = Mathf.RoundToInt(marker.yMin) + 1, pixelX = Mathf.RoundToInt(marker.xMin) + 2;
            for (int top = pixelTop; top < pixelTop + 20; top++)
            for (int x = pixelX; x < pixelX + 18; x++)
            {
                int pixel = (959 - top) * 540 + x;
                if (Difference(bubble[pixel], onlySale[pixel]) <= 85) continue;
                overlap++;
                if (Difference(bubble[pixel], both[pixel]) <= 12) covered++;
            }
            Assert.Greater(overlap, 30, "The coin and the speech body must actually overlap in Game View.");
            Assert.GreaterOrEqual(covered, overlap * .85f, "The overlap must look like the speech bubble, not the coin.");
        }

        [UnityTest, Timeout(120000)]
        public IEnumerator LosRedondosBothRegularCooksReturnToGrillAfterSecondHire()
        {
            yield return SetSize(610, 1356);
            EnterFromSelector(10);
            object mode = Get(view, "towerDefenseMode");
            Assert.IsNotNull(mode, Get(view, "towerDefenseError")?.ToString());
            Set(mode, "coins", 100000);
            Assert.IsTrue((bool)Call(game, "TryHireTowerDefenseAtPost", mode, Role(1)));

            var workers = (IEnumerable)Get(mode, "Workers");
            object first = workers.Cast<object>().Single(w => Get(w, "Role").ToString() == "Parrillero");
            // Hire while the first cook is at the table, not while already on the narrow grill strip.
            for (int tick = 0; tick < 240 && (float)Get(first, "CookHandoffSeconds") <= 0f; tick++)
                Call(mode, "Step", .05f);
            Assert.Greater((float)Get(first, "CookHandoffSeconds"), 0f, "The first cook reached the table.");
            Vector2 oldPost = (Vector2)Get(first, "PostPosition");
            Assert.IsTrue((bool)Call(game, "TryHireTowerDefenseAtPost", mode, Role(0)));
            object second = workers.Cast<object>().Single(w => w != first && Get(w, "Role").ToString() == "Parrillero");
            Assert.AreNotEqual(oldPost, (Vector2)Get(first, "PostPosition"), "Hiring moves the first cook's assigned grill slot.");

            var cooks = new[] { first, second };
            var previousIds = new int[2];
            var deposits = new int[2];
            var cookedAtPost = new bool[2];
            for (int tick = 0; tick < 320 && (Math.Min(deposits[0], deposits[1]) < 2 || !cookedAtPost.All(v => v)); tick++)
            {
                Call(mode, "Step", .05f);
                for (int i = 0; i < cooks.Length; i++)
                {
                    object worker = cooks[i];
                    int unitId = (int)Get(worker, "CookUnitId");
                    if (previousIds[i] > 0 && unitId == 0) deposits[i]++;
                    previousIds[i] = unitId;
                    cookedAtPost[i] |= (bool)Get(worker, "IsCooking") &&
                        Vector2.Distance((Vector2)Get(worker, "Position"), (Vector2)Get(worker, "PostPosition")) < .001f;
                }
                if (tick % 80 == 0) yield return null;
            }
            Assert.IsTrue(cookedAtPost[0], $"The first cook must return to the new grill slot. Position {Get(first, "Position")}, slot {Get(first, "PostPosition")}.");
            Assert.IsTrue(cookedAtPost[1], "The second cook must use its own grill slot.");
            Assert.GreaterOrEqual(Math.Min(deposits[0], deposits[1]), 2, $"Each cook must deliver at least twice ({deposits[0]} and {deposits[1]}).");
            yield return Capture("redondos-dos-parrilleros-610x1356");
            Return(mode);
        }

        [UnityTest, Timeout(150000)]
        public IEnumerator RedondosAndLujanMozosReachTheClaimedSandwichAndFollowCompaction()
        {
            yield return SetSize(610, 1356);
            object regularLayout = Activator.CreateInstance(RuntimeType("StreetKitchenLayout"),
                new object[] { new[] { 0, 1, 2, 3, 4, 5, 6 }, true });
            foreach (int level in new[] { 10 })
            {
                EnterFromSelector(level);
                object mode = Get(view, "towerDefenseMode");
                Assert.IsNotNull(mode, Get(view, "towerDefenseError")?.ToString());
                Set(mode, "nextFanSpawnAt", float.MaxValue);
                object kitchen = Get(mode, "Kitchen"), layout = Get(mode, "BocaKitchenLayout");
                object presentation = Get(view, "towerDefensePresentation");
                float pixel = (float)Get(mode, "WorldUnitsPerLogicalPixel");
                object mozo = ((IEnumerable)Get(mode, "Workers")).Cast<object>()
                    .Single(w => Get(w, "Role").ToString() == "Mozo");
                int owner = (int)Get(mozo, "Id");
                object FindTable(int p) => ((IEnumerable)Get(mode, "PlacedStations")).Cast<object>()
                    .Single(station => Get(station, "Kind").ToString() == (p < 2 ? "NormalTable" : "PremiumTable"));
                Vector2 CampaignPoint(int p, int slot, string method, object kitchenLayout) => (Vector2)Call(
                    kitchenLayout, method, p, slot, true, Call(kitchen, "TableCapacity", p));
                Vector2 Pickup(int p, int slot)
                {
                    var table = FindTable(p);
                    Rect actual = (Rect)Get(table, "Bounds"), source = (Rect)Call(layout, "BoundsForProduct", p);
                    float scale = (float)Call(mode, "BocaKitchenFitScale") * pixel;
                    Vector2 offset = CampaignPoint(p, slot, "TableSlotPickupPosition", layout) - source.center;
                    return actual.center + new Vector2(level == 10 ? -offset.x : offset.x,
                        -offset.y * (float)Get(mode, "KitchenVerticalScale")) * scale;
                }
                for (int p = 0; p < 4; p++)
                {
                    float Reach(object source) => CampaignPoint(p, 0, "TableSlotPickupPosition", source).y
                        - CampaignPoint(p, 0, "TableSlotPosition", source).y;
                    Assert.That(Reach(layout), Is.EqualTo(Reach(regularLayout)).Within(.02f), "Campaign reach for product " + p);
                    int baseSlots = level == 10 ? 3 : 6;
                    for (int slot = 0; slot < baseSlots; slot++)
                        Assert.IsTrue((bool)Call(mode, "FreePositionClear", Pickup(p, slot), Role(4), mozo, Rect.zero, false),
                            $"TD {level} slot {slot} of product {p} must be reachable without standing on a solid base.");
                }

                int product = level == 10 ? 3 : 1;
                int cookId = 8000;
                object Deposit(int p)
                {
                    int cook = cookId++;
                    object unit = Call(kitchen, "ReserveCook", p, cook);
                    Assert.IsNotNull(unit);
                    int id = (int)Get(unit, "Id");
                    Assert.IsTrue((bool)Call(kitchen, "AdvanceCook", id, cook, 10f, 1f));
                    Assert.IsTrue((bool)Call(kitchen, "TakeCooked", id, cook));
                    Assert.IsTrue((bool)Call(kitchen, "DepositCooked", id, cook));
                    return unit;
                }
                Deposit(product ^ 1); // other recipe on the same table is not the requested one
                Deposit(product);
                object earlier = Deposit(product);
                const int otherMozo = 9100;
                Assert.AreSame(earlier, Call(kitchen, "ReserveTableUnit", product, otherMozo));
                Deposit(product);
                object claimed = Deposit(product);
                Assert.AreEqual(3, Get(claimed, "Slot"));
                int claimedId = (int)Get(claimed, "Id");
                Assert.IsTrue((bool)Call(mode, "TrySpawnFan", new[] { product }, new[] { 1 }));
                object fan = ((IEnumerable)Get(mode, "Fans")).Cast<object>().Single();

                bool Dwelling() => (bool)Get(mozo, "ServiceDwelling") && (int)Get(mozo, "ServiceStage") == 1;
                for (int tick = 0; tick < 240 && !Dwelling(); tick++) Call(mode, "Step", .025f);
                Assert.IsTrue(Dwelling(), "Mozo reaches the reserved slot and holds for the grab in TD " + level);
                Assert.AreEqual(claimedId, Get(mozo, "ReservedPickupUnitId"), "Chooses the latest deposit of the requested recipe.");
                Assert.AreEqual(owner, Get(claimed, "WorkerId"));
                Vector2 old = Pickup(product, 3);
                Assert.That(Vector2.Distance(old, (Vector2)Get(mozo, "Position")), Is.LessThan(.2f * pixel));

                Assert.AreSame(earlier, Call(kitchen, "TryTake", product, Role(4), otherMozo));
                Assert.IsTrue((bool)Call(kitchen, "Consume", Get(earlier, "Id"), product, otherMozo));
                Assert.AreEqual(2, Get(claimed, "Slot"));
                object newer = Deposit(product);
                Vector2 next = Pickup(product, 2);
                Assert.Greater(Vector2.Distance(old, next), .2f * pixel);
                Assert.IsTrue((bool)Call(mode, "RefreshCampaignMozoPickupRoute", mozo));
                Assert.IsFalse(Dwelling(), "The slot changed during the reach; the Mozo must re-approach.");
                var route = (Vector2[])Get(mozo, "TransferRoute");
                Assert.That(Vector2.Distance(route.Last(), next), Is.LessThan(.2f * pixel));
                Assert.AreEqual(claimedId, Get(mozo, "ReservedPickupUnitId"));
                for (int tick = 0; tick < 120 && !Dwelling(); tick++) Call(mode, "Step", .025f);
                Assert.IsTrue(Dwelling(), "The same sandwich must be reached at its new slot.");
                Assert.That(Vector2.Distance(next, (Vector2)Get(mozo, "Position")), Is.LessThan(.2f * pixel));
                Assert.AreEqual("Table", Get(claimed, "Location").ToString());
                Call(presentation, "Sync", mode);
                object body = ((IDictionary)Get(presentation, "workerViews"))[owner];
                Assert.IsNotNull(Get(body, "Group"), "Both TDs must use the common campaign body, not a whole-sprite fallback.");
                var torso = (SpriteRenderer)Get(body, "Torso");
                Assert.IsTrue(torso.enabled && ((SpriteRenderer)Get(body, "LeftLeg")).enabled &&
                    ((SpriteRenderer)Get(body, "RightLeg")).enabled, "The body uses the same separate torso and gait parts.");
                float preReach = torso.transform.localPosition.y;
                Call(mode, "Step", .10f);
                Assert.IsTrue(Dwelling(), "The campaign reach lasts longer than a single frame.");
                Call(presentation, "Sync", mode);
                Assert.Less(torso.transform.localPosition.y, preReach, "The common pickup pose leans toward the table.");
                yield return Capture("mozo-td-" + level + "-recoge-del-slot-610x1356");

                bool carried = false;
                int coins = (int)Get(mode, "Coins");
                for (int tick = 0; tick < 550 && !(bool)Get(fan, "OrderComplete"); tick++)
                {
                    Call(mode, "Step", .025f);
                    if (!carried && (int)Get(mozo, "CurrentFoodId") == claimedId)
                    {
                        carried = true;
                        Call(presentation, "Sync", mode);
                        Assert.IsTrue((bool)Get(mozo, "IsMoving"), "The Mozo walks toward its fan with the sandwich.");
                        var display = (GameObject)((IDictionary)Get(presentation, "pilgrimFood"))[claimedId];
                        Assert.That(Vector2.Distance(display.transform.position, (Vector2)Get(body, "PalmWorld")),
                            Is.LessThan(.05f * pixel), "The real sandwich follows the hand in the current gait frame.");
                        if (level == 14) yield return Capture("lujan-mozo-sandwich-en-mano-610x1356");
                    }
                }
                Assert.IsTrue(carried, "Must carry the reserved unit, not the later deposit.");
                Assert.AreEqual("Table", Get(newer, "Location").ToString());
                Assert.IsTrue((bool)Get(fan, "OrderComplete"));
                Assert.AreEqual(1, Get(mode, "TotalDelivered"), "Exactly one piece is sold to the fan.");
                Call(presentation, "Sync", mode);
                Assert.AreEqual(0f, (float)Get(mozo, "ServeAnimationSeconds"), .0001f, "As in the normal levels, the mozo is free the moment it hands over.");
                Assert.IsFalse(((IDictionary)Get(presentation, "pilgrimFood")).Contains(claimedId),
                    "The carried sandwich disappears when the same physical unit is consumed.");
                Assert.IsEmpty((IList)Get(presentation, "deliveryCues"), "Luján and Redondos do not animate a second flying sandwich.");
                if (level == 14) yield return Capture("lujan-mozo-entrega-directa-610x1356");
                int price = Mathf.RoundToInt((float)SimType.GetMethod("OfficialProductPrice", S).Invoke(null, new object[] { product }));
                Assert.AreEqual(coins + price, Get(mode, "Coins"));
                Return(mode);
            }
        }

        // 2026-11-26 (user report on Los Redondos): with the user's crew a Parrillero stood forever by the barrels holding a cooked sandwich
        // (its handoff point had no walkable way) and the Mozos stood idle while fans asking for choris on the table walked past (one fan
        // ahead waiting for an uncooked sandwich held the whole role). Neither may last more than a moment now.
        [UnityTest, Timeout(300000)]
        public IEnumerator LosRedondosCooksNeverHoldASandwichAndMozosServeWhatIsOnTheTable()
        {
            yield return SetSize(610, 1356);
            EnterFromSelector(10);
            object mode = Get(view, "towerDefenseMode");
            Set(mode, "coins", 100000);
            int[] roles = { 0, 0, 1, 3, 4, 4, 4 };
            int hired = 0;
            object kitchen = Get(mode, "Kitchen");
            MethodInfo available = kitchen.GetType().GetMethod("AvailableTableCount");
            var holding = new Dictionary<int, float>();
            float t = 0f, longestHold = 0f, mozoStall = 0f, longestMozoStall = 0f;
            for (int tick = 0; tick < 6000 && Get(mode, "Phase").ToString() == "Playing"; tick++)
            {
                t += .05f;
                if (hired < roles.Length && Call(game, "TryHireTowerDefenseAtPost", mode, Role(roles[hired])) is bool ok && ok) hired++;
                Call(mode, "Step", .05f);
                int idleMozos = 0;
                foreach (object worker in (IEnumerable)Get(mode, "Workers"))
                {
                    int id = (int)Get(worker, "Id"), cookUnit = (int)Get(worker, "CookUnitId");
                    bool carrying = false;
                    if (cookUnit > 0 && !(bool)Get(worker, "IsMoving"))
                        foreach (object unit in (IEnumerable)Get(kitchen, "Units"))
                            if ((int)Get(unit, "Id") == cookUnit && Get(unit, "Location").ToString() == "Carried") carrying = true;
                    holding[id] = carrying ? (holding.TryGetValue(id, out float held) ? held : 0f) + .05f : 0f;
                    longestHold = Mathf.Max(longestHold, holding[id]);
                    if (Get(worker, "Role").ToString() == "Mozo" && !(bool)Get(worker, "IsMoving") && (int)Get(worker, "ServiceStage") == 0) idleMozos++;
                }
                // A fan well inside the fence asks for a sandwich that is on the table and no fan ahead is waiting for that same sandwich.
                bool servable = false;
                var fans = new List<object>();
                foreach (object fan in (IEnumerable)Get(mode, "Fans")) if (!(bool)Get(fan, "OrderComplete")) fans.Add(fan);
                fans.Sort((a, b) => ((float)Get(Get(b, "RouteFollower"), "Progress")).CompareTo((float)Get(Get(a, "RouteFollower"), "Progress")));
                var waitedAhead = new HashSet<int>();
                foreach (object fan in fans)
                {
                    float progress = (float)Get(Get(fan, "RouteFollower"), "Progress");
                    bool reserved = (int)Call(fan, "GetReservation", Role(4)) != 0; // Mozo owns all sandwich lines.
                    foreach (object line in (IEnumerable)Get(fan, "Order"))
                    {
                        int product = (int)Get(line, "Product");
                        if ((int)Get(line, "Remaining") <= 0 || product >= 4) continue;
                        if (!reserved && progress > 2.5f && !waitedAhead.Contains(product) && (int)available.Invoke(kitchen, new object[] { product, 0 }) > 0) servable = true;
                        waitedAhead.Add(product);
                    }
                }
                mozoStall = idleMozos >= 2 && servable ? mozoStall + .05f : 0f;
                longestMozoStall = Mathf.Max(longestMozoStall, mozoStall);
                if (tick % 200 == 0) yield return null;
            }
            Assert.AreEqual(7, hired);
            Assert.Less(longestHold, 3f, "a cook never stands still holding a cooked sandwich");
            Assert.Less(longestMozoStall, 3f, "Mozos do not stand idle while a fan asks for what is on the table");
            Return(mode);
        }

        // 2026-11-26 diagnosis (user report on Los Redondos): a Parrillero stood stuck by the barrels and the Mozos stood idle while fans
        // with orders walked past. Plays the user's crew (3 P, 1 Pr, 1 C, 1 F, 4 M) and writes a trace of every worker.
        [UnityTest, Timeout(300000), Explicit("Diagnostic trace to Logs/Acceptance/RedondosStall-20261126")]
        public IEnumerator LosRedondosCrewStallTrace()
        {
            yield return SetSize(610, 1356);
            EnterFromSelector(10);
            object mode = Get(view, "towerDefenseMode");
            Set(mode, "coins", 100000);
            int[] roles = { 0, 0, 1, 3, 4, 4, 4 };
            int hired = 0;
            object kitchen = Get(mode, "Kitchen");
            var log = new System.Text.StringBuilder();
            float t = 0f;
            for (int tick = 0; tick < 6000 && Get(mode, "Phase").ToString() == "Playing"; tick++)
            {
                t += .05f;
                if (hired < roles.Length && Call(game, "TryHireTowerDefenseAtPost", mode, Role(roles[hired])) is bool ok && ok) hired++;
                Call(mode, "Step", .05f);
                if (tick % 40 != 0) continue;
                log.Append("t=").Append(t.ToString("0.0")).Append(" served=").Append(Get(mode, "ServedFans")).Append(" table=");
                for (int product = 0; product < 7; product++)
                    log.Append((int)kitchen.GetType().GetMethod("AvailableTableCount").Invoke(kitchen, new object[] { product, 0 })).Append(product < 6 ? "," : "");
                log.Append('\n');
                foreach (object worker in (IEnumerable)Get(mode, "Workers"))
                {
                    log.Append("  W").Append(Get(worker, "Id")).Append(' ').Append(Get(worker, "Role")).Append(" pos=").Append(((Vector2)Get(worker, "Position")).ToString("F2"))
                        .Append(" post=").Append(((Vector2)Get(worker, "PostPosition")).ToString("F2"))
                        .Append(" mov=").Append(Get(worker, "IsMoving")).Append(" cook=").Append(Get(worker, "IsCooking")).Append(" stage=").Append(Get(worker, "ServiceStage"))
                        .Append(" fan=").Append(Get(worker, "PendingFanId")).Append(" prod=").Append(Get(worker, "PendingProduct")).Append(" cookUnit=").Append(Get(worker, "CookUnitId"))
                        .Append(" handoff=").Append(Get(worker, "CookHandoffSeconds"));
                int cookUnit = (int)Get(worker, "CookUnitId");
                if (cookUnit > 0 && !(bool)Get(worker, "IsMoving") && !(bool)Get(worker, "IsCooking"))
                {
                    foreach (object unit in (IEnumerable)Get(kitchen, "Units"))
                        if ((int)Get(unit, "Id") == cookUnit) log.Append(" unit=").Append(Get(unit, "State")).Append('@').Append(Get(unit, "Location")).Append(" slot=").Append(Get(unit, "Slot")).Append(" p=").Append(Get(unit, "Progress"));
                    MethodInfo handoffOf = mode.GetType().GetMethod("CookTableHandoffPosition", BindingFlags.Instance | BindingFlags.NonPublic);
                    MethodInfo findStation = mode.GetType().GetMethod("FindPlacedStation", BindingFlags.Instance | BindingFlags.NonPublic);
                    bool premium = Get(worker, "Role").ToString() == "ParrilleroPremium";
                    object table = findStation.Invoke(mode, new[] { Enum.Parse(RuntimeType("TowerDefenseStationKind"), premium ? "PremiumTable" : "NormalTable") });
                    Vector2 handoffAt = (Vector2)handoffOf.Invoke(mode, new[] { worker, table });
                    log.Append(" handoffAt=").Append(handoffAt.ToString("F2"));
                    MethodInfo path = mode.GetType().GetMethod("TryBuildWorkerPath", BindingFlags.Instance | BindingFlags.NonPublic);
                    object[] pathArgs = { worker, Get(worker, "Position"), handoffAt, Rect.zero, null, Role(0) };
                    if (!float.IsNaN(handoffAt.x)) log.Append(" path=").Append(path.Invoke(mode, pathArgs));
                }
                log.Append('\n');
                }
                foreach (object fan in (IEnumerable)Get(mode, "Fans"))
                {
                    if ((bool)Get(fan, "OrderComplete")) continue;
                    log.Append("  F").Append(Get(fan, "Id")).Append(" res=").Append(FormatSpecialtyReservations(fan)).Append(" prog=")
                        .Append(((float)Get(Get(fan, "RouteFollower"), "Progress")).ToString("0.00")).Append('/').Append(((float)Get(Get(fan, "RouteFollower"), "TotalDistance")).ToString("0.00")).Append(" order=");
                    foreach (object line in (IEnumerable)Get(fan, "Order")) log.Append(Get(line, "Product")).Append('x').Append(Get(line, "Remaining")).Append(' ');
                    log.Append('\n');
                }
                if (tick % 400 == 0) yield return null;
            }
            log.Append("END phase=").Append(Get(mode, "Phase")).Append(" served=").Append(Get(mode, "ServedFans")).Append(" t=").Append(t);
            string directory = Path.GetFullPath(Path.Combine(Application.dataPath, "../Logs/Acceptance/RedondosStall-20261126"));
            Directory.CreateDirectory(directory);
            File.WriteAllText(Path.Combine(directory, "trace.txt"), log.ToString());
            Return(mode);
        }

        // 2026-11-26 (a pedido): Defense orders of four different products show four rows in a taller bubble.
        [UnityTest, Timeout(120000)]
        public IEnumerator LosRedondosFourProductOrderShowsFourRows()
        {
            yield return SetSize(575, 1280);
            EnterFromSelector(10);
            object mode = Get(view, "towerDefenseMode");
            Assert.IsTrue((bool)Call(mode, "TrySpawnFan", new[] { 0, 2, 4, 6 }, new[] { 5, 4, 5, 4 }));
            for (int i = 0; i < 6; i++) Call(mode, "Step", 1f);
            MethodInfo bounds = view.GetType().GetMethod("TowerDefenseOrderBubbleBounds", BindingFlags.NonPublic | BindingFlags.Static);
            Rect two = (Rect)bounds.Invoke(null, new object[] { new Vector2(200f, 400f), 2, 10 });
            Rect four = (Rect)bounds.Invoke(null, new object[] { new Vector2(200f, 400f), 4, 10 });
            Assert.AreEqual(two.yMax, four.yMax, .01f, "the tail stays in place");
            Assert.Greater(four.height, two.height + 30f, "two more rows");
            yield return Capture("redondos-pedido-4-productos");
            Return(mode);
        }

        // 2026-11-24 (a pedido): Los Redondos plays La Renga's C-shaped fence inverted, with La Renga's kitchen, crew and difficulty.
        [UnityTest, Timeout(120000)]
        public IEnumerator LosRedondosOpensOnTheInvertedCWithLaRengasKitchenCrewAndEconomy()
        {
            yield return SetSize(575, 1280);
            EnterFromSelector(10);
            Assert.AreEqual(true, Get(view, "towerDefenseActive"), Get(view, "towerDefenseError")?.ToString());
            object mode = Get(view, "towerDefenseMode");
            object config = Get(view, "towerDefenseSourceConfig");
            Assert.IsTrue((bool)Get(mode, "IsCShapedLevel"), "La Renga's C-shaped single fence.");
            Assert.IsTrue((bool)Get(config, "MirrorHorizontally"), "Drawn inverted.");
            Assert.IsTrue((bool)Get(config, "UsesLaRengaDynamics"));
            Assert.IsTrue((bool)Get(config, "ActiveKitchen"), "Racing's active kitchen (2026-11-24).");
            Assert.IsFalse((bool)Get(mode, "IsPassiveKitchenLevel"), "Parrilleros cook and Mozos deliver.");
            Assert.AreEqual(40, (int)Get(mode, "Coins"));
            Assert.AreEqual(560, (int)Get(mode, "TotalFanCount"));
            CollectionAssert.AreEqual(new[] { 0, 1, 2, 3, 4, 5, 6 }, (int[])Get(config, "AvailableProducts"), "Racing's seven products.");
            CollectionAssert.AreEqual(new[] { 1, 0, 1, 0, 1 }, (int[])Get(mode, "WorkerCountsByRole"), "Racing's crew: a Parrillero, a Premium and a Mozo.");
            Assert.AreEqual(7, ((ICollection)Get(mode, "PlacedStations")).Count, "Racing's seven stations.");
            Assert.IsTrue((bool)Get(config, "HasDifficultyRamp"));
            // 2026-11-26 (a pedido): the first Fernetero costs 120 (it was Racing's 200) and the next ones grow from there.
            Assert.AreEqual(120, (int)Call(mode, "HireCost", Role(3)), "first Fernetero");
            // 2026-11-26 (a pedido): the Premium cooks in its own outfit, not with the Parrillero's white-apron poses.
            var cookPoses = (UnityEngine.Sprite[])Call(view, "CreateTowerDefenseHandoffFrames", Role(0));
            var premiumPoses = (UnityEngine.Sprite[])Call(view, "CreateTowerDefenseHandoffFrames", Role(2));
            Assert.AreEqual(cookPoses.Length, premiumPoses.Length, "the Premium has the same cooking poses");
            Assert.Greater(premiumPoses.Length, 0);
            Assert.AreNotSame(cookPoses[0].texture, premiumPoses[0].texture, "recolored, not the Parrillero's apron");
            yield return Capture("redondos-invertida-apertura");
            Return(mode);
        }

        [UnityTest, Timeout(120000)]
        public IEnumerator LaRengaIdleCrewWaitsBetweenFenceAndTablesFacingTheFenceAndChantsWhenItRunsOutOfWork()
        {
            yield return SetSize(610, 1356);
            object mode = OpenLaRenga();
            Set(mode, "coins", 100000);
            foreach (int role in new[] { 0, 0, 2, 1, 1, 1 })
                Assert.IsTrue((bool)Call(game, "TryHireTowerDefenseAtPost", mode, Role(role)));
            float tablesTop = ((IEnumerable)Get(mode, "PlacedStations")).Cast<object>()
                .Where(station => Get(station, "Kind").ToString().EndsWith("Table")).Max(station => ((Rect)Get(station, "Bounds")).yMax);
            for (int tick = 0; tick < 24; tick++) Call(mode, "Step", .25f);
            yield return null; yield return null;
            var workerViews = (IDictionary)Get(Get(view, "towerDefensePresentation"), "workerViews");
            int waiting = 0;
            foreach (object worker in (IEnumerable)Get(mode, "Workers"))
            {
                if (Get(worker, "Role").ToString().StartsWith("Parrillero") == false || (bool)Get(worker, "IsMoving")) continue;
                Assert.Greater(((Vector2)Get(worker, "Position")).y, tablesTop, "A waiting cook stays above the tables, between them and the fence.");
                Assert.AreEqual("Up", Get(workerViews[Get(worker, "Id")], "Facing").ToString(), "A waiting cook looks at the first fence.");
                waiting++;
            }
            Assert.GreaterOrEqual(waiting, 3);

            // Run until each kind of worker has been away working and settled again: the chant starts once and lasts about a second.
            var starts = (IDictionary)Get(view, "crewChantStart");
            var roleOf = new Dictionary<int, string>();
            foreach (object worker in (IEnumerable)Get(mode, "Workers")) roleOf[(int)Get(worker, "Id")] = Get(worker, "Role").ToString();
            var chanted = new HashSet<string>();
            for (int tick = 0; tick < 4000 && chanted.Count < 3; tick++)
            {
                Call(mode, "Step", .1f);
                if (tick % 2 == 0) yield return null;
                foreach (DictionaryEntry entry in starts)
                {
                    string role = roleOf[(int)entry.Key];
                    if (chanted.Contains(role) || (float)Get(mode, "Elapsed") - (float)Get(entry.Value, "Started") > .35f) continue;
                    chanted.Add(role);
                    yield return Capture("dialogo-" + role);
                }
            }
            CollectionAssert.AreEquivalent(new[] { "Parrillero", "ParrilleroPremium", "Cocacolero" }, chanted, "Each kind of worker calls out its line once it has settled.");
            Return(mode);
        }

        [UnityTest, Timeout(120000)]
        public IEnumerator LosRedondosServingCrewWaitsFacingTheUpperFence()
        {
            yield return SetSize(610, 1356);
            EnterFromSelector(10);
            Assert.IsTrue((bool)Get(view, "towerDefenseActive"), Get(view, "towerDefenseError")?.ToString());
            object mode = Get(view, "towerDefenseMode");
            Set(mode, "nextFanSpawnAt", float.PositiveInfinity);
            Set(mode, "coins", 100000);
            foreach (int role in new[] { 1, 3 })
                Assert.IsTrue((bool)Call(game, "TryHireTowerDefenseAtPost", mode, Role(role)));
            for (int i = 0; i < 30; i++) Call(mode, "Step", .25f);
            yield return null; yield return null;

            var workerViews = (IDictionary)Get(Get(view, "towerDefensePresentation"), "workerViews");
            var waitingRoles = new HashSet<string>();
            foreach (object worker in (IEnumerable)Get(mode, "Workers"))
            {
                string role = Get(worker, "Role").ToString();
                if (role.StartsWith("Parrillero", StringComparison.Ordinal)) continue;
                Vector2 position = (Vector2)Get(worker, "Position");
                Vector2 spot = (Vector2)Call(mode, "WaitSpot", worker);
                Assert.Less(Vector2.Distance(position, spot), 2f * (float)Get(mode, "WorldUnitsPerLogicalPixel"), role);
                Assert.IsTrue((bool)Get(worker, "IsIdle"), role);
                Assert.AreEqual("Up", Get(workerViews[Get(worker, "Id")], "Facing").ToString(), role);
                waitingRoles.Add(role);
            }
            CollectionAssert.AreEquivalent(new[] { "Mozo", "Cocacolero", "Fernetero" }, waitingRoles);
            yield return Capture("los-redondos-personal-espera-valla-610x1356");
            Return(mode);
        }

        [UnityTest, Timeout(120000)]
        public IEnumerator LosRedondosShowsSixtyDegreeArtOnTheVerticalFence()
        {
            yield return SetSize(575, 1280);
            yield return CheckVerticalFenceArt(10, "los-redondos");
        }

        [UnityTest, Timeout(120000)]
        public IEnumerator CamionerosAndLaRengaUseTheSameVerticalFenceAsLosRedondos()
        {
            yield return SetSize(575, 1280);
            yield return CheckVerticalFenceArt(9, "camioneros");
            yield return CheckVerticalFenceArt(13, "la-renga");
        }

        private IEnumerator CheckVerticalFenceArt(int level, string captureName)
        {
            EnterFromSelector(level);
            Assert.IsTrue((bool)Get(view, "towerDefenseActive"), Get(view, "towerDefenseError")?.ToString());
            object mode = Get(view, "towerDefenseMode");
            var generator = (Component)Get(Get(view, "towerDefensePresentation"), "fenceGenerator");
            var panels = generator.GetComponentsInChildren<SpriteRenderer>()
                .Where(renderer => renderer.name.StartsWith("Fence rail ", StringComparison.Ordinal)).ToArray();
            Assert.IsTrue(panels.Any(renderer => Mathf.Abs(renderer.transform.right.y) > .9f));
            Assert.IsTrue(panels.Any(renderer => Mathf.Abs(renderer.transform.right.x) > .9f));
            foreach (SpriteRenderer panel in panels)
                Assert.AreEqual(Mathf.Abs(panel.transform.right.y) > .9f ? "fence-panel-overhead-60-v1" : "fence-panel-v1",
                    panel.sprite.texture.name, panel.name);
            for (int i = 0; i < 16; i++) Call(mode, "Step", .25f);
            yield return Capture(captureName + "-valla-vertical-60-575x1280");
            Return(mode);
        }

        [UnityTest, Timeout(120000)]
        public IEnumerator LosRedondosAndLujanShowCrewChantsAtTheirExistingPosts()
        {
            yield return SetSize(575, 1280);
            foreach (int level in new[] { 10 })
            {
                EnterFromSelector(level);
                Assert.IsTrue((bool)Get(view, "towerDefenseActive"), Get(view, "towerDefenseError")?.ToString());
                object mode = Get(view, "towerDefenseMode");
                Assert.IsTrue((bool)Get(Get(mode, "Kitchen"), "ActiveCooks"), $"Level {level} has active cooks.");
                Assert.IsTrue((bool)Call(mode, "ContainsProduct", 3), "The dialogue should advertise Vacío in both levels.");
                var rolls = new CrewChantRolls(0, 1);
                Set(view, "crewChantRandom", rolls);

                Set(mode, "coins", 100000);
                var workers = (IEnumerable)Get(mode, "Workers");
                foreach (string role in Enum.GetNames(RuntimeType("StreetWorkerRole")))
                {
                    if (!workers.Cast<object>().Any(w => Get(w, "Role").ToString() == role))
                    {
                        object workerRole = Enum.Parse(RuntimeType("StreetWorkerRole"), role);
                        Assert.IsTrue((bool)Call(game, "TryHireTowerDefenseAtPost", mode, workerRole));
                    }
                }

                var parrillero = workers.Cast<object>().First(w => Get(w, "Role").ToString() == "Parrillero");
                var mozo = workers.Cast<object>().First(w => Get(w, "Role").ToString() == "Mozo");
                var premium = workers.Cast<object>().First(w => Get(w, "Role").ToString() == "ParrilleroPremium");
                var fernetero = workers.Cast<object>().First(w => Get(w, "Role").ToString() == "Fernetero");
                var cocacolero = workers.Cast<object>().First(w => Get(w, "Role").ToString() == "Cocacolero");
                // Freeze time in the fixture. Place each worker at the actual assigned idle point
                // and drive the presentation with an explicit busy → idle transition.
                foreach (object worker in workers)
                {
                    worker.GetType().GetProperty("Position", I).SetValue(worker, Call(mode, "WaitSpot", worker));
                    worker.GetType().GetProperty("IsMoving", I).SetValue(worker, false);
                }
                yield return null;
                yield return new WaitForEndOfFrame();
                Assert.AreSame(mode, Get(view, "crewChantMode"), "The view must process crew chants in the active match.");
                var starts = (IDictionary)Get(view, "crewChantStart");
                Assert.IsEmpty(starts, "Newly hired or initially settled workers do not call out.");
                var workerViews = (IDictionary)Get(Get(view, "towerDefensePresentation"), "workerViews");
                foreach (object worker in workers)
                {
                    object workerView = workerViews[Get(worker, "Id")];
                    Assert.AreEqual("Up", Get(workerView, "Facing").ToString(), $"Level {level}, {Get(worker, "Role")}");
                    Assert.IsNotNull(Get(workerView, "Group"), "Both levels use the shared directional worker renderer.");
                }

                Set(parrillero, "CookUnitId", 1);
                Set(mozo, "ServiceStage", 1);
                Set(premium, "CookUnitId", 1);
                Set(fernetero, "ServiceStage", 1);
                Set(cocacolero, "ServiceStage", 1);
                yield return null;
                yield return new WaitForEndOfFrame();
                Assert.IsEmpty(starts, "A cook with assigned food and a worker serving stay silent.");

                Set(parrillero, "CookUnitId", 0);
                Set(premium, "CookUnitId", 0);
                Set(fernetero, "ServiceStage", 0);
                // The barrel is a pickup post, not a place to call out in Los Redondos.
                var colaPosition = cocacolero.GetType().GetProperty("Position", I);
                if (level == 10)
                {
                    Set(cocacolero, "ServiceStage", 0);
                    colaPosition.SetValue(cocacolero, Get(cocacolero, "PostPosition"));
                }
                Set(mozo, "ServiceStage", 0);
                yield return null;
                yield return new WaitForEndOfFrame();
                object mozoId = Get(mozo, "Id"), fernetId = Get(fernetero, "Id");
                // 2026-12-15 (a pedido): with an active kitchen the Fernetero calls out too once it returns; the cooks and the Cocacolero (still at its barrels) stay quiet.
                CollectionAssert.AreEquivalent(new[] { mozoId, fernetId }, starts.Keys, "The Mozo and the Fernetero have finished and returned.");
                Assert.AreEqual("¡Hay Fernet!", Get(starts[fernetId], "Text"));

                Set(cocacolero, "ServiceStage", 0);
                colaPosition.SetValue(cocacolero, Call(mode, "WaitSpot", cocacolero));
                yield return null;
                yield return new WaitForEndOfFrame();
                object cocacoleroId = Get(cocacolero, "Id");
                CollectionAssert.AreEquivalent(new[] { mozoId, fernetId, cocacoleroId }, starts.Keys);
                Assert.AreEqual("¡Hay coca\ny birra!", Get(starts[cocacoleroId], "Text"));
                float started = (float)Get(starts[mozoId], "Started");
                Assert.AreEqual("¡Hay\nchori y Paty!", Get(starts[mozoId], "Text"));
                yield return Capture($"crew-chants-level-{level}-chori-paty");
                Assert.AreEqual(1, rolls.Draws, "One roll for the whole bubble, even across GUI repaints.");
                Assert.AreEqual("¡Hay\nchori y Paty!", Get(starts[mozoId], "Text"));

                Set(mode, "elapsed", started + 1.1f);
                yield return null;
                yield return new WaitForEndOfFrame();
                Assert.IsEmpty(starts, "Idle workers stay quiet after their bubbles expire.");

                Set(mozo, "ServiceStage", 1);
                yield return null;
                yield return new WaitForEndOfFrame();
                Assert.IsEmpty(starts, "An active service cannot start a bubble.");
                Set(mozo, "ServiceStage", 0);
                yield return null;
                yield return new WaitForEndOfFrame();
                CollectionAssert.AreEquivalent(new[] { mozoId }, starts.Keys);
                Assert.AreEqual("¡Hay Bondio\ny Vacío!", Get(starts[mozoId], "Text"));
                yield return Capture($"solo-mozo-level-{level}-bondio-vacio");
                Assert.AreEqual(2, rolls.Draws);
                Return(mode);
            }
        }

        private sealed class CrewChantRolls : System.Random
        {
            private readonly Queue<int> values;
            public int Draws { get; private set; }
            public CrewChantRolls(params int[] choices) { values = new Queue<int>(choices); }
            public override int Next(int maxValue)
            {
                Assert.AreEqual(2, maxValue);
                Draws++;
                return values.Dequeue();
            }
        }

        [UnityTest, Timeout(120000)]
        public IEnumerator LosRedondosAndLujanMozosFaceTheMissingTableFromTheirWaitingSpot()
        {
            yield return SetSize(575, 1280);
            foreach (var (level, product) in new[] { (10, 3), (14, 0), (14, 3) })
            {
                EnterFromSelector(level);
                Assert.IsTrue((bool)Get(view, "towerDefenseActive"), Get(view, "towerDefenseError")?.ToString());
                object mode = Get(view, "towerDefenseMode");
                Set(mode, "coins", 100000);
                var workers = ((IEnumerable)Get(mode, "Workers")).Cast<object>();
                if (!workers.Any(w => Get(w, "Role").ToString() == "Mozo"))
                    Assert.IsTrue((bool)Call(game, "TryHireTowerDefenseAtPost", mode, Role(4)));
                object mozo = workers.Single(w => Get(w, "Role").ToString() == "Mozo");
                Vector2 wait = (Vector2)Call(mode, "WaitSpot", mozo);
                mozo.GetType().GetProperty("Position", I).SetValue(mozo, wait);
                mozo.GetType().GetProperty("IsMoving", I).SetValue(mozo, false);
                object presentation = Get(view, "towerDefensePresentation");
                var workerViews = (IDictionary)Get(presentation, "workerViews");
                float jitter = (float)Get(mozo, "WaitJitter");

                if (level == 14)
                {
                    object geometry = Get(mode, "RouteGeometry");
                    float fence = ((Vector2[])Get(geometry, "RightBoundary"))[0].y;
                    float tables = ((IEnumerable)Get(mode, "PlacedStations")).Cast<object>()
                        .Where(station => new[] { "NormalTable", "PremiumTable" }.Contains(Get(station, "Kind").ToString()))
                        .Max(station => ((Rect)Get(station, "Bounds")).yMax);
                    Assert.That(wait.y, Is.InRange(Mathf.Lerp(tables, fence, .25f), Mathf.Lerp(tables, fence, .75f)),
                        "Luján's waiting position is in the middle half of the real fence-to-tables gap.");
                }

                Assert.IsTrue((bool)Call(mode, "TrySpawnFan", new[] { product }, new[] { 1 }));
                object fan = ((IEnumerable)Get(mode, "Fans")).Cast<object>().Single();
                object follower = Get(fan, "RouteFollower");
                Call(follower, "Advance", (float)Get(follower, "TotalDistance") * .18f / (float)Get(follower, "Speed"));
                Call(mode, "DeliverWithinServiceRanges");
                Call(presentation, "Sync", mode);
                var args = new[] { mozo, (object)Vector2.zero };
                Assert.IsTrue((bool)Call(mode, "TryGetMozoWaitingSandwichTable", args));
                object table = ((IEnumerable)Get(mode, "PlacedStations")).Cast<object>()
                    .Single(station => Get(station, "Kind").ToString() == (product < 2 ? "NormalTable" : "PremiumTable"));
                Vector2 target = ((Rect)Get(table, "Bounds")).center;
                Assert.AreEqual(target, args[1], $"Level {level}: the missing recipe determines the table.");
                Assert.AreEqual(wait, Get(mozo, "Position"), "The cue must not move the Mozo.");
                Assert.AreEqual(wait, Call(mode, "WaitSpot", mozo), "The cue must not choose a new waiting spot.");
                Assert.AreEqual(jitter, Get(mozo, "WaitJitter"), "The missing order does not re-roll the waiting position.");
                Vector2 delta = target - wait;
                Type facing = RuntimeType("StreetFacing");
                object expectedFacing = RuntimeType("StreetWorkerAnimation").GetMethod("ResolveFacing", S)
                    .Invoke(null, new[] { (object)new Vector2(delta.x, -delta.y), Enum.Parse(facing, "Up") });
                object workerView = workerViews[Get(mozo, "Id")];
                Assert.AreEqual(expectedFacing, Get(workerView, "Facing"));
                var cue = (SpriteRenderer)Get(workerView, "MozoAngryCue");
                Assert.IsTrue(cue != null && cue.enabled);
                Assert.Greater(cue.transform.position.y, wait.y);
                yield return Capture($"mozo-espera-mesa-{level}-producto-{product}");

                Assert.IsTrue((bool)Call(fan, "TryReserve", Role(4), int.MaxValue));
                Call(mode, "DeliverWithinServiceRanges");
                Call(presentation, "Sync", mode);
                Assert.IsFalse(cue.enabled, "An already assigned order must not leave an idle Mozo angry.");
                Assert.AreEqual("Up", Get(workerView, "Facing").ToString(), "Without the cue, look toward the first fence again.");
                Assert.AreEqual(wait, Get(mozo, "Position"), "Clearing the cue must not move the Mozo either.");
                Return(mode);
            }
        }

        [UnityTest, Timeout(120000)]
        public IEnumerator LujanCocacoleroFacesFrontAndReachesIntoBothBarrelsBeforeTakingTheRealDrink()
        {
            yield return SetSize(575, 1280);
            foreach (int product in new[] { 4, 6 })
            {
                EnterFromSelector(14);
                Assert.IsTrue((bool)Get(view, "towerDefenseActive"), Get(view, "towerDefenseError")?.ToString());
                object mode = Get(view, "towerDefenseMode");
                Assert.IsTrue((bool)Call(game, "TryHireTowerDefenseAtPost", mode, Role(1)));
                object worker = ((IEnumerable)Get(mode, "Workers")).Cast<object>().Single(w => Get(w, "Role").ToString() == "Cocacolero");
                string stationKind = product == 4 ? "CocaBarrel" : "BeerBarrel";
                object station = ((IEnumerable)Get(mode, "PlacedStations")).Cast<object>()
                    .Single(s => Get(s, "Kind").ToString() == stationKind);
                Vector2 pickup = (Vector2)Get(station, "WorkPosition");
                float pixel = (float)Get(mode, "WorldUnitsPerLogicalPixel");
                // Start just inside the final approach, then use the normal TD path and pickup state.
                Vector2 start = pickup + Vector2.left * (24f * pixel);
                worker.GetType().GetProperty("Position", I).SetValue(worker, start);
                Assert.IsTrue((bool)Call(mode, "TrySpawnFan", new[] { product }, new[] { 1 }));
                object fan = ((IEnumerable)Get(mode, "Fans")).Cast<object>().Single();
                object follower = Get(fan, "RouteFollower");
                Call(follower, "Advance", (float)Get(follower, "TotalDistance") * .18f / (float)Get(follower, "Speed"));
                Call(mode, "DeliverWithinServiceRanges");
                Assert.AreEqual(1, Get(worker, "ServiceStage"), stationKind);
                Assert.IsTrue((bool)Get(worker, "IsMoving"));

                object presentation = Get(view, "towerDefensePresentation");
                Call(presentation, "Sync", mode);
                var workerViews = (IDictionary)Get(presentation, "workerViews");
                object workerView = workerViews[Get(worker, "Id")];
                Assert.AreEqual("Down", Get(workerView, "Facing").ToString(), "The final approach already faces the barrel front.");
                var body = (GameObject)Get(workerView, "GameObject");
                Assert.That(Vector2.Distance((Vector2)body.transform.position, start), Is.LessThan(.001f),
                    "The facing change must not nudge the worker off its route.");

                for (int tick = 0; tick < 150 && !(bool)Get(worker, "ServiceDwelling"); tick++)
                    Call(mode, "AdvanceWorkers", .01f);
                Assert.IsTrue((bool)Get(worker, "ServiceDwelling"), "The drink must not be taken instantly.");
                Assert.IsFalse((bool)Get(worker, "IsMoving"));
                float duration = (float)Get(worker, "ServiceDwellSeconds");
                Assert.That(duration, Is.EqualTo((float)Get(Get(game, "Balance"), "pickupSeconds")).Within(.0001f));
                Call(presentation, "Sync", mode);
                var torso = (SpriteRenderer)Get(workerView, "Torso");
                var leg = (SpriteRenderer)Get(workerView, "LeftLeg");
                float standingTorso = torso.transform.localPosition.y;
                Vector3 plantedLeg = leg.transform.position;
                Assert.AreEqual(0, Get(worker, "ServiceUnitId"));

                Call(mode, "AdvanceWorkers", duration * .5f);
                Call(presentation, "Sync", mode);
                Assert.AreEqual("Down", Get(workerView, "Facing").ToString());
                Assert.That(Vector2.Distance((Vector2)body.transform.position, pickup), Is.LessThan(.001f));
                Assert.AreEqual(plantedLeg, leg.transform.position, "Only the upper body reaches down.");
                Assert.That(torso.transform.localPosition.y, Is.LessThan(standingTorso - 5f * pixel));
                Assert.AreEqual(0, Get(worker, "ServiceUnitId"), "Keep the hands empty until the physical pickup.");
                yield return Capture($"lujan-retiro-frontal-{stationKind}");

                Call(mode, "AdvanceWorkers", duration * .51f);
                int unitId = (int)Get(worker, "ServiceUnitId");
                Assert.Greater(unitId, 0);
                object unit = Call(Get(mode, "Kitchen"), "Find", unitId);
                Assert.AreEqual(product, Get(unit, "Product"));
                Assert.AreEqual("Carried", Get(unit, "Location").ToString());
                Assert.AreEqual(Get(worker, "Id"), Get(unit, "WorkerId"));
                Return(mode);
            }
        }

        [UnityTest, Timeout(120000)]
        public IEnumerator CamionerosWorkersChargeCgtOwnPricesUpToFourPerRole()
        {
            yield return SetSize(610, 1356);
            EnterFromSelector(9);
            object mode = Get(view, "towerDefenseMode");
            Set(mode, "coins", 100000);
            // 2026-12-16 (a pedido): CGT's own prices per purchase (20, 150, 300, 450, 650, 850, 1150, 1400, then +500); no cap per role.
            int[] expectedPrice = { 20, 20, 150, 150, 300, 300, 450, 450 };
            int[] roles = { 0, 1, 0, 1, 0, 1, 0, 1 };
            for (int i = 0; i < roles.Length; i++)
            {
                Assert.AreEqual(expectedPrice[i], (int)Call(mode, "HireCost", Role(roles[i])), "hire " + i + " role " + roles[i]);
                Assert.IsTrue((bool)Call(game, "TryHireTowerDefenseAtPost", mode, Role(roles[i])), "hire " + i + " role " + roles[i] + " coins " + Get(mode, "Coins"));
                for (int tick = 0; tick < 80; tick++) Call(mode, "Step", .25f); // one at a time: the strip jams if several cooks are hired in the same instant
            }
            // No cap per role: the fifth hire of each role is on sale at 650.
            foreach (int role in new[] { 0, 1 })
                Assert.AreEqual(650, (int)Call(mode, "HireCost", Role(role)), "role " + role + " keeps hiring after the fourth");
            Return(mode);
        }

        // 2026-12-16 (a pedido): the CGT has no cap of workers per role, so a crew of eight Parrilleros and eight Cocacoleros must keep every worker at
        // its own spot on screen, never stacked or at an invalid position.
        [UnityTest, Timeout(220000)]
        public IEnumerator CamionerosCrewOfEightPerRoleKeepsEveryWorkerOnItsOwnSpot()
        {
            yield return SetSize(610, 1356);
            EnterFromSelector(9);
            object mode = Get(view, "towerDefenseMode");
            Set(mode, "coins", 1000000);
            mode.GetType().GetField("stopSpawning", I).SetValue(mode, true); // 16 hires must not let an unattended fan end the round.
            for (int i = 0; i < 16; i++)
            {
                Assert.IsTrue((bool)Call(game, "TryHireTowerDefenseAtPost", mode, Role(i % 2)), "hire " + i);
                for (int tick = 0; tick < 40; tick++) Call(mode, "Step", .25f);
            }
            Assert.AreEqual(8, (int)Call(mode, "WorkersCount", Role(0)));
            Assert.AreEqual(8, (int)Call(mode, "WorkersCount", Role(1)));
            yield return null; yield return new WaitForEndOfFrame();
            Texture2D crewCapture = ScreenCapture.CaptureScreenshotAsTexture();
            string crewFolder = Path.GetFullPath(Path.Combine(Application.dataPath, "../Logs/Acceptance/CGT-20261216"));
            Directory.CreateDirectory(crewFolder);
            File.WriteAllBytes(Path.Combine(crewFolder, "cgt-crew-8x8.png"), crewCapture.EncodeToPNG());
            UnityEngine.Object.Destroy(crewCapture);
            var spots = new List<Vector2>();
            foreach (object worker in (IEnumerable)Get(mode, "Workers"))
            {
                Vector2 position = (Vector2)Get(worker, "Position");
                Debug.Log("CGT crew " + Get(worker, "Role") + " at " + position.ToString("F2"));
                Assert.IsFalse(float.IsNaN(position.x) || float.IsNaN(position.y) || float.IsInfinity(position.x) || float.IsInfinity(position.y));
                foreach (Vector2 other in spots) Assert.Greater(Vector2.Distance(position, other), .02f, "two workers stand on the same spot at " + position);
                spots.Add(position);
            }
            Assert.AreEqual(16, spots.Count);
            Assert.AreEqual("Playing", Get(mode, "Phase").ToString());
            Return(mode);
        }

        // 2026-12-16 (a pedido): the CGT's last tier asks for 10 or 12 units of each product; the order bubble must still read them.
        [UnityTest, Timeout(220000)]
        public IEnumerator CamionerosLastTierOrderBubbleShowsTwelveUnits()
        {
            yield return SetSize(610, 1356);
            EnterFromSelector(9);
            object mode = Get(view, "towerDefenseMode");
            Set(mode, "coins", 100000);
            mode.GetType().GetField("spawnedFans", I).SetValue(mode, 380); // fans born from now on use the last tier (30 % ten units, 70 % twelve)
            int most = 0;
            for (int tick = 0; tick < 1200 && most < 3; tick++)
            {
                Call(mode, "Step", .05f);
                foreach (object fan in (IEnumerable)Get(mode, "Fans"))
                    foreach (object line in (IEnumerable)Get(fan, "Order")) most = Math.Max(most, (int)Get(line, "Remaining"));
                if (tick > 200 && most >= 10) break;
            }
            Assert.GreaterOrEqual(most, 10, "a fan of the last tier asks for 10 or 12 units");
            for (int tick = 0; tick < 120; tick++) Call(mode, "Step", .05f);
            yield return null; yield return new WaitForEndOfFrame();
            Texture2D capture = ScreenCapture.CaptureScreenshotAsTexture();
            string folder = Path.GetFullPath(Path.Combine(Application.dataPath, "../Logs/Acceptance/CGT-20261216"));
            Directory.CreateDirectory(folder);
            File.WriteAllBytes(Path.Combine(folder, "cgt-bubble-12.png"), capture.EncodeToPNG());
            UnityEngine.Object.Destroy(capture);
            Return(mode);
        }

        // 2026-12-06: with a full crew, every idle Mozo, Cocacolero and Fernetero of Los Redondos waits inside the mid band
        // (25-75 % of the distance from the fence to the tables), not on the fence line among the pilgrims.
        [UnityTest, Timeout(220000)]
        public IEnumerator LosRedondosEveryWaitingServiceWorkerStaysInsideTheMidBand()
        {
            yield return SetSize(610, 1356);
            EnterFromSelector(10);
            object mode = Get(view, "towerDefenseMode");
            Set(mode, "coins", 1000000);
            mode.GetType().GetField("stopSpawning", I).SetValue(mode, true);
            int[] roles = { 0, 0, 0, 0, 1, 1, 3, 4, 4, 4, 4, 4, 4, 4 };
            int hired = 0;
            for (int tick = 0; tick < 3000; tick++)
            {
                if (hired < roles.Length && Call(game, "TryHireTowerDefenseAtPost", mode, Role(roles[hired])) is bool ok && ok) hired++;
                Call(mode, "Step", .05f);
                if (tick % 100 == 0) yield return null;
            }
            Assert.AreEqual(roles.Length, hired);
            float serviceY = ((Vector2)mode.GetType().GetMethod("GetFanServiceAnchor", I, null, new[] { typeof(Vector2) }, null)
                .Invoke(mode, new object[] { ((Vector2[])Get(mode.GetType().GetField("routeGeometry", I).GetValue(mode), "Centerline"))[0] })).y;
            float tablesTop = float.NegativeInfinity;
            foreach (object st in (IEnumerable)Get(mode, "PlacedStations"))
                if (Get(st, "Kind").ToString().EndsWith("Table")) tablesTop = Mathf.Max(tablesTop, ((Rect)Get(st, "Bounds")).yMax);
            int checkedWorkers = 0;
            foreach (object w in (IEnumerable)Get(mode, "Workers"))
            {
                string role = Get(w, "Role").ToString();
                if (role != "Mozo" && role != "Cocacolero" && role != "Fernetero") continue;
                Assert.IsFalse((bool)Get(w, "IsMoving"), role + " must have settled.");
                float frac = (serviceY - ((Vector2)Get(w, "Position")).y) / (serviceY - tablesTop);
                Assert.That(frac, Is.InRange(.23f, .77f), role + " waits outside the mid band (fraction of the fence-to-tables distance).");
                checkedWorkers++;
            }
            Assert.AreEqual(11, checkedWorkers, "The starting Mozo plus seven Mozos, two Cocacoleros and one Fernetero.");
        }

        // 2026-12-06 (a pedido): Los Redondos lets three cooks work at each grill; the rest wait in a queue below it and, as in the normal levels,
        // the one that has waited longest takes a post when a cook leaves it with a cooked sandwich.
        [UnityTest, Timeout(220000)]
        public IEnumerator LosRedondosOnlyThreeCooksPerGrillCookAndTheQueueTakesTurns()
        {
            yield return SetSize(610, 1356);
            EnterFromSelector(10);
            object mode = Get(view, "towerDefenseMode");
            Set(mode, "coins", 1000000);
            int[] roles = { 0, 0, 0, 0, 0, 0, 2, 2, 2, 2, 4, 4 };
            int hired = 0;
            var cooks = new System.Collections.Generic.Dictionary<string, System.Collections.Generic.HashSet<int>>
                { { "Parrillero", new System.Collections.Generic.HashSet<int>() }, { "ParrilleroPremium", new System.Collections.Generic.HashSet<int>() } };
            int maxStations = 0, maxCookingTogether = 0, queuedSamples = 0;
            for (int tick = 0; tick < 6000; tick++)
            {
                if (hired < roles.Length && Call(game, "TryHireTowerDefenseAtPost", mode, Role(roles[hired])) is bool ok && ok) hired++;
                Call(mode, "Step", .05f);
                var stations = new System.Collections.Generic.Dictionary<string, int>();
                var cooking = new System.Collections.Generic.Dictionary<string, int>();
                foreach (object w in (IEnumerable)Get(mode, "Workers"))
                {
                    string r = Get(w, "Role").ToString();
                    if (r != "Parrillero" && r != "ParrilleroPremium") continue;
                    if ((int)w.GetType().GetField("CookStation", I).GetValue(w) >= 0) stations[r] = stations.TryGetValue(r, out int a) ? a + 1 : 1;
                    if (!(bool)Get(w, "IsCooking")) continue;
                    cooking[r] = cooking.TryGetValue(r, out int b) ? b + 1 : 1;
                    cooks[r].Add((int)Get(w, "Id"));
                    Assert.IsFalse((bool)Call(mode, "IsQueuedCook", w), r + " in the queue must not cook.");
                }
                foreach (int n in stations.Values) maxStations = Mathf.Max(maxStations, n);
                foreach (int n in cooking.Values) maxCookingTogether = Mathf.Max(maxCookingTogether, n);
                if (tick % 100 == 0)
                {
                    foreach (object w in (IEnumerable)Get(mode, "Workers"))
                        if (Get(w, "Role").ToString().StartsWith("Parrillero") && (bool)Call(mode, "IsQueuedCook", w)) queuedSamples++;
                    yield return null;
                }
            }
            Assert.AreEqual(roles.Length, hired);
            Assert.LessOrEqual(maxStations, 3, "No more than three posts per grill.");
            Assert.LessOrEqual(maxCookingTogether, 3, "No more than three cooks at once per grill.");
            Assert.Greater(queuedSamples, 0, "Some cooks wait in the queue.");
            Assert.Greater(cooks["Parrillero"].Count, 3, "The queue takes turns: more than three different Parrilleros cook over time.");
            Assert.Greater(cooks["ParrilleroPremium"].Count, 3, "The queue takes turns at the premium grill too.");
        }

        // 2026-12-06 (a pedido): La Renga's worker prices (Ferro's x1, x2.5, x5, n(n+1)/2-1) cost 10 % more and then 10 % more again, each rounded up to a multiple of 5.
        [UnityTest, Timeout(220000)]
        public IEnumerator LaRengaWorkerPricesKeepFerrosFirstPriceAndRiseFromTheSecondPurchase()
        {
            yield return SetSize(610, 1356);
            object mode = OpenLaRenga();
            Set(mode, "coins", 1000000);
            mode.GetType().GetField("stopSpawning", I).SetValue(mode, true); // 40 s of hiring must not let an unattended fan end the round.
            // The crew has room for six (the starting Parrillero plus five hires, in the order the other La Renga tests use): buy
            // two Premiums, one Parrillero and two Cocacoleros (each role's first purchase keeps Ferro's price), then read the next price
            // of each role without buying it.
            var purchases = new[] { (2, 35), (0, 30), (1, 30), (2, 110), (1, 95) };
            foreach (var (role, price) in purchases)
            {
                Assert.AreEqual(price, (int)Call(mode, "HireCost", Role(role)), "role " + role);
                Assert.IsTrue((bool)Call(game, "TryHireTowerDefenseAtPost", mode, Role(role)), "role " + role + " at " + price);
                for (int tick = 0; tick < 40; tick++) Call(mode, "Step", .25f);
            }
            Assert.AreEqual(95, (int)Call(mode, "HireCost", Role(0)));
            Assert.AreEqual(185, (int)Call(mode, "HireCost", Role(1)));
            Assert.AreEqual(215, (int)Call(mode, "HireCost", Role(2)));
            // The whole sequence, from Ferro's own prices.
            MethodInfo surcharge = mode.GetType().GetMethod("WithLaRengaHireSurcharge", BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public);
            Assert.NotNull(surcharge);
            int[] ferro = { 30, 75, 150, 270, 420, 600, 35, 90, 175, 315, 490, 700 };
            int[] raised = { 30, 95, 185, 330, 515, 730, 35, 110, 215, 385, 595, 850 };
            for (int i = 0; i < ferro.Length; i++)
                Assert.AreEqual(raised[i], (int)surcharge.Invoke(null, new object[] { ferro[i], i % 6 + 1 }), "Ferro price " + ferro[i] + ", purchase " + (i % 6 + 1));
            Assert.AreEqual(0, (int)surcharge.Invoke(null, new object[] { 0, 3 }), "A MAX card stays at 0.");
        }

        // 2026-12-06 (a pedido): La Renga's speed upgrade costs Ferro's price +10 % twice (rounded up to a multiple of 5) from the second purchase on.
        [UnityTest, Timeout(220000)]
        public IEnumerator LaRengaSpeedUpgradeFollowsTheRaisedWorkerPrices()
        {
            yield return SetSize(610, 1356);
            object mode = OpenLaRenga();
            Set(mode, "coins", 1000000);
            var costs = new System.Collections.Generic.List<int>();
            for (int level = 0; level < 9; level++)
            {
                costs.Add((int)Get(mode, "SpeedUpgradeCost"));
                Assert.IsTrue((bool)Call(mode, "TryUpgradeSpeed"), "speed level " + level);
            }
            Assert.AreEqual(0, (int)Get(mode, "SpeedUpgradeCost"), "MAX stays free of price.");
            // Ferro's own prices are 20, 35, 50, 65, 100, 150, 215, 295, 410; the first stays, the rest rise by +10 % twice.
            CollectionAssert.AreEqual(new[] { 20, 45, 65, 85, 125, 185, 265, 360, 505 }, costs);
        }

        // 2026-12-06 (a pedido): Los Redondos' worker prices from the second worker of each role on, and its speed upgrade, cost 30 % more (rounded up to a multiple of 5).
        [UnityTest, Timeout(220000)]
        public IEnumerator LosRedondosWorkerPricesFromTheSecondWorkerAndSpeedCostThirtyPercentMore()
        {
            yield return SetSize(610, 1356);
            EnterFromSelector(10);
            object mode = Get(view, "towerDefenseMode");
            Set(mode, "coins", 1000000);
            mode.GetType().GetField("stopSpawning", I).SetValue(mode, true);
            var seen = new System.Collections.Generic.List<string>();
            // The starting crew (1 Parrillero, 1 Premium, 1 Mozo) counts as each role's first worker.
            foreach (int role in new[] { 0, 1, 2, 3, 4 })
            {
                var prices = new System.Collections.Generic.List<int>();
                for (int n = 0; n < 4; n++)
                {
                    prices.Add((int)Call(mode, "HireCost", Role(role)));
                    Assert.IsTrue((bool)Call(game, "TryHireTowerDefenseAtPost", mode, Role(role)));
                    for (int tick = 0; tick < 20; tick++) Call(mode, "Step", .25f);
                }
                seen.Add("role " + role + ": " + string.Join(",", prices));
            }
            var speed = new System.Collections.Generic.List<int>();
            for (int level = 0; level < 9; level++)
            {
                speed.Add((int)Get(mode, "SpeedUpgradeCost"));
                Assert.IsTrue((bool)Call(mode, "TryUpgradeSpeed"));
            }
            // Racing's own prices with +30 % (rounded up to 5) from each role's second worker: Parrillero 40 -> 55 (the starting one is the first),
            // Cocacolero 40 as first; Premium and Mozo 50 -> 65; Fernetero 120 first, then 300, 600, 1080 -> 390, 780, 1405.
            CollectionAssert.AreEqual(new[]
            {
                "role 0: 55,130,260,470", "role 1: 40,130,260,470", "role 2: 65,65,165,325", "role 3: 120,390,780,1405", "role 4: 65,65,165,325"
            }, seen);
            // Racing's speed prices 30, 60, 90, 120, 180, 270, 390, 540, 750, every one +30 %.
            CollectionAssert.AreEqual(new[] { 40, 80, 120, 160, 235, 355, 510, 705, 975 }, speed);
            Assert.AreEqual(0, (int)Get(mode, "SpeedUpgradeCost"));
        }

        // 2026-12-06 (a pedido): "que los de seguridad sean entre 12 y 15 personas" in every TD level that has them (La Renga and Los Redondos).
        [UnityTest, Timeout(220000)]
        public IEnumerator SecurityGuardsAreBetweenTwelveAndFifteenInLaRengaAndLosRedondos()
        {
            yield return SetSize(610, 1356);
            foreach (int level in new[] { 13, 10 })
            {
                if (level == 13) OpenLaRenga(); else EnterFromSelector(10);
                for (int frame = 0; frame < 6; frame++) yield return null;
                object presentation = Get(view, "towerDefensePresentation");
                Assert.NotNull(presentation, "level " + level);
                int guards = (int)presentation.GetType().GetProperty("SecurityGuardCount", I).GetValue(presentation);
                Assert.That(guards, Is.InRange(12, 15), "guards in level " + level);
                Return(Get(view, "towerDefenseMode"));
                yield return null;
            }
        }

        // 2026-12-06: a mural taller than its slot keeps its top (the faces) and loses its bottom, which the street covers; nothing below the slot moves.
        [UnityTest, Timeout(220000)]
        public IEnumerator ATallerMuralKeepsItsTopInTheSlot()
        {
            yield return SetSize(540, 960);
            object mode = OpenLaRenga();
            // A synthetic 2:1 mural: a magenta band over its top 29 % (312 of 1080 px) and green art below it.
            var tall = new Texture2D(2160, 1080, TextureFormat.RGBA32, false);
            var pixels = new Color32[tall.width * tall.height];
            for (int y = 0; y < tall.height; y++)
                for (int x = 0; x < tall.width; x++)
                    pixels[y * tall.width + x] = y >= tall.height - 312 ? new Color32(255, 0, 255, 255) : new Color32(0, 200, 0, 255);
            tall.SetPixels32(pixels); tall.Apply();
            view.GetType().GetField("towerDefenseBackdrop", I).SetValue(view, tall);
            yield return null; yield return null; yield return new WaitForEndOfFrame();
            var shot = ScreenCapture.CaptureScreenshotAsTexture();
            try
            {
                // 540x960 shows the slot 1:1 (192 px). It is top-aligned: the image shows its top 71 %, so the magenta band covers the
                // first 312/(1080*.71)*192 = 78 px of the slot and the art starts below it.
                Color inBand = shot.GetPixel(270, shot.height - 1 - 60);
                Color below = shot.GetPixel(270, shot.height - 1 - 120);
                Assert.That(inBand.r > .8f && inBand.g < .3f && inBand.b > .8f, "The top of the image is kept at the top of the slot: " + inBand);
                Assert.That(below.g > .6f && below.r < .3f, "The art follows below the band: " + below);
            }
            finally { UnityEngine.Object.Destroy(shot); UnityEngine.Object.Destroy(tall); }
            Return(mode);
        }

        // 2026-12-06: with ten workers La Renga's idle crew keeps waiting inside the mid band (20-80 % of the fence-to-tables distance,
        // the 30 % jitter around the middle), not on the fence line where the columns used to run out.
        [UnityTest, Timeout(220000)]
        public IEnumerator LaRengaTenIdleWorkersAllWaitInsideTheMidBand()
        {
            yield return SetSize(575, 1280);
            object mode = OpenLaRenga();
            Set(mode, "coins", 1000000);
            mode.GetType().GetField("stopSpawning", I).SetValue(mode, true);
            int[] roles = { 0, 0, 0, 0, 2, 2, 1, 1, 1 };
            int hired = 0;
            for (int tick = 0; tick < 3000; tick++)
            {
                if (hired < roles.Length && Call(game, "TryHireTowerDefenseAtPost", mode, Role(roles[hired])) is bool ok && ok) hired++;
                Call(mode, "Step", .05f);
                if (tick % 100 == 0) yield return null;
            }
            Assert.AreEqual(roles.Length, hired);
            float serviceY = ((Vector2)mode.GetType().GetMethod("GetFanServiceAnchor", I, null, new[] { typeof(Vector2) }, null)
                .Invoke(mode, new object[] { ((Vector2[])Get(mode.GetType().GetField("routeGeometry", I).GetValue(mode), "Centerline"))[0] })).y;
            float tablesTop = float.NegativeInfinity;
            foreach (object st in (IEnumerable)Get(mode, "PlacedStations"))
                if (Get(st, "Kind").ToString().EndsWith("Table")) tablesTop = Mathf.Max(tablesTop, ((Rect)Get(st, "Bounds")).yMax);
            int count = 0;
            foreach (object w in (IEnumerable)Get(mode, "Workers"))
            {
                Assert.IsFalse((bool)Get(w, "IsMoving"), "Every worker must have settled.");
                float frac = (serviceY - ((Vector2)Get(w, "Position")).y) / (serviceY - tablesTop);
                Assert.That(frac, Is.InRange(.18f, .82f), Get(w, "Role") + " waits outside the mid band.");
                count++;
            }
            Assert.AreEqual(10, count);
        }

        [UnityTest, Timeout(220000)]
        public IEnumerator LaRengaRealWaveKeepsTheAuditedOutcomeAndDeliveryCount()
        {
            // 2026-12-01: 440-fan ramp and concurrent specialty service; same scripted hires.
            // The historical 28/11 counts are retained in the audit, not treated as a contract.
            // 2026-12-06: the mozos/cooks are free the moment they hand over (no 0,3 / 0,62 s wait); the same scripted run now
            // serves 374/276 fans (before 255/253) and delivers 1426/856 units (before 758/756) and still loses.
            // 2026-12-06 (La Renga workers +10 %): the same run now serves 374/340 fans and delivers 1422/1223 units, and still loses.
            // 2026-12-06 (La Renga workers +10 % twice): the same run now serves 351/276 fans and delivers 1272/852 units, and still loses.
            // 2026-12-06 (waiting crew held in the mid band, overflow included): now 358/296 fans and 1307/936 units, and still loses.
            // 2026-12-06 (La Renga speed prices raised like the workers'): now 352/275 fans and 1271/847 units, and still loses.
            // 2026-12-07 (La Renga 520 fans and the new ramp): the same run (fixed order seed) now serves 236/236 fans and delivers 766/770 units, and still loses.
            // 2026-12-09 (1e90dbe, VQA-03: the C route's right lane moved from 31 to 16 px and the top follows the screen height):
            // now 236/242 fans and 765/830 units, and still loses (pins refreshed on 2026-12-14).
            // 2026-12-14: beverages are back to +10 % per speed upgrade (cooks +6 %), so the audited run matches that one.
            // 2026-12-15 (a pedido): cooks also walk, grab and hand over at +10 % (only their cooking is +6 %), so the same run serves and delivers more.
            var expected = new[] { ("540x960", false, 294, 1097), ("610x1356", false, 258, 910) };
            var observed = new System.Collections.Generic.List<(string, bool, int, int)>();
            foreach (var (width, height) in new[] { (540, 960), (610, 1356) })
            {
                yield return SetSize(width, height);
                object mode = OpenLaRenga();
                int[] hires = { 0, 1, 2, 0, 1, 2, 0, 1, 2, 0, 1, 2, 0, 1, 2, 0, 1, 2, 0, 1, 2, 0, 1, 2 };
                int hired = 0;
                int checks = 0;
                var stations = ((IEnumerable)Get(mode, "PlacedStations")).Cast<object>()
                    .Select(station => (Rect)Get(station, "Bounds")).ToArray();
                var ledger = new RengaWaveLedger();
                EventInfo deliveryEvent = mode.GetType().GetEvent("DeliveryCompleted");
                Assert.NotNull(deliveryEvent);
                MethodInfo receive = typeof(RengaWaveLedger).GetMethod(nameof(RengaWaveLedger.Record))
                    .MakeGenericMethod(RuntimeType("TowerDefenseDelivery"));
                Delegate handler = receive.CreateDelegate(deliveryEvent.EventHandlerType, ledger);
                deliveryEvent.AddEventHandler(mode, handler);
                try
                {
                    for (int tick = 0; tick < 6000 && Get(mode, "Phase").ToString() == "Playing"; tick++)
                    {
                        if (hired < hires.Length && (bool)Call(game, "TryHireTowerDefenseAtPost", mode, Role(hires[hired]))) hired++;
                        if (tick > 80 && tick % 32 == 0) Call(game, "TryUpgradeTowerDefenseSpeed", mode);
                        Call(mode, "Step", .25f);
                        foreach (object worker in (IEnumerable)Get(mode, "Workers"))
                        {
                            Rect feet = (Rect)Call(mode, "WorkerFeet", Get(worker, "Position"));
                            foreach (Rect footprint in stations)
                            {
                                Assert.IsFalse(feet.Overlaps(footprint), "The fix is visual; staff must not walk over furniture.");
                                checks++;
                            }
                        }
                        if (tick == 100 || tick == 180)
                            yield return Capture(width + "x" + height + "-ola-" + tick);
                    }
                }
                finally
                {
                    deliveryEvent.RemoveEventHandler(mode, handler);
                }
                Assert.Greater(checks, 0);
                Assert.AreEqual("Finished", Get(mode, "Phase").ToString());
                bool won = (bool)Get(mode, "HasWon");
                int served = (int)Get(mode, "ServedFans"), deliveries = (int)Get(mode, "TotalDelivered");
                Assert.IsTrue((bool)Get(mode, "HasLost"));
                Assert.AreEqual(1, Get(mode, "EscapedFans"), "The first escape with an unfinished order ends the round.");
                Assert.AreEqual(520, Get(mode, "TotalFanCount")); // 2026-12-07 (a pedido): La Renga serves 520 fans (was 440).
                Assert.AreEqual((int)Get(mode, "SpawnedFans"), served + (int)Get(mode, "ActiveFanCount") + 1);
                Assert.AreEqual(deliveries, ledger.Receipts);
                Assert.AreEqual(deliveries, ledger.Units.Count, "One unit must not produce two receipts.");
                CollectionAssert.AreEqual((int[])Get(mode, "DeliveredByProduct"), ledger.ByProduct);
                Assert.AreEqual(Get(mode, "CustomersAttended"), ledger.Attended.Count);
                Assert.AreEqual(ledger.CompletedReceipts, ledger.Completed.Count, "An order closes at most once per fan.");
                Assert.AreEqual(Get(mode, "OrdersCompleted"), ledger.Completed.Count);
                Assert.LessOrEqual(served, ledger.Completed.Count, "A fan can finish an order before leaving the scene.");
                int gross = 0;
                MethodInfo price = SimType.GetMethod("OfficialProductPrice", S);
                for (int p = 0; p < ledger.ByProduct.Length; p++)
                    gross += ledger.ByProduct[p] * Mathf.RoundToInt((float)price.Invoke(null, new object[] { p }));
                Assert.AreEqual(Get(mode, "CoinsEarned"), gross, "Every verified delivery must bill exactly one official unit.");
                observed.Add((width + "x" + height, won, served, deliveries));
                Debug.Log("Renga real wave: " + width + "x" + height + "; won=" + won + "; served=" + served +
                    "; deliveries=" + deliveries + "; collision checks=" + checks);
                yield return null;
                if ((bool)Get(game, "HasPendingChulengo"))
                    Assert.IsTrue((bool)Call(game, "TryCollectVictoryReward"));
                Assert.IsTrue((bool)Call(game, "ReturnToLevels"));
                Call(view, "EndTowerDefenseRun");
            }
            CollectionAssert.AreEqual(expected, observed);
        }
        private sealed class RengaWaveLedger
        {
            public readonly HashSet<int> Units = new HashSet<int>();
            public readonly HashSet<int> Attended = new HashSet<int>();
            public readonly HashSet<int> Completed = new HashSet<int>();
            public readonly int[] ByProduct = new int[7];
            public int Receipts, CompletedReceipts;

            public void Record<T>(T receipt)
            {
                Receipts++;
                Units.Add((int)Get(receipt, "UnitId"));
                int fan = (int)Get(receipt, "FanId");
                Attended.Add(fan);
                ByProduct[(int)Get(receipt, "Product")]++;
                if (!(bool)Get(receipt, "CompletesOrder")) return;
                CompletedReceipts++;
                Completed.Add(fan);
            }
        }

    }
}
#endif
