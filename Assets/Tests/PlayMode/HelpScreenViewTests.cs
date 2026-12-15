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
    public sealed class HelpScreenViewTests
    {
        const BindingFlags I = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance;
        const BindingFlags S = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static;
        const string ProgressKey = "HayChoriYPaty.StreetGame.v1";
        static Type Runtime(string name) => Type.GetType("HayChoriYPaty." + name + ", Assembly-CSharp", true);
        static readonly Type GameType = Runtime("StreetGame");
        static readonly Type ViewType = Runtime("StreetView");
        static readonly FieldInfo Gate = GameType.GetField("AllowEditorTestInitialization", S);
        static readonly int[] Order = (int[])Runtime("StreetSimulation").GetField("CampaignOrder", S).GetValue(null);

        Scene scene;
        Component game, view;
        PortraitGameView portrait;
        bool gate, background;
        float time;
        string progress;
        object Market => Get(game, "Market");
        static int Action(string name) => (int)ViewType.GetField(name, S).GetRawConstantValue();
        static object Get(object target, string name)
        {
            var property = target.GetType().GetProperty(name, I);
            return property != null ? property.GetValue(target) : target.GetType().GetField(name, I).GetValue(target);
        }
        static object Call(object target, string name, params object[] args) =>
            target.GetType().GetMethods(I).Single(method => method.Name == name && method.GetParameters().Length == args.Length).Invoke(target, args);
        static void Set(object target, string name, object value) => target.GetType().GetField(name, I).SetValue(target, value);
        int writes, rejectAt, rejected;
        string tutorialKey;
        bool hadTutorialKey;
        int previousTutorial;

        bool Persist<T>(string snapshot, T match)
        {
            if (++writes != rejectAt) return true;
            rejected++;
            return false;
        }

        [UnitySetUp]
        public IEnumerator Mount()
        {
            progress = PlayerPrefs.GetString(ProgressKey, null);
            gate = (bool)Gate.GetValue(null); background = Application.runInBackground; time = Time.timeScale;
            Gate.SetValue(null, false);
            Application.runInBackground = true;
            Time.timeScale = 0f;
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
            foreach (string flag in new[] { "introActive", "hubActive", "levelSelectActive", "rankingActive" })
                Set(view, flag, false);
            // Exercise retry from the Market, rather than Chicago's first-start tutorial.
            tutorialKey = (string)ViewType.GetField("LevelTwoCocacoleroTutorialCompletedKey", S).GetRawConstantValue();
            hadTutorialKey = PlayerPrefs.HasKey(tutorialKey);
            previousTutorial = PlayerPrefs.GetInt(tutorialKey, 0);
            PlayerPrefs.SetInt(tutorialKey, 1);
        }

        [UnityTearDown]
        public IEnumerator Clean()
        {
            if (scene.IsValid() && scene.isLoaded) yield return SceneManager.UnloadSceneAsync(scene);
            portrait?.End();
            if (tutorialKey != null)
            {
                if (hadTutorialKey) PlayerPrefs.SetInt(tutorialKey, previousTutorial);
                else PlayerPrefs.DeleteKey(tutorialKey);
            }
            Gate.SetValue(null, gate);
            Application.runInBackground = background; Time.timeScale = time;
            Assert.AreEqual(progress, PlayerPrefs.GetString(ProgressKey, null));
        }

        IEnumerator Size(int width, int height)
        {
            portrait?.End();
            portrait = new PortraitGameView(width, height);
            portrait.Begin();
            yield return portrait.WaitUntilApplied(9f);
            Assert.AreEqual(new Vector2Int(width, height), new Vector2Int(Screen.width, Screen.height));
        }

        IEnumerator Capture(string name)
        {
            yield return new WaitForEndOfFrame();
            var screenshot = ScreenCapture.CaptureScreenshotAsTexture();
            try
            {
                string dir = Path.GetFullPath(Path.Combine(Application.dataPath, "../Logs/Acceptance/QA-Help/frames"));
                Directory.CreateDirectory(dir);
                File.WriteAllBytes(Path.Combine(dir, name + ".jpg"), screenshot.EncodeToJPG(92));
            }
            finally { UnityEngine.Object.Destroy(screenshot); }
        }

        IEnumerator Tap(int action)
        {
            Call(view, "DispatchAction", action);
            yield return null; yield return null;
        }

        [UnityTest, Timeout(200000)]
        public IEnumerator HelpOpensFromTheBarrioAndEveryTopicCanBeReadToTheEnd()
        {
            foreach (var (width, height) in new[] { (610, 1356), (768, 1024) })
            {
                string key = width + "x" + height;
                yield return Size(width, height);
                Set(view, "hubActive", true);
                yield return null; yield return null;
                yield return Capture(key + "-00-barrio");
                long balance = (long)Get(Market, "BalanceCents");
                int before = writes;

                yield return Tap(Action("HelpOpenAction"));
                Assert.AreEqual(true, Get(view, "helpActive"), key);
                Assert.AreEqual(false, Get(view, "hubActive"), key);
                yield return Capture(key + "-01-temas");

                var topics = (System.Collections.IList)Get(view, "helpTopics");
                Assert.AreEqual(12, topics.Count, key);
                // Every tile answers its own tap, stays above the back button and does not cover another one.
                float canvas = (float)Get(view, "logicalCanvasHeight");
                var bounds = ViewType.GetMethod("HelpTileBounds", S);
                var close = (Rect)ViewType.GetMethod("HelpCloseBounds", S).Invoke(null, new object[] { canvas });
                var tiles = new Rect[topics.Count];
                for (int topic = 0; topic < topics.Count; topic++)
                {
                    tiles[topic] = (Rect)bounds.Invoke(null, new object[] { topics, topic, canvas });
                    Assert.AreEqual(Action("HelpTopicAction") + topic, Call(view, "HitHelpAction", tiles[topic].center), key + " tile " + topic);
                    Assert.LessOrEqual(tiles[topic].yMax, close.y, key + " tile " + topic);
                    for (int earlier = 0; earlier < topic; earlier++)
                        Assert.IsFalse(tiles[earlier].Overlaps(tiles[topic]), key + " tiles " + earlier + "/" + topic);
                }
                yield return Tap(Action("HelpTopicAction"));
                for (int topic = 0; topic < topics.Count; topic++)
                {
                    Assert.AreEqual(topic, Get(view, "helpTopic"), key);
                    Assert.Greater((float)Get(view, "helpContentHeight"), 0f, key + " topic " + topic);
                    string prefix = key + "-tema" + (topic + 1).ToString("00");
                    yield return Capture(prefix);
                    float max = (float)Call(view, "HelpMaxScroll", Get(view, "logicalCanvasHeight"));
                    if (max > 0f)
                    {
                        Set(view, "helpScroll", max);
                        yield return null; yield return null;
                        yield return Capture(prefix + "-final");
                    }
                    yield return Tap(Action("HelpNextAction"));
                }
                Assert.AreEqual(false, Get(view, "helpActive"), key);
                Assert.AreEqual(true, Get(view, "hubActive"), key);
                Assert.AreEqual(balance, Get(Market, "BalanceCents"), key);
                Assert.AreEqual(before, writes, "Reading the help never writes. " + key);
            }
        }
    }
}
#endif
