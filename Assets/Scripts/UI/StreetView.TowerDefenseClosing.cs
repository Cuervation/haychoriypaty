using UnityEngine;

namespace HayChoriYPaty
{
    /// <summary>
    /// Plan D (2026-12-06), one screen since 2026-12-07: every finished Tower Defense, won or not, closes on the
    /// victory parchment with the fans served, the tickets and the time played. Three figuritas in the club's
    /// colours (the Hay Chori y Paty logo faint on their back) wait face down; the one the player picks flips in
    /// place and shows the multiplier already drawn and credited when the result was saved (×1, ×2 or ×3). The only
    /// button is the parchment's: grey "ELEGÍ UNA FIGURITA" first, then NIVELES. It never says "perdiste" and never
    /// shows the fan total.
    /// </summary>
    public sealed partial class StreetView
    {
        private const int TowerDefenseClosingCardFirstAction = 7852;
        private const int TowerDefenseClosingMultiplyAction = 7855;
        private const int TowerDefenseClosingLevelsAction = 7856;
        private const int TowerDefenseClosingCollectAction = 7857;
        private const float TowerDefenseClosingCountDelay = .35f, TowerDefenseClosingCountSeconds = 1.4f;
        private const float TowerDefenseClosingRevealSeconds = .55f;
        /// <summary>The screen is laid out in a 540 × 1150 reference space and shrinks uniformly on shorter canvases.</summary>
        private const float TowerDefenseClosingReferenceHeight = 1150f;
        private const string ClosingStreetResource = "Finale/finale-boca-street-night-v1";

        private enum TowerDefenseClosingStage { Ready, Choosing, Reveal, Done }

        private string towerDefenseClosingAttemptId;
        private float towerDefenseClosingStartedAt, towerDefenseClosingStageAt;
        private TowerDefenseClosingStage towerDefenseClosingStage;
        private int towerDefenseClosingPickedCard = -1;
        /// <summary>The player took the tickets without pressing MULTIPLICAR.</summary>
        private bool towerDefenseClosingCollected;
        private float towerDefenseClosingRevealAt = -1f;
        private Texture2D towerDefenseClosingStreet;

        private static readonly Color ClosingNightBottom = new Color(.043f, .063f, .125f);
        private static readonly Color ClosingGold = new Color(1f, .89f, .48f);
        private static readonly Color ClosingCream = new Color(1f, .965f, .88f);
        private static readonly Color ClosingInk = new Color(.08f, .035f, .018f);
        private static readonly Color ClosingHint = new Color(.78f, .72f, 1f);

        private bool TowerDefenseClosingScreenActive => game != null && game.IsPlayerActive && !game.ShowChulengoResult &&
            !marketActive && !levelSelectActive && !hubActive && !profileActive && !badgesActive && !rankingActive &&
            !introActive && !IsTowerDefenseNavigationActive && game.TryGetCurrentTowerDefenseTicketAward(out _);

        private bool TryTowerDefenseClosingAward(out StreetTowerDefenseTicketAward award)
        {
            award = default;
            if (!TowerDefenseClosingScreenActive || !game.TryGetCurrentTowerDefenseTicketAward(out award)) return false;
            if (award.AttemptId != towerDefenseClosingAttemptId)
            {
                towerDefenseClosingAttemptId = award.AttemptId;
                towerDefenseClosingStartedAt = Time.unscaledTime;
                towerDefenseClosingStageAt = Time.unscaledTime;
                // As in the Chulengo: first the tickets earned and MULTIPLICAR; the figuritas appear only after pressing it.
                // Without a whole ticket there is nothing to multiply: the screen goes straight to the exit button.
                towerDefenseClosingStage = award.BaseTickets > 0 ? TowerDefenseClosingStage.Ready : TowerDefenseClosingStage.Done;
                towerDefenseClosingPickedCard = -1;
                towerDefenseClosingCollected = false;
            }
            if (towerDefenseClosingStage == TowerDefenseClosingStage.Reveal &&
                Time.unscaledTime - towerDefenseClosingStageAt >= TowerDefenseClosingRevealSeconds)
                SetTowerDefenseClosingStage(TowerDefenseClosingStage.Done);
            return true;
        }

        private void SetTowerDefenseClosingStage(TowerDefenseClosingStage stage)
        {
            towerDefenseClosingStage = stage;
            towerDefenseClosingStageAt = Time.unscaledTime;
        }

        /// <summary>Seconds since the figurita was picked; -1 while choosing, large when there was nothing to pick.</summary>
        private float TowerDefenseClosingRevealElapsed()
        {
            if (towerDefenseClosingStage == TowerDefenseClosingStage.Ready || towerDefenseClosingStage == TowerDefenseClosingStage.Choosing) return -1f;
            return towerDefenseClosingPickedCard >= 0 || towerDefenseClosingCollected ? Time.unscaledTime - towerDefenseClosingRevealAt : 99f;
        }

