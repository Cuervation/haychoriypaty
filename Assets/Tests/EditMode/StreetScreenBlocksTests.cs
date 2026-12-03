using System;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;

namespace HayChoriYPaty.Tests
{
    /// <summary>
    /// Phase 1 of docs/PLAN_BLOQUES_PANTALLA.md: StreetSceneLayout.GameplayBlocks is the single source of the
    /// gameplay screen blocks and reproduces the pre-existing geometry exactly (no visual change).
    /// </summary>
    public sealed class StreetScreenBlocksTests
    {
        private const float Tolerance = .02f;
        // A compact mural whose natural height (117.76) is just under the 118-unit minimum, as Chicago's.
        private const float CompactMuralHeight = 117.76f;

        private static Type Layout => Type.GetType("HayChoriYPaty.StreetSceneLayout, Assembly-CSharp", true);
        private static Type MuralKind => Type.GetType("HayChoriYPaty.StreetSceneLayout+MuralKind, Assembly-CSharp", true);
        private static Type SidewalkKind => Type.GetType("HayChoriYPaty.StreetSceneLayout+FarSidewalkKind, Assembly-CSharp", true);

        private static float HudBottom => ((Rect)Type.GetType("HayChoriYPaty.StreetView, Assembly-CSharp", true)
            .GetField("HudBar", BindingFlags.NonPublic | BindingFlags.Static).GetValue(null)).yMax;

        private static object Blocks(float canvasHeight, float screenWidth, bool activeCooks, string mural,
            float naturalHeight, string sidewalk)
        {
            return Layout.GetMethod("GameplayBlocks").Invoke(null, new[]
            {
                (object)canvasHeight, screenWidth, HudBottom, activeCooks,
                Enum.Parse(MuralKind, mural), naturalHeight, Enum.Parse(SidewalkKind, sidewalk)
            });
        }

        private static Rect Block(object blocks, string name) => (Rect)blocks.GetType().GetField(name).GetValue(blocks);
        private static object Call(string method, params object[] args) => Layout.GetMethod(method).Invoke(null, args);

        // Values measured from the formulas before the refactor (logical units, width 540).
        [TestCase(360f, 800f, 147.50f, 182.21f, 147.50f, 182.21f, 393.07f, 470.53f, 831.25f, 918.75f)]
        [TestCase(390f, 844f, 143.64f, 175.78f, 143.64f, 175.78f, 382.79f, 458.23f, 809.51f, 894.72f)]
        [TestCase(610f, 1356f, 147.55f, 182.29f, 147.55f, 182.29f, 393.20f, 470.69f, 831.52f, 919.05f)]
        [TestCase(1080f, 1920f, 118.00f, 132.91f, 118.00f, 132.91f, 314.27f, 376.31f, 665.00f, 735.00f)]
        [TestCase(800f, 1280f, 117.76f, 85.15f, 106.20f, 96.71f, 266.27f, 328.31f, 598.50f, 661.50f)]
        [TestCase(768f, 1024f, 117.76f, 13.15f, 87.41f, 43.50f, 194.27f, 256.31f, 498.75f, 551.25f)]
        [TestCase(600f, 600f, 40.91f, 0.00f, 14.28f, 26.62f, 104.27f, 166.31f, 374.06f, 413.44f)]
        public void BlocksMatchTheCurrentGeometry(float screenWidth, float screenHeight,
            float traditionalMural, float traditionalStreet, float activeMural, float activeStreet,
            float counterTop, float counterBottom, float traditionalKitchenBottom, float activeKitchenBottom)
        {
            float canvasHeight = screenHeight * 540f / screenWidth;
            float hud = HudBottom;

            object traditional = Blocks(canvasHeight, screenWidth, false, "Themed", CompactMuralHeight, "SharedFarSidewalk");
            object active = Blocks(canvasHeight, screenWidth, true, "Themed", CompactMuralHeight, "SharedFarSidewalk");
            foreach (object blocks in new[] { traditional, active })
            {
                Assert.AreEqual(new Rect(0f, 0f, 540f, hud), Block(blocks, "Hud"));
                Assert.AreEqual(hud, Block(blocks, "Mural").y, Tolerance);
                Assert.AreEqual(counterTop, Block(blocks, "Counter").y, Tolerance);
                Assert.AreEqual(counterBottom, Block(blocks, "Counter").yMax, Tolerance);
                Assert.AreEqual(counterBottom, Block(blocks, "Kitchen").y, Tolerance);
            }
            Assert.AreEqual(traditionalMural, Block(traditional, "Mural").height, Tolerance);
            Assert.AreEqual(traditionalStreet, Block(traditional, "Street").height, Tolerance);
            Assert.AreEqual(traditionalKitchenBottom, Block(traditional, "Kitchen").yMax, Tolerance);
            Assert.AreEqual(traditionalKitchenBottom, Block(traditional, "Footer").y, Tolerance);
            Assert.AreEqual(activeMural, Block(active, "Mural").height, Tolerance);
            Assert.AreEqual(activeStreet, Block(active, "Street").height, Tolerance);
            Assert.AreEqual(activeKitchenBottom, Block(active, "Kitchen").yMax, Tolerance);
            Assert.AreEqual(activeKitchenBottom, Block(active, "Footer").y, Tolerance);
        }

