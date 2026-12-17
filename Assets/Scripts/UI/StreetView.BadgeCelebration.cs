using UnityEngine;

namespace HayChoriYPaty
{
    // Festejo de insignia nueva sobre la persiana de COBRAR (2026-12-15, a pedido, opción 1 de las maquetas).
    // Con la persiana cerrada, la estatuilla de la vitrina cae con su pedestal, rebota y suena un «clinc»; debajo aparece
    // el cartel «¡CHORIS DE PLATA!». Reutiliza el arte de StreetView.BadgesArt (sin texturas nuevas) y solo alarga la
    // espera de la persiana cuando hay algo que festejar. No cambia insignias, umbrales, premios ni guardado.
    public sealed partial class StreetView
    {
        internal const float BadgeCelebrationHold = 2.4f;
        private const float BadgeDropSeconds = .42f, BadgeDropStagger = .14f, BadgeLandingSoundAt = .05f + BadgeDropSeconds;
        private const int BadgeCelebrationMaxFigures = 3;
        // 2026-12-16 (a pedido): dark brown on the cream sign, well above AA (the former gold barely read).
        private static readonly Color BadgeTitleInk = new Color(.29f, .12f, .02f);
        private static readonly string[] BadgeTierNames = { "BRONCE", "PLATA", "ORO" };
        private int[] badgeCelebration;
        private bool badgeCelebrationLandingSounded;
        private AudioClip badgeLandingClip;

        private bool BadgeCelebrationActive => badgeCelebration != null && badgeCelebration.Length > 0;

        /// <summary>Called from Update once the claim is paid: takes the badges that claim (or earlier rounds) earned.</summary>
        private void BeginBadgeCelebration()
        {
            badgeCelebration = game != null ? game.TakeBadgeCelebrations() : null;
            badgeCelebrationLandingSounded = false;
            if (!BadgeCelebrationActive) { badgeCelebration = null; return; }
            EnsureBadgeShapes(); // Reads the icon atlases outside OnGUI, as the badge case does.
            rewardShutterHold = BadgeCelebrationHold;
        }

        private void UpdateBadgeCelebrationSound(float sinceCovered)
        {
            if (!BadgeCelebrationActive || badgeCelebrationLandingSounded || sinceCovered < BadgeLandingSoundAt) return;
            badgeCelebrationLandingSounded = true;
            PlayRewardShutterSound(ref badgeLandingClip, "Audio/coin-appear-classic", RewardCoinsVolume);
        }

        public static string BadgeCelebrationName(int id)
        {
            if (id == StreetGame.CampaignBadgeCelebrationId) return "COPA DE PLATA";
            if (id == StreetGame.CampaignBadgeCelebrationId + 1) return "COPA DE ORO";
            if (id < 0 || id >= StreetSalesBadges.BadgeCount) return "INSIGNIA";
            return BadgeProductPlurals[id / StreetSalesBadges.TierCount] + " DE " + BadgeTierNames[id % StreetSalesBadges.TierCount];
        }

        public static string BadgeCelebrationTitle(int[] ids)
        {
            if (ids == null || ids.Length == 0) return "";
            return ids.Length == 1 ? "¡" + BadgeCelebrationName(ids[0]) + "!" : "¡" + ids.Length + " INSIGNIAS NUEVAS!";
        }

        public static string BadgeCelebrationSubtitle(int[] ids)
        {
            if (ids == null || ids.Length == 0) return "";
            if (ids.Length > 1)
            {
                var names = new string[Mathf.Min(ids.Length, BadgeCelebrationMaxFigures)];
                for (int i = 0; i < names.Length; i++) names[i] = BadgeCelebrationName(ids[i]);
                return string.Join(" · ", names) + (ids.Length > names.Length ? " Y MÁS" : "");
            }
            int id = ids[0];
            if (id == StreetGame.CampaignBadgeCelebrationId) return "PASASTE TODOS LOS NIVELES";
            if (id == StreetGame.CampaignBadgeCelebrationId + 1) return "TODOS LOS NIVELES SIN EXTRAS";
            if (id < 0 || id >= StreetSalesBadges.BadgeCount) return "";
            return "INSIGNIA NUEVA · VENDISTE " + BadgeNumber(StreetSalesBadges.Threshold(id % StreetSalesBadges.TierCount)) + " " +
                BadgeProductPlurals[id / StreetSalesBadges.TierCount];
        }

        /// <summary>Vertical offset (logical px, negative = above) of a falling statuette <paramref name="t"/> s after it starts.</summary>
        public static float BadgeDropOffset(float t)
        {
            if (t <= 0f) return -620f;
            if (t < BadgeDropSeconds) { float u = t / BadgeDropSeconds; return -620f * (1f - u * u); }
            t -= BadgeDropSeconds;
            if (t < .20f) { float u = t / .20f; return -48f * 4f * u * (1f - u); }
            t -= .20f;
            if (t < .12f) { float u = t / .12f; return -12f * 4f * u * (1f - u); }
            return 0f;
        }

        /// <summary>Pop of the name banner: grows past full size, then settles.</summary>
        public static float BadgeBannerScale(float t)
        {
            if (t <= 0f) return 0f;
            if (t < .18f) return 1.12f * t / .18f;
            if (t < .30f) return Mathf.Lerp(1.12f, 1f, (t - .18f) / .12f);
            return 1f;
        }

