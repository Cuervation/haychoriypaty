using UnityEngine;

namespace HayChoriYPaty
{
    /// <summary>All Boys is the spatial root. Club art never controls gameplay geometry.</summary>
    public static class StreetSceneLayout
    {
        public const float Width = 540f, Height = 960f;
        public const float WorkerServiceY = 400f;
        public const float CustomerHeight = 76f, CustomerHiddenLegHeight = 32f;
        public const float FarSidewalkHeight = 24f;
        public const float MuralSidewalkMaxScreenPixels = 25f;
        public const float FerroMuralSidewalkMaxScreenPixels = MuralSidewalkMaxScreenPixels;
        public static readonly Vector2 ReferenceBackdropSize = new Vector2(940, 1673);
        public static readonly Vector2 FerroBackdropSize = new Vector2(941, 1672);
        public static readonly Vector2 LosRedondosBackdropSize = new Vector2(941, 1672);
        public static readonly Rect CounterSource = new Rect(0, 548, 940, 108);
        public static readonly Rect MuralBounds = new Rect(0, 0, Width, 118);

        public static float SourceY(float sourceY, float canvasHeight)
        {
            float scale = Mathf.Max(Width / ReferenceBackdropSize.x, canvasHeight / ReferenceBackdropSize.y);
            return (canvasHeight - ReferenceBackdropSize.y * scale) * .5f + sourceY * scale;
        }
        /// <summary>Uniform scale of the root plate: width-bound below 16:9, height-bound above.</summary>
        public static float BackdropScale(float canvasHeight) =>
            Mathf.Max(Width / ReferenceBackdropSize.x, canvasHeight / ReferenceBackdropSize.y);

        /// <summary>
        /// From 16:9 up the counter is where the plate puts it. Below 16:9 the plate is width-bound and would leave
        /// the counter too high for the kitchen, which scales with the height; keep its front edge where the kitchen
        /// expects it (proportional to 16:9) and its own height whole.
        /// </summary>
        public static float CounterTop(float canvasHeight)
        {
            if (canvasHeight >= Height) return SourceY(CounterSource.y, canvasHeight);
            return SourceY(CounterSource.yMax, Height) * canvasHeight / Height - CounterHeight(canvasHeight);
        }
        public static float CounterHeight(float canvasHeight) => CounterSource.height * BackdropScale(canvasHeight);

        /// <summary>The mural never shrinks below this (keeps Racing's banner whole) unless there is not even that.</summary>
        public const float MuralMinimumHeight = 88f;
        /// <summary>Mirrors StreetView's order bubble: its tail sits this far above the customer's feet anchor.</summary>
        public const float OrderBubbleTailGap = 68f;
        /// <summary>Mirrors StreetView's tallest order bubble: two lines plus the "•••" footer.</summary>
        public const float OrderBubbleMaxHeight = 88f;

        /// <summary>
        /// Street needed above the counter for the front row and the second row with its order bubble
        /// (the same top StreetView.TopProjectedOrderBubbleY reports for the second row).
        /// </summary>
        public static float StreetMinimumHeight(float verticalScale) =>
            (CustomerHeight - CustomerHiddenLegHeight)
            + (StreetSimulation.QueueRowSpacing + OrderBubbleTailGap - CustomerHeight) * verticalScale
            + Mathf.Min(OrderBubbleMaxHeight, StreetSimulation.QueueRowSpacing * verticalScale);

        /// <summary>
        /// Height of a mural that must always be shown whole (San Lorenzo). It keeps its natural full-width height while
        /// that leaves, above the counter, at least the 16:9 gap scaled to this canvas; on shorter canvases (tablets) it
        /// shrinks proportionally so it never reaches the counter. Its width shrinks with it and the caller fills the sides.
        /// </summary>
        public static float FitWholeMuralHeight(float canvasHeight, float naturalHeight)
        {
            if (naturalHeight <= 0f || canvasHeight <= 0f) return 0f;
            float gap = Mathf.Max(0f, CounterTop(Height) - naturalHeight) * canvasHeight / Height;
            return Mathf.Clamp(CounterTop(canvasHeight) - gap, 0f, naturalHeight);
        }

        /// <summary>Row (0–1 from the top) where the wall of San Lorenzo's neighborhood plate meets its sidewalk.</summary>
        public const float SanLorenzoBackdropWallFoot = 515f / 1774f;

