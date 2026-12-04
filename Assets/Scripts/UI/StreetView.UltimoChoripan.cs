using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace HayChoriYPaty
{
    // «El Último Choripán» (specs/features/ultimo-choripan.md): the one-off ending after the first win of the last level (Boca).
    // Pure presentation drawn over the whole screen; it never touches economy, unlocks or the save.
    public sealed partial class StreetView
    {
        private const string FinaleResourceRoot = "Finale/";
        private const int UltimoChoripanSkipAction = 8800;
        // Shot boundaries (seconds from the start). The table in the contract mirrors these values.
        internal const float FinaleSurpriseAt = 10f, FinalePartyAt = 11f, FinaleCloseUpAt = 20f, FinaleBiteAt = 25f,
            FinaleMemoriesAt = 30f, FinaleThanksAt = 42f, FinaleShutterAt = 50f, FinaleFinAt = 55f,
            FinaleQuestionAt = 55.6f, FinalePromptAt = 57f, FinaleSkipVisibleAt = 1.5f, FinaleSkipTarget = 52.5f;
        private const float FinaleMemoryInterval = .5f;
        // Short photo captions by stable ID (0–14); the selector's full names do not fit a small polaroid.
        private static readonly string[] FinaleCardNames =
        {
            "ALL BOYS", "NUEVA CHICAGO", "VÉLEZ", "FERRO", "INDEPENDIENTE", "RACING", "SAN LORENZO", "RIVER", "BOCA",
            "CAMIONEROS", "LOS REDONDOS", "HURACÁN", "ARGENTINOS", "LA RENGA", "LUJÁN"
        };
        private static readonly Color FinaleInk = new Color(.06f, .05f, .09f);
        private static readonly Color FinaleCream = new Color(1f, .96f, .84f);
        private static readonly Color FinaleGold = new Color(1f, .80f, .22f);
        private static readonly Color[] FinaleSparkColors =
        {
            new Color(1f, .82f, .25f), new Color(.45f, .80f, 1f), new Color(1f, .36f, .38f),
            new Color(.55f, 1f, .55f), new Color(1f, 1f, 1f), new Color(.95f, .5f, 1f)
        };
        // Fireworks: start times (s) and normalized screen centers. Two dense volleys: the surprise party and the closing celebration.
        private static readonly Vector3[] FinaleFireworks =
        {
            new Vector3(10.15f, .50f, .16f), new Vector3(11.2f, .24f, .12f), new Vector3(12.4f, .76f, .18f),
            new Vector3(13.5f, .44f, .08f), new Vector3(15f, .82f, .10f), new Vector3(16.2f, .18f, .20f),
            new Vector3(17.8f, .62f, .13f), new Vector3(19f, .34f, .17f),
            new Vector3(42.2f, .50f, .12f), new Vector3(42.8f, .22f, .18f), new Vector3(43.3f, .78f, .10f),
            new Vector3(43.9f, .40f, .20f), new Vector3(44.4f, .66f, .08f), new Vector3(45f, .16f, .11f),
            new Vector3(45.5f, .86f, .19f), new Vector3(46.1f, .54f, .15f), new Vector3(46.6f, .30f, .09f),
            new Vector3(47.2f, .72f, .16f), new Vector3(47.8f, .48f, .11f), new Vector3(48.4f, .20f, .14f),
            new Vector3(49f, .80f, .13f)
        };
        private const float FinaleFireworkLife = 1.7f;

        // Separate flag: skipping moves the start back 52.5 s, which may be before the app's own start (negative time).
        private bool ultimoChoripanRunning;
        private float ultimoChoripanStarted;
        private bool ultimoChoripanSkipHeld;
        private bool ultimoChoripanQuestionSounded;
        private int ultimoChoripanFireworksSounded;
        private Texture2D finaleNight, finaleParty, finaleWalkBack, finaleSurprised, finaleCrowd, finaleWorkers,
            finaleReceive, finaleBite, finaleSoftDisc;
        private bool finaleArtLoaded;
        private AudioClip finaleQuestionClip, finaleFireworkClip;
        private long[] finaleStats;

        private bool UltimoChoripanActive => ultimoChoripanRunning;
#if UNITY_EDITOR
        private float ultimoChoripanFrozenElapsed = -1f; // Editor captures only: holds one exact frame of the timeline.
        private float UltimoChoripanElapsed => !UltimoChoripanActive ? 0f
            : ultimoChoripanFrozenElapsed >= 0f ? ultimoChoripanFrozenElapsed : Time.unscaledTime - ultimoChoripanStarted;
#else
        private float UltimoChoripanElapsed => UltimoChoripanActive ? Time.unscaledTime - ultimoChoripanStarted : 0f;
#endif
        // The barrio music starts with the surprise, not while the street is dark and empty.
        private bool UltimoChoripanMutesHubMusic => UltimoChoripanActive && UltimoChoripanElapsed < FinaleSurpriseAt;

        /// <summary>True only for the claim of the first win of the last campaign position (Boca, stable ID 8, since 2026-12-03),
        /// after statistics include it.</summary>
        public static bool ShouldPlayUltimoChoripan(int levelId, StreetPlayerStatistics statistics)
        {
            int finale = StreetSimulation.CampaignLevelAt(StreetSimulation.CampaignOrder.Length - 1);
            return levelId == finale && statistics != null && statistics.winsByLevel != null &&
                finale < statistics.winsByLevel.Length && statistics.winsByLevel[finale] == 1;
        }

        // TEMPORARY TEST HOOK (2026-12-04, user request, NOT for production): leaving the result of Los Redondos (ID 10),
        // won or lost, plays the ending so it can be tried on a phone without beating the whole campaign.
        // Remove before release: delete this field, StartUltimoChoripanTestHook and every call to it ("TestHook").
        private static readonly bool UltimoChoripanLosRedondosTestHook = true;

        private void StartUltimoChoripanTestHook(int finishedLevel)
        {
            if (UltimoChoripanLosRedondosTestHook && finishedLevel == StreetSimulation.LosRedondosTowerDefenseCampaignLevelId)
                StartUltimoChoripan();
        }

        private void StartUltimoChoripan()
        {
            if (UltimoChoripanActive) return;
            EnsureFinaleArt();
            StreetPlayerStatistics statistics = game != null ? game.PlayerStatistics : null;
            long courts = 0;
            if (statistics?.winsByLevel != null)
                for (int i = 0; i < statistics.winsByLevel.Length; i++) if (statistics.winsByLevel[i] > 0) courts++;
            finaleStats = new[]
            {
                courts,
                statistics?.deliveredByProduct != null && statistics.deliveredByProduct.Length > 0 ? statistics.deliveredByProduct[0] : 0L,
                statistics?.customersAttended ?? 0L,
                statistics?.wins ?? 0L
            };
            // The barrio is the screen underneath: it is what remains when the ending finishes.
            levelSelectActive = false; marketActive = false; marketFromSelector = false;
            badgesActive = false; rankingActive = false; settingsActive = false;
            CloseProfile();
            hubActive = true;
            pressedAction = 0;
            ultimoChoripanSkipHeld = false;
            ultimoChoripanQuestionSounded = false;
            ultimoChoripanFireworksSounded = 0;
            Font.textureRebuilt -= HandleFinaleFontRebuilt;
            Font.textureRebuilt += HandleFinaleFontRebuilt;
            PrewarmFinaleGlyphs();
            ultimoChoripanStarted = Time.unscaledTime;
            ultimoChoripanRunning = true;
        }

        private void FinishUltimoChoripan()
        {
            ultimoChoripanRunning = false;
            Font.textureRebuilt -= HandleFinaleFontRebuilt;
            finaleTextStyles.Clear();
#if UNITY_EDITOR
            ultimoChoripanFrozenElapsed = -1f;
#endif
            ultimoChoripanSkipHeld = false;
            pressedAction = 0;
            hubActive = true;
            // The ending plays once: give its full-screen plates back instead of keeping them for the session.
            foreach (Texture2D art in new[] { finaleNight, finaleParty, finaleWalkBack, finaleSurprised, finaleCrowd, finaleWorkers,
                         finaleReceive, finaleBite })
                if (art != null) Resources.UnloadAsset(art);
            finaleNight = finaleParty = finaleWalkBack = finaleSurprised = finaleCrowd = finaleWorkers = finaleReceive = finaleBite = null;
            finaleArtLoaded = false;
        }

        private void SkipUltimoChoripan()
        {
            if (UltimoChoripanElapsed >= FinaleSkipTarget) return;
            ultimoChoripanStarted = Time.unscaledTime - FinaleSkipTarget;
            // Fireworks that were skipped stay silent.
            ultimoChoripanFireworksSounded = FinaleFireworks.Length;
        }

        private void EnsureFinaleArt()
        {
            if (finaleArtLoaded) return;
            finaleArtLoaded = true;
            finaleNight = Resources.Load<Texture2D>(FinaleResourceRoot + "finale-barrio-night-v1");
            finaleParty = Resources.Load<Texture2D>(FinaleResourceRoot + "finale-barrio-party-v1");
            finaleWalkBack = Resources.Load<Texture2D>(FinaleResourceRoot + "finale-puestero-walk-back-v1");
            finaleSurprised = Resources.Load<Texture2D>(FinaleResourceRoot + "finale-puestero-surprised-v1");
            finaleCrowd = Resources.Load<Texture2D>(FinaleResourceRoot + "finale-crowd-mixed-v1");
            finaleWorkers = Resources.Load<Texture2D>(FinaleResourceRoot + "finale-workers-cheer-v1");
            finaleReceive = Resources.Load<Texture2D>(FinaleResourceRoot + "finale-ultimo-choripan-receive-v1");
            finaleBite = Resources.Load<Texture2D>(FinaleResourceRoot + "finale-ultimo-choripan-bite-v1");
            if (rewardShutterPanel == null) rewardShutterPanel = Resources.Load<Texture2D>("street-reward-shutter-v1");
        }

        // ---------------------------------------------------------------- Update / input

        private void UpdateUltimoChoripan()
        {
            float t = UltimoChoripanElapsed;
            if (!ultimoChoripanQuestionSounded && t >= FinaleQuestionAt)
            {
                ultimoChoripanQuestionSounded = true;
                PlayRewardShutterSound(ref finaleQuestionClip, "Audio/order-complete-bubble", .8f);
            }
            while (ultimoChoripanFireworksSounded < FinaleFireworks.Length && t >= FinaleFireworks[ultimoChoripanFireworksSounded].x)
            {
                // Only bursts that happen now are heard; a long frame never plays a backlog.
                if (t - FinaleFireworks[ultimoChoripanFireworksSounded].x < .25f)
                    PlayRewardShutterSound(ref finaleFireworkClip, "Audio/coin-appear-classic", .35f);
                ultimoChoripanFireworksSounded++;
            }
            if (RewardShutterActive) return; // The opening shutter owns the screen for its last half second.
#if ENABLE_INPUT_SYSTEM
            bool down = false, up = false; Vector2 pixel = default;
            Touchscreen touch = Touchscreen.current; Mouse mouse = Mouse.current;
            if (touch != null && (touch.primaryTouch.press.isPressed || touch.primaryTouch.press.wasReleasedThisFrame))
            {
                pixel = touch.primaryTouch.position.ReadValue();
                down = touch.primaryTouch.press.wasPressedThisFrame; up = touch.primaryTouch.press.wasReleasedThisFrame;
            }
            else if (mouse != null)
            {
                pixel = mouse.position.ReadValue();
                down = mouse.leftButton.wasPressedThisFrame; up = mouse.leftButton.wasReleasedThisFrame;
            }
            HandleUltimoChoripanPointer(new Vector2(pixel.x, Screen.height - pixel.y), down, up);
#endif
        }

        /// <summary>Pointer in top-left physical pixels. SALTAR jumps to the shutter; only a tap after FIN? leaves.</summary>
        private void HandleUltimoChoripanPointer(Vector2 point, bool down, bool up)
        {
            float t = UltimoChoripanElapsed;
            bool skipVisible = t >= FinaleSkipVisibleAt && t < FinaleSkipTarget;
            bool onSkip = skipVisible && UltimoChoripanSkipScreenRect().Contains(point);
            if (down)
            {
                ultimoChoripanSkipHeld = onSkip;
                pressedAction = onSkip ? UltimoChoripanSkipAction : 0;
            }
            if (!up) return;
            bool wasSkip = ultimoChoripanSkipHeld;
            ultimoChoripanSkipHeld = false;
            pressedAction = 0;
            if (wasSkip && onSkip) SkipUltimoChoripan();
            else if (!wasSkip && t >= FinalePromptAt) FinishUltimoChoripan();
        }

        private Rect UltimoChoripanSkipLogicalBounds() => new Rect(W - 150f, 16f, 134f, 52f);

        private Rect UltimoChoripanSkipScreenRect()
        {
            Rect v = CanvasViewport(new Vector2(Screen.width, Screen.height), Screen.safeArea);
            float scale = v.width / W, vertical = CanvasLogicalHeight(v) / H;
            Rect b = UltimoChoripanSkipLogicalBounds();
            return new Rect(v.x + b.x * scale, v.y + b.y * vertical * scale, b.width * scale, b.height * scale);
        }

        // ---------------------------------------------------------------- Drawing

        private void DrawUltimoChoripan()
        {
            if (!UltimoChoripanActive) return;
            EnsureFinaleArt();
            Styles();
            float t = UltimoChoripanElapsed;
            Matrix4x4 previousMatrix = GUI.matrix; Color previousColor = GUI.color;
            try
            {
                GUI.matrix = Matrix4x4.identity;
                float sw = Screen.width, sh = Screen.height;
                GUI.color = Color.black;
                GUI.DrawTexture(new Rect(0, 0, sw, sh), Texture2D.whiteTexture);
                GUI.color = Color.white;
                if (t < FinaleSurpriseAt) DrawFinaleHomecoming(t, sw, sh);
                else if (t < FinaleCloseUpAt) DrawFinaleParty(t, sw, sh, true);
                else if (t < FinaleMemoriesAt) DrawFinaleCloseUp(t, sw, sh);
                else if (t < FinaleThanksAt) DrawFinaleMemories(t, sw, sh);
                else DrawFinaleParty(t, sw, sh, false);
                if (t >= FinaleShutterAt) DrawFinaleShutter(t, sw, sh);
                // Fade in from black over the opening shutter.
                if (t < 1f)
                {
                    GUI.color = new Color(0f, 0f, 0f, 1f - t);
                    GUI.DrawTexture(new Rect(0, 0, sw, sh), Texture2D.whiteTexture);
                }
                GUI.color = Color.white;
                if (t >= FinaleSkipVisibleAt && t < FinaleSkipTarget) DrawFinaleSkipButton();
            }
            finally { GUI.matrix = previousMatrix; GUI.color = previousColor; }
        }

        private void DrawFinaleSkipButton()
        {
            Rect v = CanvasViewport(new Vector2(Screen.width, Screen.height), Screen.safeArea);
            if (v.width <= 0f) return;
            float previousVertical = layoutVerticalScale;
            logicalCanvasHeight = CanvasLogicalHeight(v);
            layoutVerticalScale = logicalCanvasHeight / H;
            GUI.matrix = Matrix4x4.TRS(new Vector3(v.x, v.y), Quaternion.identity, new Vector3(v.width / W, v.width / W, 1f));
            float alpha = Mathf.Clamp01((UltimoChoripanElapsed - FinaleSkipVisibleAt) / .4f);
            GUI.color = new Color(1f, 1f, 1f, alpha);
            // Input is read in Update (HandleUltimoChoripanPointer); the native button must do nothing on its own.
            DrawStandardButton(UltimoChoripanSkipLogicalBounds(), UltimoChoripanSkipAction, "SALTAR", true, () => { });
            GUI.color = Color.white;
            GUI.matrix = Matrix4x4.identity;
            layoutVerticalScale = previousVertical;
        }

        // Shot 1–2: the dark, empty barrio; the puestero walks back to his stall and turns around puzzled.
        private void DrawFinaleHomecoming(float t, float sw, float sh)
        {
            float push = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t / 9f));
            float zoom = 1f + .22f * push;
            Vector2 focus = Vector2.Lerp(new Vector2(.5f, .5f), new Vector2(.32f, .40f), push);
            if (finaleNight != null) DrawFinaleFullBleed(finaleNight, Color.white, zoom, focus, sw, sh);
            else DrawFinaleFullBleed(hubBackdrop != null ? hubBackdrop : coverArt, new Color(.20f, .25f, .45f), zoom, focus, sw, sh);
            DrawFinaleVignette(sw, sh, .55f);

            // A single stall bulb flickers once he stops in front of it.
            if (t >= 6.5f)
            {
                float flicker = Mathf.PerlinNoise(t * 9f, .3f) > .45f ? 1f : .15f;
                DrawFinaleGlow(new Vector2(sw * .30f, sh * .30f), sw * .26f, new Color(1f, .78f, .38f, .55f * flicker));
            }

            if (t < 7f)
            {
                float k = Mathf.Clamp01(t / 7f);
                float baseY = Mathf.Lerp(sh * 1.10f, sh * .80f, k), height = Mathf.Lerp(sh * .44f, sh * .30f, k);
                float x = Mathf.Lerp(sw * .55f, sw * .44f, k);
                if (finaleWalkBack != null)
                    DrawFinaleSheetFrame(finaleWalkBack, 4, Mathf.FloorToInt(t * 6f) % 4, x, baseY, height, Color.white);
            }
            else DrawFinalePuestero(t, sw, sh, false);

            if (t >= .8f && t < 3.6f) DrawFinaleCaption("Después de la Bombonera…", FadeWindow(t, .8f, 3.6f), sw, sh, .86f);
            else if (t >= 3.8f && t < 6.8f) DrawFinaleCaption("…de vuelta en el barrio.", FadeWindow(t, 3.8f, 6.8f), sw, sh, .86f);
            else if (t >= 7.3f) DrawFinaleCaption("¿Y acá qué pasó?", FadeWindow(t, 7.3f, 10.2f), sw, sh, .14f);
        }

        // Shots 3–4 and 7: lights on, ¡SORPRESA!, fireworks, the whole barrio jumping (shot 7 without text).
        private void DrawFinaleParty(float t, float sw, float sh, bool surprise)
        {
            float local = surprise ? t - FinaleSurpriseAt : t - FinaleThanksAt;
            float zoom = surprise ? Mathf.Lerp(1.16f, 1.04f, Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(local / 4f))) : 1.02f;
            Vector2 focus = new Vector2(.42f, .42f);
            if (finaleParty != null) DrawFinaleFullBleed(finaleParty, Color.white, zoom, focus, sw, sh);
            else
            {
                DrawFinaleFullBleed(hubBackdrop != null ? hubBackdrop : coverArt, new Color(.80f, .62f, .62f), zoom, focus, sw, sh);
                DrawFinaleGarlands(t, sw, sh);
            }
            DrawFinaleVignette(sw, sh, .35f);
            DrawFinaleFireworks(t, sw, sh);

            if (finaleCrowd != null)
            {
                float jump = Mathf.Abs(Mathf.Sin(t * 5.2f)) * sh * .018f;
                float width = sw * 1.12f, height = width * finaleCrowd.height / Mathf.Max(1f, finaleCrowd.width);
                GUI.DrawTexture(new Rect((sw - width) * .5f, sh * .86f - height - jump, width, height), finaleCrowd, ScaleMode.StretchToFill, true);
            }
            DrawFinalePuestero(t, sw, sh, true);
            if (finaleWorkers != null)
            {
                float[] xs = { .10f, .29f, .50f, .71f, .90f };
                for (int i = 0; i < xs.Length; i++)
                {
                    float hop = Mathf.Max(0f, Mathf.Sin(t * 6.3f + i * 1.3f)) * sh * .035f;
                    DrawFinaleSheetFrame(finaleWorkers, 5, i, sw * xs[i], sh * .985f - hop, sh * .20f, Color.white);
                }
            }
            DrawFinaleConfetti(t - FinaleSurpriseAt, sw, sh, surprise ? 1f : .6f);

            if (surprise)
            {
                // Brief white flash when the lights come on, under the title so ¡SORPRESA! pops over it.
                if (local < .7f)
                {
                    GUI.color = new Color(1f, 1f, 1f, 1f - local / .7f);
                    GUI.DrawTexture(new Rect(0, 0, sw, sh), Texture2D.whiteTexture);
                    GUI.color = Color.white;
                }
                if (local < 3.6f)
                    DrawFinaleTitle("¡SORPRESA!", PopScale(local, .45f), Mathf.Clamp01((3.6f - local) / .4f), sw, sh, .20f, .135f, FinaleGold);
            }
            // Shot 7 has no title: the last volley of fireworks says it on its own.
        }

        private void DrawFinalePuestero(float t, float sw, float sh, bool celebrating)
        {
            if (finaleSurprised != null)
            {
                float hop = celebrating ? Mathf.Max(0f, Mathf.Sin(t * 5.6f)) * sh * .03f : 0f;
                DrawFinaleSheetFrame(finaleSurprised, 2, celebrating ? 1 : 0, sw * .5f, sh * (celebrating ? .80f : .80f) - hop,
                    sh * .30f, Color.white);
                return;
            }
            if (!celebrating || parrilleroIcon == null) return; // Without the full-body art, the dark street stays empty.
            // Provisional: the exact gameplay portrait pops up from the bottom with a happy bounce.
            float rise = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((t - FinaleSurpriseAt) / .5f));
            float bounce = Mathf.Abs(Mathf.Sin(t * 4.8f)) * sh * .02f;
            float width = sw * .62f, height = width * parrilleroIcon.height / Mathf.Max(1f, parrilleroIcon.width);
            GUI.DrawTexture(new Rect((sw - width) * .5f, sh - height * rise * .92f - bounce, width, height), parrilleroIcon,
                ScaleMode.StretchToFill, true);
        }

        // Shot 5: the team hands him the last choripán; he bites it.
        private void DrawFinaleCloseUp(float t, float sw, float sh)
        {
            float local = t - FinaleCloseUpAt;
            bool bite = t >= FinaleBiteAt;
            Texture2D receive = finaleReceive != null ? finaleReceive : coverArt;
            Texture2D bitePlate = finaleBite != null ? finaleBite : receive;
            float zoom = bite ? Mathf.Lerp(1.10f, 1.22f, (t - FinaleBiteAt) / 5f) : Mathf.Lerp(1f, 1.10f, local / 5f);
            Vector2 focus = new Vector2(.5f, finaleReceive != null ? .45f : .62f);
            DrawFinaleFullBleed(bite ? bitePlate : receive, Color.white, zoom, focus, sw, sh);
            // Short crossfade into the bite when both plates exist.
            if (bite && finaleBite != null && t < FinaleBiteAt + .4f)
            {
                GUI.color = new Color(1f, 1f, 1f, 1f - (t - FinaleBiteAt) / .4f);
                DrawFinaleFullBleed(receive, Color.white, Mathf.Lerp(1f, 1.10f, 1f), focus, sw, sh);
                GUI.color = Color.white;
            }
            DrawFinaleVignette(sw, sh, .30f);
            // Cinema bars.
            float bar = sh * .075f * Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(local / .6f));
            GUI.color = Color.black;
            GUI.DrawTexture(new Rect(0, 0, sw, bar), Texture2D.whiteTexture);
            GUI.DrawTexture(new Rect(0, sh - bar, sw, bar), Texture2D.whiteTexture);
            GUI.color = Color.white;
            if (local >= 1f)
                DrawFinaleTitle("EL ÚLTIMO\nCHORIPÁN", PopScale(local - 1f, .5f), FadeWindow(t, FinaleCloseUpAt + 1f, FinaleMemoriesAt),
                    sw, sh, .80f, .105f, FinaleCream);
        }

        // Shot 6: fifteen photos on three strings and the player's own numbers.
        private void DrawFinaleMemories(float t, float sw, float sh)
        {
            float local = t - FinaleMemoriesAt;
            if (finaleParty != null) DrawFinaleFullBleed(finaleParty, new Color(.38f, .36f, .42f), 1.04f, new Vector2(.42f, .42f), sw, sh);
            else DrawFinaleFullBleed(hubBackdrop != null ? hubBackdrop : coverArt, new Color(.30f, .26f, .32f), 1.04f, new Vector2(.42f, .42f), sw, sh);
            DrawFinaleVignette(sw, sh, .45f);

            int count = StreetSimulation.CampaignOrder.Length;
            const int perRow = 5;
            float cardWidth = Mathf.Min(sw * .178f, sh * .11f), cardHeight = cardWidth * 184f / 244f;
            for (int row = 0; row * perRow < count; row++)
            {
                float y = sh * (.11f + row * .195f);
                DrawFinaleString(sw, y, sh * .03f);
                for (int c = 0; c < perRow; c++)
                {
                    int position = row * perRow + c;
                    if (position >= count) break;
                    float appear = local - position * FinaleMemoryInterval;
                    if (appear < 0f) continue;
                    float drop = Mathf.Clamp01(appear / .35f);
                    float settle = drop < 1f ? 0f : Mathf.Sin(Mathf.Min(appear - .35f, 1.2f) * 9f) * Mathf.Exp(-(appear - .35f) * 3f);
                    float cx = sw * (.11f + c * .195f);
                    float sag = Mathf.Sin(Mathf.PI * (cx / sw)) * sh * .03f;
                    float top = y + sag - sh * .08f * (1f - drop) + sh * .006f;
                    float angle = ((position * 37) % 9 - 4) * 1.2f + settle * 6f;
                    DrawFinaleMemoryCard(StreetSimulation.CampaignLevelAt(position), new Rect(cx - cardWidth * .5f, top, cardWidth, cardHeight),
                        angle, drop);
                }
            }

            // The player's numbers, counting up line by line on a dark board.
            string[] labels = { "CANCHAS GANADAS", "CHORIS VENDIDOS", "HINCHAS ATENDIDOS", "PARTIDOS GANADOS" };
            Rect board = new Rect(sw * .08f, sh * .69f, sw * .84f, sh * .24f);
            float boardAlpha = Mathf.Clamp01((local - 6.5f) / .5f);
            if (boardAlpha <= 0f) return;
            GUI.color = new Color(.05f, .07f, .06f, .78f * boardAlpha);
            GUI.DrawTexture(board, Texture2D.whiteTexture);
            GUI.color = new Color(FinaleCream.r, FinaleCream.g, FinaleCream.b, .5f * boardAlpha);
            float edge = Mathf.Max(2f, sw * .005f);
            GUI.DrawTexture(new Rect(board.x, board.y, board.width, edge), Texture2D.whiteTexture);
            GUI.DrawTexture(new Rect(board.x, board.yMax - edge, board.width, edge), Texture2D.whiteTexture);
            GUI.color = Color.white;
            float lineHeight = board.height / labels.Length;
            for (int i = 0; i < labels.Length; i++)
            {
                float start = 7f + i * .9f;
                if (local < start) break;
                float k = Mathf.Clamp01((local - start) / 1.1f);
                long value = finaleStats != null && i < finaleStats.Length ? finaleStats[i] : 0L;
                long shown = (long)Mathf.Round(value * Mathf.SmoothStep(0f, 1f, k));
                Rect line = new Rect(board.x + board.width * .05f, board.y + i * lineHeight, board.width * .9f, lineHeight);
                float alpha = Mathf.Clamp01((local - start) / .3f) * boardAlpha;
                DrawFinaleText(line, labels[i], lineHeight * .40f, FinaleCream, FinaleInk, menuFont, TextAnchor.MiddleLeft, alpha);
                DrawFinaleText(line, shown.ToString("N0", System.Globalization.CultureInfo.GetCultureInfo("es-AR")),
                    lineHeight * .52f, FinaleGold, FinaleInk, menuFont, TextAnchor.MiddleRight, alpha);
            }
        }

        private void DrawFinaleMemoryCard(int levelId, Rect card, float angle, float alpha)
        {
            int key = levelId * 2 + 1;
            if (!selectorCardSurfaces.TryGetValue(key, out Texture2D surface) || surface == null)
            {
                surface = CreateLevelSelectorCardSurface(levelId, true);
                selectorCardSurfaces[key] = surface;
            }
            Matrix4x4 matrix = GUI.matrix;
            GUIUtility.RotateAroundPivot(angle, new Vector2(card.center.x, card.y));
            GUI.color = new Color(0f, 0f, 0f, .35f * alpha);
            GUI.DrawTexture(new Rect(card.x + card.width * .04f, card.y + card.height * .05f, card.width, card.height), Texture2D.whiteTexture);
            GUI.color = new Color(1f, 1f, 1f, alpha);
            GUI.DrawTexture(card, surface, ScaleMode.StretchToFill, true);
            float scale = card.width / 244f;
            Texture2D crest = LevelCrestForLevel(levelId);
            if (crest != null) DrawLevelCrest(new Rect(card.x + 8f * scale, card.y + 8f * scale, 38f * scale, 42f * scale), crest);
            string name = levelId >= 0 && levelId < FinaleCardNames.Length ? FinaleCardNames[levelId]
                : ClubVisualTheme.ForLevel(levelId).ClubName.ToUpperInvariant();
            DrawFinaleText(new Rect(card.x + 6f * scale, card.y + 128f * scale, card.width - 12f * scale, 50f * scale), name,
                Mathf.Max(7f, 24f * scale), FinaleInk, Color.clear, menuFont, TextAnchor.MiddleCenter, alpha, true);
            // Clothespin.
            GUI.color = new Color(.72f, .52f, .30f, alpha);
            GUI.DrawTexture(new Rect(card.center.x - card.width * .035f, card.y - card.height * .10f, card.width * .07f, card.height * .2f),
                Texture2D.whiteTexture);
            GUI.color = Color.white;
            GUI.matrix = matrix;
        }

        private static void DrawFinaleString(float sw, float y, float sag) =>
            DrawFinaleString(sw, y, sag, new Color(.92f, .88f, .78f, .85f));

        private static void DrawFinaleString(float sw, float y, float sag, Color color)
        {
            GUI.color = color;
            const int segments = 24;
            float thickness = Mathf.Max(2f, sw * .004f);
            for (int i = 0; i < segments; i++)
            {
                float x0 = sw * i / segments;
                float yy = y + Mathf.Sin(Mathf.PI * (x0 + sw * .5f / segments) / sw) * sag;
                GUI.DrawTexture(new Rect(x0, yy, sw / segments + 1f, thickness), Texture2D.whiteTexture);
            }
            GUI.color = Color.white;
        }

        // Shots 8–9: the stall shutter comes down with FIN painted on it, then the «?».
        private void DrawFinaleShutter(float t, float sw, float sh)
        {
            float k = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((t - FinaleShutterAt) / (FinaleFinAt - FinaleShutterAt - .6f)));
            float bottom = sh * k;
            Texture2D panel = rewardShutterPanel;
            GUI.color = panel != null ? new Color(.74f, .78f, .86f) : new Color(.13f, .36f, .56f);
            // The panel art is half a screen tall with its riveted edge at the bottom: stack two so it reaches the top.
            GUI.DrawTexture(new Rect(0f, bottom - sh * .5f, sw, sh * .5f), panel != null ? panel : Texture2D.whiteTexture, ScaleMode.StretchToFill, true);
            GUI.DrawTexture(new Rect(0f, bottom - sh, sw, sh * .5f), panel != null ? panel : Texture2D.whiteTexture, ScaleMode.StretchToFill, true);
            GUI.color = Color.white;

            // Slightly above center: IMGUI turned this scaled title into solid white blocks when it was centered exactly
            // on the middle of the screen (reproduced in Game view captures 2026-12-03).
            float textCenter = bottom - sh * .58f;
            float size = Mathf.Min(sw * .30f, sh * .17f);
            Rect fin = new Rect(0f, textCenter - size * .7f, sw, size * 1.4f);
            if (t < FinaleQuestionAt)
            {
                DrawFinaleText(fin, "FIN", size, Color.white, FinaleInk, menuFont, TextAnchor.MiddleCenter, 1f);
            }
            else
            {
                // FIN shifts a little left to make room for the question mark, which pops and wobbles.
                float shift = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((t - FinaleQuestionAt) / .25f)) * size * .32f;
                DrawFinaleText(new Rect(fin.x - shift, fin.y, fin.width, fin.height), "FIN", size, Color.white, FinaleInk,
                    menuFont, TextAnchor.MiddleCenter, 1f);
                float pop = PopScale(t - FinaleQuestionAt, .35f);
                float wobble = Mathf.Sin((t - FinaleQuestionAt) * 7f) * 10f * Mathf.Exp(-(t - FinaleQuestionAt) * 1.2f);
                Vector2 pivot = new Vector2(sw * .5f + size * .95f - shift, textCenter);
                Matrix4x4 matrix = GUI.matrix;
                GUIUtility.RotateAroundPivot(wobble + 8f, pivot);
                DrawFinaleText(new Rect(pivot.x - size, pivot.y - size * .7f, size * 2f, size * 1.4f), "?", size * pop, FinaleGold,
                    FinaleInk, menuFont, TextAnchor.MiddleCenter, 1f);
                GUI.matrix = matrix;
            }
            if (t >= FinalePromptAt)
            {
                float blink = .55f + .45f * Mathf.Sin((t - FinalePromptAt) * 3.2f);
                DrawFinaleText(new Rect(0f, sh * .80f, sw, sh * .06f), "TOCÁ PARA VOLVER AL BARRIO",
                    Mathf.Min(sw * .045f, sh * .028f), Color.white, FinaleInk, googleSansFont, TextAnchor.MiddleCenter,
                    Mathf.Clamp01((t - FinalePromptAt) / .4f) * blink);
            }
        }

        // ---------------------------------------------------------------- Helpers

        private static float FadeWindow(float t, float start, float end, float fade = .45f) =>
            Mathf.Clamp01((t - start) / fade) * Mathf.Clamp01((end - t) / fade);

        /// <summary>Overshooting pop: 0 → 1.18 → 1 within <paramref name="duration"/> seconds.</summary>
        private static float PopScale(float local, float duration)
        {
            if (local <= 0f) return 0f;
            float k = Mathf.Clamp01(local / duration);
            return k < .6f ? Mathf.Lerp(0f, 1.18f, k / .6f) : Mathf.Lerp(1.18f, 1f, (k - .6f) / .4f);
        }

        /// <summary>Scale-and-crop with an extra zoom centered on a normalized point of the texture.</summary>
        private static void DrawFinaleFullBleed(Texture2D texture, Color tint, float zoom, Vector2 focus, float sw, float sh)
        {
            if (texture == null) return;
            float scale = Mathf.Max(sw / texture.width, sh / texture.height) * Mathf.Max(1f, zoom);
            float width = texture.width * scale, height = texture.height * scale;
            float x = Mathf.Clamp(sw * .5f - focus.x * width, sw - width, 0f);
            float y = Mathf.Clamp(sh * .5f - focus.y * height, sh - height, 0f);
            Color previous = GUI.color;
            // Linear projects multiply in linear space: convert the authored (perceived) tint so night reads as night.
            Color applied = QualitySettings.activeColorSpace == ColorSpace.Linear ? tint.linear : tint;
            GUI.color = new Color(applied.r, applied.g, applied.b, tint.a * previous.a);
            // alphaBlend must stay on: the opaque blit path ignores GUI.color, and the night/party tints rely on it.
            GUI.DrawTexture(new Rect(x, y, width, height), texture, ScaleMode.StretchToFill, true);
            GUI.color = previous;
        }

        /// <summary>One cell of a horizontal sheet, bottom-centered at (x, baseline), preserving the cell's aspect.</summary>
        private static void DrawFinaleSheetFrame(Texture2D sheet, int cells, int cell, float x, float baseline, float height, Color tint)
        {
            float cellWidth = sheet.width / (float)cells;
            float width = height * cellWidth / sheet.height;
            GUI.color = tint;
            GUI.DrawTextureWithTexCoords(new Rect(x - width * .5f, baseline - height, width, height), sheet,
                new Rect(cell / (float)cells, 0f, 1f / cells, 1f), true);
            GUI.color = Color.white;
        }

        private Texture2D FinaleSoftDisc()
        {
            if (finaleSoftDisc != null) return finaleSoftDisc;
            const int size = 64;
            finaleSoftDisc = new Texture2D(size, size, TextureFormat.RGBA32, false) { name = "Finale soft disc", wrapMode = TextureWrapMode.Clamp };
            var pixels = new Color32[size * size];
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float d = Vector2.Distance(new Vector2(x + .5f, y + .5f), new Vector2(size * .5f, size * .5f)) / (size * .5f);
                byte a = (byte)(255f * Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((1f - d) * 1.6f)));
                pixels[y * size + x] = new Color32(255, 255, 255, a);
            }
            finaleSoftDisc.SetPixels32(pixels);
            finaleSoftDisc.Apply(false, true);
            return finaleSoftDisc;
        }

        private void DrawFinaleGlow(Vector2 center, float radius, Color color)
        {
            GUI.color = color;
            GUI.DrawTexture(new Rect(center.x - radius, center.y - radius, radius * 2f, radius * 2f), FinaleSoftDisc());
            GUI.color = Color.white;
        }

        private void DrawFinaleVignette(float sw, float sh, float strength)
        {
            // Darker top and bottom bands keep captions readable over any plate.
            GUI.color = new Color(0f, 0f, 0f, strength * .55f);
            GUI.DrawTexture(new Rect(0, 0, sw, sh * .12f), Texture2D.whiteTexture);
            GUI.DrawTexture(new Rect(0, sh * .88f, sw, sh * .12f), Texture2D.whiteTexture);
            GUI.color = new Color(0f, 0f, 0f, strength * .28f);
            GUI.DrawTexture(new Rect(0, sh * .12f, sw, sh * .06f), Texture2D.whiteTexture);
            GUI.DrawTexture(new Rect(0, sh * .82f, sw, sh * .06f), Texture2D.whiteTexture);
            GUI.color = Color.white;
        }

        private void DrawFinaleGarlands(float t, float sw, float sh)
        {
            Texture2D disc = FinaleSoftDisc();
            for (int line = 0; line < 3; line++)
            {
                float y = sh * (.20f + line * .13f), sag = sh * .05f;
                DrawFinaleString(sw, y, sag, new Color(.12f, .10f, .10f, .9f));
                const int bulbs = 11;
                for (int i = 0; i < bulbs; i++)
                {
                    float u = (i + .5f) / bulbs;
                    Vector2 p = new Vector2(sw * u, y + Mathf.Sin(Mathf.PI * u) * sag);
                    float on = .65f + .35f * Mathf.Sin(t * 4f + i * 1.7f + line);
                    Color color = FinaleSparkColors[(i + line * 2) % FinaleSparkColors.Length];
                    float r = sw * .045f;
                    GUI.color = new Color(color.r, color.g, color.b, .55f * on);
                    GUI.DrawTexture(new Rect(p.x - r, p.y - r, r * 2f, r * 2f), disc);
                    GUI.color = new Color(Mathf.Lerp(color.r, 1f, .6f), Mathf.Lerp(color.g, 1f, .6f), Mathf.Lerp(color.b, 1f, .6f), 1f);
                    GUI.DrawTexture(new Rect(p.x - r * .32f, p.y - r * .22f, r * .64f, r * .64f), disc);
                }
            }
            GUI.color = Color.white;
        }

        private void DrawFinaleFireworks(float t, float sw, float sh)
        {
            Texture2D disc = FinaleSoftDisc();
            float unit = Mathf.Min(sw, sh * .5625f);
            for (int f = 0; f < FinaleFireworks.Length; f++)
            {
                Vector3 burst = FinaleFireworks[f];
                float age = t - burst.x;
                Vector2 center = new Vector2(sw * burst.y, sh * burst.z + sh * .06f);
                if (age < -.45f || age > FinaleFireworkLife) continue;
                Color color = FinaleSparkColors[f % FinaleSparkColors.Length];
                if (age < 0f)
                {
                    // Rising rocket.
                    float k = 1f + age / .45f;
                    Vector2 rocket = Vector2.Lerp(new Vector2(center.x, sh * .55f), center, k);
                    GUI.color = new Color(1f, .95f, .8f, .9f);
                    float r = unit * .012f;
                    GUI.DrawTexture(new Rect(rocket.x - r, rocket.y - r, r * 2f, r * 2f), disc);
                    continue;
                }
                float life = age / FinaleFireworkLife;
                float radius = unit * .20f * (1f - (1f - life) * (1f - life));
                float fall = life * life * unit * .08f;
                float alpha = 1f - life;
                if (age < .15f)
                {
                    float flash = unit * .16f * (1f - age / .15f);
                    GUI.color = new Color(1f, 1f, 1f, .6f);
                    GUI.DrawTexture(new Rect(center.x - flash, center.y - flash, flash * 2f, flash * 2f), disc);
                }
                const int sparks = 26;
                for (int s = 0; s < sparks; s++)
                {
                    float a = (s + f * .37f) / sparks * Mathf.PI * 2f;
                    float jitter = .82f + .18f * Mathf.Sin(s * 12.9898f + f * 78.233f);
                    for (int trail = 0; trail < 2; trail++)
                    {
                        float rr = radius * jitter * (1f - trail * .12f);
                        Vector2 p = center + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * rr + new Vector2(0f, fall);
                        float size = unit * (.016f - trail * .006f);
                        GUI.color = new Color(color.r, color.g, color.b, alpha * (trail == 0 ? 1f : .5f));
                        GUI.DrawTexture(new Rect(p.x - size, p.y - size, size * 2f, size * 2f), disc);
                    }
                }
            }
            GUI.color = Color.white;
        }

        private void DrawFinaleConfetti(float local, float sw, float sh, float density)
        {
            if (local < 0f) return;
            int count = Mathf.RoundToInt(150 * density);
            float unit = Mathf.Min(sw, sh * .5625f);
            for (int i = 0; i < count; i++)
            {
                float seed = i * 1.618034f;
                float x0 = Mathf.Repeat(seed * .7548f, 1f);
                float speed = .16f + Mathf.Repeat(seed * .5698f, 1f) * .16f;
                float offset = Mathf.Repeat(seed * .3819f, 1f);
                // The first burst falls from above the screen; afterwards it keeps raining.
                float y = Mathf.Repeat(offset + local * speed, 1.15f) - .12f;
                if (local < 1.2f && y > local * 1.1f) continue;
                float x = x0 + Mathf.Sin(local * (1.3f + offset) + seed) * .025f;
                float flutter = Mathf.Abs(Mathf.Cos(local * (5f + offset * 4f) + seed));
                float w = unit * .018f * (.25f + .75f * flutter), h = unit * .011f;
                Color c = FinaleSparkColors[i % FinaleSparkColors.Length];
                GUI.color = new Color(c.r, c.g, c.b, .95f);
                GUI.DrawTexture(new Rect(x * sw - w * .5f, y * sh, w, h), Texture2D.whiteTexture);
            }
            GUI.color = Color.white;
        }

        private void DrawFinaleCaption(string text, float alpha, float sw, float sh, float yNormalized)
        {
            if (alpha <= 0f) return;
            float size = Mathf.Min(sw * .055f, sh * .032f);
            DrawFinaleText(new Rect(sw * .06f, sh * yNormalized - size, sw * .88f, size * 2f), text, size, FinaleCream, FinaleInk,
                googleSansFont, TextAnchor.MiddleCenter, alpha);
        }

        private void DrawFinaleTitle(string text, float scale, float alpha, float sw, float sh, float yNormalized, float relativeSize, Color fill)
        {
            if (scale <= 0f || alpha <= 0f) return;
            float size = Mathf.Min(sw * relativeSize, sh * relativeSize * .5625f) * scale;
            DrawFinaleText(new Rect(0f, sh * yNormalized - size * 1.4f, sw, size * 2.8f), text, size, fill, FinaleInk, menuFont,
                TextAnchor.MiddleCenter, alpha);
        }

        // Dynamic fonts rebuild their atlas whenever a new size is requested, and text already queued in that frame then
        // samples stale UVs (solid white blocks). Glyphs are rendered only at these sizes, prewarmed, and scaled by matrix.
        private static readonly int[] FinaleGlyphSizes = { 20, 32, 48, 72, 96 };
        private const string FinaleGlyphCharacters =
            "ABCDEFGHIJKLMNÑOPQRSTUVWXYZabcdefghijklmnñopqrstuvwxyzÁÉÍÓÚáéíóú0123456789¡!¿?.,…-– ";

        private void PrewarmFinaleGlyphs()
        {
            foreach (Font font in new[] { menuFont, googleSansFont })
            {
                if (font == null || !font.dynamic) continue;
                foreach (int size in FinaleGlyphSizes) font.RequestCharactersInTexture(FinaleGlyphCharacters, size);
            }
        }

        // IMGUI keeps each style's text mesh; after an atlas rebuild those meshes sample stale UVs (white blocks).
        // Fresh styles force fresh meshes.
        private void HandleFinaleFontRebuilt(Font font)
        {
            if (font == menuFont || font == googleSansFont) finaleTextStyles.Clear();
        }

        private static int FinaleGlyphSize(float size)
        {
            foreach (int glyph in FinaleGlyphSizes) if (glyph >= size) return glyph;
            return FinaleGlyphSizes[FinaleGlyphSizes.Length - 1];
        }

        private void DrawFinaleText(Rect bounds, string text, float size, Color fill, Color outline, Font font, TextAnchor anchor, float alpha,
            bool fitWidth = false)
        {
            if (alpha <= 0f || size < 1f || string.IsNullOrEmpty(text)) return;
            int glyph = FinaleGlyphSize(size);
            if (fitWidth)
            {
                // Shrink long club names until they fit their caption instead of clipping.
                float measured = FinaleTextStyle(font, glyph, Color.white, anchor).CalcSize(new GUIContent(text)).x * size / glyph;
                if (measured > bounds.width && measured > 0f) size *= bounds.width / measured;
            }
            float scale = size / glyph;
            Matrix4x4 matrix = GUI.matrix;
            Color previous = GUI.color;
            try
            {
                Rect inner = bounds;
                if (!Mathf.Approximately(scale, 1f))
                {
                    GUIUtility.ScaleAroundPivot(new Vector2(scale, scale), bounds.center);
                    inner = new Rect(bounds.center.x - bounds.width / scale * .5f, bounds.center.y - bounds.height / scale * .5f,
                        bounds.width / scale, bounds.height / scale);
                }
                // A style per color (as the standard buttons do); fades go through GUI.color, not the cache key.
                GUI.color = new Color(1f, 1f, 1f, alpha);
                if (outline.a > 0f)
                {
                    GUIStyle border = FinaleTextStyle(font, glyph, outline, anchor);
                    float o = Mathf.Max(1.5f / scale, glyph * .06f);
                    for (int y = -1; y <= 1; y++)
                    for (int x = -1; x <= 1; x++)
                        if (x != 0 || y != 0)
                            GUI.Label(new Rect(inner.x + x * o, inner.y + y * o, inner.width, inner.height), text, border);
                }
                GUI.Label(inner, text, FinaleTextStyle(font, glyph, fill, anchor));
            }
            finally { GUI.matrix = matrix; GUI.color = previous; }
        }

        private readonly System.Collections.Generic.Dictionary<(Font, int, Color32, TextAnchor), GUIStyle> finaleTextStyles =
            new System.Collections.Generic.Dictionary<(Font, int, Color32, TextAnchor), GUIStyle>();

        private GUIStyle FinaleTextStyle(Font font, int fontSize, Color color, TextAnchor anchor)
        {
            Color32 opaque = new Color(color.r, color.g, color.b, 1f);
            var key = (font, fontSize, opaque, anchor);
            if (finaleTextStyles.TryGetValue(key, out GUIStyle cached) && cached != null) return cached;
            if (finaleTextStyles.Count >= 256) finaleTextStyles.Clear();
            var style = new GUIStyle(GUI.skin.label)
            {
                font = font, fontSize = fontSize, alignment = anchor, wordWrap = false, richText = false,
                padding = new RectOffset(0, 0, 0, 0), clipping = TextClipping.Overflow
            };
            style.normal.textColor = opaque;
            finaleTextStyles[key] = style;
            return style;
        }

        partial void ReleaseUltimoChoripanResources();
        partial void ReleaseUltimoChoripanResources()
        {
            Font.textureRebuilt -= HandleFinaleFontRebuilt;
            if (finaleSoftDisc != null) Destroy(finaleSoftDisc);
            finaleSoftDisc = null;
        }

#if UNITY_EDITOR
        internal void StartUltimoChoripanForTesting() => StartUltimoChoripan();
        internal void SetUltimoChoripanElapsedForTesting(float elapsed)
        {
            if (UltimoChoripanActive) ultimoChoripanStarted = Time.unscaledTime - Mathf.Max(0f, elapsed);
        }
        internal void FreezeUltimoChoripanForTesting(float elapsed) => ultimoChoripanFrozenElapsed = elapsed;
        internal void HandleUltimoChoripanPointerForTesting(Vector2 topLeftPixel, bool down, bool up) =>
            HandleUltimoChoripanPointer(topLeftPixel, down, up);
        internal Rect UltimoChoripanSkipScreenRectForTesting() => UltimoChoripanSkipScreenRect();
        internal bool UltimoChoripanActiveForTesting => UltimoChoripanActive;
        internal bool HubActiveForTesting => hubActive;
        internal bool LevelSelectActiveForTesting => levelSelectActive;
#endif
    }
}