        /// <summary>Progress of the count-up of the three result rows, 0..1.</summary>
        private float TowerDefenseClosingCountProgress()
        {
            float t = Mathf.Clamp01((Time.unscaledTime - towerDefenseClosingStartedAt - TowerDefenseClosingCountDelay) /
                TowerDefenseClosingCountSeconds);
            return 1f - (1f - t) * (1f - t) * (1f - t);
        }

        // ------------------------------------------------------------------ layout (reference space → canvas)
        private float TowerDefenseClosingScale => Mathf.Min(1f, logicalCanvasHeight / TowerDefenseClosingReferenceHeight);

        private Rect ClosingRect(float x, float y, float width, float height)
        {
            float s = TowerDefenseClosingScale;
            float top = Mathf.Max(0f, (logicalCanvasHeight - TowerDefenseClosingReferenceHeight * s) * .5f);
            return new Rect(W * .5f + (x - W * .5f) * s, top + y * s, width * s, height * s);
        }

        private int ClosingFont(int preferred) => Mathf.Max(10, Mathf.RoundToInt(preferred * TowerDefenseClosingScale));

        private Rect TowerDefenseClosingFrame() => ClosingRect(34f, 28f, 472f, 590f);
        /// <summary>The parchment's own button slot: grey "ELEGÍ UNA FIGURITA", then hidden under the tickets ticket.</summary>
        private Rect TowerDefenseClosingButtonBounds() => VictorySlot(TowerDefenseClosingFrame(), VictoryExit);
        /// <summary>NIVELES, the only button, at the very bottom of the screen.</summary>
        private Rect TowerDefenseClosingLevelsBounds() => ClosingRect(110f, 1074f, 320f, 68f);

        /// <summary>MULTIPLICAR, under the parchment, where the figuritas appear once it is pressed.</summary>
        private Rect TowerDefenseClosingMultiplyBounds() => ClosingRect(110f, 700f, 320f, 76f);

        private Rect TowerDefenseClosingCardBounds(int index) =>
            index == 1 ? ClosingRect(202f, 708f, 136f, 200f) : ClosingRect(index == 0 ? 56f : 348f, 724f, 136f, 200f);

        private bool TowerDefenseClosingPrimaryEnabled() => towerDefenseClosingStage == TowerDefenseClosingStage.Done;

        private int HitTowerDefenseClosingAction(Vector2 point)
        {
            if (!TryTowerDefenseClosingAward(out StreetTowerDefenseTicketAward award)) return 0;
            if (towerDefenseClosingStage == TowerDefenseClosingStage.Ready)
                return TowerDefenseClosingMultiplyBounds().Contains(point) ? TowerDefenseClosingMultiplyAction
                    : TowerDefenseClosingButtonBounds().Contains(point) ? TowerDefenseClosingCollectAction : 0;
            if (towerDefenseClosingStage == TowerDefenseClosingStage.Choosing)
            {
                for (int i = 0; i < 3; i++)
                    if (TowerDefenseClosingCardBounds(i).Contains(point)) return TowerDefenseClosingCardFirstAction + i;
                return 0;
            }
            if (towerDefenseClosingStage != TowerDefenseClosingStage.Done) return 0;
            return TowerDefenseClosingLevelsBounds().Contains(point) ? TowerDefenseClosingLevelsAction : 0;
        }

        private bool HandleTowerDefenseClosingAction(int action)
        {
            if (action < TowerDefenseClosingCardFirstAction || action > TowerDefenseClosingCollectAction) return false;
            if (!TryTowerDefenseClosingAward(out StreetTowerDefenseTicketAward award)) return true;
            bool ok = true;
            if (action == TowerDefenseClosingMultiplyAction && towerDefenseClosingStage == TowerDefenseClosingStage.Ready)
            {
                // A rewarded ad plays first. Only its reward draws the figurita and credits the extra tickets (once; the card
                // the player picks only reveals it). Without the reward the screen stays on Ready: the base tickets are kept.
                ok = !AdsBusy && StartRewardedMultiplyAd(() =>
                {
                    if (game == null || towerDefenseClosingStage != TowerDefenseClosingStage.Ready) return;
                    if (game.TryMultiplyCurrentTowerDefenseTickets(out _)) SetTowerDefenseClosingStage(TowerDefenseClosingStage.Choosing);
                });
            }
            else if (action == TowerDefenseClosingCollectAction && towerDefenseClosingStage == TowerDefenseClosingStage.Ready)
            {
                // "N TICKETS": take the tickets as they are (×1). They were credited with the result; this only shows them landing.
                towerDefenseClosingCollected = true;
                towerDefenseClosingRevealAt = Time.unscaledTime;
                SetTowerDefenseClosingStage(TowerDefenseClosingStage.Done);
            }
            else if (action >= TowerDefenseClosingCardFirstAction && action < TowerDefenseClosingCardFirstAction + 3 &&
                towerDefenseClosingStage == TowerDefenseClosingStage.Choosing)
            {
                // The multiplier was drawn and credited with the result; the card only reveals it.
                towerDefenseClosingPickedCard = action - TowerDefenseClosingCardFirstAction;
                towerDefenseClosingRevealAt = Time.unscaledTime;
                SetTowerDefenseClosingStage(TowerDefenseClosingStage.Reveal);
            }
            else if (action == TowerDefenseClosingLevelsAction && towerDefenseClosingStage == TowerDefenseClosingStage.Done)
            {
                int finishedLevel = game.Sim.LevelIndex;
                ok = game.ReturnToLevels();
                if (ok) { marketActive = false; levelSelectActive = true; levelSelectScroll = 0f; StartUltimoChoripanTestHook(finishedLevel); }
            }
            else ok = false;
            lastAction = action; feedbackUntil = Time.unscaledTime + .22f; feedbackScale = ok ? 1.04f : .97f;
            return true;
        }

