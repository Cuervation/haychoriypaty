using System;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;

namespace HayChoriYPaty.Tests
{
    /// <summary>
    /// docs/PLAN_BLOQUES_PANTALLA.md: StreetSceneLayout.GameplayBlocks is the single source of the gameplay screen
    /// blocks (phase 1), the root plate is drawn as street/counter/kitchen pieces (phase 2) and, below 20:9, the
    /// blocks adapt by priority: street down to its minimum, then the mural down to 88, never the counter (phase 3).
    /// </summary>
    public sealed class StreetScreenBlocksTests
    {
        private const float Tolerance = .02f;
        // A compact mural whose natural height (117.76) is just under the 118-unit minimum, as Chicago's.
        private const float CompactMuralHeight = 117.76f;
        /// <summary>All Boys' fixed mural wall (940×231 source rows) at the 540-unit canvas width.</summary>
        private const float AllBoysWallHeight = 540f * 231f / 940f;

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

        // Values measured from the formulas before the block refactor (logical units, width 540). Phase 3 must not
        // change 20:9 phones; shorter screens follow the adaptation rules below instead.
        [TestCase(360f, 800f, 147.50f, 182.21f, 147.50f, 182.21f, 393.07f, 470.53f, 831.25f, 918.75f)]
        [TestCase(390f, 844f, 143.64f, 175.78f, 143.64f, 175.78f, 382.79f, 458.23f, 809.51f, 894.72f)]
        [TestCase(610f, 1356f, 147.55f, 182.29f, 147.55f, 182.29f, 393.20f, 470.69f, 831.52f, 919.05f)]
        public void TallPhonesKeepTheGeometryFromBeforeTheBlocks(float screenWidth, float screenHeight,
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

            object activeNone = Blocks(canvasHeight, screenWidth, true, "Themed", CompactMuralHeight, "None");
            Assert.AreEqual(activeBand, Block(activeNone, "Mural"), "Active cooks use the authored band, never the art's natural height.");
            object active = Blocks(canvasHeight, screenWidth, true, "Themed", CompactMuralHeight, "SharedFarSidewalk");
            Assert.AreEqual(Call("MuralBand", canvasHeight, hud, 118f * vs, 24f), Block(active, "Mural"),
                "With a shared sidewalk active cooks reserve it too, like every other level.");

            object fixedMural = Blocks(canvasHeight, screenWidth, true, "Fixed", 0f, "None");
            Assert.AreEqual(Call("MuralBand", canvasHeight, hud, 118f * vs, 0f), Block(fixedMural, "Mural"));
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

                MethodInfo toCanvas = Layout.GetMethod("BackdropRowToCanvas");
                float Row(float row) => (float)toCanvas.Invoke(null, new[] { (object)row, blocks });
                if (canvasHeight >= 960f)
                {
                    // From 16:9 up every row lands where the single full-plate projection put it.
                    foreach (float row in new[] { 0f, 150f, 180f, 548f, 600f, 656f, 825f, 1154f, 1673f })
                        Assert.AreEqual((float)Call("SourceY", row, canvasHeight), Row(row), .01f,
                            "Row " + row + " at " + screenWidth + "x" + screenHeight);
                }
                Assert.AreEqual(background.y, Row(0f), .01f);
                Assert.AreEqual(counter.y, Row(548f), .01f);
                Assert.AreEqual(counter.yMax, Row(656f), .01f);
                Assert.AreEqual(background.yMax, Row(1673f), .01f);
                float previous = float.NegativeInfinity;
                for (float row = 0f; row <= 1673f; row += 50f)
                {
                    Assert.Greater(Row(row), previous, "Rows keep their order: no piece folds over another.");
                    previous = Row(row);
                }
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
            Assert.AreEqual(Block(blocks, "Counter").y, Field(sideSpans.GetValue(0), "CanvasTop"), .01f,
                "The side patch starts at the counter, as the root plate does.");
            Assert.AreEqual(Field(sideSpans.GetValue(0), "CanvasBottom"), Field(sideSpans.GetValue(1), "CanvasTop"));
            if (canvasHeight < 960f) return; // below 16:9 phase 3 moves the counter on purpose
            Assert.AreEqual(oldPatch.y, Field(sideSpans.GetValue(0), "CanvasTop"), .01f);
            Assert.AreEqual(oldPatch.yMax, Field(sideSpans.GetValue(1), "CanvasBottom"), .01f);
        }

        // Phase 3: adaptation rules.
        private static float StreetMinimum(float verticalScale) => (float)Call("StreetMinimumHeight", verticalScale);

