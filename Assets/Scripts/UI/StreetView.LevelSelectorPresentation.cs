using UnityEngine;

namespace HayChoriYPaty
{
    public sealed partial class StreetView
    {
        private static readonly Color SelectorInk = new Color(.0015f, .006f, .023f);
        private readonly System.Collections.Generic.Dictionary<int, Texture2D> selectorCardSurfaces =
            new System.Collections.Generic.Dictionary<int, Texture2D>();
        private Texture2D selectorHeadingRay;
        private GUIStyle selectorText;
        private Font selectorFont;

        private static Rect LevelSelectorViewportBounds(float canvasHeight)
        {
            Rect rect = LevelSelectorViewport;
            rect.height = Mathf.Max(150f, canvasHeight - rect.y - 100f);
            return rect;
        }
        private static Rect LevelSelectorBackBounds(float canvasHeight)
        {
            Rect rect = LevelSelectBack;
            rect.y = canvasHeight - 90f;
            return rect;
        }
        private int HitLevelSelectorAction(Vector2 point)
        {
            if (LevelSelectorBackBounds(logicalCanvasHeight).Contains(point)) return LevelSelectorBackAction;
            if (!LevelSelectorViewportBounds(logicalCanvasHeight).Contains(point)) return 0;
            for (int i = 0; i < StreetSimulation.LevelNames.Length; i++)
            {
                Rect card = LevelSelectCardBounds(i);
                card.y -= levelSelectScroll;
                int levelId = StreetSimulation.CampaignLevelAt(i);
                if (game.IsLevelUnlocked(levelId) && card.Contains(point)) return LevelSelectFirstAction + i;
            }
            return 0;
        }

        private void DisposeLevelSelectorPresentation()
        {
            foreach (Texture2D texture in selectorCardSurfaces.Values)
                if (texture != null) Destroy(texture);
            selectorCardSurfaces.Clear();
            if (selectorHeadingRay != null) Destroy(selectorHeadingRay);
            selectorHeadingRay = null;
            selectorText = null;
        }

