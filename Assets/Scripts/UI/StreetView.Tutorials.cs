using System;
using UnityEngine;

namespace HayChoriYPaty
{
    // Guía del barrio (2026-12-10, a pedido): en la primera partida de cada nivel que trae algo nuevo, el Parrillero lo cuenta
    // desde un globo de historieta. El resto de la pantalla se oscurece, el elemento nuevo queda iluminado con un aro amarillo
    // y una flecha amarilla sale del globo hasta él. Contrato: specs/features/tutoriales-barrio.md.
    public sealed partial class StreetView
    {
        private enum GuideTargetKind { HudQuota, HudCoins, UpgradeCard, PilgrimRole }

        private readonly struct GuideStep
        {
            public readonly string Title, Body;
            public readonly int Icon;
            public readonly GuideTargetKind Target;
            public readonly int Argument;
            public GuideStep(string title, string body, int icon, GuideTargetKind target, int argument)
            {
                Title = title; Body = body; Icon = icon; Target = target; Argument = argument;
            }
        }

        // Geometry of one guide step in the rendered canvas (540 wide, logicalCanvasHeight high).
        internal struct GuideLayout
        {
            public bool Valid, HasTarget;
            public float Unit;
            public Rect Target, Hole, Bubble, Parrillero, Title, Body, Icon, Primary, Skip;
            public Vector2 TailTip;
            public float TailBaseX, TailHalfWidth;
            public Vector2 ArrowStart, ArrowControlA, ArrowControlB, ArrowEnd;
            public bool ParrilleroOnLeft, ArrowUp;
        }

        // Product ids: 0 Chori, 1 Paty, 2 Bondiola, 3 Vacío, 4 Coca, 5 Fernet, 6 cerveza; 10 is the coin. {meta} is the level's goal
        // for the step's product and {tope} the Premium cap; neither text tells what an item pays (2026-12-10, a pedido).
        private static readonly GuideStep[] AllBoysGuide =
        {
            new GuideStep("¡ARRANCAMOS!", "Tu objetivo: entregar {meta} choris. Acá ves cuánto llevás.", 0, GuideTargetKind.HudQuota, 0),
            new GuideStep("¡LAS MONEDAS!", "Acá juntás las monedas para contratar y mejorar.", 10, GuideTargetKind.HudCoins, 0),
            new GuideStep("¡SUMÁ PARRILLEROS!", "Más Parrilleros cocinan más choris. Contratalos en esta tarjeta.", -1, GuideTargetKind.UpgradeCard, 2),
            new GuideStep("¡MÁS RÁPIDO!", "En esta tarjeta mejorás la velocidad de los trabajadores.", -1, GuideTargetKind.UpgradeCard, 3),
        };
        private static readonly GuideStep[] NuevaChicagoGuide =
        {
            new GuideStep("¡LLEGÓ LA COCA!", "En Nueva Chicago la Coca tiene su propia meta: {meta}.", 4, GuideTargetKind.HudQuota, 4),
            new GuideStep("¡EL COCACOLERO!", "Él entrega la Coca. Contratalo en esta tarjeta apenas empieces.", -1, GuideTargetKind.UpgradeCard, HireCocacoleroAction),
        };
        private static readonly GuideStep[] VelezGuide =
        {
            new GuideStep("¡CHE, LLEGÓ EL PATY!", "En Vélez también vendés Patys. Meta: {meta}.", 1, GuideTargetKind.HudQuota, 1),
        };
        private static readonly GuideStep[] ArgentinosGuide =
        {
            new GuideStep("¡LLEGÓ LA CERVEZA!", "La cerveza la entrega el Cocacolero. Meta: {meta}.", 6, GuideTargetKind.HudQuota, 6),
        };
        private static readonly GuideStep[] FerroGuide =
        {
            new GuideStep("¡LLEGÓ LA BONDIOLA!", "La entrega el Parrillero Premium. Contratalo en esta tarjeta. Meta: {meta}.", 2, GuideTargetKind.UpgradeCard, HirePremiumAction),
        };
        private static readonly GuideStep[] HuracanGuide =
        {
            new GuideStep("¡LLEGÓ EL VACÍO!", "También lo entrega el Parrillero Premium. Meta: {meta}.", 3, GuideTargetKind.UpgradeCard, HirePremiumAction),
        };
        private static readonly GuideStep[] IndependienteGuide =
        {
            new GuideStep("¡LLEGÓ EL FERNET!", "Lo entrega el Fernetero. Contratalo en esta tarjeta. Meta: {meta}.", 5, GuideTargetKind.UpgradeCard, HireFerneteroAction),
        };
        private static readonly GuideStep[] RacingGuide =
        {
            new GuideStep("¡COCINA ACTIVA!", "En Racing los Parrilleros cocinan cada sándwich y lo dejan en la mesa.", -1, GuideTargetKind.UpgradeCard, 2),
            new GuideStep("¡LLEGA EL MOZO!", "Lleva cada sándwich al hincha. Si el pedido tarda, se enoja; cuando lo recibe, se calma.", -1, GuideTargetKind.UpgradeCard, HireMozoAction),
        };
        private static readonly GuideStep[] BocaGuide =
        {
            new GuideStep("¡OJO, EN BOCA!", "Acá podés tener hasta {tope} Parrilleros Premium.", -1, GuideTargetKind.UpgradeCard, HirePremiumAction),
        };
        private static readonly GuideStep[] CamionerosGuide =
        {
            new GuideStep("¡A DEFENDER EL PUESTO!", "Los hinchas avanzan por la valla: atendelos antes de que lleguen a la salida. Sumá Parrilleros en esta tarjeta.", -1,
                GuideTargetKind.PilgrimRole, (int)StreetWorkerRole.Parrillero),
            new GuideStep("¡QUE NO FALTE LA COCA!", "El Cocacolero entrega la Coca. Sumalo en esta tarjeta.", 4,
                GuideTargetKind.PilgrimRole, (int)StreetWorkerRole.Cocacolero),
        };
        private static readonly GuideStep[] LaRengaGuide =
        {
            new GuideStep("¡LA RENGA PIDE MÁS!", "Acá los hinchas piden cinco productos. La Bondiola la entrega el Parrillero Premium.", 2,
                GuideTargetKind.PilgrimRole, (int)StreetWorkerRole.ParrilleroPremium),
        };
        private static readonly GuideStep[] LosRedondosGuide =
        {
            new GuideStep("¡COCINA ACTIVA!", "Los Parrilleros cocinan y los Mozos llevan cada pedido. Sumá Mozos en esta tarjeta.", -1,
                GuideTargetKind.PilgrimRole, (int)StreetWorkerRole.Mozo),
        };
        private static readonly GuideStep[] LujanGuide =
        {
            new GuideStep("¡LLEGAN LOS PEREGRINOS!", "Los puestos ya están armados. Sumá gente en estas tarjetas y atendé a todos los peregrinos.", -1,
                GuideTargetKind.PilgrimRole, (int)StreetWorkerRole.Parrillero),
        };