        // ------------------------------------------------------------------ drawing
        private void DrawTowerDefenseClosing()
        {
            if (!TryTowerDefenseClosingAward(out StreetTowerDefenseTicketAward award)) return;
            ClubVisualTheme theme = ClubVisualTheme.ForLevel(award.Level);
            DrawIntroScreen(Texture2D.whiteTexture, ClosingNightBottom, ScaleMode.StretchToFill);
            Texture2D street = TowerDefenseClosingStreetTexture();
            if (street != null) DrawIntroScreen(street, new Color(.55f, .55f, .55f, 1f), ScaleMode.ScaleAndCrop);
            float previousVertical = layoutVerticalScale;
            Color previousColor = GUI.color;
            Matrix4x4 previousMatrix = GUI.matrix;
            try
            {
                layoutVerticalScale = 1f;
                bool revealing = towerDefenseClosingStage != TowerDefenseClosingStage.Choosing && towerDefenseClosingStage != TowerDefenseClosingStage.Ready &&
                    towerDefenseClosingPickedCard >= 0;
                if (revealing) DrawTowerDefenseClosingRays(TowerDefenseClosingCardBounds(towerDefenseClosingPickedCard).center);
                if (award.Won) DrawTowerDefenseClosingPapelitos(logicalCanvasHeight, theme);

                Rect frame = TowerDefenseClosingFrame();
                Texture2D popup = ClubColoredVictoryPopup(award.Level);
                if (popup != null) GUI.DrawTexture(LayoutRect(frame), popup, ScaleMode.StretchToFill, true);
                else FillRect(frame, new Color(.19f, .07f, .025f));
                DrawTowerDefenseClosingRows(frame, award);

                if (award.BaseTickets > 0)
                {
                    if (towerDefenseClosingStage == TowerDefenseClosingStage.Ready) DrawTowerDefenseClosingReady(award);
                    else if (towerDefenseClosingStage == TowerDefenseClosingStage.Choosing) DrawTowerDefenseClosingChoosing(theme);
                    else if (towerDefenseClosingCollected) DrawTowerDefenseClosingBalance(award);
                    else DrawTowerDefenseClosingRevealed(award, theme);
                }
                else
                {
                    VictoryText(ClosingRect(30f, 700f, 480f, 150f), "TODAVÍA NO LLEGASTE\nA 2:30 DE JUEGO", ClosingFont(36),
                        ClosingGold, TextAnchor.MiddleCenter, ClosingInk);
                    DrawTowerDefenseClosingBalance(award);
                }

                bool done = TowerDefenseClosingPrimaryEnabled();
                if (!done && towerDefenseClosingStage == TowerDefenseClosingStage.Ready)
                    DrawStandardButton(TowerDefenseClosingButtonBounds(), TowerDefenseClosingCollectAction, award.BaseTickets + (award.BaseTickets == 1 ? " TICKET" : " TICKETS"), true,
                        null, null, null, chulengoCollectButton, ChulengoPendingButtonTextColor);
                else if (!done)
                    DrawStandardButton(TowerDefenseClosingButtonBounds(), TowerDefenseClosingLevelsAction, "ELEGÍ UNA FIGURITA", false,
                        null, null, null, TowerDefenseClosingGreyButton());
                else
                {
                    // The ticket sign hides the parchment plate, so NIVELES is the only thing that looks like a button.
                    DrawStandardButton(TowerDefenseClosingLevelsBounds(), TowerDefenseClosingLevelsAction, "NIVELES");
                }
            }
            finally
            {
                layoutVerticalScale = previousVertical;
                GUI.color = previousColor;
                GUI.matrix = previousMatrix;
            }
        }

        private Texture2D towerDefenseClosingGreyButton;