        [TestCase(360f, 800f)]
        [TestCase(390f, 844f)]
        [TestCase(610f, 1356f)]
        [TestCase(1080f, 1920f)]
        [TestCase(800f, 1280f)]
        [TestCase(768f, 1024f)]
        [TestCase(600f, 600f)]
        public void BlocksReuseTheExistingFormulasForEveryMuralAndSidewalk(float screenWidth, float screenHeight)
        {
            float canvasHeight = screenHeight * 540f / screenWidth;
            float vs = canvasHeight / 960f;
            float hud = HudBottom;
            Rect counter = (Rect)Call("CounterBounds", canvasHeight);
            Rect background = (Rect)Call("BackgroundBounds", canvasHeight);
            Rect themed = (Rect)Call("ThemedMuralBand", canvasHeight, vs, hud, CompactMuralHeight, 0f);
            Rect reserved = (Rect)Call("ThemedMuralBand", canvasHeight, vs, hud, CompactMuralHeight, 24f);
            Rect activeBand = (Rect)Call("ActiveMuralBand", canvasHeight, vs, hud);

            object none = Blocks(canvasHeight, screenWidth, false, "Themed", CompactMuralHeight, "None");
            Assert.AreEqual(themed, Block(none, "Mural"));
            Assert.AreEqual(Rect.zero, Block(none, "FarSidewalk"));
            Assert.AreEqual(background, Block(none, "Background"));
            Assert.AreEqual(counter, Block(none, "Counter"));

            object shared = Blocks(canvasHeight, screenWidth, false, "Themed", CompactMuralHeight, "SharedFarSidewalk");
            Assert.AreEqual(reserved, Block(shared, "Mural"));
            Assert.AreEqual(Call("FarSidewalkBounds", reserved), Block(shared, "FarSidewalk"));

            object raised = Blocks(canvasHeight, screenWidth, false, "Themed", CompactMuralHeight, "SharedFarSidewalkRaisingMural");
            Rect raisedBand = (Rect)Call("RaiseMuralForFarSidewalk", themed);
            Assert.AreEqual(raisedBand, Block(raised, "Mural"));
            Assert.AreEqual(Call("FarSidewalkBounds", raisedBand), Block(raised, "FarSidewalk"));

            object foot = Blocks(canvasHeight, screenWidth, false, "Themed", CompactMuralHeight, "MuralFootStrip");
            Assert.AreEqual(themed, Block(foot, "Mural"));
            Assert.AreEqual(Call("FerroMuralSidewalkBounds", themed, screenWidth), Block(foot, "FarSidewalk"));

            object active = Blocks(canvasHeight, screenWidth, true, "Themed", CompactMuralHeight, "SharedFarSidewalk");
            Assert.AreEqual(activeBand, Block(active, "Mural"), "Active cooks keep their mural band, sidewalk or not.");

            object fixedMural = Blocks(canvasHeight, screenWidth, true, "Fixed", 0f, "None");
            Assert.AreEqual(new Rect(0f, hud, 540f, 118f * vs), Block(fixedMural, "Mural"));
            Assert.AreEqual(Rect.zero, Block(Blocks(canvasHeight, screenWidth, false, "None", 0f, "SharedFarSidewalk"), "FarSidewalk"));

            foreach (object blocks in new[] { none, shared, raised, foot, active })
            {
                Rect mural = Block(blocks, "Mural"), sidewalk = Block(blocks, "FarSidewalk"), street = Block(blocks, "Street");
                Assert.AreEqual(Mathf.Max(hud, mural.yMax, sidewalk.yMax), street.y, .001f, "The street starts below HUD, mural and sidewalk.");
                Assert.AreEqual(Mathf.Max(0f, counter.y - street.y), street.height, .001f, "The street ends at the counter.");
                Assert.AreEqual(canvasHeight, Block(blocks, "Footer").yMax, .001f, "The footer reaches the bottom of the canvas.");
            }
        }

