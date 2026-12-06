using System;
using System.Collections;
using System.IO;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace HayChoriYPaty.Tests
{
    // specs/features/ultimo-choripan.md — C3/C4/C5 on a real StreetView, plus Explicit shot captures (C7).
    public sealed class UltimoChoripanViewTests
    {
        const BindingFlags P = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;
        GameObject root;
        Component view;
        Type gt, vt;
        string key, previous;
        bool hadSave;
        float oldScale;
#if UNITY_EDITOR
        PortraitGameView portrait;
#endif

        object Field(string name) => vt.GetField(name, P).GetValue(view);
        bool Active => (bool)vt.GetProperty("UltimoChoripanActiveForTesting", P).GetValue(view);
        float Elapsed => (float)vt.GetProperty("UltimoChoripanElapsed", P).GetValue(view);
        void Freeze(float elapsed) => vt.GetMethod("FreezeUltimoChoripanForTesting", P).Invoke(view, new object[] { elapsed });
        void Tap(Vector2 topLeftPixel)
        {
            MethodInfo pointer = vt.GetMethod("HandleUltimoChoripanPointerForTesting", P);
            pointer.Invoke(view, new object[] { topLeftPixel, true, false });
            pointer.Invoke(view, new object[] { topLeftPixel, false, true });
        }

        [UnitySetUp] public IEnumerator SetUp()
        {
            gt = Type.GetType("HayChoriYPaty.StreetGame, Assembly-CSharp", true);
            vt = Type.GetType("HayChoriYPaty.StreetView, Assembly-CSharp", true);
            key = (string)gt.GetField("ProgressKey").GetValue(null);
            hadSave = PlayerPrefs.HasKey(key); previous = hadSave ? PlayerPrefs.GetString(key) : null;
            object seed = Activator.CreateInstance(gt.GetNestedType("SaveData", BindingFlags.Public));
            seed.GetType().GetField("version").SetValue(seed, 4);
            PlayerPrefs.SetString(key, JsonUtility.ToJson(seed)); PlayerPrefs.Save();
            oldScale = Time.timeScale; Time.timeScale = 1;
#if UNITY_EDITOR
            int width = PortraitGameView.DefaultWidth, height = PortraitGameView.DefaultHeight;
            if (int.TryParse(Environment.GetEnvironmentVariable("HCYP_GAMEVIEW_WIDTH"), out int w) && w >= 320) width = w;
            if (int.TryParse(Environment.GetEnvironmentVariable("HCYP_GAMEVIEW_HEIGHT"), out int h) && h >= 480) height = h;
            portrait = new PortraitGameView(width, height);
            portrait.Begin();
            yield return portrait.WaitUntilApplied();
#endif
            root = new GameObject("Temporary Último Choripán test");
            root.AddComponent<Camera>(); root.AddComponent<AudioListener>();
            root.AddComponent(gt); view = root.AddComponent(vt);
            float deadline = Time.realtimeSinceStartup + 30f;
            while (!(bool)Field("viewResourcesReady") && Time.realtimeSinceStartup < deadline) yield return null;
            Assert.IsTrue((bool)Field("viewResourcesReady"), "Artwork must be loaded before the ending starts.");
            vt.GetField("introActive", P).SetValue(view, false);
            // Start from the selector, as after a real claim, to prove the ending replaces it with the barrio.
            vt.GetField("hubActive", P).SetValue(view, false);
            vt.GetField("levelSelectActive", P).SetValue(view, true);
            vt.GetMethod("StartUltimoChoripanForTesting", P).Invoke(view, null);
            yield return null;
        }

        [UnityTearDown] public IEnumerator TearDown()
        {
            if (root != null) UnityEngine.Object.Destroy(root);
            yield return null;
            if (hadSave) PlayerPrefs.SetString(key, previous); else PlayerPrefs.DeleteKey(key);
            PlayerPrefs.Save(); Time.timeScale = oldScale;
#if UNITY_EDITOR
            portrait?.End();
#endif
        }

        [UnityTest] public IEnumerator NothingSkipsTheStoryAndOnlyTheFinalTapReturnsToTheBarrio()
        {
            Assert.IsTrue(Active);
            Assert.IsTrue((bool)Field("hubActive"), "The barrio is the screen under the ending.");
            Assert.IsFalse((bool)Field("levelSelectActive"), "The selector no longer opens after the first Boca claim.");
            Assert.IsNull(vt.GetMethod("SkipUltimoChoripan", P), "The ending has no skip.");

            // No tap, anywhere (the old SALTAR corner included), moves or ends the story.
            foreach (float at in new[] { 3f, 30f, 50f })
                foreach (Vector2 spot in new[] { new Vector2(.5f, .6f), new Vector2(.88f, .05f) })
                {
                    Freeze(at);
                    Tap(new Vector2(Screen.width * spot.x, Screen.height * spot.y));
                    yield return null;
                    Assert.IsTrue(Active, "A tap at " + at + " s must not end the ending.");
                }

            // Coming back after a long pause does not jump ahead either: one step counts at most 0.15 s.
            Freeze(-1f);
            vt.GetMethod("SetUltimoChoripanElapsedForTesting", P).Invoke(view, new object[] { 10f });
            vt.GetMethod("AdvanceUltimoChoripanForTesting", P).Invoke(view, new object[] { 600f });
            Assert.That(Elapsed, Is.InRange(10.1f, 10.2f), "A long frame must not skip part of the story.");

            // Before the prompt, still no exit; after it, one tap opens the barrio.
            Freeze(56f);
            Tap(new Vector2(Screen.width * .5f, Screen.height * .5f));
            Assert.IsTrue(Active, "The question mark shows before the ending can be closed.");
            Freeze(57.5f);
            Tap(new Vector2(Screen.width * .5f, Screen.height * .5f));
            yield return null;
            Assert.IsFalse(Active);
            Assert.IsTrue((bool)Field("hubActive"), "The ending finishes in the barrio.");
            Assert.IsFalse((bool)Field("levelSelectActive"));
            Assert.IsFalse((bool)Field("marketActive"));
        }

        [UnityTest] public IEnumerator EveryShotDrawsWithProvisionalArtWithoutErrors()
        {
            // C5: whichever new Finale/ art is still missing, every shot renders through its fallback.
            foreach (float t in new[] { .4f, 2.5f, 4.6f, 6.1f, 9f, 12f, 15f, 21f, 24f, 28f, 31f, 36f, 39.5f, 42f, 46f, 48.5f, 50f, 51f, 52.6f, 55.3f, 55.8f, 58f })
            {
                Freeze(t);
                yield return null;
                yield return new WaitForEndOfFrame();
                Assert.IsTrue(Active, "Shot at " + t + " s");
            }
            LogAssert.NoUnexpectedReceived();
        }

        [UnityTest, Explicit("Visual capture for manual review; writes PNGs to HCYP_CAPTURE_DIR or the temp folder.")]
        public IEnumerator CaptureEveryShot()
        {
            string folder = Environment.GetEnvironmentVariable("HCYP_CAPTURE_DIR");
            if (string.IsNullOrEmpty(folder)) folder = Path.Combine(Path.GetTempPath(), "hcyp-ultimo-choripan");
            Directory.CreateDirectory(folder);
            // Sample numbers so the board is reviewed with realistic widths (the test profile has none).
            vt.GetField("finaleStats", P).SetValue(view, new long[] { 15, 12480, 6235, 3110, 1874, 8920, 4386, 5541, 18640, 61 });
            var shots = new (float time, string name)[]
            {
                (2.5f, "01a-estadio"), (5.5f, "01b-estadio-apagado"), (8f, "02a-se-fue-la-gente"), (11.5f, "02b-barrendero"),
                (16f, "03a-caja"), (21.5f, "03b-caja-numeros"), (24f, "04a-queda-uno"), (28.5f, "04b-pan"), (31f, "05a-fotos"),
                (35f, "05b-fotos"), (39.5f, "05c-fotos-boca"), (41f, "06a-cordon-mordisco"), (46f, "06b-cordon"),
                (48.8f, "07a-queda-uno-pregunta"), (50.4f, "07b-media-sonrisa"), (51.6f, "07c-brasa"), (53f, "08-persiana"),
                (55.3f, "09a-fin-chispas"), (55.8f, "09b-fin-pregunta"), (57.8f, "09c-toca")
            };
            foreach (var shot in shots)
            {
                Freeze(shot.time);
                yield return null;
                yield return new WaitForEndOfFrame();
                Texture2D capture = ScreenCapture.CaptureScreenshotAsTexture();
                File.WriteAllBytes(Path.Combine(folder, shot.name + "-" + Screen.width + "x" + Screen.height + ".png"), capture.EncodeToPNG());
                UnityEngine.Object.Destroy(capture);
            }
        }

        [UnityTest, Timeout(1800000), Explicit("Frame-by-frame recording for a review video; writes JPGs to HCYP_CAPTURE_DIR/frames.")]
        public IEnumerator RecordVideoFrames()
        {
            string folder = Environment.GetEnvironmentVariable("HCYP_CAPTURE_DIR");
            if (string.IsNullOrEmpty(folder)) folder = Path.Combine(Path.GetTempPath(), "hcyp-ultimo-choripan");
            folder = Path.Combine(folder, "frames");
            Directory.CreateDirectory(folder);
            foreach (string old in Directory.GetFiles(folder, "*.jpg")) File.Delete(old);
            vt.GetField("finaleStats", P).SetValue(view, new long[] { 15, 12480, 6235, 3110, 1874, 8920, 4386, 5541, 18640, 61 });
            int fps = int.TryParse(Environment.GetEnvironmentVariable("HCYP_VIDEO_FPS"), out int f) && f >= 6 ? f : 24;
            const float length = 59.5f;
            int count = Mathf.CeilToInt(length * fps);
            for (int i = 0; i < count; i++)
            {
                Freeze(i / (float)fps);
                yield return null;
                yield return new WaitForEndOfFrame();
                Texture2D capture = ScreenCapture.CaptureScreenshotAsTexture();
                File.WriteAllBytes(Path.Combine(folder, i.ToString("D5") + ".jpg"), capture.EncodeToJPG(92));
                UnityEngine.Object.Destroy(capture);
            }
            Assert.IsTrue(Active, "The recording ends on FIN? with the prompt, before any tap.");
        }
    }
}
