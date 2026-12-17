using UnityEngine;

namespace HayChoriYPaty
{
    // Estilo «Persiana metálica» de Perfil y Ranking (2026-12-15, a pedido: opción 6 de las maquetas; reemplaza la «Chapa de
    // madera»). El panel es la misma persiana azul de COBRAR (street-reward-shutter-v1, solo sus tablillas, repetidas), con
    // marco azul; encima van carteles azul marino con borde dorado y fichas crema con remaches plateados. Las piezas son
    // procedurales y se cachean por tamaño, como el arte del Ranking; no agrega assets.
    public sealed partial class StreetView
    {
        // The project renders in linear colour space: IMGUI tints, text colours and procedural pixels are read as linear, so
        // these sRGB picks from the mock-up go through Srgb() to look the same on screen.
        private static Color Srgb(float r, float g, float b, float a = 1f) { Color c = new Color(r, g, b).linear; c.a = a; return c; }
        private static readonly Color PersianaFrame = Srgb(.137f, .278f, .431f), PersianaNavy = Srgb(.086f, .227f, .388f);
        private static readonly Color PersianaGold = Srgb(.957f, .753f, .2f), PersianaGoldText = Srgb(.973f, .788f, .227f);
        private static readonly Color PersianaCream = Srgb(.965f, .922f, .816f), PersianaCardRim = Srgb(.431f, .29f, .165f);
        private static readonly Color PersianaInk = Srgb(.231f, .165f, .102f), PersianaLabel = Srgb(.357f, .227f, .118f);
        private static readonly Color PersianaAmber = Srgb(.659f, .396f, .059f), PersianaBlue = Srgb(.184f, .435f, .753f);
        private static readonly Color PersianaOutline = Srgb(.231f, .102f, .024f), PersianaBlueOutline = Srgb(.063f, .149f, .302f);
        // The player's own ranking row is light green with dark green ink, so it never reads as one of the navy/gold titles.
        private static readonly Color PersianaMineFace = Srgb(.89f, .965f, .79f), PersianaMineRim = Srgb(.461f, .729f, .378f),
            PersianaMineInk = Srgb(.296f, .561f, .24f);
        private static readonly Color PersianaOrange = Srgb(.969f, .635f, .106f), PersianaOrangeRim = Srgb(.478f, .259f, 0f);
        private static readonly Color PersianaNavyRim = Srgb(.043f, .165f, .267f);
        private static readonly Color[] PersianaMetalFace = { Srgb(.957f, .753f, .2f), Srgb(.843f, .871f, .902f), Srgb(.851f, .588f, .369f) };
        private static readonly Color[] PersianaMetalRim = { Srgb(.478f, .31f, .039f), Srgb(.298f, .333f, .4f), Srgb(.431f, .235f, .11f) };

        // The shutter texture is 432×384: horizontal slats with a riveted bottom bar 16 px high, left out of the panel.
        private const float PersianaTextureWidth = 432f, PersianaTextureHeight = 384f, PersianaSlatsHeight = 368f;
        private const float PersianaTileWidth = 216f;

        // Same panel for the profile and the ranking: full width, from under the status bar to above VOLVER AL BARRIO.
        private static Rect PersianaPanelBounds(float height) => new Rect(12f, 16f, W - 24f, height - 16f - 92f);

        private void DrawPersianaPanel(Rect panel)
        {
            if (rewardShutterPanel == null) rewardShutterPanel = Resources.Load<Texture2D>("street-reward-shutter-v1");
            RankingPill(new Rect(panel.x, panel.y + 4f, panel.width, panel.height), new Color(0f, 0f, 0f, .45f), 16f);
            Rect inner = new Rect(panel.x + 5f, panel.y + 5f, panel.width - 10f, panel.height - 10f);
            if (rewardShutterPanel != null)
            {
                float tileHeight = PersianaTileWidth * PersianaSlatsHeight / PersianaTextureWidth;
                float slats = PersianaSlatsHeight / PersianaTextureHeight;
                for (float y = inner.y; y < inner.yMax - .5f; y += tileHeight)
                for (float x = inner.x; x < inner.xMax - .5f; x += PersianaTileWidth)
                {
                    float w = Mathf.Min(PersianaTileWidth, inner.xMax - x), h = Mathf.Min(tileHeight, inner.yMax - y);
                    float v = slats * h / tileHeight; // texture v grows upwards: take the top of the slats
                    GUI.DrawTextureWithTexCoords(LayoutRect(new Rect(x, y, w, h)), rewardShutterPanel,
                        new Rect(0f, 1f - v, w / PersianaTileWidth, v));
                }
            }
            else RankingPill(inner, Srgb(.18f, .42f, .68f), 9f);
            int pw = Mathf.CeilToInt(panel.width), ph = Mathf.CeilToInt(panel.height);
            Texture2D frame = RankingTexture("persianaFrame" + pw + "x" + ph, pw, ph, (x, y) =>
            {
                Rect outer = new Rect(0, 0, pw, ph), hole = new Rect(5, 5, pw - 10, ph - 10);
                float band = RoundedCoverage(x, y, outer, 14) * (1f - RoundedCoverage(x, y, hole, 9));
                Color c = Over(Color.clear, PersianaFrame, band);
                // A soft inner shadow so the slats sit behind the frame.
                float inside = RoundedCoverage(x, y, hole, 9);
                float edge = Mathf.Min(Mathf.Min(x - hole.x, hole.xMax - x), Mathf.Min(y - hole.y, hole.yMax - y));
                return Over(c, new Color(0f, .02f, .06f, 1f), inside * .32f * Mathf.Clamp01(1f - edge / 6f));
            });
            GUI.DrawTexture(LayoutRect(new Rect(panel.x, panel.y, pw, ph)), frame, ScaleMode.StretchToFill, true);
        }