        // A selector is not a frozen gameplay screen: it has its own continuous original street,
        // with no counter, kitchen footer, blue clear color, or pennants behind the cards.
        private void DrawLevelSelectorBackdrop()
        {
            if (muralArt == null) return;
            Matrix4x4 matrix = GUI.matrix;
            Color color = GUI.color;
            try
            {
                float scale = Screen.width / W;
                float height = Screen.height / scale;
                GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1f));
                GUI.color = Color.white;
                Rect pavement = new Rect(0, 744, 840, 452);
                float tileHeight = pavement.height * W / pavement.width;
                for (float y = 0; y < height; y += tileHeight)
                    DrawSelectorRaw(new Rect(0, y, W, tileHeight), muralArt, pavement);
                var header = new Rect(0, 0, W, 161f);
                ClubVisualTheme theme = ClubVisualTheme.ForLevel(SelectorHeaderLevelId(game.IsLevelUnlocked));
                if (PrepareGameplayMural(theme, out Rect source, out _) == StreetSceneLayout.MuralKind.Themed)
                {
                    float width = Mathf.Min(header.width, header.height * source.width / source.height);
                    float side = (header.width - width) * .5f;
                    if (side > .5f) DrawMuralSideWalls(header, side);
                    DrawSelectorRaw(new Rect(side, header.y, width, header.height), clubMuralTexture, source);
                }
                GUI.color = new Color(.08f, .055f, .035f, .08f);
                GUI.DrawTexture(new Rect(0, 0, W, height), Texture2D.whiteTexture);
            }
            finally { GUI.matrix = matrix; GUI.color = color; }
        }

        // The header mural is the one of the furthest unlocked cancha in campaign order (Bonus Track included).
        internal static int SelectorHeaderLevelId(System.Func<int, bool> isUnlocked)
        {
            for (int position = StreetSimulation.CampaignOrder.Length - 1; position > 0; position--)
                if (isUnlocked(StreetSimulation.CampaignLevelAt(position))) return StreetSimulation.CampaignLevelAt(position);
            return StreetSimulation.CampaignLevelAt(0);
        }

        private static void DrawSelectorRaw(Rect destination, Texture2D texture, Rect source)
        {
            GUI.DrawTextureWithTexCoords(destination, texture,
                new Rect(source.x / texture.width, 1f - source.yMax / texture.height,
                    source.width / texture.width, source.height / texture.height), true);
        }

        private void SelectorLabel(Rect bounds, string value, int size, Color color,
            TextAnchor alignment = TextAnchor.MiddleLeft)
        {
            if (selectorFont == null) selectorFont = Resources.Load<Font>("Google/GoogleSans-Medium");
            if (selectorText == null)
                selectorText = new GUIStyle(GUI.skin.label) {
                    font = selectorFont, fontStyle = FontStyle.Bold, wordWrap = false,
                    padding = new RectOffset(), margin = new RectOffset() };
            selectorText.fontSize = size;
            selectorText.alignment = alignment;
            selectorText.normal.textColor = color;
            float measured = selectorText.CalcSize(new GUIContent(value)).x;
            if (measured > bounds.width)
                selectorText.fontSize = Mathf.Max(10, Mathf.FloorToInt(size * bounds.width / measured));
            GUI.Label(LayoutRect(bounds), value, selectorText);
        }

        private void DrawLevelSelectorHeading()
        {
            int prior = menuTitle.fontSize;
            menuTitle.fontSize = 41; // "LA RUTA DEL CHORI" has to fit between the two green accents.
            OutlineLabel(new Rect(LevelSelectTitle.x + 1f, LevelSelectTitle.y + 3f,
                LevelSelectTitle.width, LevelSelectTitle.height), "LA RUTA DEL CHORI",
                menuTitle, new Color(.21f, .12f, .045f), 3f);
            OutlineLabel(LevelSelectTitle, "LA RUTA DEL CHORI", menuTitle,
                new Color(1f, .97f, .86f), 2.5f);
            menuTitle.fontSize = prior;
            DrawSelectorHeadingAccents();
        }

        private void DrawSelectorHeadingAccents()
        {
            if (selectorHeadingRay == null)
            {
                const int width=880, height=140;
                var pixels = new Color[width*height];
                for (int y=0;y<height;y++)
                for (int x=0;x<width;x++)
                {
                    Vector2 point=new Vector2((x+.5f)*.5f,(height-y-.5f)*.5f);
                    float d=Mathf.Min(
                        Mathf.Min(SelectorSegmentDistance(point,new Vector2(12,16),new Vector2(20,24)),
                            SelectorSegmentDistance(point,new Vector2(9,45),new Vector2(20,47))),
                        Mathf.Min(SelectorSegmentDistance(point,new Vector2(408,16),new Vector2(400,24)),
                            SelectorSegmentDistance(point,new Vector2(411,45),new Vector2(400,47))));
                    Color color=new Color(.15f,.075f,.025f,Mathf.Clamp01(4.5f-d));
                    pixels[y*width+x]=Over(color,new Color(.12f,.48f,.025f),Mathf.Clamp01(2.8f-d));
                }
                selectorHeadingRay=SelectorTexture(width,height,pixels,"Selector green heading accents");
            }
            GUI.DrawTexture(LayoutRect(new Rect(50,84,440,70)),selectorHeadingRay,ScaleMode.StretchToFill,true);
        }

        // Visible numbering is independent of the stable IDs and the card positions used for progression.
        private static int CampaignNormalLevelNumber(int levelId)
        {
            int number = 0;
            foreach (int id in StreetSimulation.CampaignOrder)
            {
                bool isBonusTrack = StreetSimulation.IsTowerDefenseLevel(id);
                if (!isBonusTrack) number++;
                if (id == levelId) return isBonusTrack ? 0 : number;
            }
            return 0;
        }

        private static string CampaignLevelCaption(int levelId) =>
            StreetSimulation.IsTowerDefenseLevel(levelId) ? "BONUS TRACK" : "NIVEL " + CampaignNormalLevelNumber(levelId);

        internal static string LevelSelectorClubCaption(int levelId)
        {
            string name = ClubVisualTheme.ForLevel(levelId).ClubName.ToUpperInvariant();
            if (levelId == 9) name = name.Split('/')[0].Trim();
            if (levelId == StreetSimulation.PeregrinacionTowerDefenseCampaignLevelId) name = "PEREGRINACIÓN - LUJÁN";
            return name;
        }

        // Mural window of a card, in the card's own 244x180 space (matches the face of CreateLevelSelectorCardSurface).
        private static readonly Rect SelectorMuralWindow = new Rect(3.5f, 3.5f, 237f, 122.5f);
        // Locked cards close the stall's shutter over the mural: the same panel and tint as the level transition
        // (blue for the normal levels, military green for the Bonus Track), fully opaque.
        internal static Color LockedShutterTint(int levelId) =>
            StreetSimulation.IsTowerDefenseLevel(levelId) ? BonusTrackShutterTint : Color.white;
        private static readonly Color LockedAccentBarColor = new Color(.42f, .42f, .40f);

        private void DrawLevelSelectorCardPresentation(int index, Rect baseBounds)
        {
            int levelId = StreetSimulation.CampaignLevelAt(index);
            bool unlocked = game.IsLevelUnlocked(levelId);
            Rect bounds = ScaleCardBounds(baseBounds, Mathf.Min(1f, layoutVerticalScale));
            int key = levelId * 2 + (unlocked ? 1 : 0);
            Texture2D surface;
            if (!selectorCardSurfaces.TryGetValue(key, out surface))
            {
                surface = CreateLevelSelectorCardSurface(levelId, unlocked);
                selectorCardSurfaces.Add(key, surface);
            }
            float scale = bounds.width / 244f;
            // 2026-12-09: a locked card must not reveal its club (no crest, no name): the shutter is down over the mural.
            // It is drawn under the card surface, whose mural window is transparent for locked cards.
            if (!unlocked)
            {
                if (rewardShutterPanel == null) rewardShutterPanel = Resources.Load<Texture2D>("street-reward-shutter-v1");
                if (rewardShutterPanel != null)
                {
                    Color previousColor = GUI.color;
                    GUI.color = LockedShutterTint(levelId);
                    // Upper part of the panel only: the riveted leading edge stays out of the card.
                    GUI.DrawTextureWithTexCoords(LayoutRect(new Rect(bounds.x + SelectorMuralWindow.x * scale,
                        bounds.y + SelectorMuralWindow.y * scale, SelectorMuralWindow.width * scale,
                        SelectorMuralWindow.height * scale)), rewardShutterPanel, new Rect(0f, .42f, 1f, .58f), true);
                    GUI.color = previousColor;
                }
            }
            GUI.DrawTexture(LayoutRect(bounds), surface, ScaleMode.StretchToFill, true);
            Texture2D crest = unlocked ? LevelCrestForLevel(levelId) : null;
            if (crest != null)
                DrawLevelCrest(LayoutRect(new Rect(bounds.x + 11f * scale, bounds.y + 10f * scale,
                    30f * scale, 34f * scale)), crest);

            Rect caption = new Rect(bounds.x + 24f * scale, bounds.y + 129f * scale,
                bounds.width - 34f * scale, 24f * scale);
            SelectorLabel(caption, CampaignLevelCaption(levelId), Mathf.RoundToInt(22f * scale), SelectorInk);
            if (unlocked)
                SelectorLabel(new Rect(caption.x, bounds.y + 155f * scale, caption.width, 20f * scale),
                    LevelSelectorClubCaption(levelId), Mathf.RoundToInt(15f * scale), SelectorInk);

            if (!unlocked)
                Item(new Rect(bounds.center.x - 21f * scale, bounds.y + 38f * scale, 42f * scale, 50f * scale), 17);

            // 2026-12-09: no DISPONIBLE / BLOQUEADO badge; the shutter and the big padlock already say it.

            if (unlocked && GUI.Button(LayoutRect(bounds), "", invisible) && !SuppressLevelSelectorNativeTap)
                NativeAction(LevelSelectFirstAction + index);
        }

        private Texture2D CreateLevelSelectorCardSurface(int index, bool unlocked)
        {
            const int width = 488, height = 368;
            ClubVisualTheme theme = ClubVisualTheme.ForLevel(index);
            Texture2D artwork = Resources.Load<Texture2D>(theme.MuralResource);
            Rect uv = theme.MuralSource;
            Rect source = new Rect(uv.x * artwork.width, uv.y * artwork.height,
                uv.width * artwork.width, uv.height * artwork.height);
            // Crop a real source region to fill the thumbnail, without stretching edge pixels.
            float aspect = 236f / 122f;
            if (source.width / source.height > aspect)
            {
                float cropWidth = source.height * aspect;
                source = new Rect(source.center.x - cropWidth * .5f, source.y, cropWidth, source.height);
            }
            else
            {
                float cropHeight = source.width / aspect;
                source = new Rect(source.x, source.center.y - cropHeight * .5f, source.width, cropHeight);
            }
            Texture2D readable = null;
            Color32[] artPixels = null;
            if (artwork != null)
            {
                if (artwork.isReadable) artPixels = artwork.GetPixels32();
                else
                {
                    RenderTexture previous = RenderTexture.active;
                    RenderTexture temporary = RenderTexture.GetTemporary(artwork.width, artwork.height, 0, RenderTextureFormat.ARGB32);
                    try
                    {
                        Graphics.Blit(artwork, temporary);
                        RenderTexture.active = temporary;
                        readable = new Texture2D(artwork.width, artwork.height, TextureFormat.RGBA32, false);
                        readable.ReadPixels(new Rect(0, 0, artwork.width, artwork.height), 0, 0);
                        readable.Apply();
                        artPixels = readable.GetPixels32();
                    }
                    finally { RenderTexture.active = previous; RenderTexture.ReleaseTemporary(temporary); }
                }
            }
            var pixels = new Color[width * height];
            Color accent = ClubVisualTheme.ForLevel(index).PrimaryColor;
            if (accent.grayscale > .84f) accent = ClubVisualTheme.ForLevel(index).SecondaryColor;
            Rect outer = new Rect(0, 0, 244, 180), inner = new Rect(2, 2, 240, 176);
            Rect face = new Rect(3.5f, 3.5f, 237, 173);
            for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++)
            {
                float px = (x + .5f) * .5f, py = (height - y - .5f) * .5f;
                Color c = new Color(.12f, .075f, .025f,
                    .32f * RoundedCoverage(px, py, new Rect(0, 4, 244, 180), 13f));
                c = Over(c, new Color(.84f, .71f, .41f), RoundedCoverage(px, py, outer, 12f));
                c = Over(c, new Color(.48f, .43f, .31f), RoundedCoverage(px, py, inner, 10f));
                Color cream = Color.Lerp(new Color(1f, .975f, .88f), new Color(.98f, .94f, .81f),
                    Mathf.Clamp01((py - 126f) / 54f));
                c = Over(c, cream, RoundedCoverage(px, py, face, 9f));
                float mask = RoundedCoverage(px, py, face, 9f);
                if (py < 126f && artPixels != null)
                {
                    float sx = source.x + Mathf.Clamp01((px - 4f) / 236f) * source.width;
                    float sy = source.y + Mathf.Clamp01((py - 4f) / 122f) * source.height;
                    Color sample = SelectorSample(artPixels, artwork.width, artwork.height,
                        sx, artwork.height - 1f - sy);
                    // Locked: leave the mural window transparent (the shutter shows through); the frame stays opaque.
                    if (unlocked) c = Over(c, sample, mask);
                    else c.a *= 1f - mask;
                }
                else if (py >= 126f)
                {
                    if (!unlocked) c = Over(c, new Color(.72f, .75f, .78f), mask * .55f);
                    if (px < 14f) c = Over(c, unlocked ? accent : LockedAccentBarColor,
                        mask * RoundedCoverage(px, py, new Rect(4, 126, 10, 51), 4f));
                }
                pixels[y * width + x] = c;
            }
            if (readable != null) Destroy(readable);
            return SelectorTexture(width, height, pixels, "Original mural rounded selector card");
        }

        private static Color SelectorSample(Color32[] pixels, int width, int height, float x, float y)
        {
            x = Mathf.Clamp(x, 0, width - 1); y = Mathf.Clamp(y, 0, height - 1);
            int x0 = Mathf.FloorToInt(x), y0 = Mathf.FloorToInt(y);
            int x1 = Mathf.Min(x0 + 1, width - 1), y1 = Mathf.Min(y0 + 1, height - 1);
            return Color.Lerp(Color.Lerp(pixels[y0 * width + x0], pixels[y0 * width + x1], x - x0),
                Color.Lerp(pixels[y1 * width + x0], pixels[y1 * width + x1], x - x0), y - y0);
        }

        private static float SelectorSegmentDistance(Vector2 point, Vector2 from, Vector2 to)
        {
            Vector2 line = to - from;
            return Vector2.Distance(point, from + line * Mathf.Clamp01(Vector2.Dot(point - from, line) / line.sqrMagnitude));
        }

        private static Texture2D SelectorTexture(int width, int height, Color[] pixels, string name)
        {
            var texture = new Texture2D(width, height, TextureFormat.RGBA32, false) {
                name = name, hideFlags = HideFlags.HideAndDontSave,
                wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
            texture.SetPixels(pixels); texture.Apply(false, true); return texture;
        }
    }
}
