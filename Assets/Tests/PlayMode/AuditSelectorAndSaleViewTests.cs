#if UNITY_EDITOR
using System;
using System.Collections;
using System.IO;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace HayChoriYPaty.Tests
{
    public sealed class AuditSelectorAndSaleViewTests
    {
        const BindingFlags I = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance;
        const BindingFlags S = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static;
        const string ProgressKey = "HayChoriYPaty.StreetGame.v1";
        const float CanvasWidth = 540f;
        static Type Runtime(string name) => Type.GetType("HayChoriYPaty." + name + ", Assembly-CSharp", true);
        static readonly Type GameType = Runtime("StreetGame");
        static readonly Type ViewType = Runtime("StreetView");
        static readonly FieldInfo Gate = GameType.GetField("AllowEditorTestInitialization", S);
        static readonly int[] Order = (int[])Runtime("StreetSimulation").GetField("CampaignOrder", S).GetValue(null);

        Scene scene;
        Component game, view;
        PortraitGameView portrait;
        bool previousGate, previousBackground;
        float previousTime;
        string progress;
        bool rejectNextAttempt;
        int rejected, successfulWrites;
        object Sim => Get(game, "Sim");
        object Save => Get(game, "save");
        object Market => Get(game, "Market");
        object MarketData => Get(Market, "Data");
        long Attempts => Convert.ToInt64(Get(Get(Save, "statistics"), "attemptsStarted"));
        static object Get(object target, string name)
        {
            var property = target.GetType().GetProperty(name, I);
            return property != null ? property.GetValue(target) : target.GetType().GetField(name, I).GetValue(target);
        }
        static object Call(object target, string name, params object[] args) =>
            target.GetType().GetMethods(I).Single(m => m.Name == name && m.GetParameters().Length == args.Length).Invoke(target, args);
        static object ViewStatic(string name, params object[] args) =>
            ViewType.GetMethods(S).Single(m => m.Name == name && m.GetParameters().Length == args.Length).Invoke(null, args);
        static void Set(object target, string name, object value) => target.GetType().GetField(name, I).SetValue(target, value);
        bool Persist<T>(string snapshot, T match)
        {
            if (rejectNextAttempt && snapshot.Contains("\"attemptActive\":true"))
            {
                rejectNextAttempt = false;
                rejected++;
                return false;
            }
            successfulWrites++;
            return true;
        }

        [UnitySetUp]
        public IEnumerator Mount()
        {
            progress = PlayerPrefs.GetString(ProgressKey, null);
            previousGate = (bool)Gate.GetValue(null); previousBackground = Application.runInBackground; previousTime = Time.timeScale;
            Gate.SetValue(null, false); Application.runInBackground = true; Time.timeScale = 0f;
            Assert.IsNull(Runtime("Cloud.FirebasePlayerSession").GetProperty("Instance", S).GetValue(null));
            yield return SceneManager.LoadSceneAsync("Main", LoadSceneMode.Additive);
            scene = SceneManager.GetSceneByName("Main");
            game = scene.GetRootGameObjects().SelectMany(root => root.GetComponentsInChildren(GameType, true)).Single();
            view = game.GetComponent(ViewType);
            var match = Runtime("StreetMatchRecord");
            var callback = GetType().GetMethod(nameof(Persist), I).MakeGenericMethod(match)
                .CreateDelegate(typeof(Func<,,>).MakeGenericType(typeof(string), match, typeof(bool)), this);
            Assert.IsTrue((bool)Call(game, "ActivatePlayer", null, callback));
            float end = Time.realtimeSinceStartup + 85f;
            while (!(bool)Get(view, "viewResourcesReady") && Time.realtimeSinceStartup < end) yield return null;
            Assert.IsTrue((bool)Get(view, "viewResourcesReady"));
            foreach (string flag in new[] { "introActive", "hubActive", "levelSelectActive", "marketActive", "rankingActive" })
                Set(view, flag, false);
            var ids = (bool[])Get(Save, "unlockedLevelIds");
            for (int index = 0; index < ids.Length; index++) ids[index] = true;
        }

        [UnityTearDown]
        public IEnumerator Clean()
        {
            if (scene.IsValid() && scene.isLoaded) yield return SceneManager.UnloadSceneAsync(scene);
            portrait?.End();
            Gate.SetValue(null, previousGate); Application.runInBackground = previousBackground; Time.timeScale = previousTime;
            Assert.AreEqual(progress, PlayerPrefs.GetString(ProgressKey, null));
        }

        IEnumerator Size(int width, int height)
        {
            portrait?.End();
            portrait = new PortraitGameView(width, height);
            portrait.Begin();
            yield return portrait.WaitUntilApplied(9f);
            Assert.AreEqual(new Vector2Int(width, height), new Vector2Int(Screen.width, Screen.height));
            yield return null;
        }

        void Tap(Vector2 local)
        {
            Rect viewport = (Rect)ViewStatic("CanvasViewport", new Vector2(Screen.width, Screen.height), Screen.safeArea);
            float scale = viewport.width / CanvasWidth;
            var pixel = new Vector2(viewport.x + local.x * scale, Screen.height - viewport.y - local.y * scale);
            Call(view, "HandlePointer", pixel, true, false);
            Call(view, "HandlePointer", pixel, false, true);
        }

        IEnumerator WaitForShutter()
        {
            Assert.IsTrue((bool)Get(view, "RewardShutterActive"), "The visible selector card must start the real shutter.");
            float end = Time.realtimeSinceStartup + 8f;
            while ((bool)Get(view, "RewardShutterActive") && Time.realtimeSinceStartup < end) yield return null;
            Assert.IsFalse((bool)Get(view, "RewardShutterActive"));
            Assert.IsTrue((bool)Get(view, "RoundPriceBoardActive"),
                "A permitted Camioneros selection must reach the price board before attempting to save.");
            Call(view, "AdvanceRoundPriceBoard", 3f);
            Call(view, "AdvanceRoundPriceBoard", .12f);
            yield return null;
        }

        [UnityTest]
        public IEnumerator AllCampaignPriceBoardMenusMatchTheLevelAndSortByPrice()
        {
            const string tdConfigPrefix = "TowerDefense/";
            var configType = Runtime("TowerDefenseLevelConfig");
            foreach (int level in Order)
            {
                Assert.IsTrue((bool)Call(game, "SelectLevel", level), "Campaign ID " + level);
                var sim = Sim;
                int[] actual = (int[])ViewStatic("RoundPriceBoardProductIds", sim);
                string configPath = (string)configType.GetMethod("ResourcesPathForCampaignLevel", S).Invoke(null, new object[] { level });
                int[] catalog = configPath != null && configPath.StartsWith(tdConfigPrefix, StringComparison.Ordinal)
                    ? (int[])Get(Resources.Load(configPath, configType), "AvailableProducts")
                    : Enumerable.Range(0, (int)Get(sim, "ProductCount")).Select(i => (int)Call(sim, "GetAvailableProduct", i)).ToArray();
                CollectionAssert.AreEquivalent(catalog, actual, "Menu at campaign ID " + level);
                CollectionAssert.IsOrdered(actual.Select(i => (float)Call(sim, "GetProductPrice", i)).ToArray(),
                    "Price display at campaign ID " + level);
            }
            yield break;
        }

        static readonly int[] PriceBoardLevels = { 8, 5, 13 };

        [UnityTest, Timeout(120000)]
        public IEnumerator RoundPriceBoardShowsTheLiveMenuAndStartsAfterTheShortZeroBeep([ValueSource(nameof(PriceBoardLevels))] int level)
        {
            yield return Size(610, 1356);
            long before = Attempts;
            bool defense = level == 13;
            if (defense)
            {
                Set(view, "levelSelectActive", true);
                int first = (int)ViewType.GetField("LevelSelectFirstAction", S).GetRawConstantValue();
                MarketPermitFixture.Provide(game, level);
                Call(view, "EnterSelectedLevel", first + Array.IndexOf(Order, level), level);
            }
            else
            {
                Assert.IsTrue((bool)Call(game, "SelectLevel", level));
                Set(view, "marketActive", true);
                Set(MarketData, "balanceCents", 10000000L);
                MarketPermitFixture.Provide(game);                if (!(bool)Get(game, "CanStartRound")) Assert.IsTrue((bool)Call(game, "TryBuyMissingIngredients"));
                if (level == 8) Call(view, "HandleMarketPlay");
                else Call(view, "StartAfterRoundPriceBoard", (Action)(() => Call(view, "StartTraditionalMarketRound")));
            }
            Assert.IsTrue((bool)Get(view, "RoundPriceBoardActive"));
            CollectionAssert.AreEqual(defense ? new[] { 0, 1, 4, 6, 2 } : new[] { 0, 1, 4, 6, 2, 3, 5 },
                (int[])Get(view, "roundPriceBoardProducts"), "The actual menu is sorted by price, then ID.");
            CollectionAssert.AreEqual(defense ? new[] { "$5", "$5", "$5", "$7", "$10" }
                : new[] { "$5", "$5", "$5", "$7", "$10", "$12", "$12" }, (string[])Get(view, "roundPriceBoardPrices"));
            Assert.AreEqual("street-price-board-iron-v1", ((Texture2D)Get(view, "roundPriceBoardArt")).name);
            if (defense)
                Assert.AreEqual("street-background-larenga-autodromo-v1", ((Texture2D)Get(view, "roundPriceBoardDefenseBackdrop")).name);
            else
                Assert.AreEqual(level == 8 ? "street-background-boca-v1" : "street-background-racing-v1",
                    ((Texture2D)Call(view, "CurrentGameplayBackdrop")).name);
            Set(view, "roundPriceBoardPaused", true);
            string name = level == 8 ? "boca" : level == 5 ? "racing" : "la-renga";
            yield return Capture("610x1356-pizarra-hierro-" + name);
            Call(view, "AdvanceRoundPriceBoard", 1f);
            Assert.AreEqual(3, Get(view, "RoundPriceBoardNumber"), "Background pause keeps the whole countdown.");
            Assert.AreEqual(-1, Get(view, "roundPriceBoardLastSound"), "No tick while paused.");
            Set(view, "roundPriceBoardPaused", false);
            Call(view, "AdvanceRoundPriceBoard", 0f); // First active frame plays 3.
            var tick = (AudioClip)Get(view, "roundPriceBoardTick");
            Assert.That(tick.length, Is.EqualTo(.12f).Within(.001f));

            for (int digit = 3; digit >= 1; digit--)
            {
                Assert.AreEqual(digit, Get(view, "RoundPriceBoardNumber"));
                Assert.AreEqual(digit, Get(view, "roundPriceBoardLastSound"), "The tone matches the displayed digit.");
                Assert.AreSame(tick, Get(view, "roundPriceBoardTick"));
                Assert.AreEqual("Ready", Get(Sim, "Phase").ToString());
                Assert.AreEqual(0f, Get(Sim, "Elapsed"));
                Assert.AreEqual(before, Attempts);
                Assert.IsFalse((bool)Get(MarketData, "attemptActive"));
                Call(view, "DispatchAction", 160); // A second tap cannot restart the countdown.
                Call(view, "AdvanceRoundPriceBoard", 1f);
            }
            Assert.IsTrue((bool)Get(view, "RoundPriceBoardActive"), "The same board stays up when 0 replaces 1.");
            Assert.AreEqual(0, Get(view, "RoundPriceBoardNumber"));
            Assert.AreEqual(0, Get(view, "roundPriceBoardLastSound"));
            Assert.AreSame(tick, Get(view, "roundPriceBoardTick"), "0 uses exactly the same short clip as 3–2–1.");
            Assert.That((float)Get(view, "roundPriceBoardZeroRemaining"), Is.EqualTo(tick.length).Within(.001f));
            Assert.AreEqual("Ready", Get(Sim, "Phase").ToString());
            Assert.AreEqual(0f, Get(Sim, "Elapsed"));
            Assert.AreEqual(before, Attempts);
            Assert.IsFalse((bool)Get(MarketData, "attemptActive"));
            Call(view, "DispatchAction", 160);
            Set(view, "roundPriceBoardPaused", true);
            if (level == 8) yield return Capture("610x1356-pizarra-cero-en-cartel-boca");
            Call(view, "AdvanceRoundPriceBoard", 1f);
            Assert.AreEqual("Ready", Get(Sim, "Phase").ToString(), "Pause must hold the 0 too.");
            Set(view, "roundPriceBoardPaused", false);
            Call(view, "AdvanceRoundPriceBoard", .06f);
            Assert.AreEqual("Ready", Get(Sim, "Phase").ToString(), "Do not enter while the short zero phase is still running.");
            Assert.AreEqual(0, Get(view, "RoundPriceBoardNumber"));
            Assert.AreEqual(before, Attempts);
            Call(view, "AdvanceRoundPriceBoard", .06f);
            Assert.AreEqual("Playing", Get(Sim, "Phase").ToString());
            Assert.IsFalse((bool)Get(view, "RoundPriceBoardActive"));
            Assert.AreEqual(before + 1, Attempts);
            Call(view, "AdvanceRoundPriceBoard", 3f);
            Assert.AreEqual(before + 1, Attempts);
        }

        [UnityTest]
        public IEnumerator AllBoysGameplayShowsASingleSidewalkUnderTheMural()
        {
            // 2026-12-05: the fixed All Boys mural no longer brings its own painted sidewalk on top of the shared one.
            yield return Size(610, 1356);
            Assert.IsTrue((bool)Call(game, "SelectLevel", 0));
            Set(view, "marketActive", true);
            Set(MarketData, "balanceCents", 10000000L);
            MarketPermitFixture.Provide(game);
            if (!(bool)Get(game, "CanStartRound")) Assert.IsTrue((bool)Call(game, "TryBuyMissingIngredients"));
            Call(view, "StartAfterRoundPriceBoard", (Action)(() => Call(view, "StartTraditionalMarketRound")));
            Call(view, "AdvanceRoundPriceBoard", 3f);
            Call(view, "AdvanceRoundPriceBoard", .12f);
            Call(view, "AdvanceRoundPriceBoard", .12f);
            Assert.AreEqual("Playing", Get(Sim, "Phase").ToString());
            Assert.AreEqual(0, Get(Sim, "LevelIndex"));
            yield return null;
            yield return Capture("610x1356-allboys-una-vereda");
        }

        static readonly Vector2Int[] SelectorSizes =
        {
            new Vector2Int(610, 1356), new Vector2Int(720, 1280), new Vector2Int(768, 1024), new Vector2Int(1080, 1920),
            new Vector2Int(1080, 2160), new Vector2Int(1080, 2400), new Vector2Int(1170, 2532), new Vector2Int(1200, 1920),
            new Vector2Int(1440, 3200), new Vector2Int(1640, 2360)
        };

        [UnityTest]
        public IEnumerator SelectorHeaderCapturesTheFurthestUnlockedMural([ValueSource(nameof(SelectorSizes))] Vector2Int size)
        {
            // 2026-12-14: All Boys, Chicago, CGT and Vélez open -> the header shows Vélez.
            yield return Size(size.x, size.y);
            var ids = (bool[])Get(Save, "unlockedLevelIds");
            for (int index = 0; index < ids.Length; index++) ids[index] = index == 0 || index == 1 || index == 9 || index == 2;
            Set(view, "levelSelectActive", true);
            yield return null;
            yield return Capture(size.x + "x" + size.y + "-selector-mural-velez");
        }

        static IEnumerator Capture(string name)
        {
            yield return new WaitForEndOfFrame();
            var image = ScreenCapture.CaptureScreenshotAsTexture();
            try
            {
                Assert.IsNotNull(image);
                Assert.AreEqual(new Vector2Int(Screen.width, Screen.height), new Vector2Int(image.width, image.height));
                string dir = Path.GetFullPath(Path.Combine(Application.dataPath, "../Logs/Acceptance/QA-Selector-And-Sale/frames"));
                Directory.CreateDirectory(dir);
                File.WriteAllBytes(Path.Combine(dir, name + ".png"), image.EncodeToPNG());
            }
            finally { UnityEngine.Object.Destroy(image); }
        }

        [UnityTest]
        public IEnumerator ChulengoWoodTickPlaysOncePerVisibleEdge()
        {
            void At(float seconds) => Call(view, "UpdateChulengoEdgeSound", seconds);
            AudioClip Tick() => (AudioClip)Get(view, "chulengoWoodTick");
            void ForgetClip() => Set(view, "chulengoWoodTick", null); // A new play dispatch loads the WAV again.

            At(0f);
            Assert.IsNull(Tick(), "No tick before the result is pending.");
            Set(MarketData, "balanceCents", 10000000L);
            MarketPermitFixture.Provide(game);            if (!(bool)Get(game, "CanStartRound")) Assert.IsTrue((bool)Call(game, "TryBuyMissingIngredients"));
            MarketPermitFixture.Provide(game);
            Assert.IsTrue((bool)Call(game, "TryStartRound"));
            object sim = Sim;
            var phase = sim.GetType().GetProperty("Phase", I);
            phase.SetValue(sim, Enum.Parse(phase.PropertyType, "Won"));
            sim.GetType().GetProperty("Coins", I).SetValue(sim, 10);
            sim.GetType().GetProperty("CoinsEarned", I).SetValue(sim, 10);
            Assert.IsTrue((bool)Call(game, "ProcessRoundResult"));
            Assert.IsTrue((bool)Get(game, "HasPendingChulengo"));

            At(.69f);
            Assert.IsNull(Tick(), "Opening the visible wheel is not a hit.");
            At(.701f);
            Assert.AreEqual("chulengo-edge-wood", Tick().name, "Right edge dispatches the approved single hit.");
            Assert.That(Tick().length, Is.EqualTo(.064f).Within(.001f));
            ForgetClip();
            At(.701f);
            At(.72f);
            At(1.399f);
            Assert.IsNull(Tick(), "Repeated frames near an edge or intermediate sectors do not sound.");
            At(1.401f);
            Assert.IsNotNull(Tick(), "Left edge dispatches exactly the same hit.");
            ForgetClip();

            Call(view, "OnApplicationPause", true);
            At(2.101f);
            Assert.IsNull(Tick(), "Background crossings stay silent.");
            Call(view, "OnApplicationPause", false);
            At(4.201f);
            Assert.IsNull(Tick(), "No delayed tick on resume.");
            At(4.901f);
            Assert.IsNotNull(Tick());
            ForgetClip();
            At(7.001f);
            Assert.IsNull(Tick(), "No catch-up burst after skipped edges.");
            At(7.701f);
            Assert.IsNotNull(Tick(), "The next observed edge is audible.");
            ForgetClip();

            Set(view, "rewardShutterStarted", 1f);
            At(8.401f);
            Assert.IsNull(Tick(), "The closed shutter stops the needle sound.");
            Set(view, "rewardShutterStarted", -1f);
            At(8.405f);
            Assert.IsNull(Tick(), "A revealed wheel starts silently again.");
            Assert.IsTrue((bool)Call(game, "TrySelectVictoryRewardMultiplierAtPosition", .5f));
            At(9.101f);
            Assert.IsNull(Tick(), "The stopped needle never sounds.");
            yield break;
        }

        [UnityTest, Timeout(210000)]
        public IEnumerator CamionerosShowsRejectedAttemptSaveOnSelectorAndRetriesByTouch()
        {
            foreach (var (width, height) in new[] { (540, 960), (610, 1356), (600, 600) })
            {
                yield return Size(width, height);
                string key = width + "x" + height;
                Set(view, "levelSelectActive", true);
                Set(view, "levelSelectScroll", 0f);
                Rect card = (Rect)ViewStatic("LevelSelectCardBounds", Array.IndexOf(Order, 9));
                // This case exercises a rejected start, not the mandatory permit gate.
                MarketPermitFixture.Provide(game, 9);
                var stock = (int[])((int[])Get(MarketData, "stockUnits")).Clone();
                long balance = (long)Get(Market, "BalanceCents"), attempts = Attempts;
                int rejects = rejected, writes = successfulWrites;
                rejectNextAttempt = true;

                Tap(new Vector2(card.center.x, card.yMin + 42f));
                yield return WaitForShutter();
                Assert.AreEqual(rejects + 1, rejected, key);
                Assert.AreEqual(writes + 1, successfulWrites, "Level selection must save successfully first.");
                Assert.AreEqual(9, Get(game, "SelectedLevel"), key);
                Assert.AreEqual("Ready", Get(Sim, "Phase").ToString(), key);
                Assert.IsFalse((bool)Get(view, "RoundPriceBoardActive"), "A rejected start returns to the selector, without a lingering 0.");
                Assert.AreEqual(0, Get(view, "roundPriceBoardLastSound"), "The 0 is a countdown tick, never an extra start sound.");
                Assert.AreEqual(true, Get(view, "levelSelectActive"), key);
                Assert.AreEqual(false, Get(view, "towerDefenseActive"), key);
                Assert.IsNull(Get(view, "towerDefenseMode"), key);
                Assert.IsFalse((bool)Get(MarketData, "attemptActive"), key);
                Assert.IsTrue(string.IsNullOrEmpty((string)Get(Save, "activeAttemptId")), key);
                Assert.AreEqual(attempts, Attempts, key);
                Assert.AreEqual(balance, Get(Market, "BalanceCents"), key);
                CollectionAssert.AreEqual(stock, (int[])Get(MarketData, "stockUnits"), key);
                Assert.AreEqual("No se pudo guardar el inicio. Volvé a intentar.", Get(view, "levelSelectorStartError"), key);
                yield return Capture(key + "-camioneros-fallo-visible");

                Tap(new Vector2(card.center.x, card.yMin + 42f));
                yield return WaitForShutter();
                Assert.AreEqual("Playing", Get(Sim, "Phase").ToString(), key);
                Assert.AreEqual(false, Get(view, "levelSelectActive"), key);
                Assert.AreEqual(true, Get(view, "towerDefenseActive"), key);
                Assert.IsTrue(string.IsNullOrEmpty((string)Get(view, "levelSelectorStartError")), key);
                Assert.AreEqual(attempts + 1, Attempts, key);
                Assert.AreEqual(balance, Get(Market, "BalanceCents"), key);
                yield return Capture(key + "-camioneros-reintento");
                Assert.IsTrue((bool)Call(game, "ExitTowerDefenseRound", Get(view, "towerDefenseMode")), key);
                Call(view, "EndTowerDefenseRun");
            }
        }

        [UnityTest, Timeout(210000)]
        public IEnumerator NaturalSaleRisesAboveOrdersWithoutChangingItsFlight()
        {
            foreach (var (width, height, level) in new[] { (540, 960, 0), (610, 1356, 11), (600, 600, 0) })
            {
                yield return Size(width, height);
                string key = width + "x" + height + "-id" + level;
                Assert.IsTrue((bool)Call(game, "SelectLevel", level), key);
                Set(MarketData, "balanceCents", 10000000L);
                MarketPermitFixture.Provide(game);                if (!(bool)Get(game, "CanStartRound")) Assert.IsTrue((bool)Call(game, "TryBuyMissingIngredients"), key);
                Assert.IsTrue((bool)Call(game, "TryStartRound"), key);
                yield return null;
                float vertical = (float)Get(view, "layoutVerticalScale");
                float top = (float)Get(view, "projectedCounterTopY");
                float canvasHeight = (float)Get(view, "logicalCanvasHeight");
                Rect viewport = (Rect)ViewStatic("CanvasViewport", new Vector2(width, height), Screen.safeArea);
                float clearTop = (float)Call(view, "SaleFeedbackTop", viewport);
                Vector2 upperBand = (Vector2)Call(view, "PrepareSaleFeedbackUpperBand", viewport, Sim);
                var hud = (IEnumerable)Get(view, "saleFeedbackHudObstacles");
                foreach (float x in new[] { 45f, 115f, 270f, 425f, 495f })
                {
                    float upperEnd = (float)Call(view, "SaleFeedbackUpperEnd", upperBand, x, vertical);
                    if (level == 11) Assert.GreaterOrEqual(upperEnd, 0f, key + ": phone format must fit all hand-off columns.");
                    Rect edge = (Rect)ViewStatic("SaleFeedbackBounds", new Vector2(x, 360f), 0f, clearTop, vertical, upperEnd);
                    Rect label = (Rect)ViewStatic("SaleFeedbackAmountBounds", edge);
                    Assert.That(edge.center.x, Is.EqualTo(x).Within(.001f));
                    Assert.GreaterOrEqual(label.xMin, 0f, key + ": amount stays on screen.");
                    Assert.LessOrEqual(label.xMax, CanvasWidth, key + ": amount stays on screen.");
                    if (x > 450f) Assert.Less(label.xMax, edge.xMin, "At the right edge the amount switches sides, not the coin.");
                }
                var step = Sim.GetType().GetMethod("Step", I);
                object simulation = Sim;
                bool found = false;
                for (int i = 0; i < 1100 && !found; i++)
                {
                    step.Invoke(simulation, new object[] { .05f });
                    var customers = ((IEnumerable)Get(simulation, "Customers")).Cast<object>().Where(c =>
                    {
                        var position = (Vector2)Get(c, "Position");
                        string state = Get(c, "State").ToString();
                        return (int)Get(c, "PendingOrderLineCount") > 0 && state != "Entering" && state != "Leaving" &&
                            (bool)ViewStatic("ShouldDrawOrderBubble", Mathf.Clamp(
                                Mathf.RoundToInt(((float)Runtime("StreetSimulation").GetField("FrontQueueY", S).GetRawConstantValue() - position.y) /
                                    (float)Runtime("StreetSimulation").GetField("QueueRowSpacing", S).GetRawConstantValue()), 0, 2));
                    }).ToArray();
                    if (customers.Length < 5) continue;
                    var sales = ((IEnumerable)Get(simulation, "Sales")).Cast<object>().Where(s => (float)Get(s, "Age") < .4f).ToArray();
                    if (sales.Length == 0) continue;
                    var bubbles = customers.Select(c =>
                    {
                        Vector2 p = (Vector2)Call(view, "CustomerViewPosition", Get(c, "Position"));
                        Rect b = (Rect)ViewStatic("OrderBubbleBounds", p, Get(c, "PendingOrderLineCount"), 24f);
                        return (Rect)ViewStatic("OrderBubbleLayoutBounds", b, vertical);
                    }).ToArray();
                    foreach (object sale in sales)
                    {
                        Vector2 p = (Vector2)Get(sale, "Position");
                        float age = (float)Get(sale, "Age");
                        float upperEnd = (float)Call(view, "SaleFeedbackUpperEnd", upperBand, p.x, vertical);
                        bool above = upperEnd >= 0f;
                        Assert.AreEqual(width != height, above, key + ": compact square keeps the counter-side fallback.");
                        Rect At(float t) => (Rect)ViewStatic("SaleFeedbackBounds", p, t, clearTop, vertical, upperEnd);
                        Rect marker = At(age), start = At(0f), end = At(2.2f);
                        Assert.That(start.yMin - end.yMin, Is.EqualTo(43.56f * vertical).Within(.001f), key + ": same travel as before.");
                        foreach (Rect coin in new[] { start, marker, end })
                            Assert.That(coin.center.x, Is.EqualTo(p.x).Within(.001f), key + ": same X as the hand-off.");
                        Rect amount = (Rect)ViewStatic("SaleFeedbackAmountBounds", start);
                        Rect flight = Rect.MinMaxRect(Mathf.Min(start.xMin, amount.xMin), end.yMin,
                            Mathf.Max(start.xMax, amount.xMax), start.yMax);
                        if (above)
                        {
                            Assert.LessOrEqual(start.yMax, (float)ViewStatic("TopProjectedOrderBubbleY", top, vertical, 1f),
                                key + ": starts above the settled orders.");
                            if (upperEnd <= upperBand.x + .001f)
                                Assert.LessOrEqual(start.yMax, bubbles.Min(b => b.yMin), key + ": conservative space above advancing orders.");
                            foreach (Rect blocker in hud)
                                Assert.IsFalse(flight.Overlaps(blocker), key + ": coin and amount stay clear of HUD.");
                        }
                        else
                        {
                            Assert.That(end.yMin, Is.EqualTo(Mathf.Max((p.y - 86f - 72.6f) * vertical, clearTop + 6f)).Within(.001f),
                                key + ": keeps the original safe endpoint when there is no upper lane.");
                            Assert.GreaterOrEqual(end.yMin, top + 30f, key + ": compact HUD uses the counter face.");
                            Assert.IsFalse(bubbles.Any(b => b.Overlaps(marker)), key);
                        }
                        Assert.LessOrEqual(marker.yMax, canvasHeight, key);
                        Assert.GreaterOrEqual(marker.xMin, 0f, key);
                        Assert.LessOrEqual(marker.xMax, CanvasWidth, key);
                    }
                    found = true;
                }
                Assert.IsTrue(found, key + ": expected a real sale with active orders.");
                Assert.Greater((int)Get(simulation, "Delivered"), 0, key);
                Assert.Greater((int)Get(simulation, "CoinsEarned"), 0, key);
                yield return Capture(key + "-moneda-x-de-entrega");
                Assert.IsTrue((bool)Call(game, "ReturnToLevels"), key);
            }
        }
    }
}
#endif