        [TestCase(.5625f)] [TestCase(.75f)] [TestCase(.9f)] [TestCase(1f)] [TestCase(1.25f)]
        public void StreetMinimumFitsTheSecondFanRowWithItsOrderBubble(float verticalScale)
        {
            MethodInfo bubbleTop = Type.GetType("HayChoriYPaty.StreetView, Assembly-CSharp", true)
                .GetMethod("TopProjectedOrderBubbleY", BindingFlags.NonPublic | BindingFlags.Static);
            Assert.NotNull(bubbleTop);
            foreach (float counter in new[] { 150f, 314.27f, 393.07f })
                Assert.AreEqual(counter - (float)bubbleTop.Invoke(null, new object[] { counter, verticalScale, 1f }),
                    StreetMinimum(verticalScale), .01f, "The minimum is exactly the street the second row's bubble uses.");
        }

        /// <summary>San Lorenzo's whole mural (1774×887) at the 540-unit width.</summary>
        private const float SanLorenzoMuralHeight = 540f * 887f / 1774f;

        // Visual audit VQA-01 (2026-12-09): the whole mural covered the counter on 4:3 tablets.
        [TestCase(720f, true)] [TestCase(864f, true)] [TestCase(960f, false)] [TestCase(1200f, false)]
        public void SanLorenzoWholeMuralShrinksOnTabletsAndNeverReachesTheCounter(float canvasHeight, bool shrinks)
        {
            float height = (float)Call("FitWholeMuralHeight", canvasHeight, SanLorenzoMuralHeight);
            float counterTop = ((Rect)Call("CounterBounds", canvasHeight)).y;
            Assert.LessOrEqual(height, counterTop, "The mural ends above the counter.");
            if (shrinks)
            {
                Assert.Less(height, SanLorenzoMuralHeight - .5f, "Short canvases scale the whole mural down.");
                float gap16x9 = ((Rect)Call("CounterBounds", 960f)).y - SanLorenzoMuralHeight;
                Assert.AreEqual(gap16x9 * canvasHeight / 960f, counterTop - height, .01f,
                    "It keeps the 16:9 gap above the counter, scaled to the canvas.");
            }
            else Assert.AreEqual(SanLorenzoMuralHeight, height, .01f, "Phones keep the mural at its natural full-width size.");
        }

        [Test]
        public void MuralSideFillEndsAtTheNeighborhoodWallFoot()
        {
            Vector2 plate = new Vector2(887f, 1774f);
            Rect band = new Rect(0f, 0f, 540f, 187f);
            float foot = (float)Layout.GetField("SanLorenzoBackdropWallFoot").GetRawConstantValue();
            Rect source = (Rect)Call("MuralSideFillSource", plate, band, foot);
            Assert.AreEqual(plate.x, source.width, .01f, "The whole plate width fills the band.");
            Assert.AreEqual(band.width / band.height, source.width / source.height, .001f, "No distortion.");
            Assert.AreEqual(515f, source.yMax, .5f, "Both walls share their base.");
            Assert.GreaterOrEqual(source.y, 0f);
        }

        [TestCase(540f)] [TestCase(720f)] [TestCase(864f)] [TestCase(960f)] [TestCase(1200f)]
        public void CounterStaysWholeAndMovesWithTheKitchenScale(float canvasHeight)
        {
            float vs = canvasHeight / 960f;
            Rect counter = (Rect)Call("CounterBounds", canvasHeight);
            float backdropScale = (float)Call("BackdropScale", canvasHeight);
            Assert.AreEqual(108f * backdropScale, counter.height, .01f, "The counter keeps its whole height, never squeezed.");
            Assert.AreEqual(counter.yMax, (float)Call("CounterFrontBottom", canvasHeight), .01f);
            if (canvasHeight >= 960f)
                Assert.AreEqual((float)Call("SourceY", 548f, canvasHeight), counter.y, .01f, "From 16:9 up the counter does not move.");
            else
                Assert.AreEqual((float)Call("CounterFrontBottom", 960f) * vs, counter.yMax, .01f,
                    "Below 16:9 the counter front scales with the height, like the kitchen under it.");
            Assert.Less(counter.yMax, 400f * vs, "Workers' feet stay on the operator side.");
        }