        /// <summary>Draws over the closed shutter; <paramref name="t"/> counts from the moment it covered the screen.</summary>
        private void DrawBadgeCelebration(float t)
        {
            if (!BadgeCelebrationActive || t < 0f) return;
            Rect v = CanvasViewport(new Vector2(Screen.width, Screen.height), Screen.safeArea);
            if (v.width <= 0f) return;
            float alpha = 1f - Mathf.Clamp01((t - (rewardShutterHold - .3f)) / .3f);
            if (alpha <= 0f) return;
            float savedCanvas = logicalCanvasHeight, savedScale = layoutVerticalScale;
            Matrix4x4 savedMatrix = GUI.matrix; Color savedColor = GUI.color;
            try
            {
                logicalCanvasHeight = CanvasLogicalHeight(v);
                // Canvas units, no vertical stretch (2026-12-16): LayoutRect only moves positions and MarketText skips it,
                // which on tall phones pulled the statuettes off their pedestals and the line out of the sign.
                layoutVerticalScale = 1f;
                float scale = v.width / W;
                Matrix4x4 canvas = Matrix4x4.TRS(new Vector3(v.x, v.y), Quaternion.identity, new Vector3(scale, scale, 1f));
                GUI.color = new Color(1f, 1f, 1f, alpha);

                int count = Mathf.Min(badgeCelebration.Length, BadgeCelebrationMaxFigures);
                float box = count == 1 ? 150f : 112f, spacing = count == 3 ? 160f : 180f, baseY = logicalCanvasHeight * .5f + 22f;
                for (int i = 0; i < count; i++)
                {
                    float local = t - .05f - i * BadgeDropStagger;
                    if (local <= 0f) continue;
                    float centerX = W * .5f + (i - (count - 1) * .5f) * spacing;
                    GUI.matrix = canvas * Matrix4x4.Translate(new Vector3(0f, BadgeDropOffset(local), 0f));
                    DrawCelebratedTrophy(centerX, baseY, box, badgeCelebration[i], local >= BadgeDropSeconds);
                }

                float pop = BadgeBannerScale(t - .55f - (count - 1) * BadgeDropStagger);
                if (pop > 0f)
                {
                    Rect banner = new Rect(36f, baseY + 22f, W - 72f, 104f);
                    var pivot = new Vector3(banner.center.x, banner.center.y, 0f);
                    GUI.matrix = canvas * Matrix4x4.Translate(pivot) * Matrix4x4.Scale(new Vector3(pop, pop, 1f)) * Matrix4x4.Translate(-pivot);
                    DrawBadgeCase(banner);
                    RankingOutlined(new Rect(banner.x + 12f, banner.y + 12f, banner.width - 24f, 46f), BadgeCelebrationTitle(badgeCelebration),
                        count == 1 ? 30 : 28, BadgeTitleInk, Color.white, TextAnchor.MiddleCenter, 1.2f);
                    MarketText(new Rect(banner.x + 12f, banner.y + 60f, banner.width - 24f, 30f), BadgeCelebrationSubtitle(badgeCelebration),
                        count == 1 ? 15 : 13, MarketInk);
                }
            }
            finally
            {
                GUI.matrix = savedMatrix; GUI.color = savedColor;
                logicalCanvasHeight = savedCanvas; layoutVerticalScale = savedScale;
            }
        }

        private void DrawCelebratedTrophy(float centerX, float baseY, float box, int id, bool landed)
        {
            bool campaign = id >= StreetGame.CampaignBadgeCelebrationId;
            int tier = campaign ? (id == StreetGame.CampaignBadgeCelebrationId ? 1 : 2) : id % StreetSalesBadges.TierCount;
            float pedestalWidth = box * .8f, pedestalHeight = box * .36f;
            Rect pedestal = new Rect(centerX - pedestalWidth * .5f, baseY - pedestalHeight, pedestalWidth, pedestalHeight);
            Texture2D figure = campaign ? CampaignBadgeStar(tier, true) : BadgeStatuette(id / StreetSalesBadges.TierCount, tier, true);
            float fw = box * (campaign ? .72f : 1f), fh = fw;
            if (figure != null && !campaign)
            {
                float aspect = figure.width / (float)figure.height;
                if (aspect >= 1f) fh = fw / aspect; else fw = fh * aspect;
            }
            Rect art = new Rect(centerX - fw * .5f, pedestal.y + 4f - fh, fw, fh);
            if (landed)
            {
                float glow = Mathf.Max(fw, fh) * 1.8f;
                RankingDraw(new Rect(art.center.x - glow * .5f, art.center.y - glow * .5f, glow, glow), BadgeGlow(), Color.white);
            }
            RankingPill(new Rect(pedestal.x - 4f, pedestal.yMax - 4f, pedestal.width + 8f, 7f), new Color(.10f, .04f, .0f, .30f));
            DrawBadgePedestal(pedestal, tier, true);
            if (figure != null) GUI.DrawTexture(LayoutRect(art), figure, ScaleMode.StretchToFill, true);
            Rect plaque = new Rect(pedestal.center.x - pedestal.width * .32f, pedestal.y + pedestal.height * .30f, pedestal.width * .64f, 16f);
            RankingPill(plaque, Color.Lerp(BadgeMetal(tier), Color.white, .25f), 4f);
            MarketText(plaque, campaign ? "COPA" : BadgeNumber(StreetSalesBadges.Threshold(tier)), 11, MarketInk);
            if (!landed) return;
            // Same sparkle count as the badge case: one for bronze, two for silver, three for gold.
            Vector2[] spots = { new Vector2(.92f, .10f), new Vector2(.06f, .28f), new Vector2(.84f, .62f) };
            for (int i = 0; i <= tier; i++)
            {
                float size = i == 0 ? 18f : 14f;
                DrawRankingStar(new Rect(art.x + art.width * spots[i].x - size * .5f, art.y + art.height * spots[i].y - size * .5f, size, size));
            }
        }
    }
}
