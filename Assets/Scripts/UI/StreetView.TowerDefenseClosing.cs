using UnityEngine;

namespace HayChoriYPaty
{
    /// <summary>
    /// Plan D (2026-12-06), one screen since 2026-12-07: every finished Tower Defense, won or not, closes on the
    /// victory parchment with the fans served, the tickets and the time played. Three figuritas in the club's
    /// colours (the Hay Chori y Paty logo faint on their back) wait face down; the one the player picks flips in
    /// place and shows the multiplier already drawn and credited when the result was saved (×1, ×2 or ×3). It never
    /// says "perdiste" and never shows the fan total.
    /// </summary>
    public sealed partial class StreetView
    {
        private const int TowerDefenseClosingCardFirstAction = 7852;
        private const int TowerDefenseClosingPrimaryAction = 7855;
        private const int TowerDefenseClosingLevelsAction = 7856;
        private const int TowerDefenseClosingReplayAction = 7857;
        private const float TowerDefenseClosingCountDelay = .35f, TowerDefenseClosingCountSeconds = 1.4f;
        private const float TowerDefenseClosingRevealSeconds = .55f;
        /// <summary>The screen is laid out in a 540 × 1150 reference space and shrinks uniformly on shorter canvases.</summary>
        private const float TowerDefenseClosingReferenceHeight = 1150f;
        private const string ClosingStreetResource = "Finale/finale-boca-street-night-v1";

        private enum TowerDefenseClosingStage { Choosing, Reveal, Done }

        private string towerDefenseClosingAttemptId;
        private float towerDefenseClosingStartedAt, towerDefenseClosingStageAt;
        private TowerDefenseClosingStage towerDefenseClosingStage;
        private int towerDefenseClosingPickedCard = -1;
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
                // Without a whole ticket there is nothing to multiply: the screen goes straight to the exit button.
                towerDefenseClosingStage = award.BaseTickets > 0 ? TowerDefenseClosingStage.Choosing : TowerDefenseClosingStage.Done;
                towerDefenseClosingPickedCard = -1;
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
        private Rect TowerDefenseClosingPrimaryBounds() => VictorySlot(TowerDefenseClosingFrame(), VictoryExit);

        private Rect TowerDefenseClosingCardBounds(int index) =>
            index == 1 ? ClosingRect(202f, 708f, 136f, 200f) : ClosingRect(index == 0 ? 56f : 348f, 724f, 136f, 200f);

        private Rect TowerDefenseClosingReplayBounds() => ClosingRect(34f, 1074f, 230f, 60f);
        private Rect TowerDefenseClosingLevelsBounds() => TowerDefenseClosingNextUnlocked()
            ? ClosingRect(276f, 1074f, 230f, 60f)
            : ClosingRect(155f, 1074f, 230f, 60f);

        private bool TowerDefenseClosingPrimaryEnabled() => towerDefenseClosingStage == TowerDefenseClosingStage.Done;

        /// <summary>A finished Tower Defense (won or not) opens its campaign successor once the result is saved.</summary>
        private int TowerDefenseClosingNextLevel()
        {
            int next = game != null && game.Sim != null ? StreetSimulation.NextCampaignLevelId(game.Sim.LevelIndex) : -1;
            return next >= 0 && game.IsLevelUnlocked(next) ? next : -1;
        }
        private bool TowerDefenseClosingNextUnlocked() => TowerDefenseClosingNextLevel() >= 0;

        private int HitTowerDefenseClosingAction(Vector2 point)
        {
            if (!TryTowerDefenseClosingAward(out StreetTowerDefenseTicketAward award)) return 0;
            if (towerDefenseClosingStage == TowerDefenseClosingStage.Choosing)
            {
                for (int i = 0; i < 3; i++)
                    if (TowerDefenseClosingCardBounds(i).Contains(point)) return TowerDefenseClosingCardFirstAction + i;
                return 0;
            }
            if (towerDefenseClosingStage != TowerDefenseClosingStage.Done) return 0;
            if (TowerDefenseClosingPrimaryBounds().Contains(point)) return TowerDefenseClosingPrimaryAction;
            if (TowerDefenseClosingNextUnlocked() && TowerDefenseClosingReplayBounds().Contains(point)) return TowerDefenseClosingReplayAction;
            return TowerDefenseClosingLevelsBounds().Contains(point) ? TowerDefenseClosingLevelsAction : 0;
        }

