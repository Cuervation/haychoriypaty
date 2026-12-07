using UnityEngine;

namespace HayChoriYPaty
{
    /// <summary>
    /// Plan D (2026-12-06): one closing screen for every finished Tower Defense, won or not. It never says
    /// "perdiste": it counts the active play time into tickets, opens a sobre de figuritas whose multiplier was
    /// already drawn and credited when the result was saved, and offers the next step.
    /// </summary>
    public sealed partial class StreetView
    {
        private const int TowerDefenseClosingSkipAction = 7850;
        private const int TowerDefenseClosingSobreAction = 7851;
        private const int TowerDefenseClosingCardFirstAction = 7852;
        private const int TowerDefenseClosingPrimaryAction = 7855;
        private const int TowerDefenseClosingLevelsAction = 7856;
        private const int TowerDefenseClosingReplayAction = 7857;
        private const float TowerDefenseClosingIntroSeconds = .9f, TowerDefenseClosingCountSeconds = 2.4f;
        private const float TowerDefenseClosingRevealSeconds = .55f, TowerDefenseClosingSummaryDelay = 1.25f;
        private const int TowerDefenseClosingMaxTicketIcons = 9;

        private enum TowerDefenseClosingStage { Counting, Sobre, Cards, Reveal, Summary }

        private string towerDefenseClosingAttemptId;
        private float towerDefenseClosingStartedAt, towerDefenseClosingStageAt;
        private TowerDefenseClosingStage towerDefenseClosingStage;
        private int towerDefenseClosingPickedCard = -1;

