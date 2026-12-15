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
        public void MusicAndHelpShareOneRowAtTheTopRightAsHighAsTheProfileSign()
        {
            var screen = new Vector2(1080, 2400);
            var safe = new Rect(0f, 80f, 1080f, 2200f); // bottom-left origin: 120 px reserved at the top
            Assert.IsNull(View.GetMethod("HubSettingsButtonScreenBounds", Static), "The gear repeated the music button.");
            MethodInfo musicBounds = View.GetMethod("HubTopMusicButtonScreenBounds", Static);
            var music = (Rect)musicBounds.Invoke(null, new object[] { screen, safe });
            var help = (Rect)View.GetMethod("HubHelpButtonScreenBounds", Static).Invoke(null, new object[] { screen, safe });
            // The sign is 54 canvas units high; the viewport is 2 px per unit and the row starts 8 units below its top.
            foreach (Rect button in new[] { music, help })
            {
                Assert.AreEqual(136f, button.yMin, .01f, "Same top as the profile sign, below the reserved top of the screen.");
                Assert.AreEqual(108f, button.width, .01f);
                Assert.AreEqual(108f, button.height, .01f, "As high as the profile sign.");
            }
            Assert.AreEqual(1060f, help.xMax, .01f);
            Assert.AreEqual(music.xMax + 16f, help.xMin, .01f, "Side by side, music to the left of help.");
        }

        [TestCase(540, 960)]
        [TestCase(720, 1600)]
        [TestCase(1080, 2400)]
        public void MusicAndHelpTouchTargetsScaleAndStayOnScreen(int width, int height)
        {
            var screen = new Vector2(width, height);
            float scale = Mathf.Clamp(width / 540f, 1f, 3f);
            Rect music = Bounds("HubTopMusicButtonScreenBounds", screen, true);
            Rect help = Bounds("HubHelpButtonScreenBounds", screen, true);
            Assert.GreaterOrEqual(music.width, 48f * scale - .01f);
            Assert.GreaterOrEqual(help.width, 48f * scale - .01f);
            foreach (Rect r in new[] { music, help })
            {
                Assert.GreaterOrEqual(r.xMin, -.01f);
                Assert.GreaterOrEqual(r.yMin, -.01f);
                Assert.LessOrEqual(r.xMax, width + .01f);
                Assert.LessOrEqual(r.yMax, height + .01f);
            }
            Assert.IsFalse(music.Overlaps(help), "Music and help targets must not overlap.");
        }
    }
}