        // Stable campaign level id → guide. Levels without anything new (San Lorenzo, River) have none.
        private static GuideStep[] GuideStepsForLevel(int levelId)
        {
            switch (levelId)
            {
                case 0: return AllBoysGuide;
                case 1: return NuevaChicagoGuide;
                case 2: return VelezGuide;
                case 3: return FerroGuide;
                case 4: return IndependienteGuide;
                case 5: return RacingGuide;
                case 8: return BocaGuide;
                case 11: return HuracanGuide;
                case 12: return ArgentinosGuide;
                case TowerDefenseLevelConfig.CamionerosCampaignLevelId: return CamionerosGuide;
                case TowerDefenseLevelConfig.LaRengaCampaignLevelId: return LaRengaGuide;
                case TowerDefenseLevelConfig.LosRedondosCampaignLevelId: return LosRedondosGuide;
                case TowerDefenseLevelConfig.PeregrinacionLujanCampaignLevelId: return LujanGuide;
                default: return Array.Empty<GuideStep>();
            }
        }

        // Temporary manual QA switch (Editor and player). Set false to restore once-only guides.
        // Repeating must not write or erase any existing completion markers.
        private static bool RepeatTutorialsForTesting = true;

        private static bool ShouldShowTutorial(string completionKey) =>
            completionKey != null && (RepeatTutorialsForTesting || PlayerPrefs.GetInt(completionKey, 0) == 0);

        private static void MarkTutorialCompleted(string completionKey)
        {
            if (completionKey == null || RepeatTutorialsForTesting) return;
            PlayerPrefs.SetInt(completionKey, 1);
            PlayerPrefs.Save();
        }

        // Guides added on 2026-12-10 for the normal levels that had none (Argentinos, Huracán, Boca) share one state machine.
        private const string ArgentinosGuideCompletedKey = "HayChoriYPaty.ArgentinosGuide.Completed.v1";
        private const string HuracanGuideCompletedKey = "HayChoriYPaty.HuracanGuide.Completed.v1";
        private const string BocaGuideCompletedKey = "HayChoriYPaty.BocaGuide.Completed.v1";
        private const string LaRengaGuideCompletedKey = "HayChoriYPaty.TowerDefense.LaRenga.Guide.Completed.v1";
        private const string LosRedondosGuideCompletedKey = "HayChoriYPaty.TowerDefense.LosRedondos.Guide.Completed.v1";
        private const string LujanGuideCompletedKey = "HayChoriYPaty.TowerDefense.Lujan.Guide.Completed.v1";
        private bool levelGuideActive;
        private int levelGuideStep;
        private int levelGuideLevelId = -1;

        private static string NewLevelGuideCompletedKey(int levelId) =>
            levelId == 12 ? ArgentinosGuideCompletedKey : levelId == 11 ? HuracanGuideCompletedKey : levelId == 8 ? BocaGuideCompletedKey : null;

        private static string TowerDefenseGuideCompletedKey(int levelId) =>
            levelId == TowerDefenseLevelConfig.CamionerosCampaignLevelId ? CamionerosTutorialCompletedKey
            : levelId == TowerDefenseLevelConfig.LaRengaCampaignLevelId ? LaRengaGuideCompletedKey
            : levelId == TowerDefenseLevelConfig.LosRedondosCampaignLevelId ? LosRedondosGuideCompletedKey
            : levelId == TowerDefenseLevelConfig.PeregrinacionLujanCampaignLevelId ? LujanGuideCompletedKey : null;

        private bool TryShowLevelGuide()
        {
            if (game == null || game.Sim == null || !game.CanStartRound) return false;
            int level = game.Sim.LevelIndex;
            string key = NewLevelGuideCompletedKey(level);
            if (!ShouldShowTutorial(key) || GuideStepsForLevel(level).Length == 0) return false;
            marketMessage = "";
            marketActive = false;
            hubActive = false;
            levelSelectActive = false;
            levelGuideActive = true;
            levelGuideStep = 0;
            levelGuideLevelId = level;
            return true;
        }

        private bool HandleLevelGuideAction(int action)
        {
            if (!levelGuideActive) return false;
            int last = GuideStepsForLevel(levelGuideLevelId).Length - 1;
            if (action == LevelOneTutorialSkipAction || (action == LevelOneTutorialPrimaryAction && levelGuideStep >= last))
            {
                string key = NewLevelGuideCompletedKey(levelGuideLevelId);
                StartTraditionalWithPriceBoard(() =>
                {
                    levelGuideActive = false;
                    levelGuideStep = 0;
                    MarkTutorialCompleted(key);
                    marketActive = false;
                    hubActive = false;
                    levelSelectActive = false;
                });
            }
            else if (action == LevelOneTutorialPrimaryAction && levelGuideStep < last)
                levelGuideStep++;
            return true;
        }

        private bool TraditionalGuideActive =>
            levelOneTutorialActive || levelTwoCocacoleroTutorialActive || levelThreePatyTutorialActive ||
            levelFourSpecialistsTutorialActive || levelFiveSpecialistsTutorialActive || levelSixRacingTutorialActive || levelGuideActive;

        private bool ActiveTraditionalGuide(out int levelId, out int step)
        {
            levelId = -1; step = 0;
            if (levelOneTutorialActive) { levelId = 0; step = levelOneTutorialStep; }
            else if (levelTwoCocacoleroTutorialActive) { levelId = 1; step = levelTwoCocacoleroTutorialStep; }
            else if (levelThreePatyTutorialActive) { levelId = 2; step = 0; }
            else if (levelFourSpecialistsTutorialActive) { levelId = 3; step = levelFourSpecialistsTutorialStep; }
            else if (levelFiveSpecialistsTutorialActive) { levelId = 4; step = levelFiveSpecialistsTutorialStep; }
            else if (levelSixRacingTutorialActive) { levelId = 5; step = levelSixRacingTutorialStep; }
            else if (levelGuideActive) { levelId = levelGuideLevelId; step = levelGuideStep; }
            else return false;
            GuideStep[] steps = GuideStepsForLevel(levelId);
            if (steps.Length == 0) return false;
            step = Mathf.Clamp(step, 0, steps.Length - 1);
            return true;
        }

        private bool ActiveTowerDefenseGuide(out int levelId, out int step)
        {
            levelId = towerDefenseGuideLevelId; step = towerDefenseTutorialStep;
            if (!towerDefenseTutorialActive || towerDefenseMode == null) return false;
            GuideStep[] steps = GuideStepsForLevel(levelId);
            if (steps.Length == 0) return false;
            step = Mathf.Clamp(step, 0, steps.Length - 1);
            return true;
        }

        private static int LastLevelGuideStep(int levelId) => Mathf.Max(0, GuideStepsForLevel(levelId).Length - 1);

        // ---- Targets ---------------------------------------------------------------------------------------------------------