        // Navy plate with a gold rim: the screen title and the player's own row.
        private void DrawPersianaPlate(Rect bounds)
        {
            int w = Mathf.CeilToInt(bounds.width), h = Mathf.CeilToInt(bounds.height);
            Texture2D texture = RankingTexture("persianaPlate" + w + "x" + h, w, h, (x, y) =>
            {
                Rect shadow = new Rect(0, 3, w, h - 3), rim = new Rect(0, 0, w, h - 3), inner = new Rect(3, 3, w - 6, h - 9);
                Color c = new Color(0f, .02f, .06f, .5f * RoundedCoverage(x, y, shadow, 10));
                c = Over(c, PersianaGold, RoundedCoverage(x, y, rim, 10));
                float coverage = RoundedCoverage(x, y, inner, 7);
                c = Over(c, PersianaNavy, coverage);
                return Over(c, Color.white, coverage * .10f * Mathf.Clamp01(1f - (y - inner.y) / (inner.height * .45f)));
            });
            GUI.DrawTexture(LayoutRect(new Rect(bounds.x, bounds.y, w, h)), texture, ScaleMode.StretchToFill, true);
        }

        // Cream card with a brown rim and a silver rivet in each corner (or a metal rim for the podium).
        private void DrawPersianaCard(Rect bounds, Color rim, bool rivets, float alpha = 1f, Color? faceColor = null)
        {
            Color faceFill = faceColor ?? PersianaCream;
            int w = Mathf.CeilToInt(bounds.width), h = Mathf.CeilToInt(bounds.height);
            string key = "persianaCard" + w + "x" + h + ColorUtility.ToHtmlStringRGB(rim) + ColorUtility.ToHtmlStringRGB(faceFill) + (rivets ? "r" : "");
            Texture2D texture = RankingTexture(key, w, h, (x, y) =>
            {
                Rect shadow = new Rect(0, 3, w, h - 3), body = new Rect(0, 0, w, h - 3), inner = new Rect(3, 3, w - 6, h - 9);
                Color c = new Color(0f, .02f, .06f, .45f * RoundedCoverage(x, y, shadow, 8));
                c = Over(c, rim, RoundedCoverage(x, y, body, 8));
                float coverage = RoundedCoverage(x, y, inner, 6);
                c = Over(c, faceFill, coverage);
                c = Over(c, new Color(.45f, .32f, .16f, 1f), coverage * .10f * Mathf.Clamp01((y - inner.y) / inner.height));
                if (!rivets) return c;
                foreach (Vector2 rivet in new[] { new Vector2(inner.x + 7.5f, inner.y + 7.5f), new Vector2(inner.xMax - 7.5f, inner.y + 7.5f),
                             new Vector2(inner.x + 7.5f, inner.yMax - 7.5f), new Vector2(inner.xMax - 7.5f, inner.yMax - 7.5f) })
                {
                    float d = Vector2.Distance(new Vector2(x, y), rivet);
                    c = Over(c, Srgb(.227f, .165f, .102f), Mathf.Clamp01(4.6f - d));
                    c = Over(c, Color.Lerp(Srgb(.86f, .89f, .93f), Srgb(.55f, .60f, .66f), Mathf.Clamp01((y - rivet.y + 2.5f) / 5f)), Mathf.Clamp01(2.9f - d));
                }
                return c;
            });
            Color previous = GUI.color;
            GUI.color = new Color(previous.r, previous.g, previous.b, previous.a * alpha);
            GUI.DrawTexture(LayoutRect(new Rect(bounds.x, bounds.y, w, h)), texture, ScaleMode.StretchToFill, true);
            GUI.color = previous;
        }

        // Capsule like the game's buttons (dark rim, coloured face, gloss): the ranking tabs and the level arrows.
        private void DrawPersianaCap(Rect bounds, Color face, Color rim)
        {
            int w = Mathf.CeilToInt(bounds.width), h = Mathf.CeilToInt(bounds.height);
            string key = "persianaCap" + w + "x" + h + ColorUtility.ToHtmlStringRGB(face) + ColorUtility.ToHtmlStringRGB(rim);
            Texture2D texture = RankingTexture(key, w, h, (x, y) =>
            {
                float r = Mathf.Min(h * .5f, 26f);
                Rect outer = new Rect(0, 0, w, h), inner = new Rect(3, 3, w - 6, h - 6);
                Color c = Over(Color.clear, rim, RoundedCoverage(x, y, outer, r));
                c = Over(c, face, RoundedCoverage(x, y, inner, r - 3f));
                Rect gloss = new Rect(w * .10f, 4f, w * .80f, (h - 6f) * .34f);
                return Over(c, Color.white, .38f * RoundedCoverage(x, y, gloss, gloss.height * .5f));
            });
            GUI.DrawTexture(LayoutRect(new Rect(bounds.x, bounds.y, w, h)), texture, ScaleMode.StretchToFill, true);
        }