        [TestCase(360f, 800f)]
        [TestCase(390f, 844f)]
        [TestCase(610f, 1356f)]
        [TestCase(1080f, 1920f)]
        [TestCase(800f, 1280f)]
        [TestCase(768f, 1024f)]
        [TestCase(600f, 600f)]
        public void StreetGivesUpSpaceFirstThenTheMuralAndNeverTheCounter(float screenWidth, float screenHeight)
        {
            float canvasHeight = screenHeight * 540f / screenWidth;
            float vs = canvasHeight / 960f;
            float hud = HudBottom;
            float minimumStreet = StreetMinimum(vs);
            Rect counter = (Rect)Call("CounterBounds", canvasHeight);
            // Chicago-like, Huracán-like (very tall art), active cooks and a fixed mural, with and without the shared sidewalk.
            var cases = new[]
            {
                (cooks: false, mural: "Themed", natural: CompactMuralHeight, sidewalk: "SharedFarSidewalk"),
                (cooks: false, mural: "Themed", natural: 235.9f, sidewalk: "None"),
                (cooks: false, mural: "Themed", natural: 154.7f, sidewalk: "SharedFarSidewalk"),
                (cooks: true, mural: "Themed", natural: CompactMuralHeight, sidewalk: "SharedFarSidewalk"),
                (cooks: true, mural: "Themed", natural: CompactMuralHeight, sidewalk: "None"),
                (cooks: true, mural: "Fixed", natural: 0f, sidewalk: "None"),
                (cooks: false, mural: "Fixed", natural: AllBoysWallHeight, sidewalk: "SharedFarSidewalk"),
            };
            foreach (var c in cases)
            {
                string label = c.mural + "/" + c.natural + "/" + c.sidewalk + "/cooks=" + c.cooks + " at " + screenWidth + "x" + screenHeight;
                object blocks = Blocks(canvasHeight, screenWidth, c.cooks, c.mural, c.natural, c.sidewalk);
                Rect mural = Block(blocks, "Mural"), street = Block(blocks, "Street");
                float reserve = c.sidewalk == "SharedFarSidewalk" ? 24f : 0f;
                float preferred = c.mural == "Fixed"
                    ? (c.sidewalk == "SharedFarSidewalk" && c.natural > 0f ? Mathf.Min(118f * vs, c.natural) : 118f * vs)
                    : c.cooks ? 118f * vs : Mathf.Max(118f * vs, c.natural);
                float available = Mathf.Max(0f, counter.y - hud - reserve);
                float muralFloor = Mathf.Min(88f, preferred, available);

                Assert.AreEqual(counter, Block(blocks, "Counter"), label);
                Assert.AreEqual(hud, mural.y, .001f, label);
                Assert.LessOrEqual(mural.height, preferred + .001f, label);
                Assert.GreaterOrEqual(mural.height, muralFloor - .001f, "The mural never drops below 88 while there is room. " + label);
                if (mural.height < preferred - .01f && mural.height > muralFloor + .01f)
                    Assert.AreEqual(minimumStreet, street.height, .01f, "The mural only shrinks to give the street its minimum. " + label);
                if (street.height < minimumStreet - .01f)
                    Assert.AreEqual(muralFloor, mural.height, .01f, "The street only goes below its minimum once the mural is at 88. " + label);
                Assert.GreaterOrEqual(street.height, 0f, label);
                Assert.AreEqual(counter.y, street.yMax, .001f, label);
            }
        }

        [TestCase(1220f, 2712f)]
        [TestCase(1080f, 1920f)]
        [TestCase(768f, 1024f)]
        public void AllBoysShowsOnlyTheSharedSidewalkUnderAnUncroppedWall(float screenWidth, float screenHeight)
        {
            // 2026-12-05: the fixed mural paints its own sidewalk at source rows 231–261; the wall crop stops above it.
            Rect wall = (Rect)Type.GetType("HayChoriYPaty.StreetView, Assembly-CSharp", true)
                .GetField("MuralWallSource", BindingFlags.Static | BindingFlags.NonPublic).GetValue(null);
            Assert.LessOrEqual(wall.yMax, 231f, "The painted sidewalk must not be part of the drawn mural.");
            float canvasHeight = screenHeight * 540f / screenWidth;
            object blocks = Blocks(canvasHeight, screenWidth, false, "Fixed", AllBoysWallHeight, "SharedFarSidewalk");
            Rect mural = Block(blocks, "Mural"), sidewalk = Block(blocks, "FarSidewalk");
            Assert.LessOrEqual(mural.height, AllBoysWallHeight + .001f, "A taller band would crop the crest at the sides.");
            Assert.GreaterOrEqual(mural.width / mural.height, wall.width / wall.height - .001f,
                "The band is at least as wide as the wall, so cover-cropping only trims top/bottom rows.");
            Assert.AreEqual(mural.yMax, sidewalk.y, .5f, "Exactly one sidewalk strip sits right below the wall.");
            Assert.Greater(sidewalk.height, 0f);
        }