        // Phase 2: the root plate is drawn as three pieces (street, counter, kitchen floor) of the same image.
        [TestCase(360f, 800f)]
        [TestCase(390f, 844f)]
        [TestCase(610f, 1356f)]
        [TestCase(1080f, 1920f)]
        [TestCase(800f, 1280f)]
        [TestCase(768f, 1024f)]
        [TestCase(600f, 600f)]
        public void BackdropPiecesTileTheRootPlateWithoutSeams(float screenWidth, float screenHeight)
        {
            float canvasHeight = screenHeight * 540f / screenWidth;
            foreach (bool activeCooks in new[] { false, true })
            {
                object blocks = Blocks(canvasHeight, screenWidth, activeCooks, "Themed", CompactMuralHeight, "SharedFarSidewalk");
                Rect background = Block(blocks, "Background");
                Rect street = Block(blocks, "BackdropStreet"), counter = Block(blocks, "BackdropCounter"), kitchen = Block(blocks, "BackdropKitchen");

                Assert.AreEqual(Call("CounterBounds", canvasHeight), counter, "The counter piece is CounterBounds, so CounterTop stays the only source.");
                Assert.AreEqual(Block(blocks, "Counter"), counter);
                foreach (Rect piece in new[] { street, counter, kitchen })
                {
                    Assert.AreEqual(background.x, piece.x, .001f);
                    Assert.AreEqual(background.width, piece.width, .001f);
                }
                Assert.AreEqual(background.y, street.y, .001f);
                Assert.AreEqual(counter.y, street.yMax, .001f);
                Assert.AreEqual(counter.yMax, kitchen.y, .001f);
                Assert.AreEqual(background.yMax, kitchen.yMax, .001f);

                // With today's heights every row lands where the single full-plate projection put it.
                MethodInfo toCanvas = Layout.GetMethod("BackdropRowToCanvas");
                foreach (float row in new[] { 0f, 150f, 180f, 548f, 600f, 656f, 825f, 1154f, 1673f })
                    Assert.AreEqual((float)Call("SourceY", row, canvasHeight), (float)toCanvas.Invoke(null, new[] { (object)row, blocks }), .01f,
                        "Row " + row + " at " + screenWidth + "x" + screenHeight);
            }
        }

        [TestCase(390f, 844f)]
        [TestCase(1080f, 1920f)]
        [TestCase(768f, 1024f)]
        public void BackdropSpansShareTheirEdgesAndMatchTheOldSidePatch(float screenWidth, float screenHeight)
        {
            float canvasHeight = screenHeight * 540f / screenWidth;
            object blocks = Blocks(canvasHeight, screenWidth, true, "Themed", CompactMuralHeight, "SharedFarSidewalk");
            Type spanType = Type.GetType("HayChoriYPaty.StreetSceneLayout+BackdropRowSpan, Assembly-CSharp", true);
            MethodInfo split = Layout.GetMethod("SplitBackdropRows");
            float Field(object span, string name) => (float)spanType.GetField(name).GetValue(span);

            Array spans = Array.CreateInstance(spanType, 3);
            Assert.AreEqual(3, split.Invoke(null, new object[] { 0f, 1673f, blocks, spans }));
            Rect background = Block(blocks, "Background");
            Assert.AreEqual(0f, Field(spans.GetValue(0), "SourceTop"));
            Assert.AreEqual(1673f, Field(spans.GetValue(2), "SourceBottom"));
            Assert.AreEqual(background.y, Field(spans.GetValue(0), "CanvasTop"), .001f);
            Assert.AreEqual(background.yMax, Field(spans.GetValue(2), "CanvasBottom"), .001f);
            for (int i = 0; i < 2; i++)
            {
                Assert.AreEqual(Field(spans.GetValue(i), "SourceBottom"), Field(spans.GetValue(i + 1), "SourceTop"));
                Assert.AreEqual(Field(spans.GetValue(i), "CanvasBottom"), Field(spans.GetValue(i + 1), "CanvasTop"),
                    "Adjacent pieces must share the exact same canvas row (no seam, no overlap).");
            }
            Assert.AreEqual(548f, Field(spans.GetValue(1), "SourceTop"));
            Assert.AreEqual(656f, Field(spans.GetValue(1), "SourceBottom"));

            // The active-cooks side patch spans counter and kitchen and still lands where the old single projection drew it.
            Rect side = (Rect)Layout.GetField("CleanCounterSideSource").GetValue(null);
            Rect oldPatch = (Rect)Call("ProjectSourceRect", Layout.GetField("BakedSideTableSource").GetValue(null), canvasHeight);
            Array sideSpans = Array.CreateInstance(spanType, 3);
            Assert.AreEqual(2, split.Invoke(null, new object[] { side.y, side.yMax, blocks, sideSpans }));
            Assert.AreEqual(oldPatch.y, Field(sideSpans.GetValue(0), "CanvasTop"), .01f);
            Assert.AreEqual(oldPatch.yMax, Field(sideSpans.GetValue(1), "CanvasBottom"), .01f);
        }

        [Test]
        public void SidewalkKindPerLevelMatchesTheLevelsThatDrewOneBefore()
        {
            MethodInfo kindFor = Layout.GetMethod("FarSidewalkKindForLevel");
            for (int level = 0; level < 15; level++)
            {
                string expected = level == 11 ? "SharedFarSidewalkRaisingMural"
                    : level == 1 || level == 2 || level == 4 || level == 5 || level == 12 ? "SharedFarSidewalk"
                    : level == 3 || level == 10 ? "MuralFootStrip" : "None";
                Assert.AreEqual(expected, kindFor.Invoke(null, new object[] { level }).ToString(), "Level " + level);
            }
        }
    }
}
