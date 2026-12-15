using UnityEngine;

namespace HayChoriYPaty
{
    // Estilo «Chapa de madera» de Perfil y Ranking (2026-12-15, a pedido: opción 2 de las maquetas). Reutiliza la chapa
    // original de las mejoras (street-upgrade-wood-v1: madera, marco de hierro, ojo de buey y placa de bronce) como tarjeta
    // principal, y dibuja tablones remachados y barras de bronce procedurales, cacheadas por tamaño como el arte del Ranking.
    public sealed partial class StreetView
    {
        // Spots measured on the original texture (1510×1041) and expressed relative to UpgradeWoodBounds (13,148,1484,715).
        private const float ChapaAspect = 1484f / 715f;
        // The project renders in linear colour space: IMGUI tints and procedural pixels are read as linear, so these sRGB picks from
        // the mock-up go through Srgb() to look the same on screen.
        private static Color Srgb(float r, float g, float b, float a = 1f) { Color c = new Color(r, g, b).linear; c.a = a; return c; }
        private static readonly Color ChapaIron = Srgb(.23f, .23f, .24f), ChapaSeam = Srgb(.24f, .11f, .04f);
        private static readonly Color ChapaPlankFace = Srgb(.61f, .35f, .17f), ChapaDarkPlankFace = Srgb(.43f, .24f, .12f);
        private static readonly Color ChapaBrassInk = Srgb(.29f, .16f, .03f), ChapaGoldOutline = Srgb(.23f, .10f, .02f);

        // The dark disc inside the gold ring (centre 383,505; radius 195 px).
        private static Rect ChapaPorthole(Rect chapa)
        {
            float r = chapa.width * .1314f;
            Vector2 centre = new Vector2(chapa.x + chapa.width * .2493f, chapa.y + chapa.height * .4993f);
            return new Rect(centre.x - r, centre.y - r, r * 2f, r * 2f);
        }
        // The brass name plate, between its two screws.
        private static Rect ChapaPlate(Rect chapa) => Rect.MinMaxRect(chapa.x + chapa.width * .490f, chapa.y + chapa.height * .590f,
            chapa.x + chapa.width * .8605f, chapa.y + chapa.height * .807f);
        // The bare planks above the plate.
        private static Rect ChapaUpper(Rect chapa) => Rect.MinMaxRect(chapa.x + chapa.width * .4495f, chapa.y + chapa.height * .15f,
            chapa.x + chapa.width * .921f, chapa.y + chapa.height * .555f);
        private static Rect ChapaFit(Rect area)
        {
            float width = Mathf.Min(area.width, area.height * ChapaAspect), height = width / ChapaAspect;
            return new Rect(area.center.x - width * .5f, area.y, width, height);
        }

        private void DrawChapa(Rect chapa)
        {
            if (upgradeWood == null) { RankingPill(chapa, ChapaDarkPlankFace, 16f); return; }
            DrawRaw(LayoutRect(chapa), upgradeWood, UpgradeWoodBounds, true, false);
        }

        // The chapa as a player card: medallion in the porthole, a caption line over the planks and a name on the plate.
        private void DrawChapaCard(Rect chapa, LeaderboardEntryView entry, Color ring, string plate, string caption, string place = null)
        {
            DrawChapa(chapa);
            Rect porthole = ChapaPorthole(chapa);
            float inset = porthole.width * .07f;
            DrawRankingMedallion(new Rect(porthole.x + inset, porthole.y + inset, porthole.width - inset * 2f, porthole.height - inset * 2f), ring, entry, false);
            Rect plateBounds = ChapaPlate(chapa);
            MarketText(new Rect(plateBounds.x + 4f, plateBounds.y, plateBounds.width - 8f, plateBounds.height), plate,
                Mathf.RoundToInt(plateBounds.height * .62f), ChapaBrassInk);
            if (caption == null) return;
            Rect upper = ChapaUpper(chapa);
            float line = Mathf.Min(upper.height * .5f, 40f), y = upper.yMax - line - upper.height * .06f, x = upper.x;
            if (place != null)
            {
                RankingOutlined(new Rect(x, upper.y, upper.width * .34f, upper.height), place, Mathf.RoundToInt(upper.height * .72f),
                    RankingGold, ChapaGoldOutline, TextAnchor.MiddleLeft, 1.3f);
                x += upper.width * .36f; y = upper.center.y - line * .5f;
            }
            float star = line * .72f;
            DrawRankingStar(new Rect(x, y + (line - star) * .5f, star, star));
            RankingOutlined(new Rect(x + star + 4f, y, upper.xMax - x - star - 4f, line), caption, Mathf.RoundToInt(line * .62f),
                Color.white, ChapaGoldOutline, TextAnchor.MiddleLeft, 1.15f);
        }