        /// <summary>The standard button with its colour drained, for the exit that waits for a figurita.</summary>
        private Texture2D TowerDefenseClosingGreyButton()
        {
            if (towerDefenseClosingGreyButton != null || menuButton == null) return towerDefenseClosingGreyButton;
            RenderTexture previousActive = RenderTexture.active;
            RenderTexture copy = RenderTexture.GetTemporary(menuButton.width, menuButton.height, 0, RenderTextureFormat.ARGB32);
            try
            {
                Graphics.Blit(menuButton, copy);
                RenderTexture.active = copy;
                var grey = new Texture2D(menuButton.width, menuButton.height, TextureFormat.RGBA32, false)
                    { name = "Closing grey button", filterMode = menuButton.filterMode, wrapMode = TextureWrapMode.Clamp };
                grey.ReadPixels(new Rect(0f, 0f, menuButton.width, menuButton.height), 0, 0);
                Color32[] pixels = grey.GetPixels32();
                for (int i = 0; i < pixels.Length; i++)
                {
                    int luma = Mathf.RoundToInt(pixels[i].r * .3f + pixels[i].g * .55f + pixels[i].b * .15f) * 9 / 10 + 8;
                    byte v = (byte)Mathf.Clamp(luma, 0, 255);
                    pixels[i] = new Color32((byte)Mathf.Min(255, v + 4), (byte)Mathf.Min(255, v + 6), (byte)Mathf.Min(255, v + 14), pixels[i].a);
                }
                grey.SetPixels32(pixels);
                grey.Apply(false, true);
                towerDefenseClosingGreyButton = grey;
            }
            catch (UnityException) { towerDefenseClosingGreyButton = null; }
            finally { RenderTexture.active = previousActive; RenderTexture.ReleaseTemporary(copy); }
            return towerDefenseClosingGreyButton;
        }

        private Texture2D TowerDefenseClosingStreetTexture()
        {
            if (finaleStreet != null) return finaleStreet;
            if (towerDefenseClosingStreet == null) towerDefenseClosingStreet = Resources.Load<Texture2D>(ClosingStreetResource);
            if (towerDefenseClosingStreet == null) towerDefenseClosingStreet = Resources.Load<Texture2D>("street-background-boca-v1");
            return towerDefenseClosingStreet;
        }

        /// <summary>Fans served (never the total), tickets and time played, each on its own row of the parchment.</summary>
        private void DrawTowerDefenseClosingRows(Rect frame, StreetTowerDefenseTicketAward award)
        {
            VictoryText(VictorySlot(frame, new Rect(.095f, .149f, .81f, .189f)), "FIN DE LA\nJORNADA", ClosingFont(50),
                ClosingCream, TextAnchor.MiddleCenter, ClosingInk);

            float progress = TowerDefenseClosingCountProgress();
            int total = TowerDefenseLevelConfig.TotalFanCountForCampaignLevel(award.Level);
            int served = award.Won ? total : Mathf.Clamp(game.Sim.OrdersCompleted, 0, total);
            int shownServed = Mathf.RoundToInt(served * progress);
            long shownMilliseconds = (long)(award.ActiveMilliseconds * (double)progress);

            DrawTowerDefenseClosingRow(frame, .365f, shownServed.ToString(), "HINCHAS ATENDIDOS");
            DrawTowerDefenseClosingRow(frame, .655f, StreetTowerDefenseTickets.FormatClock(shownMilliseconds), "JUGADOS");

            // The coins baked into the parchment give way to a ticket: tickets are what a Defense pays.
            if (chulengoTicketTexture != null)
            {
                Rect ticket = VictorySlot(frame, new Rect(.085f, .515f, .265f, .13f));
                Matrix4x4 previous = GUI.matrix;
                try
                {
                    Vector2 pivot = LayoutRect(ticket).center;
                    GUI.matrix = previous * Matrix4x4.Translate(new Vector3(pivot.x, pivot.y, 0f)) *
                        Matrix4x4.Rotate(Quaternion.Euler(0f, 0f, 6f)) * Matrix4x4.Translate(new Vector3(-pivot.x, -pivot.y, 0f));
                    GUI.DrawTexture(LayoutRect(ticket), chulengoTicketTexture, ScaleMode.ScaleToFit, true);
                }
                finally { GUI.matrix = previous; }
            }

            Rect left = new Rect(.37f, .52f, .58f, .05f), main = new Rect(.37f, .565f, .58f, .08f);
            long baseShown = progress >= 1f ? award.BaseTickets
                : System.Math.Min(award.BaseTickets, (award.CarryBeforeMilliseconds + shownMilliseconds) / StreetTowerDefenseTickets.MillisecondsPerTicket);
            float revealElapsed = TowerDefenseClosingRevealElapsed();
            bool multiplied = award.Multiplied && revealElapsed >= .275f;
            if (multiplied && award.BaseTickets > 0)
            {
                VictoryText(VictorySlot(frame, left), award.BaseTickets + " × " +
                    StreetTowerDefenseTickets.FormatMultiplierValue(award.MultiplierNumerator) + " =", ClosingFont(22),
                    ClosingGold, TextAnchor.MiddleLeft, ClosingInk);
                // The multiplied total pops in as the figurita lands.
                float pop = 1f + .3f * Mathf.Sin(Mathf.Clamp01((revealElapsed - .275f) / .4f) * Mathf.PI);
                Rect mainRect = VictorySlot(frame, main);
                Matrix4x4 popMatrix = GUI.matrix;
                try
                {
                    Vector2 pivot = LayoutRect(mainRect).position + new Vector2(0f, LayoutRect(mainRect).height * .5f);
                    GUI.matrix = popMatrix * Matrix4x4.Translate(new Vector3(pivot.x, pivot.y, 0f)) *
                        Matrix4x4.Scale(new Vector3(pop, pop, 1f)) * Matrix4x4.Translate(new Vector3(-pivot.x, -pivot.y, 0f));
                    VictoryText(mainRect, TicketsText(award.AwardedTickets, false), ClosingFont(38),
                        ClosingCream, TextAnchor.MiddleLeft, ClosingInk);
                }
                finally { GUI.matrix = popMatrix; }
            }
            else
                VictoryText(VictorySlot(frame, new Rect(.37f, .53f, .58f, .11f)), TicketsText(baseShown, true),
                    ClosingFont(42), ClosingGold, TextAnchor.MiddleLeft, ClosingInk);
        }