        /// <summary>
        /// Source rect (texture pixels, top origin) of a neighborhood plate that fills a full-width mural band behind a
        /// narrower mural: full plate width, the band's aspect, ending at the plate's wall foot so both walls share a base.
        /// </summary>
        public static Rect MuralSideFillSource(Vector2 textureSize, Rect band, float wallFootNormalized)
        {
            if (textureSize.x <= 0f || textureSize.y <= 0f || band.width <= 0f || band.height <= 0f) return Rect.zero;
            float height = Mathf.Min(textureSize.y, textureSize.x * band.height / band.width);
            float bottom = Mathf.Clamp(wallFootNormalized * textureSize.y, height, textureSize.y);
            return new Rect(0f, bottom - height, textureSize.x, height);
        }

        /// <summary>
        /// Mural below the HUD, sized by priority: the street gives up space first down to its minimum, then the
        /// mural down to <see cref="MuralMinimumHeight"/>; past that the street goes below its minimum. Never the counter.
        /// </summary>
        public static Rect MuralBand(float canvasHeight, float hudBottom, float preferredHeight, float streetReserve)
        {
            float available = Mathf.Max(0f, CounterTop(canvasHeight) - hudBottom - streetReserve);
            float streetFirst = available - StreetMinimumHeight(canvasHeight / Height);
            float height = Mathf.Min(preferredHeight, Mathf.Max(Mathf.Min(MuralMinimumHeight, available), streetFirst));
            return new Rect(0f, hudBottom, Width, Mathf.Max(0f, height));
        }

        public static Rect ThemedMuralBand(float canvasHeight, float verticalScale, float hudBottom,
            float naturalHeight, float streetReserve) =>
            MuralBand(canvasHeight, hudBottom, Mathf.Max(MuralBounds.height * verticalScale, naturalHeight), streetReserve);

        /// <summary>Active cooks keep the authored 118-unit band, scaled; never the club art's natural height.</summary>
        public static Rect ActiveMuralBand(float canvasHeight, float verticalScale, float hudBottom) =>
            MuralBand(canvasHeight, hudBottom, MuralBounds.height * verticalScale, 0f);

        /// <summary>Bottom of the "La cuna del aliento" banner in the Racing art, as a fraction of its height.</summary>
        public const float RacingBannerBottom = .2725f;

        /// <summary>Vertical cover crop that stays centred unless that would cut <paramref name="keepRow"/> (top-origin pixels).</summary>
        public static Rect CoverKeepingRow(Rect source, float destinationAspect, float keepRow)
        {
            if (source.width <= 0f || source.height <= 0f || destinationAspect <= 0f ||
                source.width / source.height >= destinationAspect) return source;
            float height = source.width / destinationAspect;
            float top = Mathf.Max(source.y + (source.height - height) * .5f, keepRow - height);
            return new Rect(source.x, Mathf.Clamp(top, source.y, source.yMax - height), source.width, height);
        }

        public static readonly Rect CleanCounterSideSource = new Rect(0f, 548f, 470f, 608f);
        public static readonly Rect BakedSideTableSource = new Rect(470f, 548f, 470f, 608f);
        public static Rect ProjectSourceRect(Rect source, float canvasHeight)
        {
            Rect background = BackgroundBounds(canvasHeight);
            float scale = background.width / ReferenceBackdropSize.x;
            return new Rect(background.x + source.x * scale, background.y + source.y * scale,
                source.width * scale, source.height * scale);
        }

        /// <summary>Project the single baked full-screen counter into the controls' top-origin safe viewport.</summary>
        public static float CounterTopInViewport(float screenWidth, float screenHeight, Rect viewport)
        {
            if (screenWidth <= 0f || viewport.width <= 0f) return CounterTop(Height);
            float fullScale = screenWidth / Width;
            float safeScale = viewport.width / Width;
            float fullCanvasHeight = screenHeight / fullScale;
            float physicalCounterTop = CounterTop(fullCanvasHeight) * fullScale;
            return Mathf.Clamp((physicalCounterTop - viewport.y) / safeScale, 0f,
                viewport.height / safeScale);
        }