        private bool HandleTowerDefenseClosingAction(int action)
        {
            if (action < TowerDefenseClosingCardFirstAction || action > TowerDefenseClosingReplayAction) return false;
            if (!TryTowerDefenseClosingAward(out StreetTowerDefenseTicketAward award)) return true;
            bool ok = true;
            if (action >= TowerDefenseClosingCardFirstAction && action < TowerDefenseClosingCardFirstAction + 3 &&
                towerDefenseClosingStage == TowerDefenseClosingStage.Choosing)
            {
                // The multiplier was drawn and credited with the result; the card only reveals it.
                towerDefenseClosingPickedCard = action - TowerDefenseClosingCardFirstAction;
                SetTowerDefenseClosingStage(TowerDefenseClosingStage.Reveal);
            }
            else if (action == TowerDefenseClosingPrimaryAction && towerDefenseClosingStage == TowerDefenseClosingStage.Done)
                ok = TowerDefenseClosingContinue();
            else if (action == TowerDefenseClosingReplayAction && towerDefenseClosingStage == TowerDefenseClosingStage.Done)
                ok = TowerDefenseClosingEnter(game.Sim.LevelIndex);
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

        private bool TowerDefenseClosingContinue()
        {
            int finishedLevel = game.Sim.LevelIndex;
            if (game.Sim.Phase == RoundPhase.Won && game.CanAdvanceAfterResult)
            {
                bool advanced = game.NextLevel();
                if (advanced && game.IsBonusTrack) advanced = game.TryStartRound();
                else if (advanced) { marketActive = true; marketFromSelector = true; marketOtherExpanded = true; marketMessage = ""; }
                if (advanced) StartUltimoChoripanTestHook(finishedLevel);
                return advanced;
            }
            int next = TowerDefenseClosingNextLevel();
            return TowerDefenseClosingEnter(next >= 0 ? next : finishedLevel);
        }

        /// <summary>Leaves the result and enters a level through the selector's own path (price board, permits, start).</summary>
        private bool TowerDefenseClosingEnter(int level)
        {
            if (!game.ReturnToLevels()) return false;
            marketActive = false; levelSelectActive = true; levelSelectScroll = 0f;
            EnterSelectedLevel(TowerDefenseClosingPrimaryAction, level);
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
                bool revealing = towerDefenseClosingStage != TowerDefenseClosingStage.Choosing && towerDefenseClosingPickedCard >= 0;
                if (revealing) DrawTowerDefenseClosingRays(TowerDefenseClosingCardBounds(towerDefenseClosingPickedCard).center);
                if (award.Won) DrawTowerDefenseClosingPapelitos(logicalCanvasHeight, theme);

                Rect frame = TowerDefenseClosingFrame();
                Texture2D popup = ClubColoredVictoryPopup(award.Level);
                if (popup != null) GUI.DrawTexture(LayoutRect(frame), popup, ScaleMode.StretchToFill, true);
                else FillRect(frame, new Color(.19f, .07f, .025f));
                DrawTowerDefenseClosingRows(frame, award);

                if (award.BaseTickets > 0)
                {
                    if (towerDefenseClosingStage == TowerDefenseClosingStage.Choosing) DrawTowerDefenseClosingChoosing(theme);
                    else DrawTowerDefenseClosingRevealed(award, theme);
                }
                else
                {
                    VictoryText(ClosingRect(30f, 700f, 480f, 150f), "TODAVÍA NO LLEGASTE\nA 2:30 DE JUEGO", ClosingFont(36),
                        ClosingGold, TextAnchor.MiddleCenter, ClosingInk);
                    DrawTowerDefenseClosingBalance(theme);
                }

                string primary = TowerDefenseClosingNextUnlocked() ? "SIGUIENTE" : "JUGAR DE NUEVO";
                bool done = TowerDefenseClosingPrimaryEnabled();
                // Grey until a figurita is chosen, like the Chulengo before it spins.
                DrawStandardButton(TowerDefenseClosingPrimaryBounds(), TowerDefenseClosingPrimaryAction,
                    done ? primary : "ELEGÍ UNA FIGURITA", done, null, null, null, done ? null : TowerDefenseClosingGreyButton());
                if (done)
                {
                    if (TowerDefenseClosingNextUnlocked())
                        DrawStandardButton(TowerDefenseClosingReplayBounds(), TowerDefenseClosingReplayAction, "JUGAR DE NUEVO", true, null, null, null, null, null, .8f);
                    DrawStandardButton(TowerDefenseClosingLevelsBounds(), TowerDefenseClosingLevelsAction, "NIVELES", true, null, null, null, null, null, .85f);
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
            bool multiplied = towerDefenseClosingStage == TowerDefenseClosingStage.Done ||
                (towerDefenseClosingStage == TowerDefenseClosingStage.Reveal &&
                 Time.unscaledTime - towerDefenseClosingStageAt >= TowerDefenseClosingRevealSeconds * .5f);
            if (multiplied && award.BaseTickets > 0)
            {
                VictoryText(VictorySlot(frame, left), award.BaseTickets + " × " +
                    StreetTowerDefenseTickets.FormatMultiplierValue(award.MultiplierNumerator) + " =", ClosingFont(22),
                    ClosingGold, TextAnchor.MiddleLeft, ClosingInk);
                VictoryText(VictorySlot(frame, main), TicketsText(award.AwardedTickets, false), ClosingFont(38),
                    ClosingCream, TextAnchor.MiddleLeft, ClosingInk);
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

        private void DrawTowerDefenseClosingChoosing(ClubVisualTheme theme)
        {
            VictoryText(ClosingRect(20f, 648f, 500f, 44f), "MULTIPLICÁ TUS TICKETS", ClosingFont(32), ClosingGold,
                TextAnchor.MiddleCenter, ClosingInk);
            for (int i = 0; i < 3; i++)
            {
                Rect card = TowerDefenseClosingCardBounds(i);
                card.y += Mathf.Sin(Time.unscaledTime * 3f + i * 1.3f) * 3f * TowerDefenseClosingScale;
                DrawTowerDefenseClosingCard(card, i == 0 ? -6f : i == 2 ? 6f : 0f, theme, 0, i, 1f);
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
                t >= .5f ? "¡SALIÓ " + StreetTowerDefenseTickets.FormatMultiplier(award.MultiplierNumerator).Replace('×', 'x') + "!" : "MULTIPLICÁ TUS TICKETS",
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
            DrawTowerDefenseClosingBalance(theme);
        }

        private void DrawTowerDefenseClosingBalance(ClubVisualTheme theme)
        {
            Rect chip = ClosingRect(48f, 992f, 444f, 56f);
            FillRect(chip, new Color(1f, .82f, .22f));
            FillRect(new Rect(chip.x + 3f, chip.y + 3f, chip.width - 6f, chip.height - 6f), new Color(.08f, .1f, .24f, .96f));
            long balance = game.TicketBalance;
            VictoryText(chip, "TENÉS " + balance + (balance == 1 ? " TICKET" : " TICKETS"), ClosingFont(28), ClosingCream,
                TextAnchor.MiddleCenter, ClosingInk);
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
