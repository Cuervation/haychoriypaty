using System;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;

namespace HayChoriYPaty.Tests
{
    /// <summary>The hub's top controls were authored for a 540-wide canvas and must grow with wider screens.</summary>
    public sealed class StreetHubControlScaleTests
    {
        private const BindingFlags Static = BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public;
        private static Type View => Type.GetType("HayChoriYPaty.StreetView, Assembly-CSharp", true);

        private static Rect Bounds(string method, Vector2 screen, bool needsSafeArea)
        {
            MethodInfo m = View.GetMethod(method, Static);
            Assert.NotNull(m, method);
            object[] args = needsSafeArea ? new object[] { screen, new Rect(0, 0, screen.x, screen.y) } : new object[] { screen };
            return (Rect)m.Invoke(null, args);
        }

        [TestCase(360f, 1f)]
        [TestCase(540f, 1f)]
        [TestCase(1080f, 2f)]
        [TestCase(2400f, 3f)]
        public void ControlScaleFollowsScreenWidthWithinLimits(float width, float expected)
        {
            float scale = (float)View.GetMethod("HubControlScale", Static).Invoke(null, new object[] { new Vector2(width, width * 2f) });
            Assert.AreEqual(expected, scale, .001f);
        }

        [Test]
        public void SettingsAndMusicSitInTheTopCornersOfTheSafeArea()
        {
            var screen = new Vector2(1080, 2400);
            var safe = new Rect(0f, 80f, 1080f, 2200f); // bottom-left origin: 120 px reserved at the top
            MethodInfo settingsBounds = View.GetMethod("HubSettingsButtonScreenBounds", Static);
            MethodInfo musicBounds = View.GetMethod("HubTopMusicButtonScreenBounds", Static);
            var settings = (Rect)settingsBounds.Invoke(null, new object[] { screen, safe });
            var music = (Rect)musicBounds.Invoke(null, new object[] { screen, safe });
            Assert.AreEqual(16f, settings.xMin, .01f);
            Assert.AreEqual(1064f, music.xMax, .01f);
            Assert.AreEqual(136f, settings.yMin, .01f, "Below the reserved top of the screen.");
            Assert.AreEqual(settings.yMin, music.yMin, .01f);
        }

        [TestCase(540, 960)]
        [TestCase(720, 1600)]
        [TestCase(1080, 2400)]
        public void SettingsAndMusicTouchTargetsScaleAndStayOnScreen(int width, int height)
        {
            var screen = new Vector2(width, height);
            float scale = Mathf.Clamp(width / 540f, 1f, 3f);
            Rect settings = Bounds("HubSettingsButtonScreenBounds", screen, true);
            Rect music = Bounds("HubTopMusicButtonScreenBounds", screen, true);
            Assert.GreaterOrEqual(settings.width, 48f * scale - .01f);
            Assert.GreaterOrEqual(music.width, 44f * scale - .01f);
            foreach (Rect r in new[] { settings, music })
            {
                Assert.GreaterOrEqual(r.xMin, -.01f);
                Assert.GreaterOrEqual(r.yMin, -.01f);
                Assert.LessOrEqual(r.xMax, width + .01f);
                Assert.LessOrEqual(r.yMax, height + .01f);
            }
            Assert.IsFalse(settings.Overlaps(music), "Settings and music targets must not overlap.");
        }
    }
}