        public static float CounterFrontBottom(float canvasHeight) => CounterTop(canvasHeight) + CounterHeight(canvasHeight);
        public static Rect BackgroundBounds(float canvasHeight)
        {
            float scale = Mathf.Max(Width / ReferenceBackdropSize.x, canvasHeight / ReferenceBackdropSize.y);
            Vector2 size = ReferenceBackdropSize * scale;
            return new Rect((Width - size.x) * .5f, (canvasHeight - size.y) * .5f, size.x, size.y);
        }
        /// <summary>Replace the bottom strip of the old mural with the sidewalk, without scaling the mural.</summary>
        public static Rect RaiseMuralForFarSidewalk(Rect muralBounds) => muralBounds.height <= 0f ? muralBounds
            : new Rect(muralBounds.x, muralBounds.y - FarSidewalkHeight, muralBounds.width, muralBounds.height);

        /// <summary>The far-side sidewalk used in Tower Defense, immediately below the mural.</summary>
        public static Rect FarSidewalkBounds(Rect muralBounds)
        {
            if (muralBounds.width <= 0f || muralBounds.height <= 0f) return Rect.zero;
            return new Rect(muralBounds.x, muralBounds.yMax, muralBounds.width, FarSidewalkHeight);
        }

        public static Rect FarSidewalkSource(Vector2 textureSize)
        {
            float sy = textureSize.y / ReferenceBackdropSize.y;
            return new Rect(0f, 150f * sy, textureSize.x, 30f * sy);
        }

        /// <summary>Returns a reusable band of tiled pavement, excluding the baked cream footer.</summary>
        public static Rect PavementContinuationSource(Vector2 textureSize)
        {
            float sy = textureSize.y / ReferenceBackdropSize.y;
            // Use a grout-free interior (source rows 935–1055), clear of both nearby joints and their filter taps.
            return new Rect(0f, 935f * sy, textureSize.x, 120f * sy);
        }
        public static float PavementContinuationTileHeight(float canvasHeight, Vector2 textureSize)
        {
            // Fit the clean crop to the active-cook extension, avoiding a second repeated grout joint.
            float verticalScale = canvasHeight / Height;
            return (StreetKitchenLayout.ActivePlayfieldBottom - StreetKitchenLayout.TiledPlayfieldBottom) * verticalScale;
        }
        /// <summary>Covers the baked edge with at least four logical units of floor overlap.</summary>
        public static float PavementContinuationOverlap(float screenWidth)
        {
            return screenWidth > 0f ? Mathf.Max(4f, 4f * Width / screenWidth) : 0f;
        }
        public static Rect CounterBounds(float canvasHeight)
        {
            Rect background = BackgroundBounds(canvasHeight);
            return new Rect(background.x, CounterTop(canvasHeight), background.width,
                CounterFrontBottom(canvasHeight) - CounterTop(canvasHeight));
        }
        /// <summary>One thin mural-foot sidewalk strip, attached to the mural and capped in rendered pixels.</summary>
        private static Rect MuralSidewalkBounds(Rect muralBounds, float screenWidth)
        {
            if (muralBounds.width <= 0f || screenWidth <= 0f) return Rect.zero;
            float widthScale = screenWidth / Width;
            float logicalHeight = MuralSidewalkMaxScreenPixels / widthScale;
            return new Rect(muralBounds.x, muralBounds.yMax, muralBounds.width, logicalHeight);
        }
        /// <summary>One very thin Ferro sidewalk strip attached to the mural.</summary>
        public static Rect FerroMuralSidewalkBounds(Rect muralBounds, float screenWidth)
        {
            return MuralSidewalkBounds(muralBounds, screenWidth);
        }
        /// <summary>Only the Ferro wall-foot tile and a single curb edge; excludes the broad road crop.</summary>
        public static Rect FerroMuralSidewalkSource(Vector2 textureSize)
        {
            float scale = textureSize.y / FerroBackdropSize.y;
            return new Rect(0f, 775f * scale, textureSize.x, 75f * scale);
        }
        /// <summary>One original Los Redondos tile-and-curb slice in top-origin texture pixels.</summary>
        public static Rect LosRedondosMuralSidewalkBounds(Rect muralBounds, float screenWidth)
        {
            return MuralSidewalkBounds(muralBounds, screenWidth);
        }
        /// <summary>Original Los Redondos tiled sidewalk ending at a single curb, without the roadway.</summary>
        public static Rect LosRedondosMuralSidewalkSource(Vector2 textureSize)
        {
            float scale = textureSize.y / LosRedondosBackdropSize.y;
            return new Rect(0f, 680f * scale, textureSize.x, 130f * scale);
        }
        public static float CustomerOffset(float counterTop, float verticalScale)
        {
            float originalFrontFeet = (StreetSimulation.FrontQueueY - CustomerHeight) * verticalScale + CustomerHeight;
            return (counterTop + CustomerHiddenLegHeight - originalFrontFeet) / verticalScale;
        }
        public static Rect PlayerZone => new Rect(0, WorkerServiceY, Width, 700f - WorkerServiceY);

