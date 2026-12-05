using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace HayChoriYPaty
{
    // «El Último Choripán» (specs/features/ultimo-choripan.md): the one-off ending after the first win of the last level (Boca).
    // Script «La última brasa» (2026-12-04): the puestero closes alone after the last match. Pure presentation drawn over the
    // whole screen; it never touches economy, unlocks or the save.
    public sealed partial class StreetView
    {
        private const string FinaleResourceRoot = "Finale/";
        private const int UltimoChoripanSkipAction = 8800;
        // Shot boundaries (seconds from the start). The table in the contract mirrors these values.
        internal const float FinaleStreetAt = 6f, FinaleCajaAt = 14f, FinaleGrillAt = 22f, FinaleBreadAt = 26.5f, FinalePhotosAt = 30f,
            FinaleCurbAt = 40f, FinaleFaceAt = 48f, FinaleSmileAt = 49.6f, FinaleBlowAt = 50.4f, FinaleShutterAt = 52f, FinaleFinAt = 55f,
            FinaleQuestionAt = 55.6f, FinalePromptAt = 57f, FinaleSkipVisibleAt = 1.5f, FinaleSkipTarget = 52.5f;
        // The four floodlight towers switch off one by one (shot 1).
        private static readonly float[] FinaleLightsOffAt = { 4f, 4.4f, 4.8f, 5.2f };
        // Notebook lines of shot 3 (courts, the seven products, customers, wins), written at these seconds after FinaleCajaAt;
        // the pen sound of finale-caja follows the same beats.
        private static readonly float[] FinaleNotebookLineAt = { 1.4f, 1.98f, 2.56f, 3.14f, 3.72f, 4.3f, 4.88f, 5.46f, 6.04f, 6.62f };
        private const float FinaleNotebookPenSeconds = .5f;
        private static readonly float[] FinaleShotCuts = { FinaleStreetAt, FinaleCajaAt, FinaleGrillAt, FinalePhotosAt, FinaleCurbAt, FinaleFaceAt };
        // Short photo captions by stable ID (0–14); the selector's full names do not fit a small photo.
        private static readonly string[] FinaleCardNames =
        {
            "ALL BOYS", "NUEVA CHICAGO", "VÉLEZ", "FERRO", "INDEPENDIENTE", "RACING", "SAN LORENZO", "RIVER", "BOCA",
            "CAMIONEROS", "LOS REDONDOS", "HURACÁN", "ARGENTINOS", "LA RENGA", "LUJÁN"
        };
        private static readonly Color FinaleInk = new Color(.06f, .05f, .09f);
        private static readonly Color FinaleCream = new Color(1f, .96f, .84f);
        private static readonly Color FinaleEmber = new Color(1f, .55f, .16f);
        private static readonly Color FinaleNightTint = new Color(.24f, .29f, .50f);
        private static readonly Color FinalePenInk = new Color(.10f, .15f, .42f);

        // Sound cues: time, clip, volume and how late (s) a cue may still start (a skip or a long frame never plays a backlog).
        private static readonly (float at, string clip, float volume, float window)[] FinaleSoundCues =
        {
            (0f, "Audio/finale-crowd-fade", .75f, .25f),
            (4f, "Audio/finale-floodlight-clac", .8f, .25f), (4.4f, "Audio/finale-floodlight-clac", .75f, .25f),
            (4.8f, "Audio/finale-floodlight-clac", .7f, .25f), (5.2f, "Audio/finale-floodlight-clac", .85f, .25f),
            (FinaleStreetAt, "Audio/finale-street-night", .85f, .25f),
            (FinaleCajaAt, "Audio/finale-caja", .85f, .25f),
            (FinaleGrillAt, "Audio/finale-embers", .75f, .25f),
            (FinalePhotosAt, "Audio/finale-bandoneon", .7f, .25f),
            (FinaleCurbAt, "Audio/finale-night-ambience", .45f, .25f),
            (FinaleBlowAt, "Audio/finale-ember-blow", .8f, .25f),
            // The shutter cue tolerates a late start so SALTAR (landing at 52.5 s) still hears it come down.
            (FinaleShutterAt, "Audio/reward-shutter-close", .5f, .8f),
            (FinaleQuestionAt, "Audio/finale-spark", .85f, .25f),
        };

        // Separate flag: skipping moves the start back 52.5 s, which may be before the app's own start (negative time).
        private bool ultimoChoripanRunning;
        private float ultimoChoripanStarted;
        private bool ultimoChoripanSkipHeld;
        private int ultimoChoripanCuesSounded;
        private readonly AudioClip[] finaleCueClips = new AudioClip[FinaleSoundCues.Length];
        private AudioSource finaleAudio;
        private Texture2D finaleStadiumOn, finaleStadiumOff, finaleStreet, finaleSweeper, finaleCaja, finaleGrill, finaleBread,
            finaleCurb, finaleFaceTired, finaleFaceSmile, finaleSoftDisc;
        private Texture2D finaleBocaStreetFallback, finaleFans;
        private bool finaleArtLoaded;
        private long[] finaleStats;

        private bool UltimoChoripanActive => ultimoChoripanRunning;
#if UNITY_EDITOR
        private float ultimoChoripanFrozenElapsed = -1f; // Editor captures only: holds one exact frame of the timeline.
        private float UltimoChoripanElapsed => !UltimoChoripanActive ? 0f
            : ultimoChoripanFrozenElapsed >= 0f ? ultimoChoripanFrozenElapsed : Time.unscaledTime - ultimoChoripanStarted;
#else
        private float UltimoChoripanElapsed => UltimoChoripanActive ? Time.unscaledTime - ultimoChoripanStarted : 0f;
#endif
        // No barrio music during the whole ending: it is a quiet night. It comes back by itself in the barrio afterwards.
        private bool UltimoChoripanMutesHubMusic => UltimoChoripanActive;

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
                FinaleDelivered(statistics, 0), FinaleDelivered(statistics, 1), FinaleDelivered(statistics, 2), FinaleDelivered(statistics, 3),
                FinaleDelivered(statistics, 4), FinaleDelivered(statistics, 5), FinaleDelivered(statistics, 6),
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
            ultimoChoripanCuesSounded = 0;
            Font.textureRebuilt -= HandleFinaleFontRebuilt;
            Font.textureRebuilt += HandleFinaleFontRebuilt;
            PrewarmFinaleGlyphs();
            ultimoChoripanStarted = Time.unscaledTime;
            ultimoChoripanRunning = true;
        }

        private void FinishUltimoChoripan()
        {
            ultimoChoripanRunning = false;
            StopFinaleAudio();
            Font.textureRebuilt -= HandleFinaleFontRebuilt;
            finaleTextStyles.Clear();
#if UNITY_EDITOR
            ultimoChoripanFrozenElapsed = -1f;
#endif
            ultimoChoripanSkipHeld = false;
            pressedAction = 0;
            hubActive = true;
            // The ending plays once: give its own full-screen plates back instead of keeping them for the session.
            // Shared game art used as fallback (street, fans) is left alone.
            foreach (Texture2D art in new[] { finaleStadiumOn, finaleStadiumOff, finaleStreet, finaleSweeper, finaleCaja, finaleGrill,
                         finaleBread, finaleCurb, finaleFaceTired, finaleFaceSmile })
                if (art != null) Resources.UnloadAsset(art);
            finaleStadiumOn = finaleStadiumOff = finaleStreet = finaleSweeper = finaleCaja = finaleGrill = finaleBread = finaleCurb =
                finaleFaceTired = finaleFaceSmile = null;
            for (int i = 0; i < finaleCueClips.Length; i++) finaleCueClips[i] = null;
            finaleArtLoaded = false;
        }

        private void SkipUltimoChoripan()
        {
            if (UltimoChoripanElapsed >= FinaleSkipTarget) return;
            // Long ambiences of the skipped shots stop; the shutter cue still plays (its window covers the landing).
            StopFinaleAudio();
            ultimoChoripanStarted = Time.unscaledTime - FinaleSkipTarget;
        }

        private void EnsureFinaleArt()
        {
            if (finaleArtLoaded) return;
            finaleArtLoaded = true;
            finaleStadiumOn = LoadFinalePlate("finale-boca-stadium-on-v1");
            finaleStadiumOff = LoadFinalePlate("finale-boca-stadium-off-v1");
            finaleStreet = LoadFinalePlate("finale-boca-street-night-v1");
            finaleSweeper = LoadFinalePlate("finale-barrendero-v1");
            finaleCaja = LoadFinalePlate("finale-caja-hands-v1");
            finaleGrill = LoadFinalePlate("finale-parrilla-ultimo-v1");
            finaleBread = LoadFinalePlate("finale-parrilla-pan-v1");
            finaleCurb = LoadFinalePlate("finale-puestero-cordon-v1");
            finaleFaceTired = LoadFinalePlate("finale-puestero-face-tired-v1");
            finaleFaceSmile = LoadFinalePlate("finale-puestero-face-smile-v1");
            // Shared game art: the Boca street is the fallback for the night street; the Boca fans become the leaving silhouettes.
            if (finaleStreet == null && finaleBocaStreetFallback == null)
                finaleBocaStreetFallback = Resources.Load<Texture2D>("street-background-boca-v1");
            if (finaleFans == null) finaleFans = Resources.Load<Texture2D>("street-boca-fans-paired-v1");
            if (rewardShutterPanel == null) rewardShutterPanel = Resources.Load<Texture2D>("street-reward-shutter-v1");
        }

        private static Texture2D LoadFinalePlate(string name) => Resources.Load<Texture2D>(FinaleResourceRoot + name);

        // ---------------------------------------------------------------- Update / input

        private void UpdateUltimoChoripan()
        {
            float t = UltimoChoripanElapsed;
            while (ultimoChoripanCuesSounded < FinaleSoundCues.Length && t >= FinaleSoundCues[ultimoChoripanCuesSounded].at)
            {
                var cue = FinaleSoundCues[ultimoChoripanCuesSounded];
                if (t - cue.at < cue.window) PlayFinaleCue(ultimoChoripanCuesSounded);
                ultimoChoripanCuesSounded++;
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

        private void PlayFinaleCue(int index)
        {
            var cue = FinaleSoundCues[index];
            if (finaleCueClips[index] == null) finaleCueClips[index] = Resources.Load<AudioClip>(cue.clip);
            if (finaleCueClips[index] == null) return;
            if (finaleAudio == null)
            {
                // Own source, so skipping or finishing can cut the long ambiences without touching other game sounds.
                Transform child = transform.Find("UltimoChoripanAudio");
                GameObject audioObject = child != null ? child.gameObject : new GameObject("UltimoChoripanAudio");
                if (child == null) audioObject.transform.SetParent(transform, false);
                finaleAudio = audioObject.GetComponent<AudioSource>();
                if (finaleAudio == null) finaleAudio = audioObject.AddComponent<AudioSource>();
                finaleAudio.playOnAwake = false;
                finaleAudio.loop = false;
                finaleAudio.spatialBlend = 0f;
            }
            finaleAudio.PlayOneShot(finaleCueClips[index], cue.volume);
        }

        private void StopFinaleAudio()
        {
            if (finaleAudio != null) finaleAudio.Stop();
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
                if (t < FinaleStreetAt) DrawFinaleStadium(t, sw, sh);
                else if (t < FinaleCajaAt) DrawFinaleStreetEmptying(t, sw, sh);
                else if (t < FinaleGrillAt) DrawFinaleCaja(t, sw, sh);
                else if (t < FinalePhotosAt) DrawFinaleGrill(t, sw, sh);
                else if (t < FinaleCurbAt) DrawFinalePhotos(t, sw, sh);
                else if (t < FinaleFaceAt) DrawFinaleCurb(t, sw, sh);
                else DrawFinaleFace(t, sw, sh);
                // Short dips to black between shots (and the fade-in over the opening shutter): a slow, tired rhythm.
                float dip = Mathf.Clamp01(1f - t);
                foreach (float cut in FinaleShotCuts) dip = Mathf.Max(dip, 1f - Mathf.Abs(t - cut) / .35f);
                if (dip > 0f)
                {
                    GUI.color = new Color(0f, 0f, 0f, dip);
                    GUI.DrawTexture(new Rect(0, 0, sw, sh), Texture2D.whiteTexture);
                }
                GUI.color = Color.white;
                if (t >= FinaleShutterAt) DrawFinaleShutter(t, sw, sh);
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

        // Shot 1: the stadium at night; the floodlights switch off one by one.
        private void DrawFinaleStadium(float t, float sw, float sh)
        {
            float zoom = 1f + .10f * Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t / FinaleStreetAt));
            Vector2 focus = new Vector2(.5f, .40f);
            int off = 0;
            foreach (float at in FinaleLightsOffAt) if (t >= at) off++;
            float darkness = off / (float)FinaleLightsOffAt.Length;
            if (finaleStadiumOn != null)
            {
                DrawFinaleFullBleed(finaleStadiumOn, Color.white, zoom, focus, sw, sh);
                if (off > 0)
                {
                    if (finaleStadiumOff != null) DrawFinaleFullBleed(finaleStadiumOff, new Color(1f, 1f, 1f, darkness), zoom, focus, sw, sh);
                    else DrawFinaleShade(sw, sh, .55f * darkness);
                }
            }
            else
            {
                Texture2D plate = hubBackdrop != null ? hubBackdrop : coverArt;
                DrawFinaleFullBleed(plate, Color.Lerp(FinaleNightTint, FinaleNightTint * .45f, darkness), zoom, focus, sw, sh);
                // Provisional towers: four cold lamps over the stands, each one gone with its «clac».
                for (int i = off; i < FinaleLightsOffAt.Length; i++)
                    DrawFinaleGlow(new Vector2(sw * (.16f + i * .227f), sh * (.10f + (i == 1 || i == 2 ? 0f : .03f))), sw * .16f,
                        new Color(.85f, .92f, 1f, .55f));
            }
            DrawFinaleVignette(sw, sh, .5f);
            DrawFinaleCaption("La Boca. Último partido.", FadeWindow(t, .8f, 5.7f), sw, sh, .86f);
        }

        // Shot 2: the empty street; the last fans leave, papers fall and a sweeper crosses.
        private void DrawFinaleStreetEmptying(float t, float sw, float sh)
        {
            float local = t - FinaleStreetAt;
            float k = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(local / 8f));
            Rect plate = DrawFinaleStreetPlate(1.12f, new Vector2(Mathf.Lerp(.40f, .56f, k), .55f), sw, sh);
            DrawFinaleSmoke(FinalePlatePoint(plate, FinaleStallSmoke), local, sh * .22f, .5f);

            // Silhouettes of the last fans walking out of frame (the Boca fans' walking poses, darkened).
            if (finaleFans != null)
            {
                for (int i = 0; i < 6; i++)
                {
                    float speed = .07f + FinaleHash(i, 1f) * .04f;
                    bool toRight = i % 2 == 0;
                    float start = .12f + i * .15f;
                    float x = toRight ? start + local * speed : start - local * speed;
                    if (x < -.25f || x > 1.25f) continue;
                    float depth = FinaleHash(i, 3f);
                    float baseline = sh * Mathf.Lerp(.95f, .79f, depth), height = sh * Mathf.Lerp(.19f, .12f, depth);
                    float bob = Mathf.Abs(Mathf.Sin(local * 7f + i)) * height * .025f;
                    int cell = (i % 3) * 2 + 1, row = (i / 3 + i) % 4; // odd columns are the walking poses
                    DrawFinaleGridCell(finaleFans, 6, 4, cell, row, sw * x, baseline - bob, height, !toRight,
                        new Color(.04f, .05f, .10f, .82f));
                }
            }
            DrawFinalePapers(local, sw, sh);
            if (finaleSweeper != null && local >= 2.4f)
            {
                float x = Mathf.Lerp(-.2f, 1.2f, (local - 2.4f) / 6.2f); // he faces right in the sheet: walk that way
                int frame = Mathf.FloorToInt(local / .32f) % 2;
                DrawFinaleSheetFrame(finaleSweeper, 2, frame, sw * x, sh * .93f, sh * .26f, new Color(.78f, .80f, .92f));
            }
            DrawFinaleVignette(sw, sh, .45f);
            DrawFinaleCaption("Se fue la gente.", FadeWindow(t, FinaleStreetAt + 1f, FinaleCajaAt - .6f), sw, sh, .14f);
        }

        // Shot 3: counting the money; the player's numbers are handwritten in the notebook.
        private void DrawFinaleCaja(float t, float sw, float sh)
        {
            float local = t - FinaleCajaAt;
            float zoom = Mathf.Lerp(1f, 1.06f, local / 8f);
            Rect left, right;
            if (finaleCaja != null)
            {
                Rect plate = DrawFinaleFullBleed(finaleCaja, Color.white, zoom, new Vector2(.5f, .62f), sw, sh);
                left = FinalePlateRect(plate, FinaleNotebookLeft);
                right = FinalePlateRect(plate, FinaleNotebookRight);
            }
            else
            {
                // Provisional counter and notebook drawn in code.
                GUI.color = new Color(.22f, .13f, .07f);
                GUI.DrawTexture(new Rect(0, 0, sw, sh), Texture2D.whiteTexture);
                GUI.color = new Color(.16f, .09f, .05f);
                for (int i = 0; i < 12; i++) GUI.DrawTexture(new Rect(0, sh * (i / 12f + .02f), sw, Mathf.Max(2f, sh * .004f)), Texture2D.whiteTexture);
                GUI.color = new Color(.45f, .62f, .42f);
                GUI.DrawTexture(new Rect(sw * .22f, sh * .12f, sw * .56f, sh * .22f), Texture2D.whiteTexture);
                Rect page = new Rect(sw * .06f, sh * .50f, sw * .88f, sh * .40f);
                GUI.color = new Color(.96f, .93f, .84f);
                GUI.DrawTexture(page, Texture2D.whiteTexture);
                GUI.color = new Color(.55f, .70f, .90f, .7f);
                for (int i = 1; i < 9; i++)
                    GUI.DrawTexture(new Rect(page.x, page.y + page.height * i / 9f, page.width, Mathf.Max(1f, sh * .002f)), Texture2D.whiteTexture);
                GUI.color = Color.white;
                DrawFinaleGlow(new Vector2(sw * .5f, sh * .1f), sw * .9f, new Color(1f, .8f, .5f, .18f));
                left = new Rect(page.x + page.width * .03f, page.y + page.height * .06f, page.width * .44f, page.height * .88f);
                right = new Rect(page.x + page.width * .53f, left.y, page.width * .44f, left.height);
            }

            // The ledger: the number on the left page, the word on the right one, written by hand line by line.
            string[] singular = FinaleNotebookSingular, plural = FinaleNotebookPlural;
            var culture = System.Globalization.CultureInfo.GetCultureInfo("es-AR");
            float lineHeight = left.height / FinaleNotebookLineAt.Length;
            float size = Mathf.Min(lineHeight * .72f, left.width * .17f);
            for (int i = 0; i < FinaleNotebookLineAt.Length; i++)
            {
                float written = local - FinaleNotebookLineAt[i];
                if (written <= 0f) break;
                long value = finaleStats != null && i < finaleStats.Length ? finaleStats[i] : 0L;
                string number = value.ToString("N0", culture), word = value == 1 ? singular[i] : plural[i];
                // The pen takes FinaleNotebookPenSeconds per line: first the number, then the word.
                int letters = Mathf.Clamp(Mathf.CeilToInt(written / FinaleNotebookPenSeconds * (number.Length + word.Length)), 1,
                    number.Length + word.Length);
                float y = left.y + i * lineHeight;
                DrawFinaleText(new Rect(left.x, y, left.width * .9f, lineHeight), number.Substring(0, Mathf.Min(letters, number.Length)), size,
                    FinalePenInk, Color.clear, menuFont, TextAnchor.MiddleRight, .92f, true);
                if (letters > number.Length)
                    DrawFinaleText(new Rect(right.x + right.width * .08f, y, right.width * .92f, lineHeight), word.Substring(0, letters - number.Length),
                        size, FinalePenInk, Color.clear, menuFont, TextAnchor.MiddleLeft, .92f, true);
            }
            DrawFinaleVignette(sw, sh, .35f);
        }

        // Notebook words, in the order of finaleStats: courts, the seven catalog products (StreetSimulation.ProductNames), customers, wins.
        private static readonly string[] FinaleNotebookSingular =
            { "cancha", "choripán", "paty", "bondiola", "vacío", "coca", "fernet", "cerveza", "cliente", "victoria" };
        private static readonly string[] FinaleNotebookPlural =
            { "canchas", "choripanes", "patys", "bondiolas", "vacíos", "cocas", "fernets", "cervezas", "clientes", "victorias" };

        private static long FinaleDelivered(StreetPlayerStatistics statistics, int product) =>
            statistics?.deliveredByProduct != null && product < statistics.deliveredByProduct.Length ? statistics.deliveredByProduct[product] : 0L;

        // Writing area of the notebook's two empty pages inside finale-caja-hands-v1 (x, y from the top-left, width, height).
        private static readonly Rect FinaleNotebookLeft = new Rect(.08f, .585f, .37f, .29f);
        private static readonly Rect FinaleNotebookRight = new Rect(.51f, .585f, .37f, .29f);

        // Shot 4: one chorizo left on the embers; the hands put it in bread.
        private void DrawFinaleGrill(float t, float sw, float sh)
        {
            float local = t - FinaleGrillAt;
            float zoom = Mathf.Lerp(1f, 1.08f, local / 8f);
            Vector2 focus = new Vector2(.5f, .5f);
            if (finaleGrill != null)
            {
                bool bread = t >= FinaleBreadAt && finaleBread != null;
                DrawFinaleFullBleed(finaleGrill, Color.white, zoom, focus, sw, sh);
                if (bread)
                    DrawFinaleFullBleed(finaleBread, new Color(1f, 1f, 1f, Mathf.Clamp01((t - FinaleBreadAt) / .5f)), zoom, focus, sw, sh);
            }
            else
            {
                GUI.color = new Color(.06f, .035f, .025f);
                GUI.DrawTexture(new Rect(0, 0, sw, sh), Texture2D.whiteTexture);
                for (int i = 0; i < 14; i++)
                    DrawFinaleGlow(new Vector2(sw * FinaleHash(i, 4f), sh * (.55f + FinaleHash(i, 5f) * .4f)), sw * (.12f + FinaleHash(i, 6f) * .1f),
                        new Color(FinaleEmber.r, FinaleEmber.g, FinaleEmber.b, .5f));
                GUI.color = new Color(.02f, .02f, .02f, .9f);
                for (int i = 0; i < 9; i++) GUI.DrawTexture(new Rect(0, sh * (.5f + i * .055f), sw, Mathf.Max(3f, sh * .007f)), Texture2D.whiteTexture);
                GUI.color = Color.white;
            }
            // The embers breathe and spit sparks.
            float pulse = .5f + .5f * Mathf.Sin(local * 2.4f) * Mathf.Sin(local * 1.3f + 1f);
            DrawFinaleGlow(new Vector2(sw * .5f, sh * 1.02f), sw * .75f, new Color(FinaleEmber.r, FinaleEmber.g, FinaleEmber.b, .16f + .14f * pulse));
            DrawFinaleSparks(new Rect(sw * .1f, sh * .35f, sw * .8f, sh * .6f), local, 22, 1f);
            DrawFinaleVignette(sw, sh, .45f);
            DrawFinaleCaption("Queda uno.", FadeWindow(t, FinaleGrillAt + 1f, FinaleBreadAt - .2f), sw, sh, .14f);
        }

        // Shot 5: the 15 photos taped inside the stall's metal lid; the camera travels to Boca over a lone bandoneón. No text.
        private void DrawFinalePhotos(float t, float sw, float sh)
        {
            float local = t - FinalePhotosAt;
            int count = StreetSimulation.CampaignOrder.Length;
            float cardWidth = Mathf.Min(sw * .44f, sh * .25f), cardHeight = cardWidth * 184f / 244f;
            float spacing = cardWidth * .64f;
            float travel = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((local - .6f) / 8.2f));
            float camera = Mathf.Lerp(0f, (count - 1) * spacing, travel);
            float zoom = 1f + .14f * Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((local - 8.2f) / 1.6f));
            float centerY = sh * .48f;

            // The lid: the shutter's metal, darkened, scrolling with the camera.
            Texture2D metal = rewardShutterPanel != null ? rewardShutterPanel : Texture2D.whiteTexture;
            GUI.color = rewardShutterPanel != null ? new Color(.30f, .32f, .38f).linear : new Color(.16f, .18f, .22f);
            float offset = -Mathf.Repeat(camera * zoom * .8f, sw);
            for (int k = 0; k < 2; k++)
            {
                GUI.DrawTexture(new Rect(offset + k * sw, 0f, sw + 1f, sh * .5f), metal, ScaleMode.StretchToFill, true);
                GUI.DrawTexture(new Rect(offset + k * sw, sh * .5f, sw + 1f, sh * .5f), metal, ScaleMode.StretchToFill, true);
            }
            GUI.color = Color.white;
            DrawFinaleGlow(new Vector2(sw * .5f, sh * .05f), sw * .9f, new Color(1f, .78f, .45f, .22f));

            for (int position = 0; position < count; position++)
            {
                float worldX = position * spacing - camera;
                float y = (position % 2 == 0 ? sh * .37f : sh * .59f) + (FinaleHash(position, 7f) - .5f) * sh * .03f;
                float cx = sw * .5f + worldX * zoom, cy = centerY + (y - centerY) * zoom;
                float w = cardWidth * zoom, h = cardHeight * zoom;
                if (cx + w < 0f || cx - w > sw) continue;
                int levelId = StreetSimulation.CampaignLevelAt(position);
                if (position == count - 1 && local > 8f)
                    DrawFinaleGlow(new Vector2(cx, cy), w * .9f, new Color(1f, .75f, .35f, .30f * Mathf.Clamp01((local - 8f) / 1.2f)));
                float angle = ((position * 37) % 9 - 4) * 1.4f;
                DrawFinaleMemoryCard(levelId, new Rect(cx - w * .5f, cy - h * .5f, w, h), angle, 1f);
            }
            DrawFinaleVignette(sw, sh, .55f);
        }

        // Shot 6: alone on the curb under the street lamp, eating the last choripán. No music, only the night.
        private void DrawFinaleCurb(float t, float sw, float sh)
        {
            float local = t - FinaleCurbAt;
            Rect plate = DrawFinaleStreetPlate(Mathf.Lerp(1f, 1.03f, local / 8f), new Vector2(.5f, .55f), sw, sh);
            DrawFinaleSmoke(FinalePlatePoint(plate, FinaleStallSmoke), local + 3f, sh * .2f, .35f);
            // The lamp flickers twice; the street dims with it.
            bool lampOff = (local > 3.4f && local < 3.55f) || (local > 3.7f && local < 3.82f) || (local > 6.1f && local < 6.26f);
            Vector2 lamp = FinalePlatePoint(plate, FinaleLampPoint);
            DrawFinaleGlow(lamp, sw * .30f, new Color(1f, .80f, .48f, lampOff ? .02f : .22f));
            if (finaleCurb != null)
            {
                bool bite = (local > .6f && local < 1.6f) || (local > 4.2f && local < 5.2f);
                Vector2 seat = FinalePlatePoint(plate, FinaleCurbSeat);
                // Sitting on the curb: the seat is on the curb's top edge and the boots rest on the street below it.
                DrawFinaleSheetFrame(finaleCurb, 2, bite ? 0 : 1, seat.x, seat.y, plate.height * .235f, new Color(.92f, .86f, .80f));
            }
            if (lampOff) DrawFinaleShade(sw, sh, .2f);
            DrawFinaleVignette(sw, sh, .5f);
        }

        // Normalized points inside the night street plate: the lamp's bulb and where the puestero sits on the curb.
        private static readonly Vector2 FinaleLampPoint = new Vector2(.895f, .205f);
        private static readonly Vector2 FinaleCurbSeat = new Vector2(.70f, .805f);
        private static readonly Vector2 FinaleStallSmoke = new Vector2(.25f, .47f);

        // Shot 7 (and under the shutter): «¿Queda uno?», the half smile and the ember brought back to life.
        private void DrawFinaleFace(float t, float sw, float sh)
        {
            float local = t - FinaleFaceAt;
            float zoom = Mathf.Lerp(1f, 1.07f, Mathf.Clamp01(local / 4f));
            Vector2 focus = new Vector2(.5f, .42f);
            if (finaleFaceTired != null)
            {
                DrawFinaleFullBleed(finaleFaceTired, Color.white, zoom, focus, sw, sh);
                if (t >= FinaleSmileAt && finaleFaceSmile != null)
                    DrawFinaleFullBleed(finaleFaceSmile, new Color(1f, 1f, 1f, Mathf.Clamp01((t - FinaleSmileAt) / .5f)), zoom, focus, sw, sh);
            }
            else if (parrilleroIcon != null)
            {
                float width = sw * .9f * zoom, height = width * parrilleroIcon.height / Mathf.Max(1f, parrilleroIcon.width);
                GUI.color = new Color(.55f, .45f, .42f).linear;
                GUI.DrawTexture(new Rect((sw - width) * .5f, sh * .55f - height * .5f, width, height), parrilleroIcon, ScaleMode.StretchToFill, true);
                GUI.color = Color.white;
            }
            float blow = Mathf.Clamp01((t - FinaleBlowAt - .2f) / .8f);
            float pulse = .5f + .5f * Mathf.Sin(local * 2.2f);
            DrawFinaleGlow(new Vector2(sw * .5f, sh * 1.05f), sw * .85f,
                new Color(FinaleEmber.r, FinaleEmber.g, FinaleEmber.b, .05f + .04f * pulse + .16f * blow));
            if (blow > 0f) DrawFinaleSparks(new Rect(sw * .15f, sh * .45f, sw * .7f, sh * .55f), local, Mathf.RoundToInt(6 + 22 * blow), blow);
            DrawFinaleVignette(sw, sh, .35f);
            DrawFinaleSubtitle("—¿Queda uno?", FadeWindow(t, FinaleFaceAt + .4f, FinaleBlowAt + .3f), sw, sh, .86f);
        }

        // Shots 8–9: the stall shutter comes down with FIN; ember sparks jump over it and light the «?».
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
            float shift = t < FinaleQuestionAt ? 0f : Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((t - FinaleQuestionAt) / .25f)) * size * .32f;
            Vector2 pivot = new Vector2(sw * .5f + size * .95f - size * .32f, textCenter);
            // Sparks rise from the embers below and fly to where the question mark will light up.
            if (t >= FinaleFinAt - .2f && t < FinaleQuestionAt + .1f)
            {
                for (int i = 0; i < 9; i++)
                {
                    float p = Mathf.Clamp01((t - (FinaleFinAt - .2f) - i * .035f) / .55f);
                    if (p <= 0f || p >= 1f) continue;
                    Vector2 from = new Vector2(sw * (.2f + FinaleHash(i, 8f) * .6f), sh * 1.02f);
                    Vector2 p0 = Vector2.Lerp(from, pivot, p) + new Vector2(Mathf.Sin(p * Mathf.PI) * sw * (FinaleHash(i, 9f) - .5f) * .3f, 0f);
                    DrawFinaleSparkDot(p0, sw * .018f, 1f);
                }
            }
            DrawFinaleText(new Rect(fin.x - shift, fin.y, fin.width, fin.height), "FIN", size, Color.white, FinaleInk, menuFont,
                TextAnchor.MiddleCenter, 1f);
            if (t >= FinaleQuestionAt)
            {
                float local = t - FinaleQuestionAt;
                // An ember glow stays behind the «?», breathing slowly.
                DrawFinaleGlow(pivot, size * 1.1f, new Color(FinaleEmber.r, FinaleEmber.g, FinaleEmber.b, .30f + .12f * Mathf.Sin(local * 2.6f)));
                for (int i = 0; i < 18; i++)
                {
                    float a = i / 18f * Mathf.PI * 2f + FinaleHash(i, 10f);
                    float p = Mathf.Clamp01(local / (.6f + FinaleHash(i, 11f) * .4f));
                    if (p >= 1f) continue;
                    Vector2 spark = pivot + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * size * (.3f + 1.1f * p) + new Vector2(0f, p * p * size * .6f);
                    DrawFinaleSparkDot(spark, sw * .014f * (1f - p * .6f), 1f - p);
                }
                float pop = PopScale(local, .35f);
                float wobble = Mathf.Sin(local * 7f) * 10f * Mathf.Exp(-local * 1.2f);
                Matrix4x4 matrix = GUI.matrix;
                GUIUtility.RotateAroundPivot(wobble + 8f, pivot);
                DrawFinaleText(new Rect(pivot.x - size, pivot.y - size * .7f, size * 2f, size * 1.4f), "?", size * pop, new Color(1f, .72f, .28f),
                    FinaleInk, menuFont, TextAnchor.MiddleCenter, 1f);
                GUI.matrix = matrix;
            }
            if (t >= FinalePromptAt)
            {
                float blink = .55f + .45f * Mathf.Sin((t - FinalePromptAt) * 3.2f);
                DrawFinaleText(new Rect(0f, sh * .80f, sw, sh * .06f), "TOCÁ PARA VOLVER AL BARRIO",
                    Mathf.Min(sw * .045f, sh * .028f), Color.white, FinaleInk, menuFont, TextAnchor.MiddleCenter,
                    Mathf.Clamp01((t - FinalePromptAt) / .4f) * blink);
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
            GUIUtility.RotateAroundPivot(angle, card.center);
            GUI.color = new Color(0f, 0f, 0f, .45f * alpha);
            GUI.DrawTexture(new Rect(card.x + card.width * .04f, card.y + card.height * .05f, card.width, card.height), Texture2D.whiteTexture);
            // Slightly faded, as old photos stuck on a lid would be.
            GUI.color = new Color(.86f, .84f, .80f, alpha);
            GUI.DrawTexture(card, surface, ScaleMode.StretchToFill, true);
            GUI.color = Color.white;
            float scale = card.width / 244f;
            Texture2D crest = LevelCrestForLevel(levelId);
            if (crest != null) DrawLevelCrest(new Rect(card.x + 8f * scale, card.y + 8f * scale, 38f * scale, 42f * scale), crest);
            string name = levelId >= 0 && levelId < FinaleCardNames.Length ? FinaleCardNames[levelId]
                : ClubVisualTheme.ForLevel(levelId).ClubName.ToUpperInvariant();
            DrawFinaleText(new Rect(card.x + 6f * scale, card.y + 128f * scale, card.width - 12f * scale, 50f * scale), name,
                Mathf.Max(7f, 24f * scale), FinaleInk, Color.clear, menuFont, TextAnchor.MiddleCenter, alpha, true);
            // Two strips of tape on the top corners.
            GUI.color = new Color(.95f, .90f, .74f, .72f * alpha);
            foreach (float side in new[] { -1f, 1f })
            {
                Vector2 corner = new Vector2(card.center.x + side * card.width * .45f, card.y + card.height * .02f);
                Matrix4x4 inner = GUI.matrix;
                GUIUtility.RotateAroundPivot(side * 40f, corner);
                GUI.DrawTexture(new Rect(corner.x - card.width * .12f, corner.y - card.height * .05f, card.width * .24f, card.height * .10f),
                    Texture2D.whiteTexture);
                GUI.matrix = inner;
            }
            GUI.color = Color.white;
            GUI.matrix = matrix;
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

        /// <summary>Deterministic 0–1 noise, so particles are the same on every frame and every replay.</summary>
        private static float FinaleHash(int i, float salt) => Mathf.Repeat(Mathf.Sin(i * 12.9898f + salt * 78.233f) * 43758.5453f, 1f);

        /// <summary>Where a scale-and-crop plate lands on screen, with an extra zoom centered on a normalized point.</summary>
        private static Rect FinaleFullBleedRect(Texture2D texture, float zoom, Vector2 focus, float sw, float sh)
        {
            float scale = Mathf.Max(sw / texture.width, sh / texture.height) * Mathf.Max(1f, zoom);
            float width = texture.width * scale, height = texture.height * scale;
            float x = Mathf.Clamp(sw * .5f - focus.x * width, sw - width, 0f);
            float y = Mathf.Clamp(sh * .5f - focus.y * height, sh - height, 0f);
            return new Rect(x, y, width, height);
        }

        private static Rect DrawFinaleFullBleed(Texture2D texture, Color tint, float zoom, Vector2 focus, float sw, float sh)
        {
            if (texture == null) return new Rect(0f, 0f, sw, sh);
            Rect rect = FinaleFullBleedRect(texture, zoom, focus, sw, sh);
            Color previous = GUI.color;
            // Linear projects multiply in linear space: convert the authored (perceived) tint so night reads as night.
            Color applied = QualitySettings.activeColorSpace == ColorSpace.Linear ? tint.linear : tint;
            GUI.color = new Color(applied.r, applied.g, applied.b, tint.a * previous.a);
            // alphaBlend must stay on: the opaque blit path ignores GUI.color, and the night tints and crossfades rely on it.
            GUI.DrawTexture(rect, texture, ScaleMode.StretchToFill, true);
            GUI.color = previous;
            return rect;
        }

        private static Vector2 FinalePlatePoint(Rect plate, Vector2 normalized) =>
            new Vector2(plate.x + normalized.x * plate.width, plate.y + normalized.y * plate.height);

        private static Rect FinalePlateRect(Rect plate, Rect normalized) =>
            new Rect(plate.x + normalized.x * plate.width, plate.y + normalized.y * plate.height, normalized.width * plate.width,
                normalized.height * plate.height);

        /// <summary>The night street of shots 2 and 6, or the Boca level's street darkened while that art is missing.</summary>
        private Rect DrawFinaleStreetPlate(float zoom, Vector2 focus, float sw, float sh)
        {
            // The plate reads as dusk on a phone; a cool tint takes it to late night.
            if (finaleStreet != null) return DrawFinaleFullBleed(finaleStreet, new Color(.66f, .70f, .88f), zoom, focus, sw, sh);
            Texture2D fallback = finaleBocaStreetFallback != null ? finaleBocaStreetFallback : hubBackdrop != null ? hubBackdrop : coverArt;
            return DrawFinaleFullBleed(fallback, FinaleNightTint, zoom, focus, sw, sh);
        }

        /// <summary>One cell of a horizontal sheet, bottom-centered at (x, baseline), preserving the cell's aspect.</summary>
        private static void DrawFinaleSheetFrame(Texture2D sheet, int cells, int cell, float x, float baseline, float height, Color tint)
        {
            float cellWidth = sheet.width / (float)cells;
            float width = height * cellWidth / sheet.height;
            GUI.color = QualitySettings.activeColorSpace == ColorSpace.Linear ? tint.linear : tint;
            GUI.DrawTextureWithTexCoords(new Rect(x - width * .5f, baseline - height, width, height), sheet,
                new Rect(cell / (float)cells, 0f, 1f / cells, 1f), true);
            GUI.color = Color.white;
        }

        /// <summary>One cell of a columns×rows grid sheet (row 0 on top), bottom-centered, optionally mirrored.</summary>
        private static void DrawFinaleGridCell(Texture2D sheet, int columns, int rows, int column, int row, float x, float baseline,
            float height, bool mirrored, Color tint)
        {
            float cellWidth = sheet.width / (float)columns, cellHeight = sheet.height / (float)rows;
            float width = height * cellWidth / cellHeight;
            Rect uv = new Rect(column / (float)columns, 1f - (row + 1f) / rows, 1f / columns, 1f / rows);
            if (mirrored) uv = new Rect(uv.xMax, uv.y, -uv.width, uv.height);
            GUI.color = QualitySettings.activeColorSpace == ColorSpace.Linear ? tint.linear : tint;
            GUI.DrawTextureWithTexCoords(new Rect(x - width * .5f, baseline - height, width, height), sheet, uv, true);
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

        private static void DrawFinaleShade(float sw, float sh, float alpha)
        {
            GUI.color = new Color(0f, 0f, 0f, alpha);
            GUI.DrawTexture(new Rect(0, 0, sw, sh), Texture2D.whiteTexture);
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

        private void DrawFinaleSparkDot(Vector2 p, float radius, float alpha)
        {
            if (alpha <= 0f) return;
            DrawFinaleGlow(p, radius * 2.2f, new Color(FinaleEmber.r, FinaleEmber.g * .9f, FinaleEmber.b, .45f * alpha));
            DrawFinaleGlow(p, radius * .7f, new Color(1f, .93f, .62f, alpha));
        }

        /// <summary>Embers rising from the bottom of an area, each on its own loop.</summary>
        private void DrawFinaleSparks(Rect area, float time, int count, float intensity)
        {
            float unit = Mathf.Min(Screen.width, Screen.height * .5625f);
            for (int i = 0; i < count; i++)
            {
                float life = 1.3f + FinaleHash(i, 12f) * 1.2f;
                float phase = Mathf.Repeat(time / life + FinaleHash(i, 13f), 1f);
                float x = area.x + area.width * FinaleHash(i, 14f) + Mathf.Sin(time * 2f + i) * unit * .02f;
                float y = area.yMax - area.height * phase;
                float flicker = .6f + .4f * Mathf.Sin(time * 17f + i * 3f);
                DrawFinaleSparkDot(new Vector2(x, y), unit * .007f * (1f - phase * .5f), (1f - phase) * flicker * intensity);
            }
        }

        private void DrawFinaleSmoke(Vector2 origin, float time, float height, float alpha)
        {
            for (int i = 0; i < 7; i++)
            {
                float phase = Mathf.Repeat(time * .16f + i / 7f, 1f);
                Vector2 p = origin + new Vector2(Mathf.Sin(time * .7f + i * 1.9f) * height * .12f * phase, -phase * height);
                float radius = height * (.10f + .22f * phase);
                float a = alpha * Mathf.Clamp01(phase * 4f) * (1f - phase);
                DrawFinaleGlow(p, radius, new Color(.70f, .72f, .78f, a));
            }
        }

        /// <summary>The last papelitos of the match drifting down onto the empty street.</summary>
        private void DrawFinalePapers(float local, float sw, float sh)
        {
            float unit = Mathf.Min(sw, sh * .5625f);
            float density = 1f - Mathf.Clamp01(local / 7f) * .7f;
            int count = Mathf.RoundToInt(36 * density);
            for (int i = 0; i < count; i++)
            {
                float speed = .05f + FinaleHash(i, 15f) * .05f;
                float y = Mathf.Repeat(FinaleHash(i, 16f) + local * speed, 1.1f) - .05f;
                float x = FinaleHash(i, 17f) + Mathf.Sin(local * (1f + FinaleHash(i, 18f)) + i) * .03f;
                float flutter = Mathf.Abs(Mathf.Cos(local * (3f + FinaleHash(i, 19f) * 3f) + i));
                float w = unit * .016f * (.3f + .7f * flutter), h = unit * .012f;
                GUI.color = new Color(.78f, .80f, .88f, .8f);
                GUI.DrawTexture(new Rect(x * sw - w * .5f, y * sh, w, h), Texture2D.whiteTexture);
            }
            GUI.color = Color.white;
        }

        /// <summary>Small subtitle for a voice off screen: lighter and smaller than the captions.</summary>
        private void DrawFinaleSubtitle(string text, float alpha, float sw, float sh, float yNormalized)
        {
            if (alpha <= 0f) return;
            float size = Mathf.Min(sw * .05f, sh * .029f);
            DrawFinaleText(new Rect(sw * .05f, sh * yNormalized - size * 1.5f, sw * .90f, size * 3f), text, size, new Color(.86f, .88f, .92f), FinaleInk,
                menuFont, TextAnchor.MiddleCenter, alpha * .9f, true);
        }

        private void DrawFinaleCaption(string text, float alpha, float sw, float sh, float yNormalized)
        {
            if (alpha <= 0f) return;
            float size = Mathf.Min(sw * .055f, sh * .032f);
            DrawFinaleText(new Rect(sw * .06f, sh * yNormalized - size, sw * .88f, size * 2f), text, size, FinaleCream, FinaleInk,
                menuFont, TextAnchor.MiddleCenter, alpha, true);
        }

        // Dynamic fonts rebuild their atlas whenever a new size is requested, and text already queued in that frame then
        // samples stale UVs (solid white blocks). Glyphs are rendered only at these sizes, prewarmed, and scaled by matrix.
        private static readonly int[] FinaleGlyphSizes = { 20, 32, 48, 72, 96 };
        private const string FinaleGlyphCharacters =
            "ABCDEFGHIJKLMNÑOPQRSTUVWXYZabcdefghijklmnñopqrstuvwxyzÁÉÍÓÚáéíóú0123456789¡!¿?.,…-–—() ";

        private void PrewarmFinaleGlyphs()
        {
            foreach (Font font in new[] { menuFont })
            {
                if (font == null || !font.dynamic) continue;
                foreach (int size in FinaleGlyphSizes) font.RequestCharactersInTexture(FinaleGlyphCharacters, size);
            }
        }

        // IMGUI keeps each style's text mesh; after an atlas rebuild those meshes sample stale UVs (white blocks).
        // Fresh styles force fresh meshes.
        private void HandleFinaleFontRebuilt(Font font)
        {
            if (font == menuFont) finaleTextStyles.Clear();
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