        // Target in the input/layout space used by the hit-tests of the traditional view (y divided by layoutVerticalScale).
        private Rect GuideTargetLayout(GuideStep step)
        {
            if (game == null || game.Sim == null) return Rect.zero;
            switch (step.Target)
            {
                case GuideTargetKind.HudQuota: return HudQuotaTargetLayout(step.Argument);
                case GuideTargetKind.HudCoins:
                    return HudScreenRectToSafeCanvas(HudDisplayedCoinBounds(TopHudCutoutBounds(new Vector2(Screen.width, Screen.height), Screen.cutouts)));
                case GuideTargetKind.UpgradeCard: return ResponsiveUpgradeCardBounds(game.Sim, step.Argument);
                default: return Rect.zero;
            }
        }

        // Target in the rendered canvas: what the player sees, 540 × logicalCanvasHeight.
        private Rect GuideTargetRendered(GuideStep step)
        {
            if (step.Target == GuideTargetKind.PilgrimRole)
            {
                if (towerDefenseMode == null) return Rect.zero;
                StreetWorkerRole[] roles = PilgrimWorkerCardRoles;
                int index = Array.IndexOf(roles, (StreetWorkerRole)step.Argument);
                return index < 0 ? Rect.zero : PilgrimCardBounds(index + 1);
            }
            Rect layout = GuideTargetLayout(step);
            if (layout.width <= 0f || layout.height <= 0f) return Rect.zero;
            float v = Mathf.Max(.01f, layoutVerticalScale);
            // HUD rects come back with both edges divided by the vertical scale; footer cards keep their drawn size.
            return step.Target == GuideTargetKind.UpgradeCard
                ? new Rect(layout.x, layout.y * v, layout.width, layout.height)
                : Rect.MinMaxRect(layout.xMin, layout.yMin * v, layout.xMax, layout.yMax * v);
        }

        private Rect HudQuotaTargetLayout(int productId)
        {
            if (game == null || game.Sim == null) return Rect.zero;
            Rect gap = TopHudCutoutBounds(new Vector2(Screen.width, Screen.height), Screen.cutouts);
            int count = Mathf.Min(game.Sim.ProductCount, hudQuotaProductIds.Length);
            for (int slot = 0; slot < count; slot++)
                hudQuotaProductIds[slot] = game.Sim.GetAvailableProduct(slot);
            hudQuotaProductCount = count;
            for (int slot = 0; slot < count; slot++)
                if (hudQuotaProductIds[slot] == productId)
                    return HudScreenRectToSafeCanvas(HudQuotaDisplayBounds(slot, hudQuotaProductIds, count, gap));
            return Rect.zero;
        }

        private Rect HudScreenRectToSafeCanvas(Rect screenLogicalBounds)
        {
            Vector2 screen = new Vector2(Screen.width, Screen.height);
            Rect viewport = CanvasViewport(screen, Screen.safeArea);
            if (viewport.width <= 0f || screenLogicalBounds.width <= 0f || screenLogicalBounds.height <= 0f) return Rect.zero;
            float screenScale = Screen.width / W;
            Vector2 topLeft = ScreenToLayoutPoint(
                new Vector2(screenLogicalBounds.x * screenScale, Screen.height - screenLogicalBounds.y * screenScale), screen, viewport);
            Vector2 bottomRight = ScreenToLayoutPoint(
                new Vector2(screenLogicalBounds.xMax * screenScale, Screen.height - screenLogicalBounds.yMax * screenScale), screen, viewport);
            return Rect.MinMaxRect(topLeft.x, topLeft.y, bottomRight.x, bottomRight.y);
        }

        private string GuideBody(GuideStep step, StreetSimulation sim)
        {
            string body = step.Body;
            if (body.IndexOf("{meta}", StringComparison.Ordinal) >= 0)
                body = body.Replace("{meta}", sim != null && step.Icon >= 0 && step.Icon <= 6 ? sim.GetProductGoal(step.Icon).ToString() : "");
            if (body.IndexOf("{tope}", StringComparison.Ordinal) >= 0)
                body = body.Replace("{tope}", sim != null ? sim.HireCapForRole(StreetWorkerRole.ParrilleroPremium).ToString() : "3");
            return body;
        }

        // ---- Layout ----------------------------------------------------------------------------------------------------------

        private const float GuideParrilleroAspect = 1196f / 1315f;
        // street-parrillero-icon.png: the hair's top is at 1 % of the height, the head's centre at 48.5 % of the width.
        private const float GuideHeadTopFraction = .012f, GuideHeadCenterFraction = .485f;
        private const float GuideRingWidth = 4f;

        private static float GuideUnit(float canvasHeight) => Mathf.Clamp(canvasHeight / H, .78f, 1f);