        private static string TicketsText(long count, bool plus) =>
            (plus ? "+" : "") + count + (count == 1 ? " TICKET" : " TICKETS");

        private void DrawTowerDefenseClosingRow(Rect frame, float y, string value, string caption)
        {
            VictoryText(VictorySlot(frame, new Rect(.37f, y, .58f, .085f)), value, ClosingFont(48), ClosingCream,
                TextAnchor.MiddleLeft, ClosingInk);
            VictoryText(VictorySlot(frame, new Rect(.37f, y + .085f, .58f, .05f)), caption, ClosingFont(22),
                ClosingGold, TextAnchor.MiddleLeft, ClosingInk);
        }

        /// <summary>The tickets earned sit on the parchment's button; MULTIPLICAR (yellow, as in the Chulengo) opens the figuritas.</summary>
        private void DrawTowerDefenseClosingReady(StreetTowerDefenseTicketAward award)
        {
            VictoryText(ClosingRect(20f, 640f, 500f, 44f), "¿QUERÉS MULTIPLICARLOS?", ClosingFont(32), ClosingGold,
                TextAnchor.MiddleCenter, ClosingInk);
            Rect bounds = TowerDefenseClosingMultiplyBounds();
            float pulse = 1f + .035f * Mathf.Sin(Time.unscaledTime * 4f);
            Rect pulsing = new Rect(bounds.center.x - bounds.width * pulse * .5f, bounds.center.y - bounds.height * pulse * .5f,
                bounds.width * pulse, bounds.height * pulse);
            DrawStandardButton(pulsing, TowerDefenseClosingMultiplyAction, "MULTIPLICAR", !AdsBusy,
                null, null, null, chulengoMultiplyButton, ChulengoPendingButtonTextColor);
            DrawAdsMessage();
            VictoryText(ClosingRect(20f, 800f, 500f, 36f), "x1 · x2 · x3", ClosingFont(26), ClosingHint,
                TextAnchor.MiddleCenter, ClosingInk);
        }

        private void DrawTowerDefenseClosingChoosing(ClubVisualTheme theme)
        {
            VictoryText(ClosingRect(20f, 648f, 500f, 44f), "ELEGÍ UNA FIGURITA", ClosingFont(32), ClosingGold,
                TextAnchor.MiddleCenter, ClosingInk);
            for (int i = 0; i < 3; i++)
            {
                Rect card = TowerDefenseClosingCardBounds(i);
                card.y += Mathf.Sin(Time.unscaledTime * 3f + i * 1.3f) * 3f * TowerDefenseClosingScale;
                // The figuritas pop in one after another once MULTIPLICAR is pressed.
                float pop = Mathf.Clamp01((Time.unscaledTime - towerDefenseClosingStageAt - i * .12f) / .28f);
                float overshoot = 1f + .12f * Mathf.Sin(pop * Mathf.PI);
                float grow = Mathf.Lerp(.3f, 1f, pop) * overshoot;
                Rect popped = new Rect(card.center.x - card.width * grow * .5f, card.center.y - card.height * grow * .5f, card.width * grow, card.height * grow);
                DrawTowerDefenseClosingCard(popped, i == 0 ? -6f : i == 2 ? 6f : 0f, theme, 0, i, pop);
                TowerDefenseClosingTapTarget(TowerDefenseClosingCardBounds(i), TowerDefenseClosingCardFirstAction + i);
            }
            VictoryText(ClosingRect(20f, 944f, 500f, 36f), "x1 · x2 · x3", ClosingFont(26), ClosingHint,
                TextAnchor.MiddleCenter, ClosingInk);
        }