        /// <summary>Which mural art fills the band below the HUD.</summary>
        public enum MuralKind { None, Fixed, Themed }

        /// <summary>
        /// Strip under the mural: <see cref="SharedFarSidewalk"/> reserves it above the counter,
        /// <see cref="SharedFarSidewalkRaisingMural"/> lifts the mural instead (Huracán), and
        /// <see cref="MuralFootStrip"/> is the legacy thin pixel-capped strip, now only reported for Los Redondos (TD).
        /// </summary>
        public enum FarSidewalkKind { None, SharedFarSidewalk, SharedFarSidewalkRaisingMural, MuralFootStrip }

        public static FarSidewalkKind FarSidewalkKindForLevel(int levelId)
        {
            if (levelId == StreetSimulation.HuracanBonusLevelId) return FarSidewalkKind.SharedFarSidewalkRaisingMural;
            // Tower Defense levels draw their own 24-unit far sidewalk (DrawTowerDefenseSceneLayers); ID10 keeps its legacy kind.
            if (levelId == StreetSimulation.LosRedondosTowerDefenseCampaignLevelId) return FarSidewalkKind.MuralFootStrip;
            if (levelId == StreetSimulation.TowerDefenseCampaignLevelId ||
                levelId == StreetSimulation.LaRengaTowerDefenseCampaignLevelId ||
                levelId == StreetSimulation.PeregrinacionTowerDefenseCampaignLevelId) return FarSidewalkKind.None;
            // 2026-12-03 (user request): every normal level gets the same 24-unit sidewalk as Chicago, Vélez and Racing
            // (54 px on a 1220-wide phone, scaling with the screen), replacing Ferro/River's thin strip and the levels without one.
            return levelId >= 0 && levelId < StreetSimulation.LevelNames.Length ? FarSidewalkKind.SharedFarSidewalk : FarSidewalkKind.None;
        }

        /// <summary>Gameplay screen split top to bottom, in the full-screen logical canvas the backdrop uses.</summary>
        public struct ScreenBlocks
        {
            public Rect Background, Hud, Mural, FarSidewalk, Street, Counter, Kitchen, Footer;
            /// <summary>
            /// Where the three horizontal pieces of the root backdrop are drawn: street (source rows above
            /// the counter), counter (<see cref="CounterSource"/>) and kitchen floor (rows below it).
            /// </summary>
            public Rect BackdropStreet, BackdropCounter, BackdropKitchen;
        }

        /// <summary>A run of root-backdrop source rows (reference pixels) and the canvas rows it is drawn into.</summary>
        public struct BackdropRowSpan
        {
            public float SourceTop, SourceBottom, CanvasTop, CanvasBottom;
        }

        /// <summary>Maps a top-origin row of the root backdrop (reference pixels) to the canvas through its three pieces.</summary>
        public static float BackdropRowToCanvas(float sourceRow, ScreenBlocks blocks)
        {
            if (sourceRow <= CounterSource.y)
                return Mathf.LerpUnclamped(blocks.BackdropStreet.y, blocks.BackdropStreet.yMax, sourceRow / CounterSource.y);
            if (sourceRow <= CounterSource.yMax)
                return Mathf.LerpUnclamped(blocks.BackdropCounter.y, blocks.BackdropCounter.yMax,
                    (sourceRow - CounterSource.y) / CounterSource.height);
            return Mathf.LerpUnclamped(blocks.BackdropKitchen.y, blocks.BackdropKitchen.yMax,
                (sourceRow - CounterSource.yMax) / (ReferenceBackdropSize.y - CounterSource.yMax));
        }