        private static readonly Color ClosingNightTop = new Color(.13f, .20f, .37f);
        private static readonly Color ClosingNightBottom = new Color(.043f, .063f, .125f);
        private static readonly Color ClosingCeleste = new Color(.46f, .67f, .86f);
        private static readonly Color ClosingCelesteDeep = new Color(.24f, .44f, .66f);
        private static readonly Color ClosingGold = new Color(.95f, .76f, .31f);
        private static readonly Color ClosingCream = new Color(.96f, .945f, .92f);
        private static readonly Color ClosingInk = new Color(.035f, .06f, .14f);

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
                towerDefenseClosingStage = TowerDefenseClosingStage.Counting;
                towerDefenseClosingPickedCard = -1;
            }
            AdvanceTowerDefenseClosingStage(award);
            return true;
        }

        private void AdvanceTowerDefenseClosingStage(StreetTowerDefenseTicketAward award)
        {
            float now = Time.unscaledTime;
            if (towerDefenseClosingStage == TowerDefenseClosingStage.Counting &&
                now - towerDefenseClosingStartedAt >= TowerDefenseClosingIntroSeconds + TowerDefenseClosingCountSeconds + .35f)
                SetTowerDefenseClosingStage(award.BaseTickets > 0 ? TowerDefenseClosingStage.Sobre : TowerDefenseClosingStage.Summary);
            else if (towerDefenseClosingStage == TowerDefenseClosingStage.Reveal &&
                now - towerDefenseClosingStageAt >= TowerDefenseClosingSummaryDelay)
                SetTowerDefenseClosingStage(TowerDefenseClosingStage.Summary);
        }

        private void SetTowerDefenseClosingStage(TowerDefenseClosingStage stage)
        {
            towerDefenseClosingStage = stage;
            towerDefenseClosingStageAt = Time.unscaledTime;
        }

        /// <summary>Seconds of the count animation already shown, 0..1.</summary>
        private float TowerDefenseClosingCountProgress()
        {
            if (towerDefenseClosingStage != TowerDefenseClosingStage.Counting) return 1f;
            float t = (Time.unscaledTime - towerDefenseClosingStartedAt - TowerDefenseClosingIntroSeconds) / TowerDefenseClosingCountSeconds;
            t = Mathf.Clamp01(t);
            return 1f - (1f - t) * (1f - t) * (1f - t);
        }

        // ------------------------------------------------------------------ layout (uniform canvas units)
        private Rect TowerDefenseClosingSobreBounds() => new Rect(W * .5f - 100f, 300f, 200f, 260f);
        private Rect TowerDefenseClosingCardBounds(int index) => new Rect(42f + index * 160f, 352f, 136f, 188f);
        private Rect TowerDefenseClosingPrimaryBounds() => new Rect(44f, logicalCanvasHeight - 220f, W - 88f, 92f);
        private Rect TowerDefenseClosingLevelsBounds() => TowerDefenseClosingNextUnlocked()
            ? new Rect(W * .5f + 6f, logicalCanvasHeight - 116f, W * .5f - 50f, 74f)
            : new Rect(W * .5f - 150f, logicalCanvasHeight - 116f, 300f, 74f);
        private Rect TowerDefenseClosingReplayBounds() => new Rect(44f, logicalCanvasHeight - 116f, W * .5f - 50f, 74f);

        /// <summary>A finished Tower Defense (won or not) opens its campaign successor once the result is saved.</summary>
        private int TowerDefenseClosingNextLevel()
        {
            int next = game != null && game.Sim != null ? StreetSimulation.NextCampaignLevelId(game.Sim.LevelIndex) : -1;
            return next >= 0 && game.IsLevelUnlocked(next) ? next : -1;
        }
        private bool TowerDefenseClosingNextUnlocked() => TowerDefenseClosingNextLevel() >= 0;
        private Rect TowerDefenseClosingSkipBounds() => new Rect(W * .5f - 110f, logicalCanvasHeight - 112f, 220f, 70f);

        private int HitTowerDefenseClosingAction(Vector2 point)
        {
            if (!TryTowerDefenseClosingAward(out StreetTowerDefenseTicketAward award)) return 0;
            switch (towerDefenseClosingStage)
            {
                case TowerDefenseClosingStage.Counting:
                    return TowerDefenseClosingSkipBounds().Contains(point) ? TowerDefenseClosingSkipAction : 0;
                case TowerDefenseClosingStage.Sobre:
                    return TowerDefenseClosingSobreBounds().Contains(point) ? TowerDefenseClosingSobreAction : 0;
                case TowerDefenseClosingStage.Cards:
                    for (int i = 0; i < 3; i++)
                        if (TowerDefenseClosingCardBounds(i).Contains(point)) return TowerDefenseClosingCardFirstAction + i;
                    return 0;
                case TowerDefenseClosingStage.Summary:
                    if (TowerDefenseClosingPrimaryBounds().Contains(point)) return TowerDefenseClosingPrimaryAction;
                    if (TowerDefenseClosingNextUnlocked() && TowerDefenseClosingReplayBounds().Contains(point)) return TowerDefenseClosingReplayAction;
                    return TowerDefenseClosingLevelsBounds().Contains(point) ? TowerDefenseClosingLevelsAction : 0;
                default:
                    return 0;
            }
        }

        private bool HandleTowerDefenseClosingAction(int action)
        {
            if (action < TowerDefenseClosingSkipAction || action > TowerDefenseClosingReplayAction) return false;
            if (!TryTowerDefenseClosingAward(out StreetTowerDefenseTicketAward award)) return true;
            bool ok = true;
            if (action == TowerDefenseClosingSkipAction && towerDefenseClosingStage == TowerDefenseClosingStage.Counting)
                SetTowerDefenseClosingStage(award.BaseTickets > 0 ? TowerDefenseClosingStage.Sobre : TowerDefenseClosingStage.Summary);
            else if (action == TowerDefenseClosingSobreAction && towerDefenseClosingStage == TowerDefenseClosingStage.Sobre)
                SetTowerDefenseClosingStage(TowerDefenseClosingStage.Cards);
            else if (action >= TowerDefenseClosingCardFirstAction && action < TowerDefenseClosingCardFirstAction + 3 &&
                     towerDefenseClosingStage == TowerDefenseClosingStage.Cards)
            {
                // The multiplier was drawn and credited with the result; the card only reveals it.
                towerDefenseClosingPickedCard = action - TowerDefenseClosingCardFirstAction;
                SetTowerDefenseClosingStage(TowerDefenseClosingStage.Reveal);
            }
            else if (action == TowerDefenseClosingPrimaryAction && towerDefenseClosingStage == TowerDefenseClosingStage.Summary)
                ok = TowerDefenseClosingContinue();
            else if (action == TowerDefenseClosingReplayAction && towerDefenseClosingStage == TowerDefenseClosingStage.Summary)
                ok = TowerDefenseClosingEnter(game.Sim.LevelIndex);
            else if (action == TowerDefenseClosingLevelsAction && towerDefenseClosingStage == TowerDefenseClosingStage.Summary)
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
            DrawIntroScreen(Texture2D.whiteTexture, ClosingNightBottom, ScaleMode.StretchToFill);
            float previousVertical = layoutVerticalScale;
            Color previousColor = GUI.color;
            Matrix4x4 previousMatrix = GUI.matrix;
            try
            {
                layoutVerticalScale = 1f;
                float h = logicalCanvasHeight;
                for (int band = 0; band < 24; band++)
                    FillRect(new Rect(0f, h * band / 24f, W, h / 24f + 1f),
                        Color.Lerp(ClosingNightTop, ClosingNightBottom, Mathf.SmoothStep(0f, 1f, band / 23f)));
                if (award.Won) DrawTowerDefenseClosingPapelitos(h);

                float intro = Mathf.Clamp01((Time.unscaledTime - towerDefenseClosingStartedAt) / .55f);
                DrawTowerDefenseClosingHeader(award, intro);
                switch (towerDefenseClosingStage)
                {
                    case TowerDefenseClosingStage.Counting: DrawTowerDefenseClosingClock(award); break;
                    case TowerDefenseClosingStage.Sobre: DrawTowerDefenseClosingSobre(); break;
                    case TowerDefenseClosingStage.Cards:
                    case TowerDefenseClosingStage.Reveal: DrawTowerDefenseClosingCards(award); break;
                    case TowerDefenseClosingStage.Summary: DrawTowerDefenseClosingSummary(award); break;
                }
                DrawTowerDefenseClosingTickets(award);

                if (towerDefenseClosingStage == TowerDefenseClosingStage.Counting)
                    DrawStandardButton(TowerDefenseClosingSkipBounds(), TowerDefenseClosingSkipAction, "SALTAR", true, null, null, null, null, null, .8f);
                else if (towerDefenseClosingStage == TowerDefenseClosingStage.Summary)
                {
                    bool next = TowerDefenseClosingNextUnlocked();
                    DrawStandardButton(TowerDefenseClosingPrimaryBounds(), TowerDefenseClosingPrimaryAction,
                        next ? "SIGUIENTE PARTIDO" : "JUGAR DE NUEVO");
                    if (next)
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

        private void DrawTowerDefenseClosingHeader(StreetTowerDefenseTicketAward award, float intro)
        {
            Color previous = GUI.color;
            GUI.color = new Color(1f, 1f, 1f, intro);
            float rise = (1f - intro) * 18f;
            int level = award.Level;
            int total = TowerDefenseLevelConfig.TotalFanCountForCampaignLevel(level);
            string club = level >= 0 && level < StreetSimulation.LevelDisplayNames.Length ? StreetSimulation.LevelDisplayNames[level] : string.Empty;
            VictoryText(new Rect(30f, 66f + rise, W - 60f, 30f), club.ToUpperInvariant(), 20, ClosingCeleste, TextAnchor.MiddleCenter, ClosingInk);
            VictoryText(new Rect(20f, 98f + rise, W - 40f, 70f), "FIN DE LA JORNADA", 50, ClosingCream, TextAnchor.MiddleCenter, ClosingInk);
            string served = award.Won ? "¡Atendiste a los " + total + " hinchas!"
                : "Atendiste a " + Mathf.Clamp(game.Sim.OrdersCompleted, 0, total) + " de " + total + " hinchas";
            VictoryText(new Rect(30f, 170f + rise, W - 60f, 34f), served, 23, ClosingCream, TextAnchor.MiddleCenter, ClosingInk);

            // A finished Defense opens its successor whether every fan was served or not: no defeat wording.
            int next = TowerDefenseClosingNextLevel();
            if (next >= 0 && next < StreetSimulation.LevelDisplayNames.Length)
            {
                string chip = "SIGUIENTE: " + StreetSimulation.LevelDisplayNames[next].ToUpperInvariant();
                Rect chipBounds = new Rect(56f, 214f + rise, W - 112f, 44f);
                FillRect(chipBounds, ClosingGold);
                VictoryText(new Rect(chipBounds.x + 10f, chipBounds.y + 4f, chipBounds.width - 20f, chipBounds.height - 8f), chip, 19,
                    ClosingInk, TextAnchor.MiddleCenter, ClosingGold);
            }
            GUI.color = previous;
        }

        private void DrawTowerDefenseClosingClock(StreetTowerDefenseTicketAward award)
        {
            float progress = TowerDefenseClosingCountProgress();
            long shown = (long)(award.ActiveMilliseconds * (double)progress);
            long cycle = (award.CarryBeforeMilliseconds + shown) % StreetTowerDefenseTickets.MillisecondsPerTicket;
            float fraction = cycle / (float)StreetTowerDefenseTickets.MillisecondsPerTicket;
            Vector2 center = new Vector2(W * .5f, 430f);
            const int dots = 44;
            int lit = Mathf.FloorToInt(fraction * dots);
            for (int i = 0; i < dots; i++)
            {
                float angle = (i / (float)dots) * Mathf.PI * 2f - Mathf.PI * .5f;
                Vector2 p = center + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * 118f;
                float size = i < lit ? 11f : 8f;
                FillRect(new Rect(p.x - size * .5f, p.y - size * .5f, size, size),
                    i < lit ? ClosingGold : new Color(1f, 1f, 1f, .14f));
            }
            VictoryText(new Rect(center.x - 100f, center.y - 44f, 200f, 64f), StreetTowerDefenseTickets.FormatClock(shown), 54,
                ClosingCream, TextAnchor.MiddleCenter, ClosingInk);
            VictoryText(new Rect(center.x - 100f, center.y + 18f, 200f, 26f), "JUGADOS", 17, ClosingCeleste, TextAnchor.MiddleCenter, ClosingInk);
            VictoryText(new Rect(30f, 572f, W - 60f, 28f), "Cada 2:30 de juego = 1 ticket", 19, ClosingCream, TextAnchor.MiddleCenter, ClosingInk);
        }

        private void DrawTowerDefenseClosingSobre()
        {
            Rect sobre = TowerDefenseClosingSobreBounds();
            float t = Time.unscaledTime - towerDefenseClosingStageAt;
            float wobble = Mathf.Sin(t * 3.6f) * 3f;
            float pulse = .5f + .5f * Mathf.Sin(t * 3.9f);
            Matrix4x4 previous = GUI.matrix;
            try
            {
                Vector2 pivot = LayoutRect(sobre).center;
                GUI.matrix = previous * Matrix4x4.Translate(new Vector3(pivot.x, pivot.y, 0f)) *
                    Matrix4x4.Rotate(Quaternion.Euler(0f, 0f, wobble)) * Matrix4x4.Translate(new Vector3(-pivot.x, -pivot.y, 0f));
                FillRect(new Rect(sobre.x - 10f, sobre.y - 10f, sobre.width + 20f, sobre.height + 20f),
                    new Color(ClosingGold.r, ClosingGold.g, ClosingGold.b, .12f + .22f * pulse));
                FillRect(sobre, ClosingCelesteDeep);
                FillRect(new Rect(sobre.x, sobre.y, sobre.width, sobre.height * .55f), ClosingCeleste);
                FillRect(new Rect(sobre.x, sobre.y + 18f, sobre.width, 6f), ClosingCream);
                VictoryText(new Rect(sobre.x + 8f, sobre.y + 62f, sobre.width - 16f, 26f), "SOBRE DE", 18, ClosingCream, TextAnchor.MiddleCenter, ClosingInk);
                VictoryText(new Rect(sobre.x + 8f, sobre.y + 88f, sobre.width - 16f, 44f), "FIGURITAS", 32, ClosingCream, TextAnchor.MiddleCenter, ClosingInk);
                VictoryText(new Rect(sobre.x + 8f, sobre.y + sobre.height - 64f, sobre.width - 16f, 28f), "TOCÁ PARA ABRIR", 17, ClosingGold, TextAnchor.MiddleCenter, ClosingInk);
            }
            finally { GUI.matrix = previous; }
            TowerDefenseClosingTapTarget(sobre, TowerDefenseClosingSobreAction);
            VictoryText(new Rect(30f, 574f, W - 60f, 28f), "Una figurita multiplica los tickets de hoy", 19, ClosingCream, TextAnchor.MiddleCenter, ClosingInk);
        }

        /// <summary>Same native tap route as DrawStandardButton for the custom-drawn sobre and figuritas.</summary>
        private void TowerDefenseClosingTapTarget(Rect bounds, int action)
        {
            if (GUI.Button(LayoutRect(bounds), GUIContent.none, invisible)) NativeAction(action);
        }

        private void DrawTowerDefenseClosingCards(StreetTowerDefenseTicketAward award)
        {
            bool reveal = towerDefenseClosingStage == TowerDefenseClosingStage.Reveal;
            float t = reveal ? Mathf.Clamp01((Time.unscaledTime - towerDefenseClosingStageAt) / TowerDefenseClosingRevealSeconds) : 0f;
            string title = reveal && t >= .5f
                ? "¡FIGURITA " + StreetTowerDefenseTickets.FiguritaName(award.MultiplierNumerator) + "!"
                : "ELEGÍ UNA FIGURITA";
            VictoryText(new Rect(30f, 296f, W - 60f, 40f), title, 28, ClosingCream, TextAnchor.MiddleCenter, ClosingInk);
            Color previous = GUI.color;
            for (int i = 0; i < 3; i++)
            {
                Rect card = TowerDefenseClosingCardBounds(i);
                bool picked = towerDefenseClosingPickedCard == i;
                if (!reveal)
                {
                    float hover = Mathf.Sin(Time.unscaledTime * 3f + i * 1.3f) * 4f;
                    card.y += hover;
                }
                else if (!picked) GUI.color = new Color(1f, 1f, 1f, Mathf.Lerp(1f, .25f, t));
                bool faceUp = picked && t >= .5f;
                float widthScale = picked ? Mathf.Abs(Mathf.Cos(t * Mathf.PI)) : 1f;
                Rect drawn = new Rect(card.center.x - card.width * widthScale * .5f, card.y, card.width * widthScale, card.height);
                if (picked && t >= 1f) drawn = new Rect(card.x - 8f, card.y - 10f, card.width + 16f, card.height + 20f);
                if (faceUp)
                {
                    bool gold = award.MultiplierNumerator == 4;
                    FillRect(drawn, gold ? ClosingGold : ClosingCream);
                    if (drawn.width > 40f)
                    {
                        VictoryText(new Rect(drawn.x, drawn.y + drawn.height * .26f, drawn.width, 60f),
                            StreetTowerDefenseTickets.FormatMultiplier(award.MultiplierNumerator), 46, ClosingInk, TextAnchor.MiddleCenter, gold ? ClosingCream : ClosingGold);
                        VictoryText(new Rect(drawn.x, drawn.y + drawn.height * .66f, drawn.width, 28f),
                            StreetTowerDefenseTickets.FiguritaName(award.MultiplierNumerator), 17, ClosingInk, TextAnchor.MiddleCenter, gold ? ClosingCream : ClosingGold);
                    }
                }
                else
                {
                    FillRect(drawn, ClosingCelesteDeep);
                    FillRect(new Rect(drawn.x + 8f, drawn.y + 8f, Mathf.Max(0f, drawn.width - 16f), drawn.height - 16f), ClosingCeleste);
                    if (drawn.width > 40f)
                        VictoryText(new Rect(drawn.x, drawn.y + drawn.height * .3f, drawn.width, 64f), "?", 56, ClosingCream, TextAnchor.MiddleCenter, ClosingInk);
                }
                GUI.color = previous;
                if (!reveal) TowerDefenseClosingTapTarget(TowerDefenseClosingCardBounds(i), TowerDefenseClosingCardFirstAction + i);
            }
        }

        private void DrawTowerDefenseClosingSummary(StreetTowerDefenseTicketAward award)
        {
            float t = Mathf.Clamp01((Time.unscaledTime - towerDefenseClosingStageAt) / .45f);
            float pop = 1f + .18f * Mathf.Sin(t * Mathf.PI);
            Rect big = new Rect(20f, 300f, W - 40f, 84f);
            Matrix4x4 previous = GUI.matrix;
            try
            {
                Vector2 pivot = LayoutRect(big).center;
                GUI.matrix = previous * Matrix4x4.Translate(new Vector3(pivot.x, pivot.y, 0f)) *
                    Matrix4x4.Scale(new Vector3(pop, pop, 1f)) * Matrix4x4.Translate(new Vector3(-pivot.x, -pivot.y, 0f));
                string headline = award.AwardedTickets == 1 ? "+1 TICKET" : "+" + award.AwardedTickets + " TICKETS";
                VictoryText(big, headline, 66, ClosingGold, TextAnchor.MiddleCenter, ClosingInk);
            }
            finally { GUI.matrix = previous; }

            string math = award.BaseTickets > 0
                ? award.BaseTickets + (award.BaseTickets == 1 ? " ticket " : " tickets ") +
                  StreetTowerDefenseTickets.FormatMultiplier(award.MultiplierNumerator) + " de la figurita"
                : "Todavía no llegaste a 2:30 de juego";
            VictoryText(new Rect(30f, 390f, W - 60f, 30f), math, 21, ClosingCream, TextAnchor.MiddleCenter, ClosingInk);

            Rect bar = new Rect(70f, 440f, W - 140f, 12f);
            FillRect(bar, new Color(1f, 1f, 1f, .14f));
            float carry = award.CarryAfterMilliseconds / (float)StreetTowerDefenseTickets.MillisecondsPerTicket;
            FillRect(new Rect(bar.x, bar.y, bar.width * Mathf.Clamp01(carry), bar.height), ClosingCeleste);
            VictoryText(new Rect(30f, 458f, W - 60f, 26f),
                "Te quedan " + StreetTowerDefenseTickets.FormatClock(award.CarryAfterMilliseconds) + " guardados para el próximo ticket",
                17, ClosingCeleste, TextAnchor.MiddleCenter, ClosingInk);
            long balance = game.TicketBalance;
            VictoryText(new Rect(30f, 500f, W - 60f, 30f),
                "TENÉS " + balance + (balance == 1 ? " TICKET" : " TICKETS") + "  ·  3 = 1 TRABAJADOR EXTRA",
                19, ClosingCream, TextAnchor.MiddleCenter, ClosingInk);
        }

        private void DrawTowerDefenseClosingTickets(StreetTowerDefenseTicketAward award)
        {
            long count;
            bool multiplied = towerDefenseClosingStage == TowerDefenseClosingStage.Summary;
            if (towerDefenseClosingStage == TowerDefenseClosingStage.Counting)
            {
                long shown = (long)(award.ActiveMilliseconds * (double)TowerDefenseClosingCountProgress());
                count = (award.CarryBeforeMilliseconds + shown) / StreetTowerDefenseTickets.MillisecondsPerTicket;
            }
            else count = multiplied ? award.AwardedTickets : award.BaseTickets;
            if (count <= 0) return;
            int icons = (int)Mathf.Min(count, TowerDefenseClosingMaxTicketIcons);
            const float iconW = 50f, iconH = 38f, gap = 8f;
            float rowWidth = icons * iconW + (icons - 1) * gap;
            float x0 = W * .5f - rowWidth * .5f, y = 628f;
            float since = Time.unscaledTime - towerDefenseClosingStageAt;
            Color previous = GUI.color;
            for (int i = 0; i < icons; i++)
            {
                bool fresh = multiplied && i >= award.BaseTickets;
                float grow = fresh ? Mathf.Clamp01((since - (i - award.BaseTickets) * .12f) / .3f) : 1f;
                float scale = grow <= 0f ? 0f : 1f + .25f * Mathf.Sin(grow * Mathf.PI);
                if (scale <= 0f) continue;
                Rect icon = new Rect(x0 + i * (iconW + gap) + iconW * (1f - scale) * .5f, y + iconH * (1f - scale) * .5f, iconW * scale, iconH * scale);
                if (chulengoTicketTexture != null)
                {
                    GUI.color = fresh ? new Color(1f, .97f, .78f) : Color.white;
                    GUI.DrawTexture(LayoutRect(icon), chulengoTicketTexture, ScaleMode.ScaleToFit, true);
                }
                else FillRect(icon, ClosingGold);
            }
            GUI.color = previous;
            if (count > icons)
                VictoryText(new Rect(x0 + rowWidth + 6f, y, 70f, iconH), "+" + (count - icons), 20, ClosingGold, TextAnchor.MiddleLeft, ClosingInk);
        }

        private void DrawTowerDefenseClosingPapelitos(float height)
        {
            float time = Time.unscaledTime - towerDefenseClosingStartedAt;
            Color[] colors = { ClosingCeleste, ClosingCream, ClosingGold };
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