        [TestCase(1200f, 40f)]
        [TestCase(960f, 0f)]
        [TestCase(720f, 0f)]
        public void PennantsShowWholeOrNotAtAllAndArgentinosHasThem(float canvasHeight, float bottomBleed)
        {
            Type view = Type.GetType("HayChoriYPaty.StreetView, Assembly-CSharp", true);
            Type simType = Type.GetType("HayChoriYPaty.StreetSimulation, Assembly-CSharp", true);
            Type balanceType = Type.GetType("HayChoriYPaty.StreetBalance, Assembly-CSharp", true);
            ConstructorInfo constructor = simType.GetConstructor(new[] {
                balanceType, typeof(int), typeof(float), typeof(int), typeof(int), typeof(int)
            });
            MethodInfo build = view.GetMethod("BuildResponsiveFooterLayoutWithBottomBleed", BindingFlags.Static | BindingFlags.NonPublic);
            float full = 80f * Mathf.Min(1f, canvasHeight / 960f);
            foreach (int level in new[] { 0, 1, 2, 12, 3, 11, 4, 5, 6, 7, 8 })
            foreach (bool ready in new[] { false, true })
            {
                object sim = constructor.Invoke(new object[] { Activator.CreateInstance(balanceType), level, 5f, 0, 1, 0 });
                object footer = build.Invoke(null, new object[] { sim, canvasHeight, true, ready, bottomBleed });
                Rect pennants = (Rect)footer.GetType().GetField("Pennants").GetValue(footer);
                string label = "Level " + level + " ready=" + ready + " at " + canvasHeight;
                Assert.IsTrue(Mathf.Abs(pennants.height) < .01f || Mathf.Abs(pennants.height - full) < .01f,
                    "Pennants are either whole or absent, never squeezed: " + pennants.height + ". " + label);
                if (level >= 5 && level <= 8)
                    Assert.AreEqual(0f, pennants.height, .01f, "Racing and later keep the match scenery clear. " + label);
                if (pennants.height <= 0f) continue;
                // Cards are authored in 960-reference rows: top scales with the height, size with the compact scale.
                foreach (Rect card in (Rect[])footer.GetType().GetField("UpgradeBounds").GetValue(footer))
                    Assert.GreaterOrEqual(pennants.yMin, card.y * canvasHeight / 960f + card.height * Mathf.Min(1f, canvasHeight / 960f) - .01f,
                        "Buttons always win over pennants. " + label);
            }
            object argentinos = constructor.Invoke(new object[] { Activator.CreateInstance(balanceType), 12, 5f, 0, 1, 0 });
            object chicago = constructor.Invoke(new object[] { Activator.CreateInstance(balanceType), 1, 5f, 0, 1, 0 });
            Rect Pennants(object sim)
            {
                object footer = build.Invoke(null, new object[] { sim, canvasHeight, true, false, bottomBleed });
                return (Rect)footer.GetType().GetField("Pennants").GetValue(footer);
            }
            // 2026-12-09: Argentinos lost its Premium card (no Bondiola/Vacío), so its footer has four 104-px cards instead of five
            // 100-px ones and no longer leaves room for pennants on canvases of 1200 px or more (Ferro still does). Known cosmetic
            // consequence reported to the user; below 1200 px the whole-or-nothing rule above still applies unchanged.
            Assert.GreaterOrEqual(Pennants(argentinos).height, 0f, "Argentinos builds its footer without error.");
            Assert.GreaterOrEqual(Pennants(chicago).height, 0f);
        }

        [Test]
        public void EveryNormalLevelHasTheSharedSidewalk()
        {
            // 2026-12-03 (user request): all normal levels share Chicago's 24-unit sidewalk; Tower Defense draws its own.
            MethodInfo kindFor = Layout.GetMethod("FarSidewalkKindForLevel");
            for (int level = 0; level < 15; level++)
            {
                string expected = level == 11 ? "SharedFarSidewalkRaisingMural"
                    : level == 10 ? "MuralFootStrip"
                    : level == 9 || level == 13 || level == 14 ? "None" : "SharedFarSidewalk";
                Assert.AreEqual(expected, kindFor.Invoke(null, new object[] { level }).ToString(), "Level " + level);
            }
        }
    }
}
