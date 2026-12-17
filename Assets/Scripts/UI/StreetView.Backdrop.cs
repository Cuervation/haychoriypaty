using System.Collections;
using UnityEngine;

namespace HayChoriYPaty
{
    // Fondos, murales y banderines de partida. Extraído de StreetView.cs sin cambios de lógica.
    public sealed partial class StreetView
    {
        private void DrawGameplayScreenFill(bool sceneryOnly = false)
        {
            // SafeArea is for controls, not a clipping boundary for scenery.
            // Paint behind the camera/cutout and navigation insets before the safe canvas.
            Matrix4x4 previous = GUI.matrix;
            Color color = GUI.color;
            float scale = Screen.width / W;
            float fullHeight = Screen.height / scale;
            Rect viewport = CanvasViewport(new Vector2(Screen.width, Screen.height), Screen.safeArea);
            float canvasHeight = CanvasLogicalHeight(viewport);
            float bottomBleed = SafeAreaBottomInsetLogical(viewport, Screen.height);
            Rect pennantArtBounds = sceneryOnly ? Rect.zero : FooterPennantRenderBounds(
                CurrentResponsiveFooter(game.Sim, canvasHeight, bottomBleed).Pennants, canvasHeight, bottomBleed);
            try
            {
                GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1));
                GUI.color = Color.white;
                DrawBackdropLayers(fullHeight, fullHeight / H, viewport, pennantArtBounds, sceneryOnly);
            }
            finally { GUI.matrix = previous; GUI.color = color; }
        }
        private static Rect FooterPennantRenderBounds(Rect layoutBounds, float safeCanvasHeight, float bottomBleed)
        {
            // A zero slot means the playfield/footer has no safe pennant band at this aspect.
            // Do not fake one behind the cards: that hides fabric and makes the block spacing lie.
            return layoutBounds.height > 1f ? layoutBounds : Rect.zero;
        }
        private Texture2D CurrentGameplayBackdrop()
        {
            if (game == null || game.Sim == null) return backdrop;
            if (VisualLevelIndex == RiverVisualLevelIndex) return riverHeaderExtension != null ? riverHeaderExtension : backdrop;
            if (game.Sim.LevelIndex == 1 && chicagoBackground != null) return chicagoBackground;
            if (game.Sim.LevelIndex == 2 && velezBackground != null) return velezBackground;
            if (game.Sim.LevelIndex == 3 && ferroBackground != null) return ferroBackground;
            if (game.Sim.LevelIndex == 4 && independienteBackground != null) return independienteBackground;
            if (game.Sim.LevelIndex == 5 && racingBackground != null) return racingBackground;
            if (game.Sim.LevelIndex == 6 && sanLorenzoBackground != null) return sanLorenzoBackground;
            if (game.Sim.LevelIndex == 8 && bocaBackground != null) return bocaBackground;
            if (game.Sim.LevelIndex == 9 && camionerosBackground != null) return camionerosBackground;
            if (game.Sim.LevelIndex == 10 && losRedondosBackground != null) return losRedondosBackground;
            return backdrop;
        }
        private void DrawBackdropLayers(float canvasHeight, float verticalScale, Rect safeViewport, Rect safePennants, bool sceneryOnly)
        {
            int levelId = VisualLevelIndex;
            ClubVisualTheme theme = ClubVisualTheme.ForLevel(levelId);
            StreetSceneLayout.FarSidewalkKind sidewalk = AvailableFarSidewalk(levelId);
            StreetSceneLayout.ScreenBlocks blocks = CurrentGameplayBlocks(canvasHeight, sidewalk,
                out StreetSceneLayout.MuralKind muralKind, out Rect muralSource);
            // The root public ground/counter/operator floor is invariant; only scenery is themed.
            Color previous = GUI.color;
            GUI.color = theme.SceneryTint;
            // Street, counter and kitchen floor are three pieces of the same root plate.
            if (backdrop != null)
                DrawBackdropRows(backdrop, new Rect(Vector2.zero, StreetSceneLayout.ReferenceBackdropSize), 0f, blocks, false);
            GUI.color = previous;
            if (game != null && game.Sim != null && game.Sim.UsesActiveCooks && backdrop != null)
            {
                // The wide root plate contains an obsolete condiment table on its right edge.
                // Reuse its clean opposite counter/floor edge, not a new or repainted asset.
                DrawBackdropRows(backdrop, StreetSceneLayout.CleanCounterSideSource,
                    StreetSceneLayout.BakedSideTableSource.x, blocks, true);
            }
            DrawGameplayMural(muralKind, blocks.Mural, muralSource, sidewalk != StreetSceneLayout.FarSidewalkKind.None);
            if (sidewalk == StreetSceneLayout.FarSidewalkKind.MuralFootStrip)
                DrawMuralFootSidewalk(blocks.FarSidewalk);
            else if (sidewalk != StreetSceneLayout.FarSidewalkKind.None)
                DrawRawCover(blocks.FarSidewalk, backdrop,
                    StreetSceneLayout.FarSidewalkSource(new Vector2(backdrop.width, backdrop.height)));
            if (sceneryOnly)
            {
                if (backdrop == null) return;
                // Continue the original pavement in one uninterrupted projection, without the baked footer.
                // Start below the counter and table in the original artwork; keep horizontal grout aligned.
                const float floorStart = 825f, floorEnd = 1154f;
                Rect floor = StreetSceneLayout.BackgroundBounds(canvasHeight);
                float top = StreetSceneLayout.BackdropRowToCanvas(floorStart, blocks);
                float sy = backdrop.height / StreetSceneLayout.ReferenceBackdropSize.y;
                GUI.color = theme.SceneryTint;
                DrawRaw(new Rect(floor.x, top, floor.width, canvasHeight - top), backdrop,
                    new Rect(0, floorStart * sy, backdrop.width, (floorEnd - floorStart) * sy), true, false);
                GUI.color = previous;
            }
            else DrawClubPennants(canvasHeight, verticalScale, safeViewport, safePennants);
        }

        private readonly StreetSceneLayout.BackdropRowSpan[] backdropRowSpans = new StreetSceneLayout.BackdropRowSpan[3];
        private const float BackdropPieceOverlapPixels = 2f;

        /// <summary>
        /// Draws root-plate rows (reference pixels) through the street/counter/kitchen pieces, each span with its own
        /// vertical scale. Destination rows are the same source rows; columns start at <paramref name="destinationX"/>.
        /// </summary>
        private void DrawBackdropRows(Texture2D texture, Rect referenceSource, float destinationX,
            StreetSceneLayout.ScreenBlocks blocks, bool flip)
        {
            Vector2 reference = StreetSceneLayout.ReferenceBackdropSize;
            float scaleX = blocks.Background.width / reference.x;
            float left = blocks.Background.x + destinationX * scaleX;
            float right = left + referenceSource.width * scaleX;
            float pixelsX = texture.width / reference.x, pixelsY = texture.height / reference.y;
            int count = StreetSceneLayout.SplitBackdropRows(referenceSource.y, referenceSource.yMax, blocks, backdropRowSpans);
            Rect pixelSource = new Rect(referenceSource.x * pixelsX, referenceSource.y * pixelsY,
                referenceSource.width * pixelsX, referenceSource.height * pixelsY);
            // Each piece draws the whole source with its own vertical scale and is clipped to its rows. Drawing
            // sub-rects instead lets IMGUI align each quad to the pixel grid on its own (a 1 px shift) and soften
            // its edges (a visible line). Clips overlap a little; the next piece is drawn on top.
            float overlap = Screen.width > 0 ? BackdropPieceOverlapPixels * W / Screen.width : 0f;
            for (int i = 0; i < count; i++)
            {
                StreetSceneLayout.BackdropRowSpan span = backdropRowSpans[i];
                float sourceRows = span.SourceBottom - span.SourceTop;
                if (sourceRows <= 0f) continue;
                float rowScale = (span.CanvasBottom - span.CanvasTop) / sourceRows;
                float quadTop = span.CanvasTop - (span.SourceTop - referenceSource.y) * rowScale;
                float clipBottom = i < count - 1
                    ? Mathf.Min(span.CanvasBottom + overlap, backdropRowSpans[i + 1].CanvasBottom)
                    : span.CanvasBottom;
                Rect clip = Rect.MinMaxRect(left, span.CanvasTop, right, clipBottom);
                if (clip.height <= 0f) continue;
                GUI.BeginClip(clip);
                try
                {
                    Rect quad = new Rect(0f, quadTop - clip.y, right - left, referenceSource.height * rowScale);
                    if (!flip && referenceSource == new Rect(Vector2.zero, reference))
                        GUI.DrawTexture(quad, texture, ScaleMode.StretchToFill, true);
                    else
                        DrawRaw(quad, texture, pixelSource, true, flip);
                }
                finally { GUI.EndClip(); }
            }
        }

        /// <summary>The level's sidewalk strip, only when the art it is cut from is loaded.</summary>
        private StreetSceneLayout.FarSidewalkKind AvailableFarSidewalk(int levelId)
        {
            StreetSceneLayout.FarSidewalkKind kind = StreetSceneLayout.FarSidewalkKindForLevel(levelId);
            if (kind == StreetSceneLayout.FarSidewalkKind.MuralFootStrip)
                return MuralFootSidewalkTexture(levelId) != null && Screen.width > 0 ? kind
                    : StreetSceneLayout.FarSidewalkKind.None;
            return kind == StreetSceneLayout.FarSidewalkKind.None || backdrop != null ? kind
                : StreetSceneLayout.FarSidewalkKind.None;
        }

        private Texture2D MuralFootSidewalkTexture(int levelId) =>
            levelId == 3 ? ferroBackground : levelId == 10 || levelId == RiverVisualLevelIndex ? losRedondosBackground : null;

        private StreetSceneLayout.ScreenBlocks CurrentGameplayBlocks(float canvasHeight,
            StreetSceneLayout.FarSidewalkKind sidewalk, out StreetSceneLayout.MuralKind muralKind, out Rect muralSource)
        {
            ClubVisualTheme theme = ClubVisualTheme.ForLevel(VisualLevelIndex);
            muralKind = PrepareGameplayMural(theme, out muralSource, out float naturalHeight);
            bool activeCooks = game != null && game.Sim != null && game.Sim.UsesActiveCooks;
            StreetSceneLayout.ScreenBlocks blocks = StreetSceneLayout.GameplayBlocks(canvasHeight, Screen.width, HudBar.yMax, activeCooks,
                muralKind, naturalHeight, sidewalk);
            // A mural that must always be whole: from the top edge, the HUD drawn over it and the street's customers in
            // front of the wall; nothing of the image is cropped. Natural full-width height on phones; on short canvases
            // (tablets) the band shrinks so the counter stays visible and DrawThemedMural centres the scaled image in it.
            if (muralKind == StreetSceneLayout.MuralKind.Themed && theme.MuralFitWhole && naturalHeight > 0f)
            {
                blocks.Mural = new Rect(0f, 0f, StreetSceneLayout.Width,
                    StreetSceneLayout.FitWholeMuralHeight(canvasHeight, naturalHeight));
                // The kerb strip that sat under the old band must not cut across the mural: it goes below it.
                if (blocks.FarSidewalk.height > 0f)
                    blocks.FarSidewalk = new Rect(0f, blocks.Mural.yMax, StreetSceneLayout.Width, blocks.FarSidewalk.height);
            }
            return blocks;
        }

        private void DrawMuralFootSidewalk(Rect destination)
        {
            int levelId = VisualLevelIndex;
            Texture2D texture = MuralFootSidewalkTexture(levelId);
            if (texture == null) return;
            Vector2 textureSize = new Vector2(texture.width, texture.height);
            Rect source = levelId == 3
                ? StreetSceneLayout.FerroMuralSidewalkSource(textureSize)
                : StreetSceneLayout.LosRedondosMuralSidewalkSource(textureSize);
            if (destination.width <= 0f || destination.height <= 0f || source.width <= 0f || source.height <= 0f) return;

            // Reuse only the original tile-and-curb crop at the mural foot, stretched to one thin strip,
            // rather than layering the broad curb-and-road crop over the shared ground.
            DrawRaw(destination, texture, source, true, false);
        }

        /// <summary>Loads the level's mural art and reports its kind, crop and natural height at full width.</summary>
        private StreetSceneLayout.MuralKind PrepareGameplayMural(ClubVisualTheme theme, out Rect source, out float naturalHeight)
        {
            source = Rect.zero;
            naturalHeight = 0f;
            if (string.IsNullOrEmpty(theme.MuralResource))
            {
                // Natural full-width height of the wall alone, so the band never crops the mural's sides.
                naturalHeight = W * MuralWallSource.height / MuralWallSource.width;
                return muralArt != null ? StreetSceneLayout.MuralKind.Fixed : StreetSceneLayout.MuralKind.None;
            }
            if (clubMuralResource != theme.MuralResource)
            {
                clubMuralResource = theme.MuralResource;
                clubMuralTexture = Resources.Load<Texture2D>(clubMuralResource);
            }
            if (clubMuralTexture == null) return StreetSceneLayout.MuralKind.None;
            Rect normalized = theme.MuralSource;
            source = new Rect(normalized.x * clubMuralTexture.width, normalized.y * clubMuralTexture.height,
                normalized.width * clubMuralTexture.width, normalized.height * clubMuralTexture.height);
            naturalHeight = W * source.height / Mathf.Max(1f, source.width);
            return StreetSceneLayout.MuralKind.Themed;
        }

        private void DrawGameplayMural(StreetSceneLayout.MuralKind kind, Rect band, Rect source, bool sidewalkBelow = false)
        {
            if (kind == StreetSceneLayout.MuralKind.Themed) DrawThemedMural(source, band);
            // With a sidewalk strip below, drop the fixed mural's own painted sidewalk.
            else if (kind == StreetSceneLayout.MuralKind.Fixed) DrawRawCover(band, muralArt, sidewalkBelow ? MuralWallSource : MuralSource);
        }

        private void DrawGameplayMuralInScreenSpace()
        {
            if (Screen.width <= 0 || Screen.height <= 0) return;

            Matrix4x4 previous = GUI.matrix;
            Color previousColor = GUI.color;
            float scale = Screen.width / W;
            float fullHeight = Screen.height / scale;
            try
            {
                GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1f));
                GUI.color = Color.white;
                // Same mural band as gameplay, but without a sidewalk reserve (unchanged riot behaviour).
                StreetSceneLayout.ScreenBlocks blocks = CurrentGameplayBlocks(fullHeight,
                    StreetSceneLayout.FarSidewalkKind.None, out StreetSceneLayout.MuralKind kind, out Rect source);
                DrawGameplayMural(kind, blocks.Mural, source);
            }
            finally { GUI.matrix = previous; GUI.color = previousColor; }
        }

        /// <summary>Draws the themed mural into the band chosen by <see cref="StreetSceneLayout.GameplayBlocks"/>.</summary>
        private void DrawThemedMural(Rect source, Rect band)
        {
            if (clubMuralTexture == null) return;
            if (ClubVisualTheme.ForLevel(VisualLevelIndex).MuralFitWhole)
            {
                // Whole image, no crop. When the band is shorter than the mural's full-width height (tablets) the image keeps its proportions, centred, between two whitewashed brick walls.
                Rect whole = new Rect(0f, 0f, clubMuralTexture.width, clubMuralTexture.height);
                float width = band.height * clubMuralTexture.width / Mathf.Max(1f, clubMuralTexture.height);
                if (width >= band.width - .5f)
                {
                    DrawRaw(band, clubMuralTexture, whole, true, false);
                    return;
                }
                DrawMuralSideWalls(band, (band.width - width) * .5f);
                DrawRaw(new Rect(band.x + (band.width - width) * .5f, band.y, width, band.height), clubMuralTexture, whole, true, false);
                return;
            }
            // Racing's banner sits low in its art: short bands (16:9, tablets) crop from the top instead of cutting it.
            if (VisualLevelIndex == 5 && band.height > 0f)
                source = StreetSceneLayout.CoverKeepingRow(source, band.width / band.height,
                    StreetSceneLayout.RacingBannerBottom * clubMuralTexture.height);
            // Draw an independent neighborhood continuation behind the HUD. Prefer the full
            // club backdrop when the cropped mural has no suitable matching pixels above it.
            Texture2D continuation = CurrentGameplayBackdrop();
            if (continuation != null && continuation != clubMuralTexture)
                DrawMuralHeaderFromBackdrop(continuation, band);
            else
                DrawMuralContinuation(clubMuralTexture, source, band);
            DrawRawCover(band, clubMuralTexture, source);
        }

        /// <summary>
        /// Brick walls on both sides of a shortened mural. Each keeps the mural's scale and is cut from its outer
        /// edge, so the wall reads the same on any aspect.
        /// </summary>
        private void DrawMuralSideWalls(Rect band, float side)
        {
            if (muralSideLeft == null) muralSideLeft = Resources.Load<Texture2D>("street-mural-side-lime-left-v1");
            if (muralSideRight == null) muralSideRight = Resources.Load<Texture2D>("street-mural-side-lime-right-v1");
            if (muralSideLeft == null || muralSideRight == null || band.height <= 0f) return;
            float leftPixels = Mathf.Min(muralSideLeft.width, side * muralSideLeft.height / band.height);
            float rightPixels = Mathf.Min(muralSideRight.width, side * muralSideRight.height / band.height);
            DrawRaw(new Rect(band.x, band.y, side, band.height), muralSideLeft,
                new Rect(muralSideLeft.width - leftPixels, 0f, leftPixels, muralSideLeft.height), true, false);
            DrawRaw(new Rect(band.xMax - side, band.y, side, band.height), muralSideRight,
                new Rect(0f, 0f, rightPixels, muralSideRight.height), true, false);
        }

        private static void DrawMuralHeaderFromBackdrop(Texture2D texture, Rect muralBand)
        {
            if (texture == null || muralBand.y <= 0f || muralBand.width <= 0f) return;
            float extensionHeight = Mathf.Min(muralBand.y, HudBar.yMax);
            float sourceHeight = texture.width * extensionHeight / muralBand.width;
            if (sourceHeight > texture.height)
            {
                sourceHeight = texture.height;
                extensionHeight = sourceHeight * muralBand.width / texture.width;
            }
            Rect source = new Rect(0f, 0f, texture.width, sourceHeight);
            Rect destination = new Rect(muralBand.x, muralBand.y - extensionHeight,
                muralBand.width, extensionHeight);
            DrawRaw(destination, texture, source, true, false);
        }

        private static void DrawMuralContinuation(Texture2D texture, Rect muralSource, Rect muralBand)
        {
            if (texture == null || muralBand.y <= 0f || muralBand.width <= 0f || muralBand.height <= 0f) return;

            // DrawRawCover crops the source to this aspect ratio. Use that same crop and scale so
            // adjacent authored pixels join the unchanged mural band without distortion.
            Rect visibleSource = CropSourceToAspect(muralSource, muralBand.width / muralBand.height);
            if (visibleSource.y <= 0f || visibleSource.height <= 0f) return;

            float extensionHeight = Mathf.Min(muralBand.y,
                visibleSource.y * muralBand.height / visibleSource.height);
            if (extensionHeight <= 0f) return;

            float sourceHeight = extensionHeight * visibleSource.height / muralBand.height;
            Rect source = new Rect(visibleSource.x, visibleSource.y - sourceHeight,
                visibleSource.width, sourceHeight);
            Rect destination = new Rect(muralBand.x, muralBand.y - extensionHeight,
                muralBand.width, extensionHeight);
            DrawRaw(destination, texture, source, true, false);
        }

        private const float FooterHeaderPadding = 5f;

        // Screens shorter than 16:9 have no room between the kitchen field and the cards for the level name:
        // the blue panel starts just above it, so name and crest sit on the footer instead of straddling its edge.
        private float FooterPanelTop(float fieldBottom, Rect safeViewport)
        {
            if (game?.Sim == null || safeViewport.width <= 0f) return fieldBottom;
            float safeHeight = CanvasLogicalHeight(safeViewport);
            if (safeHeight >= H - 2f) return fieldBottom;
            Rect badge = CurrentResponsiveFooter(game.Sim, safeHeight,
                SafeAreaBottomInsetLogical(safeViewport, Screen.height)).LevelBadge;
            float headerTop = badge.y * safeHeight / H - FooterHeaderPadding;
            return Mathf.Min(fieldBottom,
                (safeViewport.y + headerTop * safeViewport.width / W) / (Screen.width / W));
        }

        private void DrawClubPennants(float canvasHeight, float verticalScale, Rect safeViewport, Rect safePennants)
        {
            ClubVisualTheme theme = ClubVisualTheme.ForLevel(VisualLevelIndex);
            Color previousColor = GUI.color;
            try
            {
                if (game != null && game.Sim != null && game.Sim.UsesActiveCooks)
                {
                    // Continue the tiled pavement over the baked cream footer. The source art
                    // changes from tile to cream below row ~1150, so map a reusable tile band
                    // instead of sampling deeper into the backdrop (which creates a white stripe).
                    if (backdrop != null)
                    {
                        Vector2 textureSize = new Vector2(backdrop.width, backdrop.height);
                        Rect pavement = StreetSceneLayout.PavementContinuationSource(textureSize);
                        float floorTop = StreetKitchenLayout.TiledPlayfieldBottom * verticalScale;
                        float fieldBottom = game.Sim.KitchenLayout.PlayfieldBottom * verticalScale;
                        float overlap = StreetSceneLayout.PavementContinuationOverlap(Screen.width);
                        float tileHeight = StreetSceneLayout.PavementContinuationTileHeight(canvasHeight, textureSize);
                        if (pavement.width > 0f && pavement.height > 0f && tileHeight > 0f)
                        {
                            // Match the backdrop's scenery tint so the continuation does not
                            // introduce a brighter horizontal band at its edge.
                            GUI.color = theme.SceneryTint;
                            for (float tileY = floorTop; tileY < fieldBottom; tileY += tileHeight)
                            {
                                // The clean source span avoids grout joints; overdraw closes raster gaps.
                                float drawTop = Mathf.Max(0f, tileY - overlap);
                                float drawBottom = Mathf.Min(fieldBottom, tileY + tileHeight + overlap);
                                float drawnHeight = Mathf.Max(0f, drawBottom - drawTop);
                                // Keep sampling inside the clean crop even when the screen-space bleed expands the destination.
                                float sourceHeight = pavement.height * Mathf.Min(1f, drawnHeight / tileHeight);
                                Rect uv = new Rect(pavement.x / backdrop.width,
                                    1f - (pavement.y + sourceHeight) / backdrop.height,
                                    pavement.width / backdrop.width, sourceHeight / backdrop.height);
                                GUI.DrawTextureWithTexCoords(new Rect(0f, drawTop, W, drawnHeight), backdrop, uv, true);
                            }
                        }
                    }
                    float panelTop = FooterPanelTop(game.Sim.KitchenLayout.PlayfieldBottom * verticalScale, safeViewport);
                    DrawFooterBluePanel(new Rect(0f, panelTop, W, Mathf.Max(0f, canvasHeight - panelTop)), verticalScale);
                }
                else
                {
                    // Replace the complete baked cream footer, including behind the transparent pennants.
                    float footerTop = FooterPanelTop(game.Sim.KitchenLayout.PlayfieldBottom * verticalScale, safeViewport);
                    DrawFooterBluePanel(new Rect(0f, footerTop, W, Mathf.Max(0f, canvasHeight - footerTop)), verticalScale);
                }

                if (safePennants.height <= 1f || safeViewport.width <= 0f) return;
                if (clubPennantTexture == null || clubPennantThemeName != theme.ClubName ||
                    Mathf.Abs(clubPennantLogicalHeight - safePennants.height) > .25f)
                {
                    if (clubPennantTexture != null) Destroy(clubPennantTexture);
                    clubPennantTexture = CreateFooterPennants(theme, safePennants.height);
                    clubPennantThemeName = theme.ClubName;
                    clubPennantLogicalHeight = safePennants.height;
                }

                float fullScale = Screen.width / W;
                float safeScale = safeViewport.width / W;
                Rect destination = new Rect(0f,
                    (safeViewport.y + safePennants.y * safeScale) / fullScale,
                    W, safePennants.height * safeScale / fullScale);
                GUI.color = Color.white;
                // The generated texture matches this full-width destination aspect; keep its pennant geometry undistorted.
                GUI.DrawTexture(destination, clubPennantTexture, ScaleMode.ScaleToFit, true);
            }
            finally
            {
                GUI.color = previousColor;
            }
        }

        private static Texture2D CreateFooterPennants(ClubVisualTheme theme, float logicalHeight, bool keepReadable = false) =>
            ClubPennantRenderer.CreateAdaptiveTexture(theme, logicalHeight, keepReadable, false);

        private void DrawFooterBluePanel(Rect bounds, float verticalScale)
        {
            if (bounds.width <= 0f || bounds.height <= 0f) return;
            float scale = Mathf.Max(.01f, verticalScale);
            float darkEdgeHeight = Mathf.Min(2f * scale, bounds.height);
            float warmEdgeHeight = Mathf.Min(scale, Mathf.Max(0f, bounds.height - darkEdgeHeight));
            Rect woodBounds = new Rect(bounds.x, bounds.y + darkEdgeHeight + warmEdgeHeight,
                bounds.width, Mathf.Max(0f, bounds.height - darkEdgeHeight - warmEdgeHeight));
            Color previous = GUI.color;
            try
            {
                if (gameplayFooterTexture != null && woodBounds.height > 0f)
                {
                    GUI.color = Color.white;
                    GUI.DrawTexture(woodBounds, gameplayFooterTexture, ScaleMode.StretchToFill, true);
                }
                else
                {
                    GUI.color = new Color(.025f, .12f, .34f, 1f);
                    GUI.DrawTexture(woodBounds, Texture2D.whiteTexture, ScaleMode.StretchToFill, true);
                }

                GUI.color = new Color(.012f, .035f, .13f, 1f);
                GUI.DrawTexture(new Rect(bounds.x, bounds.y, bounds.width, darkEdgeHeight),
                    Texture2D.whiteTexture, ScaleMode.StretchToFill, true);
                if (warmEdgeHeight > 0f)
                {
                    GUI.color = new Color(.12f, .72f, 1f, 1f);
                    GUI.DrawTexture(new Rect(bounds.x, bounds.y + darkEdgeHeight, bounds.width, warmEdgeHeight),
                        Texture2D.whiteTexture, ScaleMode.StretchToFill, true);
                }
            }
            finally { GUI.color = previous; }
        }
    }
}