        // Podium coin: metal disc with a darker rim and the outlined place number.
        private void DrawPersianaCoin(Rect bounds, int place)
        {
            int metal = Mathf.Clamp(place - 1, 0, 2);
            Texture2D disc = RankingDisc();
            RankingDraw(bounds, disc, PersianaMetalRim[metal]);
            RankingDraw(new Rect(bounds.x + 3f, bounds.y + 3f, bounds.width - 6f, bounds.height - 6f), disc, PersianaMetalFace[metal]);
            RankingOutlined(bounds, place.ToString(), Mathf.RoundToInt(bounds.height * .52f), Color.white, PersianaOutline);
        }

        // Progress track with a dark rim and a green fill.
        private void DrawPersianaBar(Rect bounds, float fraction)
        {
            RankingPill(bounds, PersianaLabel);
            Rect track = new Rect(bounds.x + 2f, bounds.y + 2f, bounds.width - 4f, bounds.height - 4f);
            RankingPill(track, Srgb(.886f, .82f, .659f));
            fraction = Mathf.Clamp01(fraction);
            if (fraction <= 0f) return;
            RankingPill(new Rect(track.x, track.y, Mathf.Max(track.height, track.width * fraction), track.height), Srgb(.337f, .769f, .165f));
        }

        // Gold outlined title on its navy plate.
        private void DrawPersianaTitle(Rect plate, string title, int size)
        {
            DrawPersianaPlate(plate);
            RankingOutlined(new Rect(plate.x + 12f, plate.y + 1f, plate.width - 24f, plate.height - 6f), title, size,
                PersianaGoldText, PersianaOutline, TextAnchor.MiddleCenter, 1.2f);
        }

        // The player card: medallion with laurels, the apodo and a blue line with the Liga points.
        private void DrawPersianaPlayerCard(Rect card, LeaderboardEntryView entry, string name, string points, float nameRight)
        {
            DrawPersianaCard(card, PersianaCardRim, true);
            Rect avatar = PersianaAvatarBounds(card);
            DrawRankingMedallion(avatar, RankingGold, entry, true);
            Rect nameRect = PersianaNameBounds(card, nameRight);
            if (!string.IsNullOrEmpty(name))
                MarketText(nameRect, name, Mathf.RoundToInt(Mathf.Clamp(nameRect.height * .74f, 16f, 32f)), PersianaInk, TextAnchor.MiddleLeft);
            Rect line = new Rect(nameRect.x, card.y + card.height * .56f, card.xMax - 18f - nameRect.x, card.height * .26f);
            float star = Mathf.Min(24f, line.height * .9f);
            DrawRankingStar(new Rect(line.x, line.center.y - star * .5f, star, star));
            MarketText(new Rect(line.x + star + 6f, line.y, line.width - star - 6f, line.height), points,
                Mathf.RoundToInt(Mathf.Clamp(line.height * .72f, 12f, 22f)), PersianaBlue, TextAnchor.MiddleLeft);
        }

        // Medallion (laurels included) on the left of a player card.
        private static Rect PersianaAvatarBounds(Rect card)
        {
            float area = card.height - 22f, s = area * .64f;
            return new Rect(card.x + 18f + area * .62f - s * .5f, card.center.y - s * .5f - 1f, s, s);
        }

        // The apodo, right of the laurels and above the points line.
        private static Rect PersianaNameBounds(Rect card, float right)
        {
            float area = card.height - 22f, x = card.x + 28f + area * 1.24f;
            return new Rect(x, card.y + card.height * .16f, Mathf.Max(40f, right - x), card.height * .38f);
        }

        // Cream card with a caption on the left and a value on the right.
        private void DrawPersianaStatRow(Rect bounds, string caption, string value)
        {
            DrawPersianaCard(bounds, PersianaCardRim, bounds.height >= 40f);
            float face = bounds.height - 6f;
            MarketText(new Rect(bounds.x + 22f, bounds.y, bounds.width * .62f - 22f, face), caption,
                Mathf.RoundToInt(Mathf.Clamp(face * .40f, 11f, 21f)), PersianaLabel, TextAnchor.MiddleLeft);
            MarketText(new Rect(bounds.x + bounds.width * .62f, bounds.y, bounds.width * .38f - 22f, face), value,
                Mathf.RoundToInt(Mathf.Clamp(face * .56f, 13f, 32f)), PersianaAmber, TextAnchor.MiddleRight);
        }
    }
}