        // Pure geometry: bubble above the Parrillero (whose head receives the tail), the arrow from the bubble to the target and
        // the spotlight around it. measureBody returns the body text height for a given width.
        internal static GuideLayout ComputeGuideLayout(Rect target, float canvasHeight, bool hasIcon, Func<float, float> measureBody)
        {
            var layout = new GuideLayout();
            if (canvasHeight <= 0f) return layout;
            // No visible target (should not happen): the Parrillero still speaks from above the footer, without arrow or spotlight,
            // so the buttons are always there and the player is never stuck.
            bool hasTarget = target.width > 0f && target.height > 0f;
            if (!hasTarget) target = new Rect(W * .5f - 40f, canvasHeight - 24f, 80f, 12f);
            layout.HasTarget = hasTarget;
            float u = GuideUnit(canvasHeight);
            layout.Unit = u;
            layout.Target = target;
            float pad = 6f * u;
            Rect hole = new Rect(target.x - pad, target.y - pad, target.width + pad * 2f, target.height + pad * 2f);
            layout.Hole = hole;
            float ring = GuideRingWidth * u;

            const float margin = 18f;
            float bubbleWidth = W - margin * 2f;
            float padX = 24f * u, padTop = 16f * u, padBottom = 16f * u;
            float titleHeight = 38f * u, gapTitle = 6f * u, gapButtons = 12f * u, buttonHeight = 54f * u;
            float iconSize = hasIcon ? 62f * u : 0f;
            float bodyOffset = hasIcon ? iconSize + 14f * u : 0f;
            float bodyWidth = bubbleWidth - padX * 2f - bodyOffset;
            float bodyHeight = Mathf.Max(28f * u, iconSize, measureBody != null ? measureBody(bodyWidth) : 0f);
            float bubbleHeight = padTop + titleHeight + gapTitle + bodyHeight + gapButtons + buttonHeight + padBottom;

            float parrilleroWidth = 236f * u;
            float tailLength = 44f * u;
            float minimumParrilleroWidth = 150f * u;
            bool arrowUp = target.center.y < canvasHeight * .5f;
            layout.ArrowUp = arrowUp;
            bool left;
            float bubbleY;
            if (arrowUp)
            {
                // Target in the HUD: the bubble hangs under it and the Parrillero stands under the bubble's left end.
                left = true;
                float top = hole.yMax + ring + 96f * u;
                float bottomLimit = canvasHeight - 8f * u;
                float free = bottomLimit - top - (bubbleHeight + tailLength + parrilleroWidth * GuideParrilleroAspect);
                if (free < 0f)
                {
                    parrilleroWidth = Mathf.Max(minimumParrilleroWidth, parrilleroWidth + free / GuideParrilleroAspect);
                    free = bottomLimit - top - (bubbleHeight + tailLength + parrilleroWidth * GuideParrilleroAspect);
                    if (free < 0f) top = Mathf.Max(hole.yMax + ring + 56f * u, top + free);
                }
                else top = Mathf.Min(top + free * .35f, hole.yMax + ring + 220f * u);
                bubbleY = top;
            }
            else
            {
                // Target in the footer: the Parrillero stands just above it, on the side away from it, and the arrow comes down.
                left = target.center.x >= W * .5f;
                float sideSpace = left ? target.center.x - 34f * u - 8f * u : W - 8f * u - (target.center.x + 34f * u);
                parrilleroWidth = Mathf.Clamp(sideSpace, minimumParrilleroWidth, parrilleroWidth);
                float parrilleroBottom = hole.yMin - ring - 10f * u;
                float topLimit = 6f * u;
                float needed = bubbleHeight + tailLength + parrilleroWidth * GuideParrilleroAspect;
                float deficit = topLimit - (parrilleroBottom - needed);
                if (deficit > 0f)
                {
                    float shrink = Mathf.Min(deficit, (parrilleroWidth - minimumParrilleroWidth) * GuideParrilleroAspect);
                    parrilleroWidth -= shrink / GuideParrilleroAspect;
                    deficit -= shrink;
                    if (deficit > 0f) tailLength = Mathf.Max(30f * u, tailLength - deficit);
                }
                bubbleY = Mathf.Max(2f, parrilleroBottom - (bubbleHeight + tailLength + parrilleroWidth * GuideParrilleroAspect));
            }
            float parrilleroHeight = parrilleroWidth * GuideParrilleroAspect;
            layout.ParrilleroOnLeft = left;
            Rect bubble = new Rect(margin, bubbleY, bubbleWidth, bubbleHeight);
            layout.Bubble = bubble;
            float parrilleroX = left ? 8f * u : W - 8f * u - parrilleroWidth;
            Rect parrillero = new Rect(parrilleroX, bubble.yMax + tailLength, parrilleroWidth, parrilleroHeight);
            layout.Parrillero = parrillero;

            // Tail: its base sits on the bubble's straight bottom edge, a little toward the screen centre from the head, and its tip
            // stops just above the hair, leaning toward the face.
            float radius = GuideBubbleRadius(u);
            float headX = parrillero.x + parrillero.width * GuideHeadCenterFraction;
            float headTop = parrillero.y + parrillero.height * GuideHeadTopFraction;
            float side = left ? 1f : -1f;
            layout.TailHalfWidth = 19f * u;
            layout.TailBaseX = Mathf.Clamp(headX + side * parrillero.width * .12f,
                bubble.x + radius + layout.TailHalfWidth + 4f * u, bubble.xMax - radius - layout.TailHalfWidth - 4f * u);
            layout.TailTip = new Vector2(headX - side * parrillero.width * .03f, headTop - 6f * u);

            // Content.
            layout.Title = new Rect(bubble.x + padX, bubble.y + padTop, bubbleWidth - padX * 2f, titleHeight);
            float bodyTop = layout.Title.yMax + gapTitle;
            layout.Icon = hasIcon ? new Rect(bubble.x + padX, bodyTop + (bodyHeight - iconSize) * .5f, iconSize, iconSize) : Rect.zero;
            layout.Body = new Rect(bubble.x + padX + bodyOffset, bodyTop, bodyWidth, bodyHeight);
            float primaryWidth = 156f * u;
            layout.Primary = new Rect(bubble.xMax - padX - primaryWidth, bubble.yMax - padBottom - buttonHeight, primaryWidth, buttonHeight);
            float skipWidth = 96f * u;
            layout.Skip = new Rect(layout.Primary.x - 10f * u - skipWidth, layout.Primary.y, skipWidth, buttonHeight);

            // Arrow: it leaves the bubble on the side away from the Parrillero and ends a few pixels before the yellow ring.
            float tipGap = 5f * u;
            Vector2 end = new Vector2(target.center.x, arrowUp ? hole.yMax + ring + tipGap : hole.yMin - ring - tipGap);
            float awayFromParrillero = left ? parrillero.xMax + 30f * u : parrillero.x - 30f * u;
            float startX = arrowUp
                ? target.center.x + (target.center.x < W * .5f ? 40f : -40f) * u
                : (left ? Mathf.Max(target.center.x, awayFromParrillero) : Mathf.Min(target.center.x, awayFromParrillero));
            startX = Mathf.Clamp(startX, bubble.x + radius + 30f * u, bubble.xMax - radius - 30f * u);
            Vector2 start = new Vector2(startX, arrowUp ? bubble.y + 3f * u : bubble.yMax - 3f * u);
            float dy = end.y - start.y;
            float bulge = Mathf.Clamp(Mathf.Abs(dy) * .22f, 18f * u, 56f * u) * side;
            layout.ArrowStart = start;
            layout.ArrowControlA = start + new Vector2(bulge, dy * .40f);
            layout.ArrowControlB = end + new Vector2(bulge * 1.1f, -dy * .42f);
            layout.ArrowEnd = end;
            layout.Valid = true;
            return layout;
        }

        private static float GuideBubbleRadius(float unit) => 28f * unit;

        private GuideLayout CurrentGuideLayout(GuideStep step, StreetSimulation sim)
        {
            Rect target = GuideTargetRendered(step);
            EnsureGuideStyles();
            string body = GuideBody(step, sim);
            float unit = GuideUnit(logicalCanvasHeight);
            return ComputeGuideLayout(target, logicalCanvasHeight, step.Icon >= 0,
                width => MeasureGuideBody(body, width, unit));
        }

        private float MeasureGuideBody(string body, float width, float unit)
        {
            if (guideBodyStyle == null || string.IsNullOrEmpty(body)) return 0f;
            int previous = guideBodyStyle.fontSize;
            try
            {
                guideBodyStyle.fontSize = GuideBodyFontSize(body, width, unit);
                return guideBodyStyle.CalcHeight(new GUIContent(body), width) + 2f;
            }
            finally { guideBodyStyle.fontSize = previous; }
        }

        // Up to three lines at the full size; longer texts step down to keep the bubble compact.
        private int GuideBodyFontSize(string body, float width, float unit)
        {
            int preferred = Mathf.RoundToInt(23f * unit), minimum = Mathf.RoundToInt(18f * unit);
            int previous = guideBodyStyle.fontSize;
            try
            {
                int size = preferred;
                guideBodyStyle.fontSize = size;
                float limit = guideBodyStyle.lineHeight * 3.2f;
                while (size > minimum && guideBodyStyle.CalcHeight(new GUIContent(body), width) > limit)
                {
                    size--;
                    guideBodyStyle.fontSize = size;
                    limit = guideBodyStyle.lineHeight * 3.2f;
                }
                return size;
            }
            finally { guideBodyStyle.fontSize = previous; }
        }