        /// <summary>
        /// Splits source rows <paramref name="sourceTop"/>–<paramref name="sourceBottom"/> at the piece edges so each
        /// span is drawn with its own piece's scale. Shared edges map to the same canvas row, so the pieces never leave a seam.
        /// </summary>
        public static int SplitBackdropRows(float sourceTop, float sourceBottom, ScreenBlocks blocks, BackdropRowSpan[] spans)
        {
            int count = 0;
            for (int piece = 0; piece < 3 && count < spans.Length; piece++)
            {
                float pieceTop = piece == 0 ? 0f : piece == 1 ? CounterSource.y : CounterSource.yMax;
                float pieceBottom = piece == 0 ? CounterSource.y : piece == 1 ? CounterSource.yMax : ReferenceBackdropSize.y;
                float top = Mathf.Max(sourceTop, pieceTop), bottom = Mathf.Min(sourceBottom, pieceBottom);
                if (bottom <= top) continue;
                spans[count++] = new BackdropRowSpan
                {
                    SourceTop = top, SourceBottom = bottom,
                    CanvasTop = BackdropRowToCanvas(top, blocks), CanvasBottom = BackdropRowToCanvas(bottom, blocks)
                };
            }
            return count;
        }

        /// <summary>
        /// Single source for the gameplay blocks: HUD, mural, sidewalk, street, counter, kitchen and footer.
        /// Reproduces the pre-existing formulas; the street is whatever is left between sidewalk and counter.
        /// </summary>
        public static ScreenBlocks GameplayBlocks(float canvasHeight, float screenWidth, float hudBottom,
            bool activeCooks, MuralKind mural, float muralNaturalHeight, FarSidewalkKind sidewalk)
        {
            float verticalScale = canvasHeight / Height;
            // The shared sidewalk is reserved above the street; Ferro's thin foot strip overlays the street instead.
            float reserve = sidewalk == FarSidewalkKind.SharedFarSidewalk ? FarSidewalkHeight : 0f;
            float authoredMural = MuralBounds.height * verticalScale;
            Rect muralBand = Rect.zero;
            if (mural == MuralKind.Fixed)
            {
                // 2026-12-05: under the shared sidewalk the fixed mural shows its wall only; never taller than that
                // wall's natural height, so it is not cropped at the sides (All Boys' crest) nor stretched.
                float preferred = sidewalk == FarSidewalkKind.SharedFarSidewalk && muralNaturalHeight > 0f
                    ? Mathf.Min(authoredMural, muralNaturalHeight) : authoredMural;
                muralBand = MuralBand(canvasHeight, hudBottom, preferred, reserve);
            }
            else if (mural == MuralKind.Themed)
            {
                muralBand = MuralBand(canvasHeight, hudBottom,
                    activeCooks ? authoredMural : Mathf.Max(authoredMural, muralNaturalHeight), reserve);
                if (sidewalk == FarSidewalkKind.SharedFarSidewalkRaisingMural)
                    muralBand = RaiseMuralForFarSidewalk(muralBand);
            }

            Rect farSidewalk = sidewalk == FarSidewalkKind.None ? Rect.zero
                : sidewalk == FarSidewalkKind.MuralFootStrip ? MuralSidewalkBounds(muralBand, screenWidth)
                : FarSidewalkBounds(muralBand);

            Rect background = BackgroundBounds(canvasHeight);
            Rect counter = CounterBounds(canvasHeight);
            float streetTop = Mathf.Max(hudBottom, muralBand.yMax, farSidewalk.yMax);
            float kitchenBottom = (activeCooks ? StreetKitchenLayout.ActivePlayfieldBottom
                : StreetKitchenLayout.TiledPlayfieldBottom) * verticalScale;
            return new ScreenBlocks
            {
                Background = background,
                // The counter piece keeps its proportion and CounterTop; the street piece ends there.
                BackdropStreet = Rect.MinMaxRect(background.x, background.y, background.xMax, counter.y),
                BackdropCounter = counter,
                BackdropKitchen = Rect.MinMaxRect(background.x, counter.yMax, background.xMax, background.yMax),
                Hud = new Rect(0f, 0f, Width, hudBottom),
                Mural = muralBand,
                FarSidewalk = farSidewalk,
                Street = new Rect(0f, streetTop, Width, Mathf.Max(0f, counter.y - streetTop)),
                Counter = counter,
                Kitchen = new Rect(0f, counter.yMax, Width, Mathf.Max(0f, kitchenBottom - counter.yMax)),
                Footer = new Rect(0f, kitchenBottom, Width, Mathf.Max(0f, canvasHeight - kitchenBottom))
            };
        }
    }
}