        private void DrawTowerDefenseClosingRevealed(StreetTowerDefenseTicketAward award, ClubVisualTheme theme)
        {
            float t = towerDefenseClosingStage == TowerDefenseClosingStage.Reveal
                ? Mathf.Clamp01((Time.unscaledTime - towerDefenseClosingStageAt) / TowerDefenseClosingRevealSeconds) : 1f;
            VictoryText(ClosingRect(20f, 640f, 500f, 58f),
                t >= .5f ? "¡SALIÓ " + StreetTowerDefenseTickets.FormatMultiplier(award.MultiplierNumerator).Replace('×', 'x').ToUpperInvariant() + "!"
                    : "MULTIPLICÁ TUS TICKETS",
                ClosingFont(t >= .5f ? 44 : 32), ClosingGold, TextAnchor.MiddleCenter, ClosingInk);

            int picked = Mathf.Clamp(towerDefenseClosingPickedCard, 0, 2);
            int[] others = StreetTowerDefenseTickets.OtherFiguritaNumerators(award.MultiplierNumerator);
            int otherIndex = 0;
            for (int i = 0; i < 3; i++)
            {
                Rect card = TowerDefenseClosingCardBounds(i);
                if (i != picked)
                {
                    DrawTowerDefenseClosingCard(card, i == 0 ? -6f : i == 2 ? 6f : 0f, theme, others[otherIndex++], i, Mathf.Lerp(1f, .35f, t));
                    continue;
                }
                float widthScale = t < 1f ? Mathf.Abs(Mathf.Cos(t * Mathf.PI)) : 1f;
                Rect big = ClosingRect(184f, 700f, 172f, 256f);
                Rect drawn = t < 1f ? card : big;
                drawn = new Rect(drawn.center.x - drawn.width * widthScale * .5f, drawn.y, drawn.width * widthScale, drawn.height);
                DrawTowerDefenseClosingCard(drawn, 0f, theme, t >= .5f ? award.MultiplierNumerator : 0, i, 1f);
            }
            DrawTowerDefenseClosingBalance(award);
        }

        /// <summary>
        /// "TENÉS N TICKETS" on a ticket with perforations and a stub with the star, stuck over the parchment's plate.
        /// It pops in as the figurita lands, tickets fly into it from the row, the number counts from the previous
        /// balance to the new one and the ticket flashes when it arrives.
        /// </summary>
        private void DrawTowerDefenseClosingBalance(StreetTowerDefenseTicketAward award)
        {
            float e = TowerDefenseClosingRevealElapsed();
            float appear = Mathf.Clamp01((e - .25f) / .2f);
            if (appear <= 0f) return;
            Texture2D sign = TowerDefenseClosingTicketSign();
            Rect plate = TowerDefenseClosingButtonBounds();
            float countT = Mathf.Clamp01((e - .45f) / .9f);
            float counted = 1f - (1f - countT) * (1f - countT);
            float arrive = Mathf.Clamp01((e - 1.35f) / .4f);
            float scale = Mathf.Lerp(.7f, 1f, appear) * (1f + .08f * Mathf.Sin(arrive * Mathf.PI));
            float signWidth = plate.width * 1.05f * scale, signHeight = signWidth / (1024f / 314f);
            Rect bounds = new Rect(plate.center.x - signWidth * .5f, plate.center.y - signHeight * .5f, signWidth, signHeight);

            Color previous = GUI.color;
            if (arrive > 0f && arrive < 1f)
            {
                float glow = Mathf.Sin(arrive * Mathf.PI);
                float pad = 10f * TowerDefenseClosingScale;
                FillRect(new Rect(bounds.x - pad, bounds.y - pad, bounds.width + pad * 2f, bounds.height + pad * 2f),
                    new Color(1f, .93f, .55f, .45f * glow));
            }
            GUI.color = new Color(1f, 1f, 1f, appear);
            if (sign != null) GUI.DrawTexture(LayoutRect(bounds), sign, ScaleMode.StretchToFill, true);
            else FillRect(bounds, new Color(1f, .82f, .22f));
            GUI.color = previous;

            long balance = game.TicketBalance;
            long before = System.Math.Max(0L, balance - award.AwardedTickets);
            long shown = before + Mathf.RoundToInt(award.AwardedTickets * counted);
            Rect text = new Rect(bounds.x + bounds.width * .06f, bounds.y + bounds.height * .18f, bounds.width * .66f, bounds.height * .64f);
            VictoryText(text, "TENÉS " + shown + (shown == 1 ? " TICKET" : " TICKETS"), ClosingFont(30), new Color(1f, 1f, 1f, appear),
                TextAnchor.MiddleCenter, new Color(.28f, .15f, 0f, appear));

            DrawTowerDefenseClosingFlyingTickets(award, e, bounds.center);
        }

        /// <summary>Up to six small tickets travel from the tickets row to the balance ticket.</summary>
        private void DrawTowerDefenseClosingFlyingTickets(StreetTowerDefenseTicketAward award, float elapsed, Vector2 target)
        {
            if (chulengoTicketTexture == null || award.AwardedTickets <= 0 || award.BaseTickets <= 0) return;
            Vector2 start = VictorySlot(TowerDefenseClosingFrame(), new Rect(.085f, .515f, .265f, .13f)).center;
            int count = (int)System.Math.Min(6L, award.AwardedTickets);
            Color previous = GUI.color;
            for (int i = 0; i < count; i++)
            {
                float t = (elapsed - .3f - i * .08f) / .55f;
                if (t <= 0f || t >= 1f) continue;
                float eased = t * t * (3f - 2f * t);
                Vector2 position = Vector2.Lerp(start, target, eased);
                position.y -= Mathf.Sin(t * Mathf.PI) * 46f * TowerDefenseClosingScale;
                float width = 46f * TowerDefenseClosingScale * (1f - .35f * t), height = width * .625f;
                GUI.color = new Color(1f, 1f, 1f, 1f - Mathf.Clamp01((t - .75f) / .25f));
                GUI.DrawTexture(LayoutRect(new Rect(position.x - width * .5f, position.y - height * .5f, width, height)),
                    chulengoTicketTexture, ScaleMode.ScaleToFit, true);
            }
            GUI.color = previous;
        }