        // ---- Input -----------------------------------------------------------------------------------------------------------

        private GuideLayout ActiveTraditionalGuideLayout()
        {
            if (!ActiveTraditionalGuide(out int level, out int step)) return default;
            return CurrentGuideLayout(GuideStepsForLevel(level)[step], game != null ? game.Sim : null);
        }

        private GuideLayout ActiveTowerDefenseGuideLayout()
        {
            if (!ActiveTowerDefenseGuide(out int level, out int step)) return default;
            return CurrentGuideLayout(GuideStepsForLevel(level)[step], null);
        }

        // Layout-space (input) rect for a rendered rect of the traditional canvas.
        private Rect GuideLayoutFromRendered(Rect rendered)
        {
            float v = Mathf.Max(.01f, layoutVerticalScale);
            return new Rect(rendered.x, rendered.y / v, rendered.width, rendered.height / v);
        }

        // p is a layout-space point (y divided by the vertical scale), as the traditional pointer path supplies it.
        private int HitTraditionalGuide(Vector2 p)
        {
            GuideLayout layout = ActiveTraditionalGuideLayout();
            if (!layout.Valid) return 0;
            Vector2 rendered = new Vector2(p.x, p.y * Mathf.Max(.01f, layoutVerticalScale));
            if (layout.Skip.Contains(rendered)) return LevelOneTutorialSkipAction;
            return layout.Primary.Contains(rendered) ? LevelOneTutorialPrimaryAction : 0;
        }

        // p is a rendered-canvas point, as HitTowerDefenseAction supplies it.
        private int HitTowerDefenseGuide(Vector2 p)
        {
            GuideLayout layout = ActiveTowerDefenseGuideLayout();
            if (!layout.Valid) return 0;
            if (layout.Skip.Contains(p)) return LevelOneTutorialSkipAction;
            return layout.Primary.Contains(p) ? LevelOneTutorialPrimaryAction : 0;
        }

        // Bounds kept for the existing hooks and tests: layout-space rects of the active guide's buttons and target.
        private Rect LevelOneTutorialPrimaryBounds() => GuideLayoutFromRendered(ActiveTraditionalGuideLayout().Primary);
        private Rect LevelOneTutorialSkipBounds() => GuideLayoutFromRendered(ActiveTraditionalGuideLayout().Skip);
        private Rect LevelTwoCocacoleroTutorialPrimaryBounds() => LevelOneTutorialPrimaryBounds();
        private Rect LevelTwoCocacoleroTutorialSkipBounds() => LevelOneTutorialSkipBounds();
        private Rect LevelThreePatyTutorialPrimaryBounds() => LevelOneTutorialPrimaryBounds();
        private Rect LevelThreePatyTutorialSkipBounds() => LevelOneTutorialSkipBounds();
        private Rect LevelFourSpecialistsTutorialPrimaryBounds() => LevelOneTutorialPrimaryBounds();
        private Rect LevelFourSpecialistsTutorialSkipBounds() => LevelOneTutorialSkipBounds();
        private Rect LevelFiveSpecialistsTutorialPrimaryBounds() => LevelOneTutorialPrimaryBounds();
        private Rect LevelFiveSpecialistsTutorialSkipBounds() => LevelOneTutorialSkipBounds();
        private Rect LevelSixRacingTutorialPrimaryBounds() => LevelOneTutorialPrimaryBounds();
        private Rect LevelSixRacingTutorialSkipBounds() => LevelOneTutorialSkipBounds();
        private Rect LevelGuidePrimaryBounds() => LevelOneTutorialPrimaryBounds();
        private Rect LevelGuideSkipBounds() => LevelOneTutorialSkipBounds();
        private Rect ActiveGuideTargetBounds() =>
            ActiveTraditionalGuide(out int level, out int step) ? GuideTargetLayout(GuideStepsForLevel(level)[step]) : Rect.zero;
        private Rect LevelOneTutorialTargetBounds() => ActiveGuideTargetBounds();
        private Rect LevelTwoCocacoleroTutorialTargetBounds() => ActiveGuideTargetBounds();
        private Rect LevelThreePatyTutorialTargetBounds() => ActiveGuideTargetBounds();
        private Rect LevelFourSpecialistsTutorialTargetBounds() => ActiveGuideTargetBounds();
        private Rect LevelFiveSpecialistsTutorialTargetBounds() => ActiveGuideTargetBounds();
        private Rect LevelSixRacingTutorialTargetBounds() => ActiveGuideTargetBounds();
        private string LevelOneTutorialPrimaryCaption() =>
            ActiveTraditionalGuide(out int level, out int step) ? GuidePrimaryCaption(level, step) : "SIGUIENTE";
        private static string GuidePrimaryCaption(int levelId, int step) =>
            step >= GuideStepsForLevel(levelId).Length - 1 ? "¡DALE!" : "SIGUIENTE";

        // ---- Drawing ---------------------------------------------------------------------------------------------------------

        private GUIStyle guideTitleStyle, guideBodyStyle, guideSkipStyle;
        private Texture2D guideBubbleTexture, guideArrowTexture, guideSpotTexture, guideIconTexture;
        private Rect guideBubbleTextureBounds, guideArrowTextureBounds, guideSpotTextureBounds, guideIconTextureBounds;
        private GuideLayout guideTextureLayout;
        private float guideTextureRaster;

        private void EnsureGuideStyles()
        {
            if (guideTitleStyle != null) return;
            // Built without GUI.skin so pointer hit-tests can measure the bubble outside OnGUI.
            guideTitleStyle = new GUIStyle
            {
                alignment = TextAnchor.MiddleLeft, wordWrap = false, clipping = TextClipping.Overflow,
                padding = new RectOffset(0, 0, 0, 0), margin = new RectOffset(0, 0, 0, 0), richText = false
            };
            if (menuFont != null) guideTitleStyle.font = menuFont;
            guideTitleStyle.normal.textColor = GuideVertexColor(new Color(.863f, .149f, .149f));
            guideBodyStyle = new GUIStyle(guideTitleStyle) { alignment = TextAnchor.MiddleLeft, wordWrap = true };
            if (googleSansFont != null) guideBodyStyle.font = googleSansFont;
            guideBodyStyle.fontStyle = FontStyle.Bold;
            guideBodyStyle.normal.textColor = GuideVertexColor(new Color(.122f, .161f, .216f));
            guideSkipStyle = new GUIStyle(guideBodyStyle) { alignment = TextAnchor.MiddleCenter, wordWrap = false };
            guideSkipStyle.normal.textColor = GuideVertexColor(new Color(.42f, .45f, .50f));
            foreach (GUIStyle style in new[] { guideTitleStyle, guideBodyStyle, guideSkipStyle })
                style.hover.textColor = style.active.textColor = style.focused.textColor = style.normal.textColor;
        }

