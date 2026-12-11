#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace HayChoriYPaty.Tests
{
    /// <summary>
    /// Reusable visual QA harness (2026-12-09). Explicit only: it never runs in the normal suites.
    /// Walks every screen, every campaign position (normal + Tower Defense) and several portrait resolutions,
    /// saves Game View captures plus a JSON report per capture (image heuristics, SpriteRenderer bounds,
    /// analytic order-bubble rects) under Logs/VisualQA/&lt;date&gt;/. It does not change gameplay code, scenes,
    /// assets or the real save: it uses the same isolated fixture as the other PlayMode view tests and checks
    /// that the persisted progress string is unchanged at teardown.
    /// Analyse the output with tools/qa/visual_qa_analyze.py and tools/qa/contact_sheet.swift.
    /// </summary>
    [Explicit("Visual QA harness: run on demand"), Category("VisualQA")]
    public sealed class VisualQaAuditTests
    {
        const BindingFlags I = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
        const BindingFlags S = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
        const string ProgressKey = "HayChoriYPaty.StreetGame.v1";
        static Type R(string name) => Type.GetType("HayChoriYPaty." + name + ", Assembly-CSharp", true);
        static readonly Type GameType = R("StreetGame"), ViewType = R("StreetView"), SimType = R("StreetSimulation");
        static readonly FieldInfo Gate = GameType.GetField("AllowEditorTestInitialization", S);
        static readonly int[] Order = (int[])SimType.GetField("CampaignOrder", S).GetValue(null);
        static readonly int[] TowerDefenseIds = { 9, 10, 13, 14 };
        static readonly string[] TutorialKeys =
        {
            "HayChoriYPaty.LevelOneTutorial.Completed.v2",
            "HayChoriYPaty.LevelTwoCocacoleroTutorial.Completed.v1",
            "HayChoriYPaty.LevelThreePatyTutorial.Completed.v1",
            "HayChoriYPaty.LevelFourSpecialistsTutorial.Completed.v1",
            "HayChoriYPaty.LevelFiveSpecialistsTutorial.Completed.v1",
            "HayChoriYPaty.LevelSixRacingTutorial.Completed.v1",
            "HayChoriYPaty.ArgentinosGuide.Completed.v1",
            "HayChoriYPaty.HuracanGuide.Completed.v1",
            "HayChoriYPaty.BocaGuide.Completed.v1",
            "HayChoriYPaty.TowerDefense.Camioneros.Tutorial.Completed.v3",
            "HayChoriYPaty.TowerDefense.LaRenga.Guide.Completed.v1",
            "HayChoriYPaty.TowerDefense.LosRedondos.Guide.Completed.v1",
            "HayChoriYPaty.TowerDefense.Lujan.Guide.Completed.v1",
        };

        /// <summary>Representative portrait sizes requested by the audit (phones 16:9 to 20:9 and two tablets).</summary>
        public static readonly (int w, int h)[] AllSizes =
        {
            (720, 1280), (1080, 1920), (1080, 2160), (1080, 2340), (1080, 2400), (1170, 2532), (1440, 3200),
            (768, 1024), (1200, 1920),
        };
        /// <summary>Sizes where the long per-state matrix runs (base phone, tallest phone ratio, tablet).</summary>
        public static readonly (int w, int h)[] CoreSizes = { (720, 1280), (1080, 2400), (768, 1024) };

        Scene scene;
        Component game, view;
        PortraitGameView portrait;
        bool gate, background;
        float time;
        string progress;
        readonly Dictionary<string, int?> tutorialPrefs = new Dictionary<string, int?>();
        string outDir;
        StringBuilder csv;
        readonly List<string> failures = new List<string>();

        object Sim => Get(game, "Sim");
        object Save => Get(game, "save");
        object Market => Get(game, "Market");
        string Phase => Get(Sim, "Phase").ToString();

        static object Get(object target, string name)
        {
            var property = target.GetType().GetProperty(name, I);
            if (property != null) return property.GetValue(target);
            var field = target.GetType().GetField(name, I);
            if (field == null) throw new MissingMemberException(target.GetType().Name, name);
            return field.GetValue(target);
        }
        static void Set(object target, string name, object value)
        {
            var field = target.GetType().GetField(name, I) ?? target.GetType().GetField("<" + name + ">k__BackingField", I);
            if (field == null) throw new MissingMemberException(target.GetType().Name, name);
            field.SetValue(target, value);
        }
        static object Call(object target, string name, params object[] args) => target.GetType().GetMethods(I)
            .First(m => m.Name == name && m.GetParameters().Length == args.Length).Invoke(target, args);
        static object Static(Type type, string name, params object[] args) => type.GetMethods(S)
            .First(m => m.Name == name && m.GetParameters().Length == args.Length).Invoke(null, args);
        static int Const(string name) => (int)ViewType.GetField(name, S).GetRawConstantValue();
        static bool Persist<T>(string snapshot, T match) => true;

        // ---------------------------------------------------------------- fixture
        [UnitySetUp]
        public IEnumerator Mount()
        {
            progress = PlayerPrefs.GetString(ProgressKey, null);
            foreach (string key in TutorialKeys) tutorialPrefs[key] = PlayerPrefs.HasKey(key) ? PlayerPrefs.GetInt(key) : (int?)null;
            SetTutorials(true);
            gate = (bool)Gate.GetValue(null); background = Application.runInBackground; time = Time.timeScale;
            Gate.SetValue(null, false);
            Application.runInBackground = true;
            Time.timeScale = 0f;
            Assert.IsNull(R("Cloud.FirebasePlayerSession").GetProperty("Instance", S).GetValue(null));
            yield return SceneManager.LoadSceneAsync("Main", LoadSceneMode.Additive);
            scene = SceneManager.GetSceneByName("Main");
            game = scene.GetRootGameObjects().SelectMany(root => root.GetComponentsInChildren(GameType, true)).Single();
            view = game.GetComponent(ViewType);
            var match = R("StreetMatchRecord");
            var callback = GetType().GetMethod(nameof(Persist), S).MakeGenericMethod(match)
                .CreateDelegate(typeof(Func<,,>).MakeGenericType(typeof(string), match, typeof(bool)));
            Assert.IsTrue((bool)Call(game, "ActivatePlayer", null, callback));
            float end = Time.realtimeSinceStartup + 85f;
            while (!(bool)Get(view, "viewResourcesReady") && Time.realtimeSinceStartup < end) yield return null;
            Assert.IsTrue((bool)Get(view, "viewResourcesReady"));
            var ids = (bool[])Get(Save, "unlockedLevelIds");
            for (int index = 0; index < ids.Length; index++) ids[index] = true;
            Set(Save, "unlockedLevel", 10);
            failures.Clear();
        }

        [UnityTearDown]
        public IEnumerator Clean()
        {
            if (scene.IsValid() && scene.isLoaded) yield return SceneManager.UnloadSceneAsync(scene);
            portrait?.End();
            Gate.SetValue(null, gate);
            Application.runInBackground = background; Time.timeScale = time;
            foreach (var pair in tutorialPrefs)
            {
                if (pair.Value.HasValue) PlayerPrefs.SetInt(pair.Key, pair.Value.Value);
                else PlayerPrefs.DeleteKey(pair.Key);
            }
            tutorialPrefs.Clear();
            FlushCsv();
            Assert.AreEqual(progress, PlayerPrefs.GetString(ProgressKey, null), "The real save must not change.");
        }

        void SetTutorials(bool completed)
        {
            foreach (string key in TutorialKeys) PlayerPrefs.SetInt(key, completed ? 1 : 0);
        }

        void Begin(string suite)
        {
            string day = DateTime.Now.ToString("yyyyMMdd", CultureInfo.InvariantCulture);
            outDir = Path.GetFullPath(Path.Combine(Application.dataPath, "../Logs/VisualQA", day, suite));
            Directory.CreateDirectory(Path.Combine(outDir, "json"));
            csv = new StringBuilder("key,screen,level,position,state,width,height,magenta,white,black,meanLuma,bandTop,bandBottom,bandLeft,bandRight,sprites,missingSprites,offscreenSprites,bubbles,bubbleOverlaps,bubblesClipped,note\n");
        }

        void FlushCsv()
        {
            if (csv == null || outDir == null) return;
            File.WriteAllText(Path.Combine(outDir, "captures.csv"), csv.ToString());
            if (failures.Count > 0) File.WriteAllText(Path.Combine(outDir, "harness-errors.txt"), string.Join("\n", failures));
        }

        IEnumerator Size(int width, int height)
        {
            portrait?.End();
            portrait = new PortraitGameView(width, height);
            portrait.Begin();
            yield return portrait.WaitUntilApplied(9f);
            Assert.AreEqual(new Vector2Int(width, height), new Vector2Int(Screen.width, Screen.height));
            yield return null; yield return null;
        }

        void ClearScreens()
        {
            if ((bool)Get(view, "UltimoChoripanActive")) Call(view, "FinishUltimoChoripan");
            foreach (string flag in new[] { "introActive", "hubActive", "levelSelectActive", "rankingActive", "badgesActive",
                         "settingsActive", "marketActive", "profileActive", "levelOneTutorialActive", "levelTwoCocacoleroTutorialActive",
                         "levelThreePatyTutorialActive", "levelFourSpecialistsTutorialActive", "levelFiveSpecialistsTutorialActive",
                         "levelSixRacingTutorialActive", "towerDefenseTutorialActive", "levelGuideActive" })
                Set(view, flag, false);
        }

        void Dispatch(int action) => Call(view, "DispatchAction", action);

        void SettleShutter()
        {
            FieldInfo started = ViewType.GetField("rewardShutterStarted", I);
            MethodInfo update = ViewType.GetMethod("UpdateRewardShutter", I);
            for (int i = 0; i < 3 && (float)started.GetValue(view) >= 0f; i++)
            {
                started.SetValue(view, Time.unscaledTime - 5f);
                update.Invoke(view, null);
            }
        }

        // ---------------------------------------------------------------- capture + metrics
        [Serializable] public sealed class SpriteInfo
        {
            public string name, path, sprite, layer, camera;
            public int order;
            public float x, y, w, h, offscreen, alpha;
            public bool flipX, flipY, rt;
            public float sx, sy;
        }
        [Serializable] public sealed class BubbleInfo { public float x, y, w, h; public int lines; public string state; }
        [Serializable] public sealed class CaptureReport
        {
            public string key, screen, state, res, note;
            public int level = -1, position = -1, width, height;
            public float magenta, white, black, meanLuma;
            public int bandTop, bandBottom, bandLeft, bandRight;
            public int spriteCount, missingSprites, offscreenSprites;
            public float logicalW, logicalH, verticalScale;
            public int bubbleOverlaps, bubblesClipped;
            public List<SpriteInfo> sprites = new List<SpriteInfo>();
            public List<BubbleInfo> bubbles = new List<BubbleInfo>();
        }

        IEnumerator Capture(string screen, string state, int level = -1, string note = "")
        {
            yield return null; yield return null;
            yield return new WaitForEndOfFrame();
            var shot = ScreenCapture.CaptureScreenshotAsTexture();
            var report = new CaptureReport
            {
                screen = screen, state = state, level = level, note = note,
                position = level >= 0 ? Array.IndexOf(Order, level) + 1 : -1,
                width = Screen.width, height = Screen.height, res = Screen.width + "x" + Screen.height,
            };
            report.key = report.res + "-" + screen + (level >= 0 ? "-p" + report.position.ToString("00") + "-id" + level : "") + "-" + state;
            try
            {
                Analyse(shot, report);
                File.WriteAllBytes(Path.Combine(outDir, report.key + ".jpg"), shot.EncodeToJPG(90));
            }
            finally { UnityEngine.Object.Destroy(shot); }
            try { DumpSprites(report); } catch (Exception e) { report.note += " sprites:" + e.GetBaseException().Message; }
            try { if (level >= 0 && !TowerDefenseIds.Contains(level) && Phase == "Playing") DumpBubbles(report); }
            catch (Exception e) { report.note += " bubbles:" + e.GetBaseException().Message; }
            File.WriteAllText(Path.Combine(outDir, "json", report.key + ".json"), JsonUtility.ToJson(report, true));
            csv.Append(string.Join(",", report.key, screen, level, report.position, state, report.width, report.height,
                F(report.magenta), F(report.white), F(report.black), F(report.meanLuma), report.bandTop, report.bandBottom,
                report.bandLeft, report.bandRight, report.spriteCount, report.missingSprites, report.offscreenSprites,
                report.bubbles.Count, report.bubbleOverlaps, report.bubblesClipped, "\"" + report.note.Replace("\"", "'") + "\"")).Append('\n');
            Debug.Log("VisualQA capture: " + report.key);
        }

        static string F(float v) => v.ToString("0.#####", CultureInfo.InvariantCulture);

        /// <summary>Image heuristics: missing-material magenta, flat white/black share and uniform bands touching each edge.</summary>
        static void Analyse(Texture2D shot, CaptureReport report)
        {
            Color32[] px = shot.GetPixels32();
            int w = shot.width, h = shot.height;
            long magenta = 0, white = 0, black = 0, samples = 0; double luma = 0;
            for (int y = 0; y < h; y += 2)
                for (int x = 0; x < w; x += 2)
                {
                    Color32 c = px[y * w + x];
                    samples++;
                    if (c.r > 240 && c.g < 20 && c.b > 240) magenta++;
                    if (c.r > 250 && c.g > 250 && c.b > 250) white++;
                    if (c.r < 5 && c.g < 5 && c.b < 5) black++;
                    luma += .2126 * c.r + .7152 * c.g + .0722 * c.b;
                }
            report.magenta = magenta / (float)samples;
            report.white = white / (float)samples;
            report.black = black / (float)samples;
            report.meanLuma = (float)(luma / samples);
            // Texture rows start at the bottom of the screen.
            report.bandTop = UniformRows(px, w, h, h - 1, -1);
            report.bandBottom = UniformRows(px, w, h, 0, 1);
            report.bandLeft = UniformColumns(px, w, h, 0, 1);
            report.bandRight = UniformColumns(px, w, h, w - 1, -1);
        }

        static bool Close(Color32 a, Color32 b) => Mathf.Abs(a.r - b.r) + Mathf.Abs(a.g - b.g) + Mathf.Abs(a.b - b.b) <= 18;

        static int UniformRows(Color32[] px, int w, int h, int start, int step)
        {
            Color32 reference = px[start * w];
            int count = 0;
            for (int y = start; y >= 0 && y < h; y += step, count++)
                for (int x = 0; x < w; x += 3)
                    if (!Close(px[y * w + x], reference)) return count;
            return count;
        }

        static int UniformColumns(Color32[] px, int w, int h, int start, int step)
        {
            Color32 reference = px[start];
            int count = 0;
            for (int x = start; x >= 0 && x < w; x += step, count++)
                for (int y = 0; y < h; y += 3)
                    if (!Close(px[y * w + x], reference)) return count;
            return count;
        }

        static void DumpSprites(CaptureReport report)
        {
            var cameras = Camera.allCameras.Where(c => c.isActiveAndEnabled).ToArray();
            var screen = new Rect(0, 0, Screen.width, Screen.height);
            foreach (var r in UnityEngine.Object.FindObjectsByType<SpriteRenderer>(FindObjectsInactive.Exclude, FindObjectsSortMode.None))
            {
                if (!r.enabled || !r.gameObject.activeInHierarchy) continue;
                var info = new SpriteInfo
                {
                    name = r.name, path = PathOf(r.transform), sprite = r.sprite != null ? r.sprite.name : null,
                    layer = r.sortingLayerName, order = r.sortingOrder, alpha = r.color.a, flipX = r.flipX, flipY = r.flipY,
                    sx = r.transform.lossyScale.x, sy = r.transform.lossyScale.y,
                };
                Camera cam = cameras.FirstOrDefault(c => (c.cullingMask & (1 << r.gameObject.layer)) != 0 && c.targetTexture == null);
                Camera any = cam ?? cameras.FirstOrDefault(c => (c.cullingMask & (1 << r.gameObject.layer)) != 0);
                info.camera = any != null ? any.name : null;
                info.rt = cam == null && any != null;
                if (r.sprite == null) { report.missingSprites++; report.sprites.Add(info); continue; }
                if (any == null || r.color.a <= .01f) continue;
                Bounds b = r.bounds;
                Vector3 a = any.WorldToScreenPoint(b.min), c2 = any.WorldToScreenPoint(b.max);
                Rect rect = Rect.MinMaxRect(Mathf.Min(a.x, c2.x), Mathf.Min(a.y, c2.y), Mathf.Max(a.x, c2.x), Mathf.Max(a.y, c2.y));
                // Screen y grows upwards in Unity; store top-left based rects to match the captures.
                info.x = rect.x; info.y = Screen.height - rect.yMax; info.w = rect.width; info.h = rect.height;
                if (!info.rt && rect.width > 0 && rect.height > 0)
                {
                    float ix = Mathf.Max(0, Mathf.Min(rect.xMax, screen.xMax) - Mathf.Max(rect.xMin, screen.xMin));
                    float iy = Mathf.Max(0, Mathf.Min(rect.yMax, screen.yMax) - Mathf.Max(rect.yMin, screen.yMin));
                    info.offscreen = 1f - ix * iy / (rect.width * rect.height);
                    if (info.offscreen > .02f && info.offscreen < .999f) report.offscreenSprites++;
                }
                report.sprites.Add(info);
            }
            report.spriteCount = report.sprites.Count;
        }

        static string PathOf(Transform t)
        {
            var parts = new List<string>();
            for (int i = 0; t != null && i < 4; i++, t = t.parent) parts.Insert(0, t.name);
            return string.Join("/", parts);
        }

        /// <summary>Order bubbles as StreetView lays them out (logical canvas units, same formulas as DrawCustomer).</summary>
        void DumpBubbles(CaptureReport report)
        {
            float vertical = (float)Get(view, "layoutVerticalScale");
            report.verticalScale = vertical;
            report.logicalH = (float)Get(view, "logicalCanvasHeight");
            report.logicalW = (float)R("StreetSceneLayout").GetField("Width", S).GetValue(null);
            float front = (float)SimType.GetField("FrontQueueY", S).GetValue(null);
            float spacing = (float)SimType.GetField("QueueRowSpacing", S).GetValue(null);
            var rects = new List<Rect>();
            foreach (object customer in (IEnumerable)Get(Sim, "Customers"))
            {
                string state = Get(customer, "State").ToString();
                if (state == "Entering" || state == "Leaving") continue;
                Vector2 position = (Vector2)Get(customer, "Position");
                int row = Mathf.Max(0, Mathf.RoundToInt((front - position.y) / spacing));
                int lines = (int)Get(customer, "PendingOrderLineCount");
                if (row >= 2 || lines <= 0) continue;
                Rect raw = (Rect)Static(ViewType, "OrderBubbleBounds", Call(view, "CustomerViewPosition", position), lines, 28f);
                Rect drawn = (Rect)Static(ViewType, "OrderBubbleLayoutBounds", raw, vertical);
                rects.Add(drawn);
                report.bubbles.Add(new BubbleInfo { x = drawn.x, y = drawn.y, w = drawn.width, h = drawn.height, lines = lines, state = state });
                if (drawn.xMin < 0 || drawn.xMax > report.logicalW || drawn.yMin < 0) report.bubblesClipped++;
            }
            for (int a = 0; a < rects.Count; a++)
                for (int b = a + 1; b < rects.Count; b++)
                {
                    Rect x = rects[a], y = rects[b];
                    float ix = Mathf.Max(0, Mathf.Min(x.xMax, y.xMax) - Mathf.Max(x.xMin, y.xMin));
                    float iy = Mathf.Max(0, Mathf.Min(x.yMax, y.yMax) - Mathf.Max(x.yMin, y.yMin));
                    if (ix * iy > .15f * Mathf.Min(x.width * x.height, y.width * y.height)) report.bubbleOverlaps++;
                }
        }

        // ---------------------------------------------------------------- level helpers
        void Fund()
        {
            Set(Get(Market, "Data"), "balanceCents", 1000000000L);
            MarketPermitFixture.Provide(game);
        }

        bool StartNormal(int level)
        {
            ClearScreens();
            if (!(bool)Call(game, "SelectLevel", level)) return false;
            Fund();
            if (!(bool)Get(game, "CanStartRound")) Call(game, "TryBuyMissingIngredients");
            MarketPermitFixture.Provide(game);
            return (bool)Call(game, "TryStartRound");
        }

        int HireEverything()
        {
            object sim = Sim;
            Set(sim, "Coins", 10000000);
            Type role = R("StreetWorkerRole");
            int hired = 0;
            for (int pass = 0; pass < 40; pass++)
            {
                bool any = false;
                for (int r = 0; r < 5; r++)
                    if ((bool)Call(game, "TryHire", Enum.ToObject(role, r))) { hired++; any = true; }
                for (int u = 0; u < 3; u++) if ((bool)Call(game, "TryUpgradeSpeed")) any = true;
                if (!any) break;
            }
            return hired;
        }

        void Step(int ticks)
        {
            object sim = Sim;
            for (int t = 0; t < ticks && Get(sim, "Phase").ToString() == "Playing"; t++) Call(sim, "Step", .25f);
        }

        object EnterTowerDefense(int level)
        {
            ClearScreens();
            Set(view, "levelSelectActive", true);
            MarketPermitFixture.Provide(game, level);
            Call(view, "EnterSelectedLevel", Const("LevelSelectFirstAction") + Array.IndexOf(Order, level), level);
            Call(view, "AdvanceRoundPriceBoard", 3f);
            Call(view, "AdvanceRoundPriceBoard", .12f);
            if (!(bool)Get(view, "towerDefenseActive")) return null;
            return Get(view, "towerDefenseMode");
        }

        int HireTowerDefenseEverything(object mode)
        {
            Set(mode, "coins", 1000000);
            Type role = R("StreetWorkerRole");
            int hired = 0;
            for (int pass = 0; pass < 30; pass++)
            {
                bool any = false;
                for (int r = 0; r < 5; r++)
                    if ((bool)Call(game, "TryHireTowerDefenseAtPost", mode, Enum.ToObject(role, r))) { hired++; any = true; }
                if ((bool)Call(game, "TryUpgradeTowerDefenseSpeed", mode)) any = true;
                if (!any) break;
            }
            return hired;
        }

        void StepTowerDefense(object mode, int ticks)
        {
            for (int t = 0; t < ticks && Get(mode, "Phase").ToString() == "Playing"; t++) Call(mode, "Step", .25f);
        }

        void LeaveTowerDefense(object mode)
        {
            try { Call(game, "ExitTowerDefenseRound", mode); } catch (Exception e) { failures.Add("exit TD: " + e.GetBaseException().Message); }
            try { Call(view, "EndTowerDefenseRun"); } catch (Exception e) { failures.Add("end TD: " + e.GetBaseException().Message); }
        }

        void Leave()
        {
            try { Call(game, "ReturnToLevels"); } catch (Exception e) { failures.Add("return: " + e.GetBaseException().Message); }
            ClearScreens();
        }

        // ---------------------------------------------------------------- suites
        static readonly string[] TraditionalGuideFlags =
        {
            "levelOneTutorialActive", "levelTwoCocacoleroTutorialActive", "levelThreePatyTutorialActive",
            "levelFourSpecialistsTutorialActive", "levelFiveSpecialistsTutorialActive", "levelSixRacingTutorialActive", "levelGuideActive",
        };

        /// <summary>Every step of every barrio guide (Parrillero + bubble + arrow + spotlight), on the core sizes and a square one.</summary>
        [UnityTest, Timeout(900000)]
        public IEnumerator G_BarrioGuidesOnCoreSizes()
        {
            Begin("G-guides");
            var stepsFor = ViewType.GetMethod("GuideStepsForLevel", S);
            int primary = Const("LevelOneTutorialPrimaryAction");
            foreach (var (w, h) in CoreSizes.Concat(new[] { (600, 600) }))
            {
                yield return Size(w, h);
                SetTutorials(false);
                foreach (int level in Order)
                {
                    int steps = ((Array)stepsFor.Invoke(null, new object[] { level })).Length;
                    if (steps == 0) continue;
                    bool towerDefense = TowerDefenseIds.Contains(level);
                    object mode = null;
                    if (towerDefense)
                    {
                        mode = EnterTowerDefense(level);
                        if (mode == null) { failures.Add("TD did not start " + level); continue; }
                    }
                    else
                    {
                        // All Boys starts straight from the selector, so its stock is prepared beforehand.
                        ClearScreens();
                        Assert.IsTrue((bool)Call(game, "SelectLevel", level));
                        Fund();
                        if (!(bool)Get(game, "CanStartRound")) Call(game, "TryBuyMissingIngredients");
                        MarketPermitFixture.Provide(game);
                        Set(view, "levelSelectActive", true);
                        yield return null; yield return null;   // the selector draws once before it accepts a card
                        Dispatch(Const("LevelSelectFirstAction") + Array.IndexOf(Order, level));
                        SettleShutter();
                        if ((bool)Get(view, "marketActive"))
                        {
                            Fund();
                            if (!(bool)Get(game, "CanStartRound")) Call(game, "TryBuyMissingIngredients");
                            MarketPermitFixture.Provide(game);
                            Dispatch(Const("MarketPlayAction"));
                            SettleShutter();
                        }
                        Call(view, "AdvanceRoundPriceBoard", 3f);
                        Call(view, "AdvanceRoundPriceBoard", .12f);
                    }
                    yield return new WaitForSecondsRealtime(.8f);
                    for (int step = 0; step < steps; step++)
                    {
                        bool shown = towerDefense ? (bool)Get(view, "towerDefenseTutorialActive")
                            : TraditionalGuideFlags.Any(f => (bool)Get(view, f));
                        if (!shown)
                        {
                            failures.Add("guide not shown: level " + level + " step " + step + " at " + w + "x" + h + " state:" +
                                string.Join(",", new[] { "levelSelectActive", "marketActive", "hubActive", "introActive", "towerDefenseActive" }
                                    .Select(n => n + "=" + Get(view, n))) + " phase=" + Phase + " canStart=" + Get(game, "CanStartRound") +
                                " msg=" + Get(view, "marketMessage") + " selected=" + Get(game, "SelectedLevel"));
                            break;
                        }
                        yield return Capture("guide", "step" + step, level);
                        if (step < steps - 1) Dispatch(primary);
                    }
                    if (towerDefense) { Set(view, "towerDefenseTutorialActive", false); LeaveTowerDefense(mode); ClearScreens(); }
                    else Leave();
                    SetTutorials(false);
                }
                SetTutorials(true);
            }
            Assert.IsEmpty(failures, string.Join("\n", failures));
        }

        /// <summary>Static screens (portada, barrio, ajustes, selector, mercado, ranking, vitrina, perfil) at every size.</summary>
        [UnityTest, Timeout(900000)]
        public IEnumerator A_ScreensAtEverySize()
        {
            Begin("A-screens");
            foreach (var (w, h) in AllSizes)
            {
                yield return Size(w, h);
                ClearScreens(); Set(view, "introActive", true);
                yield return new WaitForSecondsRealtime(.6f);
                yield return Capture("intro", "idle");
                ClearScreens(); Set(view, "hubActive", true);
                yield return new WaitForSecondsRealtime(.6f);
                yield return Capture("hub", "idle");
                Dispatch(Const("HubSettingsAction"));
                yield return new WaitForSecondsRealtime(.4f);
                yield return Capture("hub-settings", "open");
                Dispatch(Const("HubSettingsBackAction"));
                ClearScreens(); Set(view, "hubActive", true);
                Dispatch(Const("HubProfileAction"));
                yield return new WaitForSecondsRealtime(.4f);
                yield return Capture("profile", "open", -1, "profileActive=" + Get(view, "profileActive"));
                ClearScreens(); Set(view, "hubActive", true);
                Dispatch(Const("HubBadgesAction"));
                yield return new WaitForSecondsRealtime(.6f);
                yield return Capture("badges", "top", -1, "badgesActive=" + Get(view, "badgesActive"));
                Set(view, "badgesScroll", 100000f);
                yield return new WaitForSecondsRealtime(.3f);
                yield return Capture("badges", "bottom");
                ClearScreens(); Set(view, "hubActive", true);
                Dispatch(Const("HubRankingAction"));
                yield return new WaitForSecondsRealtime(1.2f);
                yield return Capture("ranking", "offline", -1, "rankingActive=" + Get(view, "rankingActive"));
                ClearScreens(); Set(view, "hubActive", true);
                Dispatch(Const("HubMarketAction"));
                yield return new WaitForSecondsRealtime(.5f);
                yield return Capture("market-hub", "tab0", -1, "marketActive=" + Get(view, "marketActive"));
                ClearScreens(); Set(view, "levelSelectActive", true); Set(view, "levelSelectScroll", 0f);
                yield return new WaitForSecondsRealtime(.6f);
                yield return Capture("selector", "top");
                Set(view, "levelSelectScroll", 100000f);
                yield return new WaitForSecondsRealtime(.4f);
                yield return Capture("selector", "bottom", -1, "scroll=" + Get(view, "levelSelectScroll"));
                // Locked state of the selector: lock everything after position 4 for this capture only.
                var ids = (bool[])Get(Save, "unlockedLevelIds");
                var copy = (bool[])ids.Clone();
                for (int p = 4; p < Order.Length; p++) ids[Order[p]] = false;
                Set(view, "levelSelectScroll", 0f);
                yield return new WaitForSecondsRealtime(.4f);
                yield return Capture("selector", "partly-locked");
                Array.Copy(copy, ids, ids.Length);
                // Market of a normal level (three tabs) reached from the selector, as the player does.
                ClearScreens(); Set(view, "levelSelectActive", true);
                Fund();
                Dispatch(Const("LevelSelectFirstAction") + Array.IndexOf(Order, 6)); // San Lorenzo: full menu
                SettleShutter();
                yield return new WaitForSecondsRealtime(.4f);
                yield return Capture("market-level", "ingredients", 6, "marketActive=" + Get(view, "marketActive"));
                Dispatch(Const("MarketExtrasTabAction"));
                yield return Capture("market-level", "extras", 6);
                Dispatch(Const("MarketPermitsTabAction"));
                yield return Capture("market-level", "permits", 6);
                ClearScreens();
                Debug.Log("VisualQA A done " + w + "x" + h);
            }
        }

        /// <summary>Every campaign position: crowd (few workers, long queue) and full staff (all hires and upgrades).</summary>
        [UnityTest, Timeout(1800000)]
        public IEnumerator B_EveryLevelCrowdAndFullStaff()
        {
            Begin("B-levels");
            foreach (var (w, h) in AllSizes)
            {
                yield return Size(w, h);
                bool core = CoreSizes.Contains((w, h));
                foreach (int level in Order)
                {
                    if (TowerDefenseIds.Contains(level))
                    {
                        object mode = null;
                        try { mode = EnterTowerDefense(level); }
                        catch (Exception e) { failures.Add(w + "x" + h + " TD " + level + ": " + e.GetBaseException().Message); }
                        if (mode == null) { failures.Add(w + "x" + h + " TD " + level + " did not start: " + Get(view, "towerDefenseError")); continue; }
                        StepTowerDefense(mode, 24);
                        if (core) yield return Capture("level", "start", level, "workers=" + ((IList)Get(mode, "Workers")).Count);
                        int hired = HireTowerDefenseEverything(mode);
                        StepTowerDefense(mode, core ? 360 : 200);
                        yield return Capture("level", "fullstaff", level, "hired=" + hired + " fans=" + ((IList)Get(mode, "Fans")).Count
                            + " workers=" + ((IList)Get(mode, "Workers")).Count + " delivered=" + Get(mode, "TotalDelivered") + " phase=" + Get(mode, "Phase"));
                        LeaveTowerDefense(mode);
                        ClearScreens();
                        continue;
                    }
                    bool started = false;
                    try { started = StartNormal(level); }
                    catch (Exception e) { failures.Add(w + "x" + h + " level " + level + ": " + e.GetBaseException().Message); }
                    if (!started) { failures.Add(w + "x" + h + " level " + level + " did not start"); Leave(); continue; }
                    Step(120);
                    yield return Capture("level", "crowd", level, "customers=" + ((ICollection)Get(Sim, "Customers")).Count + " phase=" + Phase);
                    if (Phase == "Playing")
                    {
                        int hired = HireEverything();
                        Step(60);
                        yield return Capture("level", "fullstaff", level, "hired=" + hired + " customers=" + ((ICollection)Get(Sim, "Customers")).Count + " phase=" + Phase);
                    }
                    Leave();
                }
                Debug.Log("VisualQA B done " + w + "x" + h);
            }
        }

        /// <summary>Round states on the core sizes: price board, tutorials, last seconds, victory/Chulengo, defeat, TD pause and TD closing.</summary>
        [UnityTest, Timeout(1200000)]
        public IEnumerator C_RoundStatesOnCoreSizes()
        {
            Begin("C-states");
            foreach (var (w, h) in CoreSizes)
            {
                yield return Size(w, h);

                // Price board before a normal round (Vélez, position 4): the same path JUGAR PARTIDO uses.
                ClearScreens();
                Assert.IsTrue((bool)Call(game, "SelectLevel", 2));
                Fund();
                if (!(bool)Get(game, "CanStartRound")) Call(game, "TryBuyMissingIngredients");
                MarketPermitFixture.Provide(game);
                Call(view, "StartTraditionalWithPriceBoard", new object[] { null });
                yield return new WaitForSecondsRealtime(.5f);
                yield return Capture("price-board", "open", 2, "remaining=" + Get(view, "roundPriceBoardRemaining"));
                Call(view, "AdvanceRoundPriceBoard", 3f); Call(view, "AdvanceRoundPriceBoard", .12f);
                yield return Capture("level", "first-frame", 2, "phase=" + Phase);
                Leave();

                // Tutorials of positions 1-6 (first-time guides), restored afterwards.
                SetTutorials(false);
                foreach (int level in new[] { 0, 1, 2, 3, 4, 5 })
                {
                    ClearScreens(); Set(view, "levelSelectActive", true); Fund();
                    Dispatch(Const("LevelSelectFirstAction") + Array.IndexOf(Order, level));
                    SettleShutter();
                    if ((bool)Get(view, "marketActive"))
                    {
                        Fund();
                        if (!(bool)Get(game, "CanStartRound")) Call(game, "TryBuyMissingIngredients");
                        MarketPermitFixture.Provide(game);
                        Dispatch(Const("MarketPlayAction"));
                        SettleShutter();
                    }
                    Call(view, "AdvanceRoundPriceBoard", 3f);
                    Call(view, "AdvanceRoundPriceBoard", .12f);
                    yield return new WaitForSecondsRealtime(1.2f);
                    SettleShutter();
                    string active = string.Join("|", new[] { "levelOneTutorialActive", "levelTwoCocacoleroTutorialActive", "levelThreePatyTutorialActive",
                        "levelFourSpecialistsTutorialActive", "levelFiveSpecialistsTutorialActive", "levelSixRacingTutorialActive" }
                        .Where(f => (bool)Get(view, f)));
                    yield return Capture("tutorial", "step0", level, "active=" + active);
                    Leave();
                }
                SetTutorials(true);

                // Normal round states on Chicago (position 2) and Racing (position 10).
                foreach (int level in new[] { 1, 5 })
                {
                    Assert.IsTrue(StartNormal(level), "start " + level);
                    HireEverything(); Step(80);
                    float duration = (float)Get(Sim, "TimeRemaining") + (float)Get(Sim, "Elapsed");
                    Set(Sim, "Elapsed", duration - 4f);
                    SettleShutter();
                    yield return new WaitForSecondsRealtime(.4f);
                    yield return Capture("level", "last-seconds", level, "remaining=" + Get(Sim, "TimeRemaining"));
                    Set(Sim, "Phase", Enum.Parse(Get(Sim, "Phase").GetType(), "Won"));
                    yield return new WaitForSecondsRealtime(.6f);
                    yield return Capture("victory", "transition", level, "transition=" + Get(view, "VictoryTransitionActive"));
                    float until = Time.realtimeSinceStartup + 6f;
                    while ((bool)Get(view, "VictoryTransitionActive") && Time.realtimeSinceStartup < until) yield return null;
                    yield return new WaitForSecondsRealtime(.4f);
                    yield return Capture("victory", "chulengo", level, "pending=" + Get(game, "HasPendingChulengo"));
                    try { Call(game, "TryCollectVictoryReward"); } catch (Exception e) { failures.Add("collect: " + e.GetBaseException().Message); }
                    yield return new WaitForSecondsRealtime(1.2f);
                    yield return Capture("victory", "after-collect", level);
                    Leave();

                    Assert.IsTrue(StartNormal(level), "restart " + level);
                    Step(40);
                    Set(Sim, "Phase", Enum.Parse(Get(Sim, "Phase").GetType(), "Lost"));
                    yield return null;
                    yield return new WaitForSecondsRealtime(1.7f);
                    yield return Capture("defeat", "riot", level, "riot=" + Get(view, "riotScreenActive"));
                    Leave();
                }

                // Out of stock in Chicago: start, then empty the stock of the first product.
                Assert.IsTrue(StartNormal(1));
                HireEverything();
                Step(20);
                object data = Get(Market, "Data");
                foreach (string field in new[] { "attemptStock", "stockUnits" })
                    if (Get(data, field) is int[] units) for (int u = 0; u < units.Length; u++) units[u] = 0;
                Step(60);
                yield return Capture("level", "out-of-stock", 1, "phase=" + Phase + " customers=" + ((ICollection)Get(Sim, "Customers")).Count);
                Leave();

                // Tower Defense: pause and loss closing screen, per venue.
                foreach (int level in TowerDefenseIds)
                {
                    object mode = EnterTowerDefense(level);
                    if (mode == null) { failures.Add("TD " + level + " not started at " + w + "x" + h); continue; }
                    HireTowerDefenseEverything(mode); StepTowerDefense(mode, 80);
                    try { Call(view, "HandleTowerDefenseAction", Const("TowerDefensePauseAction")); }
                    catch (Exception e) { failures.Add("pause " + level + ": " + e.GetBaseException().Message); }
                    yield return new WaitForSecondsRealtime(.3f);
                    yield return Capture("td-pause", "paused", level, "phase=" + SafeGet(mode, "Phase"));
                    try { Call(view, "HandleTowerDefenseAction", Const("TowerDefensePauseAction")); } catch (Exception) { }
                    bool lost = false;
                    try
                    {
                        if ((bool)Call(mode, "TrySpawnFan", new[] { 0 }, new[] { 1 }))
                        {
                            var fans = (IList)Get(mode, "Fans");
                            object fan = fans[fans.Count - 1], follower = Get(fan, "RouteFollower");
                            Call(follower, "Advance", (float)Get(follower, "TotalDistance") / Mathf.Max(.01f, (float)Get(follower, "Speed")) + 1f);
                            Call(mode, "Step", .01f);
                            lost = (bool)Get(mode, "HasLost");
                            Set(mode, "elapsed", 400f);
                            Call(view, "UpdateTowerDefenseFrame");
                        }
                    }
                    catch (Exception e) { failures.Add("td loss " + level + ": " + e.GetBaseException().Message); }
                    yield return new WaitForSecondsRealtime(2.2f);
                    yield return Capture("td-closing", "ready", level, "lost=" + lost + " closing=" + SafeGet(view, "TowerDefenseClosingScreenActive"));
                    if ((bool)SafeGet(view, "TowerDefenseClosingScreenActive", false))
                    {
                        try { Call(view, "HandleTowerDefenseClosingAction", Const("TowerDefenseClosingLevelsAction")); } catch (Exception) { }
                        try { Call(view, "HandleTowerDefenseClosingAction", 7857); } catch (Exception) { }
                    }
                    if ((bool)SafeGet(view, "towerDefenseActive", false)) LeaveTowerDefense(mode);
                    ClearScreens();
                }

                // Final cinematic of the campaign.
                ClearScreens(); Set(view, "hubActive", true);
                try { Call(view, "StartUltimoChoripanForTesting"); } catch (Exception e) { failures.Add("finale: " + e.GetBaseException().Message); }
                foreach (float seconds in new[] { .8f, 3f, 6f })
                {
                    yield return new WaitForSecondsRealtime(seconds);
                    yield return Capture("ultimo-choripan", "t" + seconds.ToString("0.0", CultureInfo.InvariantCulture), -1,
                        "active=" + SafeGet(view, "UltimoChoripanActive"));
                }
                ClearScreens();
                Debug.Log("VisualQA C done " + w + "x" + h);
            }
        }

        /// <summary>
        /// Realistic density ladder (3/6/10/15 workers per role) on representative normal venues, the opening
        /// cover at every size, and each Tower Defense route sampled over time (fans along the whole path).
        /// </summary>
        [UnityTest, Timeout(1500000)]
        public IEnumerator D_DensityLadderRoutesAndCover()
        {
            Begin("D-density");
            foreach (var (w, h) in AllSizes)
            {
                yield return Size(w, h);
                ClearScreens(); Set(view, "introActive", true); Set(view, "introArrivalVoiceStarted", false);
                yield return new WaitForSecondsRealtime(.3f);
                yield return Capture("intro", "cover", -1, "introActive=" + Get(view, "introActive"));
                ClearScreens();
            }
            Type role = R("StreetWorkerRole");
            foreach (var (w, h) in new[] { (720, 1280), (1080, 2400) })
            {
                yield return Size(w, h);
                foreach (int level in new[] { 0, 1, 12, 3, 5, 7, 8 })
                {
                    if (!StartNormal(level)) { failures.Add("D start " + level); Leave(); continue; }
                    foreach (int target in new[] { 3, 6, 10, 15 })
                    {
                        Set(Sim, "Coins", 10000000);
                        for (int r = 0; r < 5; r++)
                        {
                            object rr = Enum.ToObject(role, r);
                            for (int guard = 0; guard < 20 && (int)Call(Sim, "WorkerCount", rr) < target; guard++)
                                if (!(bool)Call(game, "TryHire", rr)) break;
                        }
                        Step(40);
                        if (Phase != "Playing") break;
                        var counts = string.Join("/", Enumerable.Range(0, 5).Select(r => Call(Sim, "WorkerCount", Enum.ToObject(role, r)).ToString()));
                        yield return Capture("density", "staff" + target.ToString("00"), level, "roles=" + counts + " customers=" + ((ICollection)Get(Sim, "Customers")).Count);
                    }
                    Leave();
                }
                foreach (int level in TowerDefenseIds)
                {
                    object mode = EnterTowerDefense(level);
                    if (mode == null) { failures.Add("D TD " + level); continue; }
                    // Modest crew (one of each role) so fans travel along the route instead of being served at once.
                    Set(mode, "coins", 1000000);
                    for (int r = 0; r < 5; r++) Call(game, "TryHireTowerDefenseAtPost", mode, Enum.ToObject(role, r));
                    int elapsedTicks = 0;
                    foreach (int ticks in new[] { 40, 120, 240, 400 })
                    {
                        StepTowerDefense(mode, ticks - elapsedTicks); elapsedTicks = ticks;
                        yield return Capture("route", "t" + (ticks / 4).ToString("000") + "s", level, "fans=" + ((IList)Get(mode, "Fans")).Count
                            + " workers=" + ((IList)Get(mode, "Workers")).Count + " phase=" + Get(mode, "Phase"));
                        if (Get(mode, "Phase").ToString() != "Playing") break;
                    }
                    if ((bool)SafeGet(view, "towerDefenseActive", false)) LeaveTowerDefense(mode);
                    ClearScreens();
                }
            }
        }

        /// <summary>The three C-shaped routes (Camioneros, Los Redondos mirrored, La Renga) at every size, for the right-lane check (VQA-03).</summary>
        [UnityTest, Timeout(1800000)]
        public IEnumerator E_CShapedRoutesAtEverySize()
        {
            Begin("E-croute");
            Type role = R("StreetWorkerRole");
            foreach (var (w, h) in AllSizes)
            {
                yield return Size(w, h);
                foreach (int level in new[] { 9, 13, 10 })
                {
                    object mode = EnterTowerDefense(level);
                    if (mode == null) { failures.Add("E TD " + level); continue; }
                    Set(mode, "coins", 1000000);
                    for (int r = 0; r < 5; r++) Call(game, "TryHireTowerDefenseAtPost", mode, Enum.ToObject(role, r));
                    int elapsedTicks = 0;
                    foreach (int ticks in new[] { 240, 400 })
                    {
                        StepTowerDefense(mode, ticks - elapsedTicks); elapsedTicks = ticks;
                        yield return Capture("route", "t" + (ticks / 4).ToString("000") + "s", level, "fans=" + ((IList)Get(mode, "Fans")).Count
                            + " phase=" + Get(mode, "Phase"));
                        if (Get(mode, "Phase").ToString() != "Playing") break;
                    }
                    if ((bool)SafeGet(view, "towerDefenseActive", false)) LeaveTowerDefense(mode);
                    ClearScreens();
                }
            }
        }

        static object SafeGet(object target, string name, object fallback = null)
        {
            try { return Get(target, name); } catch (Exception) { return fallback ?? "n/a"; }
        }
    }
}
#endif