        private Texture2D towerDefenseClosingTicketSign;

        private Texture2D TowerDefenseClosingTicketSign()
        {
            if (towerDefenseClosingTicketSign != null) return towerDefenseClosingTicketSign;
            const int width = 1024, height = 314;
            var texture = new Texture2D(width, height, TextureFormat.RGBA32, false)
                { name = "Closing ticket sign", filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp };
            var pixels = new Color32[width * height];
            Color32 navy = new Color32(9, 24, 58, 255), gold = new Color32(255, 166, 0, 255);
            Color32 yellow = new Color32(255, 207, 23, 255), face = new Color32(255, 226, 89, 255);
            Color32 red = new Color32(204, 37, 37, 255), starBlue = new Color32(20, 78, 194, 255), starHighlight = new Color32(43, 113, 232, 255);
            Vector2[] starOutline = ChulengoTicketStarPoints(.30f), starFace = ChulengoTicketStarPoints(.265f);
            const float stubCenterX = width * .88f, dividerX = width * .76f;
            for (int py = 0; py < height; py++)
            for (int px = 0; px < width; px++)
            {
                float x = px + .5f, y = py + .5f;
                Color32 pixel = new Color32(0, 0, 0, 0);
                if (TicketSignContains(x, y, width, height, 0f)) pixel = navy;
                if (TicketSignContains(x, y, width, height, 5f)) pixel = gold;
                if (TicketSignContains(x, y, width, height, 11f)) pixel = yellow;
                if (TicketSignContains(x, y, width, height, 18f)) pixel = face;
                bool horizontalDash = (y >= 30f && y <= 36f || y >= height - 36f && y <= height - 30f) && x >= 44f && x <= width - 44f &&
                    Mathf.Repeat((x - 44f) / 34f, 1f) < .58f;
                bool verticalDash = x >= dividerX - 3f && x <= dividerX + 3f && y >= 44f && y <= height - 44f &&
                    Mathf.Repeat((y - 44f) / 28f, 1f) < .58f;
                if ((horizontalDash || verticalDash) && pixel.a > 0) pixel = red;
                float u = (x - stubCenterX) / height + .5f, v = y / height;
                if (ChulengoTicketPolygonContains(u, v, starOutline)) pixel = navy;
                if (ChulengoTicketPolygonContains(u, v, starFace)) pixel = v > .5f ? starHighlight : starBlue;
                pixels[py * width + px] = pixel;
            }
            texture.SetPixels32(pixels);
            texture.Apply(false, false);
            towerDefenseClosingTicketSign = texture;
            return texture;
        }

        /// <summary>A wide ticket: chamfered corners and a round notch on each side, shrunk by <paramref name="inset"/> pixels.</summary>
        private static bool TicketSignContains(float x, float y, float width, float height, float inset)
        {
            if (x < inset || x > width - inset || y < inset || y > height - inset) return false;
            float corner = height * .16f;
            float cx = Mathf.Min(x - inset, width - inset - x), cy = Mathf.Min(y - inset, height - inset - y);
            if (cx + cy < corner) return false;
            float notchRadius = height * .15f + inset;
            float dy = y - height * .5f;
            return Mathf.Min(x, width - x) * Mathf.Min(x, width - x) + dy * dy >= notchRadius * notchRadius;
        }