        private void DrawTraditionalGuide()
        {
            if (!ActiveTraditionalGuide(out int level, out int step)) return;
            DrawGuide(GuideStepsForLevel(level)[step], game != null ? game.Sim : null, GuidePrimaryCaption(level, step));
        }

        private void DrawTowerDefenseGuide()
        {
            if (!ActiveTowerDefenseGuide(out int level, out int step)) return;
            DrawGuide(GuideStepsForLevel(level)[step], null, GuidePrimaryCaption(level, step));
        }

        private void DrawGuide(GuideStep step, StreetSimulation sim, string primaryCaption)
        {
            GuideLayout layout = CurrentGuideLayout(step, sim);
            if (!layout.Valid) return;
            float previousVertical = layoutVerticalScale;
            Color previousColor = GUI.color;
            try
            {
                // Everything below is placed in rendered canvas units.
                layoutVerticalScale = 1f;
                float raster = Mathf.Clamp(Mathf.Abs(GUI.matrix.m00), 1f, 3f);
                EnsureGuideTextures(layout, raster);
                if (layout.HasTarget)
                {
                    DrawGuideBackdrop(layout);
                    GUI.color = Color.white;
                    GUI.DrawTexture(guideArrowTextureBounds, guideArrowTexture, ScaleMode.StretchToFill, true);
                }
                else DrawIntroScreen(Texture2D.whiteTexture, GuideShade(LevelOneTutorialBackdropDimAlpha), ScaleMode.StretchToFill);
                float u = layout.Unit;
                GUI.color = GuideShade(.30f);
                GUI.DrawTexture(new Rect(guideBubbleTextureBounds.x + 6f * u, guideBubbleTextureBounds.y + 7f * u,
                    guideBubbleTextureBounds.width, guideBubbleTextureBounds.height), guideBubbleTexture, ScaleMode.StretchToFill, true);
                GUI.color = Color.white;
                GUI.DrawTexture(guideBubbleTextureBounds, guideBubbleTexture, ScaleMode.StretchToFill, true);
                if (parrilleroIcon != null)
                    GUI.DrawTexture(layout.Parrillero, parrilleroIcon, ScaleMode.StretchToFill, true);

                DrawGuideTitle(layout.Title, step.Title, u);
                if (step.Icon >= 0)
                {
                    GUI.DrawTexture(guideIconTextureBounds, guideIconTexture, ScaleMode.StretchToFill, true);
                    float inset = layout.Icon.width * .17f;
                    DrawHudIcon(new Rect(layout.Icon.x + inset, layout.Icon.y + inset, layout.Icon.width - inset * 2f,
                        layout.Icon.height - inset * 2f), step.Icon);
                }
                string body = GuideBody(step, sim);
                int bodySize = guideBodyStyle.fontSize;
                guideBodyStyle.fontSize = GuideBodyFontSize(body, layout.Body.width, u);
                GUI.Label(layout.Body, body, guideBodyStyle);
                guideBodyStyle.fontSize = bodySize;

                int skipSize = guideSkipStyle.fontSize;
                guideSkipStyle.fontSize = Mathf.RoundToInt(18f * u);
                GUI.Label(layout.Skip, "Saltar", guideSkipStyle);
                guideSkipStyle.fontSize = skipSize;
                if (GUI.Button(layout.Skip, "", invisible)) NativeAction(LevelOneTutorialSkipAction);
                DrawStandardButton(layout.Primary, LevelOneTutorialPrimaryAction, primaryCaption, true, null, null, null, buttonOrange);
            }
            finally
            {
                layoutVerticalScale = previousVertical;
                GUI.color = previousColor;
            }
        }

        // The comic title leans 2° like a hand-painted sign; it shrinks to fit the bubble's width.
        private void DrawGuideTitle(Rect bounds, string title, float unit)
        {
            int previous = guideTitleStyle.fontSize;
            Matrix4x4 matrix = GUI.matrix;
            try
            {
                int size = Mathf.RoundToInt(32f * unit);
                guideTitleStyle.fontSize = size;
                while (size > 16 && guideTitleStyle.CalcSize(new GUIContent(title)).x > bounds.width - 6f * unit)
                    guideTitleStyle.fontSize = --size;
                Vector2 pivot = bounds.center;
                GUI.matrix = matrix * Matrix4x4.TRS(pivot, Quaternion.Euler(0f, 0f, -2f), Vector3.one) * Matrix4x4.TRS(-pivot, Quaternion.identity, Vector3.one);
                GUI.Label(bounds, title, guideTitleStyle);
            }
            finally
            {
                GUI.matrix = matrix;
                guideTitleStyle.fontSize = previous;
            }
        }

        // Dims the whole physical screen except the target: four rects around the spotlight texture, which carries the rounded
        // hole and the yellow ring.
        private void DrawGuideBackdrop(GuideLayout layout)
        {
            // Drawn in physical pixels (like the intro backdrop) so the dim also covers the safe-area bands, and the four
            // rects meet the spotlight tile on whole-pixel edges.
            Color dim = GuideShade(LevelOneTutorialBackdropDimAlpha);
            Matrix4x4 matrix = GUI.matrix;
            Vector3 a = matrix.MultiplyPoint3x4(new Vector3(guideSpotTextureBounds.xMin, guideSpotTextureBounds.yMin, 0f));
            Vector3 b = matrix.MultiplyPoint3x4(new Vector3(guideSpotTextureBounds.xMax, guideSpotTextureBounds.yMax, 0f));
            Rect spot = Rect.MinMaxRect(Mathf.Round(Mathf.Min(a.x, b.x)), Mathf.Round(Mathf.Min(a.y, b.y)),
                Mathf.Round(Mathf.Max(a.x, b.x)), Mathf.Round(Mathf.Max(a.y, b.y)));
            Rect screen = new Rect(0f, 0f, Screen.width, Screen.height);
            try
            {
                GUI.matrix = Matrix4x4.identity;
                GUI.color = dim;
                DrawGuideDim(Rect.MinMaxRect(screen.xMin, screen.yMin, screen.xMax, spot.yMin));
                DrawGuideDim(Rect.MinMaxRect(screen.xMin, spot.yMax, screen.xMax, screen.yMax));
                DrawGuideDim(Rect.MinMaxRect(screen.xMin, spot.yMin, spot.xMin, spot.yMax));
                DrawGuideDim(Rect.MinMaxRect(spot.xMax, spot.yMin, screen.xMax, spot.yMax));
                GUI.color = Color.white;
                GUI.DrawTexture(spot, guideSpotTexture, ScaleMode.StretchToFill, true);
            }
            finally { GUI.matrix = matrix; }
        }

        // The project renders in linear colour space, where IMGUI blends in linear light: a 50 % black veil only darkens the
        // picture by about a quarter. GuideShade returns the black whose linear blend gives the intended darkening on screen
        // (2026-12-10: the guide's dim and shadow read like the approved design B).
        internal static Color GuideShade(float perceivedAlpha) => new Color(0f, 0f, 0f,
            QualitySettings.activeColorSpace == ColorSpace.Linear ? 1f - Mathf.Pow(1f - Mathf.Clamp01(perceivedAlpha), 2.2f) : perceivedAlpha);