        // Riveted plank tile: drop shadow, iron rim, wood face with plank seams and grain, copper rivets in the corners.
        private void DrawChapaPlank(Rect bounds, Color face, bool rivets)
        {
            int w = Mathf.CeilToInt(bounds.width), h = Mathf.CeilToInt(bounds.height);
            string key = "plank" + w + "x" + h + ColorUtility.ToHtmlStringRGB(face) + (rivets ? "r" : "");
            Texture2D texture = RankingTexture(key, w, h, (x, y) =>
            {
                Rect shadow = new Rect(0, 3, w, h - 3), rim = new Rect(0, 0, w, h - 3), inner = new Rect(4, 4, w - 8, h - 11);
                Color c = new Color(.05f, .02f, 0f, .45f * RoundedCoverage(x, y, shadow, 12));
                c = Over(c, ChapaIron, RoundedCoverage(x, y, rim, 12));
                float coverage = RoundedCoverage(x, y, inner, 9), t = Mathf.Clamp01((y - inner.y) / inner.height);
                Color fill = Color.Lerp(face * 1.12f, face * .84f, t);
                fill = Color.Lerp(fill, face * .70f, .28f * Mathf.PerlinNoise(x * .035f, y * .5f));
                float planks = Mathf.Max(1f, Mathf.Round(inner.height / 26f)), pitch = inner.height / planks;
                float seam = (y - inner.y) % pitch;
                if (y - inner.y > 3f && seam < 1.6f) fill = Color.Lerp(fill, ChapaSeam, .85f);
                fill.a = 1f;
                c = Over(c, fill, coverage);
                c = Over(c, Color.white, coverage * .16f * Mathf.Clamp01(1f - (y - inner.y) / (inner.height * .35f)));
                if (rivets)
                    foreach (Vector2 rivet in new[] { new Vector2(inner.x + 7, inner.y + 7), new Vector2(inner.xMax - 7, inner.y + 7),
                                 new Vector2(inner.x + 7, inner.yMax - 7), new Vector2(inner.xMax - 7, inner.yMax - 7) })
                    {
                        float d = Vector2.Distance(new Vector2(x, y), rivet);
                        c = Over(c, Srgb(.16f, .10f, .05f), Mathf.Clamp01(4.6f - d));
                        c = Over(c, Color.Lerp(Srgb(.95f, .70f, .38f), Srgb(.66f, .38f, .14f), Mathf.Clamp01((y - rivet.y + 3f) / 6f)), Mathf.Clamp01(3.4f - d));
                    }
                return c;
            });
            GUI.DrawTexture(LayoutRect(new Rect(bounds.x, bounds.y, w, h)), texture, ScaleMode.StretchToFill, true);
        }

        // Brass bar like the chapa's name plate: dark rim, polished gradient, gloss and a screw at each end.
        private void DrawChapaBrass(Rect bounds)
        {
            int w = Mathf.CeilToInt(bounds.width), h = Mathf.CeilToInt(bounds.height);
            Texture2D texture = RankingTexture("brass" + w + "x" + h, w, h, (x, y) =>
            {
                Rect shadow = new Rect(0, 3, w, h - 3), rim = new Rect(0, 0, w, h - 3), inner = new Rect(3, 3, w - 6, h - 9);
                Color c = new Color(.05f, .02f, 0f, .45f * RoundedCoverage(x, y, shadow, 11));
                c = Over(c, Srgb(.48f, .30f, .04f), RoundedCoverage(x, y, rim, 11));
                float coverage = RoundedCoverage(x, y, inner, 8), t = Mathf.Clamp01((y - inner.y) / inner.height);
                Color fill = Color.Lerp(Srgb(1f, .86f, .40f), Srgb(.85f, .58f, .16f), t);
                c = Over(c, fill, coverage);
                c = Over(c, Color.white, coverage * .30f * Mathf.Clamp01(1f - (y - inner.y) / (inner.height * .4f)));
                float screw = Mathf.Min(5f, inner.height * .16f);
                foreach (float sx in new[] { inner.x + screw + 6f, inner.xMax - screw - 6f })
                {
                    float d = Vector2.Distance(new Vector2(x, y), new Vector2(sx, inner.center.y));
                    c = Over(c, Srgb(.48f, .30f, .04f), Mathf.Clamp01(screw + 1.2f - d));
                    c = Over(c, Srgb(.93f, .74f, .32f), Mathf.Clamp01(screw - d));
                    if (Mathf.Abs(y - inner.center.y) < .8f && d < screw - .5f) c = Over(c, Srgb(.48f, .30f, .04f), 1f);
                }
                return c;
            });
            GUI.DrawTexture(LayoutRect(new Rect(bounds.x, bounds.y, w, h)), texture, ScaleMode.StretchToFill, true);
        }

        // Brass bar with a caption on the left and a value on the right, clear of the screws.
        private void DrawChapaBrassRow(Rect bounds, string caption, string value)
        {
            DrawChapaBrass(bounds);
            float face = bounds.height - 6f, pad = Mathf.Min(5f, (bounds.height - 9f) * .16f) * 2f + 16f;
            int size = Mathf.RoundToInt(Mathf.Clamp(face * .46f, 11f, 22f));
            MarketText(new Rect(bounds.x + pad, bounds.y, bounds.width * .62f - pad, face), caption, size, ChapaBrassInk, TextAnchor.MiddleLeft);
            MarketText(new Rect(bounds.x + bounds.width * .62f, bounds.y, bounds.width * .38f - pad, face), value,
                Mathf.RoundToInt(Mathf.Clamp(face * .62f, 13f, 30f)), ChapaBrassInk, TextAnchor.MiddleRight);
        }

        // A coin-like place marker (metal disc with the place number), for the 2nd and 3rd rows.
        private void DrawChapaPlaceCoin(Rect bounds, int place)
        {
            Texture2D disc = RankingDisc();
            RankingDraw(new Rect(bounds.x - 1.5f, bounds.y - 1f, bounds.width + 3f, bounds.height + 3f), disc, new Color(.10f, .04f, .01f, .9f));
            RankingDraw(bounds, disc, RankingMetal(place - 1));
            RankingOutlined(bounds, place.ToString(), Mathf.RoundToInt(bounds.height * .62f), Color.white, ChapaGoldOutline);
        }
    }
}