        /// <summary>One figurita. numerator 0 = face down (club colours with the faint game logo).</summary>
        private void DrawTowerDefenseClosingCard(Rect bounds, float degrees, ClubVisualTheme theme, int numerator, int fanIndex,
            float alpha)
        {
            Matrix4x4 previousMatrix = GUI.matrix;
            Color previousColor = GUI.color;
            try
            {
                if (Mathf.Abs(degrees) > .01f)
                {
                    Vector2 pivot = LayoutRect(bounds).center;
                    GUI.matrix = previousMatrix * Matrix4x4.Translate(new Vector3(pivot.x, pivot.y, 0f)) *
                        Matrix4x4.Rotate(Quaternion.Euler(0f, 0f, degrees)) * Matrix4x4.Translate(new Vector3(-pivot.x, -pivot.y, 0f));
                }
                Color primary = theme.PrimaryColor, secondary = theme.SecondaryColor;
                bool faceUp = numerator > 0;
                Color border = secondary;
                Color body = primary;
                if (faceUp && numerator >= 6) { border = new Color(.97f, .79f, .28f); body = Color.Lerp(primary, new Color(.94f, .71f, .16f), .55f); }
                else if (faceUp && numerator >= 4) { border = new Color(.91f, .96f, 1f); body = Color.Lerp(primary, Color.white, .22f); }
                body.a = border.a = alpha;
                float edge = Mathf.Max(3f, bounds.width * .05f);
                FillRect(bounds, border);
                Rect inner = new Rect(bounds.x + edge, bounds.y + edge, bounds.width - edge * 2f, bounds.height - edge * 2f);
                Color dark = Color.Lerp(body, Color.black, .45f); dark.a = alpha;
                FillRect(inner, body);
                FillRect(new Rect(inner.x, inner.y + inner.height * .55f, inner.width, inner.height * .45f), dark);
                if (!faceUp)
                {
                    if (titleLogo != null)
                    {
                        GUI.color = new Color(1f, 1f, 1f, .3f * alpha);
                        GUI.DrawTexture(LayoutRect(new Rect(inner.x + 2f, inner.y + inner.height * .12f, inner.width - 4f, inner.height * .76f)),
                            titleLogo, ScaleMode.ScaleToFit, true);
                    }
                    return;
                }
                // Face up: the level's mural fills the figurita (very opaque), tinted a little by its rarity.
                StreetSceneLayout.MuralKind muralKind = PrepareGameplayMural(theme, out Rect muralSource, out _);
                Texture2D mural = muralKind == StreetSceneLayout.MuralKind.Themed ? clubMuralTexture
                    : muralKind == StreetSceneLayout.MuralKind.Fixed ? muralArt : null;
                if (mural != null)
                {
                    if (muralKind == StreetSceneLayout.MuralKind.Fixed) muralSource = MuralSource;
                    Color rarity = numerator >= 6 ? new Color(1f, .9f, .6f) : numerator >= 4 ? new Color(.92f, .97f, 1f) : Color.white;
                    GUI.color = new Color(rarity.r, rarity.g, rarity.b, .9f * alpha);
                    DrawRawCover(LayoutRect(inner), mural, muralSource);
                }
                GUI.color = new Color(1f, 1f, 1f, alpha);
                Rect fan = new Rect(inner.x - inner.width * .05f, inner.y, inner.width * 1.1f, inner.height * .84f);
                DrawFan(fan, 1 + fanIndex * 3, false, false, theme.Fans);
                Rect band = new Rect(inner.x, inner.yMax - inner.height * .24f, inner.width, inner.height * .24f);
                Color bandColor = Color.Lerp(primary, Color.black, .6f); bandColor.a = .92f * alpha;
                FillRect(band, bandColor);
                VictoryText(band, StreetTowerDefenseTickets.FormatMultiplier(numerator).Replace('×', 'x'), Mathf.RoundToInt(band.height * .8f),
                    new Color(secondary.r, secondary.g, secondary.b, alpha), TextAnchor.MiddleCenter, ClosingInk, 10);
            }
            finally { GUI.matrix = previousMatrix; GUI.color = previousColor; }
        }

        /// <summary>Same native tap route as DrawStandardButton for the custom-drawn figuritas.</summary>
        private void TowerDefenseClosingTapTarget(Rect bounds, int action)
        {
            if (GUI.Button(LayoutRect(bounds), GUIContent.none, invisible)) NativeAction(action);
        }

        private void DrawTowerDefenseClosingRays(Vector2 center)
        {
            Matrix4x4 previous = GUI.matrix;
            try
            {
                float spin = Time.unscaledTime * 12f;
                Vector2 pivot = LayoutRect(new Rect(center.x, center.y, 0f, 0f)).position;
                for (int i = 0; i < 12; i++)
                {
                    GUI.matrix = previous * Matrix4x4.Translate(new Vector3(pivot.x, pivot.y, 0f)) *
                        Matrix4x4.Rotate(Quaternion.Euler(0f, 0f, spin + i * 30f)) * Matrix4x4.Translate(new Vector3(-pivot.x, -pivot.y, 0f));
                    FillRect(new Rect(center.x - 16f, center.y - 900f, 32f, 900f), new Color(1f, .89f, .48f, .1f));
                }
            }
            finally { GUI.matrix = previous; }
        }

        private void DrawTowerDefenseClosingPapelitos(float height, ClubVisualTheme theme)
        {
            float time = Time.unscaledTime - towerDefenseClosingStartedAt;
            Color[] colors = { theme.PrimaryColor, theme.SecondaryColor, ClosingGold };
            for (int i = 0; i < 26; i++)
            {
                float speed = 150f + (i * 37 % 90);
                float fall = (time * speed + i * 83f) % (height + 60f) - 40f;
                float sway = Mathf.Sin(time * 2.1f + i) * 14f;
                float x = (i * 53f + 17f) % (W - 20f) + 10f + sway;
                bool wide = (i + (int)(time * 4f)) % 2 == 0;
                Color c = colors[i % 3];
                FillRect(new Rect(x, fall, wide ? 12f : 6f, wide ? 7f : 13f), new Color(c.r, c.g, c.b, .75f));
            }
        }
    }
}