        private static void DrawGuideDim(Rect bounds)
        {
            if (bounds.width > 0f && bounds.height > 0f)
                GUI.DrawTexture(bounds, Texture2D.whiteTexture, ScaleMode.StretchToFill, true);
        }

        private void EnsureGuideTextures(GuideLayout layout, float raster)
        {
            if (guideBubbleTexture != null && Mathf.Approximately(raster, guideTextureRaster) && SameGuideGeometry(layout, guideTextureLayout))
                return;
            DestroyGuideTextures();
            float u = layout.Unit;
            guideBubbleTexture = CreateGuideBubbleTexture(layout, raster, out guideBubbleTextureBounds);
            guideArrowTexture = CreateGuideArrowTexture(layout, raster, out guideArrowTextureBounds);
            guideSpotTexture = CreateGuideSpotTexture(layout.Hole, GuideRingWidth * u, Mathf.Min(layout.Hole.height * .5f, 18f * u),
                GuideShade(LevelOneTutorialBackdropDimAlpha), raster, out guideSpotTextureBounds);
            guideIconTexture = layout.Icon.width > 0f ? CreateGuideIconTexture(layout.Icon, 4f * u, raster, out guideIconTextureBounds) : null;
            guideTextureLayout = layout;
            guideTextureRaster = raster;
        }

        private void DestroyGuideTextures()
        {
            foreach (Texture2D texture in new[] { guideBubbleTexture, guideArrowTexture, guideSpotTexture, guideIconTexture })
                if (texture != null) Destroy(texture);
            guideBubbleTexture = guideArrowTexture = guideSpotTexture = guideIconTexture = null;
        }

        private static bool SameGuideGeometry(GuideLayout a, GuideLayout b) =>
            a.Valid == b.Valid && a.HasTarget == b.HasTarget && a.Bubble == b.Bubble && a.Hole == b.Hole && a.Icon == b.Icon && a.TailTip == b.TailTip &&
            Mathf.Approximately(a.TailBaseX, b.TailBaseX) && Mathf.Approximately(a.TailHalfWidth, b.TailHalfWidth) &&
            a.ArrowStart == b.ArrowStart && a.ArrowControlA == b.ArrowControlA && a.ArrowControlB == b.ArrowControlB &&
            a.ArrowEnd == b.ArrowEnd && Mathf.Approximately(a.Unit, b.Unit);

        // ---- Rasterisation (signed distances, anti-aliased) ------------------------------------------------------------------

        private static readonly Color GuideInk = new Color(.067f, .067f, .067f, 1f);
        private static readonly Color GuideYellow = new Color(.98f, .80f, .08f, 1f);

        // Measured on 2026-12-10: IMGUI shows these runtime textures without decoding sRGB in the linear-space project (ink .067
        // came out as 72/255, the yellow as a pale lemon). Writing the linear value makes the screen show the authored colour.
        // Text colours go through the same path, so the guide's red title and dark body are also written as linear values.
        private static Color GuideVertexColor(Color c) =>
            QualitySettings.activeColorSpace == ColorSpace.Linear ? new Color(c.linear.r, c.linear.g, c.linear.b, c.a) : c;

        private static Color32 GuidePixel(Color c) =>
            QualitySettings.activeColorSpace == ColorSpace.Linear ? (Color32)new Color(c.linear.r, c.linear.g, c.linear.b, c.a) : (Color32)c;

        private static Texture2D NewGuideTexture(int width, int height, string name) =>
            new Texture2D(Mathf.Max(1, width), Mathf.Max(1, height), TextureFormat.RGBA32, false, false)
            {
                name = name, wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear, hideFlags = HideFlags.HideAndDontSave
            };

        // Bubble and tail as one surface: a smooth union of the rounded rectangle and the tail triangle, so the outline flows
        // around the joint without a seam and the tail is filled with the bubble's white.
        internal static Texture2D CreateGuideBubbleTexture(GuideLayout layout, float raster, out Rect bounds)
        {
            float u = layout.Unit;
            Rect bubble = layout.Bubble;
            float radius = GuideBubbleRadius(u), border = 4.5f * u, smooth = 7f * u;
            float baseY = bubble.yMax - border * 3f;
            Vector2 tip = layout.TailTip;
            Vector2 baseLeft = new Vector2(layout.TailBaseX - layout.TailHalfWidth, baseY);
            Vector2 baseRight = new Vector2(layout.TailBaseX + layout.TailHalfWidth, baseY);
            float aa = 1.5f / raster;
            bounds = Rect.MinMaxRect(Mathf.Min(bubble.xMin, tip.x) - aa - 1f, Mathf.Min(bubble.yMin, tip.y) - aa - 1f,
                Mathf.Max(bubble.xMax, tip.x) + aa + 1f, Mathf.Max(bubble.yMax, tip.y) + aa + 1f);
            int width = Mathf.CeilToInt(bounds.width * raster), height = Mathf.CeilToInt(bounds.height * raster);
            Texture2D texture = NewGuideTexture(width, height, "Barrio guide speech bubble");
            var pixels = new Color32[width * height];
            Color face = Color.white;
            for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++)
            {
                Vector2 p = new Vector2(bounds.x + (x + .5f) / raster, bounds.yMax - (y + .5f) / raster);
                float d = SmoothMin(RoundedRectDistance(p, bubble, radius), TriangleDistance(p, tip, baseLeft, baseRight), smooth);
                float alpha = Mathf.Clamp01(.5f - d * raster);
                if (alpha <= 0f) continue;
                float faceWeight = Mathf.Clamp01(.5f - (d + border) * raster);
                Color c = Color.Lerp(GuideInk, face, faceWeight);
                c.a = alpha;
                pixels[y * width + x] = GuidePixel(c);
            }
            texture.SetPixels32(pixels);
            texture.Apply(false, false);
            return texture;
        }

        // Yellow arrow with a black outline along a cubic curve; the head follows the curve's final direction.
        internal static Texture2D CreateGuideArrowTexture(GuideLayout layout, float raster, out Rect bounds)
        {
            float u = layout.Unit;
            float core = 4f * u, outline = 3.2f * u, headLength = 30f * u, headHalf = 16f * u;
            Vector2 end = layout.ArrowEnd;
            Vector2 direction = (end - GuideBezier(layout, .97f)).normalized;
            if (direction.sqrMagnitude < .5f) direction = layout.ArrowUp ? Vector2.down : Vector2.up;
            Vector2 headBase = end - direction * headLength;
            Vector2 normal = new Vector2(-direction.y, direction.x);
            Vector2 headLeft = headBase + normal * headHalf, headRight = headBase - normal * headHalf;
            const int segments = 40;
            var points = new Vector2[segments + 1];
            // The shaft stops inside the head so its rounded end never shows past the head's base.
            float shaftEnd = Mathf.Clamp01(1f - headLength * .55f / Mathf.Max(1f, Vector2.Distance(layout.ArrowStart, end)));
            for (int i = 0; i <= segments; i++) points[i] = GuideBezier(layout, shaftEnd * i / segments);
            float extent = core + outline + 2f;
            float minX = Mathf.Min(headLeft.x, headRight.x, end.x), maxX = Mathf.Max(headLeft.x, headRight.x, end.x);
            float minY = Mathf.Min(headLeft.y, headRight.y, end.y), maxY = Mathf.Max(headLeft.y, headRight.y, end.y);
            foreach (Vector2 point in points)
            {
                minX = Mathf.Min(minX, point.x); maxX = Mathf.Max(maxX, point.x);
                minY = Mathf.Min(minY, point.y); maxY = Mathf.Max(maxY, point.y);
            }
            bounds = Rect.MinMaxRect(minX - extent, minY - extent, maxX + extent, maxY + extent);
            int width = Mathf.CeilToInt(bounds.width * raster), height = Mathf.CeilToInt(bounds.height * raster);
            Texture2D texture = NewGuideTexture(width, height, "Barrio guide arrow");
            var pixels = new Color32[width * height];
            for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++)
            {
                Vector2 p = new Vector2(bounds.x + (x + .5f) / raster, bounds.yMax - (y + .5f) / raster);
                float shaft = float.MaxValue;
                for (int i = 0; i < segments; i++) shaft = Mathf.Min(shaft, SegmentDistance(p, points[i], points[i + 1]));
                float d = Mathf.Min(shaft - core, TriangleDistance(p, end, headLeft, headRight));
                float alpha = Mathf.Clamp01(.5f - (d - outline) * raster);
                if (alpha <= 0f) continue;
                Color c = Color.Lerp(GuideInk, GuideYellow, Mathf.Clamp01(.5f - d * raster));
                c.a = alpha;
                pixels[y * width + x] = GuidePixel(c);
            }
            texture.SetPixels32(pixels);
            texture.Apply(false, false);
            return texture;
        }

        // The spotlight tile: dim outside a yellow ring, clear inside it.
        internal static Texture2D CreateGuideSpotTexture(Rect hole, float ring, float radius, Color dim, float raster, out Rect bounds)
        {
            float margin = ring + 2f;
            bounds = new Rect(hole.x - margin, hole.y - margin, hole.width + margin * 2f, hole.height + margin * 2f);
            int width = Mathf.CeilToInt(bounds.width * raster), height = Mathf.CeilToInt(bounds.height * raster);
            // Snap the tile to whole raster pixels so the four dim rects meet it exactly.
            bounds.width = width / raster; bounds.height = height / raster;
            Texture2D texture = NewGuideTexture(width, height, "Barrio guide spotlight");
            var pixels = new Color32[width * height];
            for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++)
            {
                Vector2 p = new Vector2(bounds.x + (x + .5f) / raster, bounds.yMax - (y + .5f) / raster);
                float d = RoundedRectDistance(p, hole, radius);
                float inner = Mathf.Clamp01(.5f + d * raster);              // 0 inside the hole, 1 from the ring outward
                float outer = Mathf.Clamp01(.5f + (d - ring) * raster);     // 1 past the ring: the dim area
                Color ringColor = GuideYellow;
                Color c = Color.Lerp(ringColor, dim, outer);
                c.a = Mathf.Lerp(inner, dim.a, outer);
                pixels[y * width + x] = GuidePixel(c);
            }
            texture.SetPixels32(pixels);
            texture.Apply(false, false);
            return texture;
        }

        // White disc with an ink border that frames the product icon.
        internal static Texture2D CreateGuideIconTexture(Rect icon, float border, float raster, out Rect bounds)
        {
            bounds = new Rect(icon.x - 1f, icon.y - 1f, icon.width + 2f, icon.height + 2f);
            int width = Mathf.CeilToInt(bounds.width * raster), height = Mathf.CeilToInt(bounds.height * raster);
            Texture2D texture = NewGuideTexture(width, height, "Barrio guide icon disc");
            var pixels = new Color32[width * height];
            Vector2 center = icon.center;
            float radius = icon.width * .5f;
            Color face = new Color(1f, .97f, .90f, 1f);
            for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++)
            {
                Vector2 p = new Vector2(bounds.x + (x + .5f) / raster, bounds.yMax - (y + .5f) / raster);
                float d = Vector2.Distance(p, center) - radius;
                float alpha = Mathf.Clamp01(.5f - d * raster);
                if (alpha <= 0f) continue;
                Color c = Color.Lerp(GuideInk, face, Mathf.Clamp01(.5f - (d + border) * raster));
                c.a = alpha;
                pixels[y * width + x] = GuidePixel(c);
            }
            texture.SetPixels32(pixels);
            texture.Apply(false, false);
            return texture;
        }

        internal static Vector2 GuideBezier(GuideLayout layout, float t)
        {
            float s = 1f - t;
            return s * s * s * layout.ArrowStart + 3f * s * s * t * layout.ArrowControlA +
                3f * s * t * t * layout.ArrowControlB + t * t * t * layout.ArrowEnd;
        }

        private static float RoundedRectDistance(Vector2 p, Rect r, float radius)
        {
            radius = Mathf.Clamp(radius, 0f, Mathf.Min(r.width, r.height) * .5f);
            float qx = Mathf.Abs(p.x - r.center.x) - (r.width * .5f - radius);
            float qy = Mathf.Abs(p.y - r.center.y) - (r.height * .5f - radius);
            float ox = Mathf.Max(qx, 0f), oy = Mathf.Max(qy, 0f);
            return Mathf.Sqrt(ox * ox + oy * oy) + Mathf.Min(Mathf.Max(qx, qy), 0f) - radius;
        }

        private static float SegmentDistance(Vector2 p, Vector2 a, Vector2 b)
        {
            Vector2 ab = b - a;
            float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / Mathf.Max(1e-6f, ab.sqrMagnitude));
            return Vector2.Distance(p, a + ab * t);
        }

        // Exact signed distance to a triangle (negative inside).
        private static float TriangleDistance(Vector2 p, Vector2 a, Vector2 b, Vector2 c)
        {
            float d = Mathf.Min(SegmentDistance(p, a, b), Mathf.Min(SegmentDistance(p, b, c), SegmentDistance(p, c, a)));
            float s1 = Cross(b - a, p - a), s2 = Cross(c - b, p - b), s3 = Cross(a - c, p - c);
            bool inside = (s1 >= 0f && s2 >= 0f && s3 >= 0f) || (s1 <= 0f && s2 <= 0f && s3 <= 0f);
            return inside ? -d : d;
        }

        private static float Cross(Vector2 a, Vector2 b) => a.x * b.y - a.y * b.x;

        private static float SmoothMin(float a, float b, float k)
        {
            float h = Mathf.Clamp01(.5f + .5f * (b - a) / k);
            return Mathf.Lerp(b, a, h) - k * h * (1f - h);
        }
    }
}
