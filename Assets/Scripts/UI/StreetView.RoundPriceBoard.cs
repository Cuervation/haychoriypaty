using System;
using UnityEngine;

namespace HayChoriYPaty
{
    public sealed partial class StreetView
    {
        private const float RoundPriceBoardSeconds = 3f;
        private const float RoundPriceBoardShortTickSeconds = .12f;
        private const string PriceBoardResource = "Menu/street-price-board-iron-v1";
        private const float PriceBoardWidth = 476f, PriceBoardHeight = PriceBoardWidth * 1.5f;
        private static readonly string[] PriceBoardProductNames = { "CHORI", "PATY", "BONDIOLA", "VACÍO", "COCA", "FERNET", "CERVEZA" };
        private static readonly Color PriceBoardIronTint = new Color(.52f, .52f, .53f);
        private static readonly Color PriceBoardChalk = new Color(1f, .985f, .945f);
        private Action roundStartAfterPrices;
        private StreetSimulation roundPriceBoardSimulation;
        private int[] roundPriceBoardProducts;
        private float roundPriceBoardRemaining, roundPriceBoardZeroRemaining;
        private bool roundPriceBoardPaused;
        private string[] roundPriceBoardPrices;
        private Texture2D roundPriceBoardArt, roundPriceBoardDefenseBackdrop;
        private RoundPriceBoardChalk roundPriceBoardChalk;
        private AudioSource roundPriceBoardAudio;
        private AudioClip roundPriceBoardTick;
        private int roundPriceBoardLastSound;

        // Round-start prewarm: the kitchen (prefabs, textures, worker palette variants) took ~1 s inside the first gameplay frame on
        // phones. The price board counts 3 s doing almost nothing, so build it here instead, one stage per frame:
        // 0 = nothing yet, 1 = assets requested asynchronously, 2 = kitchen built, 3 = workers built.
        private int roundPrewarmStage;
        private float roundPrewarmDeadline;

        private void StepRoundPrewarm()
        {
            // An optimization must never stall the countdown: if building the kitchen early fails, stop prewarming and let the
            // first gameplay frame build it exactly as before.
            try { StepRoundPrewarmCore(); }
            catch (System.Exception error)
            {
                roundPrewarmStage = 3;
                StreetKitchenRenderer.ReleasePrefetch();
                Debug.LogWarning("Round prewarm skipped: " + error.Message);
            }
        }

        private void StepRoundPrewarmCore()
        {
            if (roundPrewarmStage >= 3 || game?.Sim == null) return;
            StreetSimulation sim = game.Sim;
            if (sim.Phase != RoundPhase.Ready) return;
            // Tower Defense builds its own presentation (no modular kitchen to prepare): it only gets the asset prefetch, which
            // stays referenced until the next price board so the run finds everything already in memory.
            bool towerDefense = StreetSimulation.IsTowerDefenseLevel(sim.LevelIndex);
            if (roundPrewarmStage == 0)
            {
                StreetKitchenRenderer.ReleasePrefetch();
                ReleasePrewarmedTowerDefenseCrew();
                StreetKitchenRenderer.PrefetchAssets();
                if (towerDefense) StreetKitchenRenderer.PrefetchTowerDefenseAssets(sim.LevelIndex);
                roundPrewarmDeadline = Time.unscaledTime + 1.5f;
                roundPrewarmStage = 1;
                return;
            }
            if (towerDefense)
            {
                // The recolored crew variants are built here, one step per frame, instead of in the first frame of the run.
                if (roundPrewarmStage == 1)
                {
                    if (!StreetKitchenRenderer.PrefetchFinished && Time.unscaledTime < roundPrewarmDeadline) return;
                    TowerDefenseLevelConfig defenseConfig = PriceBoardDefenseConfig(sim.LevelIndex);
                    if (defenseConfig != null) PrewarmTowerDefenseCrew(defenseConfig.SourceCampaignLevelId);
                    roundPrewarmStage = 2;
                    return;
                }
                EnsureTowerDefensePremiumCookingPoses(Resources.Load<Texture2D>("street-parrillero-cooking-arms-v1"));
                roundPrewarmStage = 3;
                return;
            }
            if (kitchenRenderer == null)
                kitchenRenderer = GetComponent<StreetKitchenRenderer>() ?? gameObject.AddComponent<StreetKitchenRenderer>();
            if (roundPrewarmStage == 1)
            {
                // Wait for the asynchronous reads (bounded) so the synchronous loads below find everything in memory.
                if (!StreetKitchenRenderer.PrefetchFinished && Time.unscaledTime < roundPrewarmDeadline) return;
                kitchenRenderer.Prepare(sim, layoutVerticalScale, logicalCanvasHeight);
                roundPrewarmStage = 2;
                return;
            }
            kitchenRenderer.PrepareWorkers(parrillero, parrilleroDiagonal, premiumWorker, premiumDiagonal,
                CocacoleroArtForLevel(sim.LevelIndex), UsesMatchedCocacoleroArt(sim.LevelIndex) ? fernetWorkerLater : fernetWorker,
                UsesMatchedCocacoleroArt(sim.LevelIndex));
            StreetKitchenRenderer.ReleasePrefetch();
            roundPrewarmStage = 3;
        }

        private bool RoundPriceBoardActive => roundStartAfterPrices != null;
        private int RoundPriceBoardNumber => Mathf.Clamp(Mathf.CeilToInt(roundPriceBoardRemaining), 0, 3);

        private static TowerDefenseLevelConfig PriceBoardDefenseConfig(int level) =>
            StreetSimulation.IsTowerDefenseLevel(level)
                ? Resources.Load<TowerDefenseLevelConfig>(TowerDefenseLevelConfig.ResourcesPathForCampaignLevel(level))
                : null;

        private static int[] RoundPriceBoardProductIds(StreetSimulation sim)
        {
            // AvailableProducts already returns a copy, so sorting never changes TD's catalog.
            int[] products = PriceBoardDefenseConfig(sim.LevelIndex)?.AvailableProducts;
            if (products == null || products.Length == 0)
            {
                products = new int[sim.ProductCount];
                for (int i = 0; i < products.Length; i++) products[i] = sim.GetAvailableProduct(i);
            }
            Array.Sort(products, (a, b) =>
            {
                int order = sim.GetProductPrice(a).CompareTo(sim.GetProductPrice(b));
                return order != 0 ? order : a.CompareTo(b);
            });
            return products;
        }

        private void StartAfterRoundPriceBoard(Action start)
        {
            if (RoundPriceBoardActive || game?.Sim == null) return;
            if (!game.CanStartRound)
            {
                // Let the original start path report stock/guard errors without a fake countdown.
                start();
                return;
            }
            roundPriceBoardSimulation = game.Sim;
            roundPriceBoardProducts = RoundPriceBoardProductIds(game.Sim);
            roundPriceBoardPrices = new string[roundPriceBoardProducts.Length];
            for (int i = 0; i < roundPriceBoardPrices.Length; i++)
                roundPriceBoardPrices[i] = "$" + FormatCoins(Mathf.RoundToInt(game.Sim.GetProductPrice(roundPriceBoardProducts[i])));
            roundPriceBoardArt ??= Resources.Load<Texture2D>(PriceBoardResource);
            var defenseConfig = PriceBoardDefenseConfig(game.Sim.LevelIndex);
            roundPriceBoardDefenseBackdrop = defenseConfig != null
                ? Resources.Load<Texture2D>(defenseConfig.BackgroundResource)
                : null;
            roundPriceBoardChalk ??= new RoundPriceBoardChalk();
            roundPriceBoardRemaining = RoundPriceBoardSeconds;
            roundPriceBoardZeroRemaining = 0f;
            roundPriceBoardLastSound = -1;
            roundStartAfterPrices = start;
            roundPrewarmStage = 0;
            pressedAction = 0;
            marketPointerHeld = marketDragging = levelSelectPointerHeld = levelSelectDragging = false;
        }

        private void StartTraditionalWithPriceBoard(Action startWithoutGuide = null)
        {
            StartAfterRoundPriceBoard(() =>
            {
                // The full countdown comes first. If a guide is due, keep the round Ready
                // until its final action starts it directly, without another price board.
                if (TryShowTraditionalGuide()) return;
                if (startWithoutGuide != null) startWithoutGuide();
                else StartTraditionalRound();
            });
        }

        private void StartTraditionalRound(Action onStarted = null)
        {
            if (game.TryStartRound()) onStarted?.Invoke();
        }

        private void OnApplicationPause(bool paused)
        {
            roundPriceBoardPaused = paused;
            if (paused) chulengoObservedEdge = -1;
        }

        private void ClearRoundPriceBoard()
        {
            roundStartAfterPrices = null;
            roundPriceBoardSimulation = null;
            roundPriceBoardProducts = null;
            roundPriceBoardPrices = null;
            roundPriceBoardDefenseBackdrop = null;
            roundPriceBoardRemaining = 0f;
            roundPriceBoardZeroRemaining = 0f;
        }

        private void AdvanceRoundPriceBoard(float delta)
        {
            if (!RoundPriceBoardActive) return;
            if (game == null || !game.IsPlayerActive || !ReferenceEquals(game.Sim, roundPriceBoardSimulation) ||
                game.Sim.Phase != RoundPhase.Ready || (Cloud.FirebasePlayerSession.Instance?.BlocksGameInput ?? false))
            {
                ClearRoundPriceBoard();
                return;
            }
            if (RewardShutterActive || roundPriceBoardPaused) return;
            StepRoundPrewarm();
            PlayRoundPriceBoardTick(RoundPriceBoardNumber);
            if (roundPriceBoardRemaining > 0f)
            {
                roundPriceBoardRemaining = Mathf.Max(0f, roundPriceBoardRemaining - Mathf.Max(0f, delta));
                // Zero replaces one on the board and keeps it visible for the entire short beep.
                if (roundPriceBoardRemaining <= 0f) roundPriceBoardZeroRemaining = RoundPriceBoardShortTickSeconds;
                PlayRoundPriceBoardTick(RoundPriceBoardNumber);
                return;
            }

            roundPriceBoardZeroRemaining -= Mathf.Max(0f, delta);
            if (roundPriceBoardZeroRemaining > 0f) return;
            Action start = roundStartAfterPrices;
            ClearRoundPriceBoard(); // Revalidate and run the existing start path exactly once.
            start();
        }

        private void PlayRoundPriceBoardTick(int digit)
        {
            if (digit == roundPriceBoardLastSound) return;
            roundPriceBoardLastSound = digit;
            if (roundPriceBoardAudio == null)
            {
                var audioObject = new GameObject("RoundPriceBoardAudio");
                audioObject.transform.SetParent(transform, false);
                roundPriceBoardAudio = audioObject.AddComponent<AudioSource>();
                roundPriceBoardAudio.playOnAwake = false;
                roundPriceBoardAudio.spatialBlend = 0f;
            }
            if (roundPriceBoardTick == null) roundPriceBoardTick = MakeRoundPriceBoardTick(RoundPriceBoardShortTickSeconds);
            roundPriceBoardAudio.PlayOneShot(roundPriceBoardTick, .18f);
        }

        private static AudioClip MakeRoundPriceBoardTick(float duration)
        {
            const int sampleRate = 44100;
            int count = Mathf.RoundToInt(sampleRate * duration);
            var samples = new float[count];
            for (int i = 0; i < count; i++)
            {
                float t = (float)i / sampleRate;
                float envelope = Mathf.Min(1f, t / .008f) * Mathf.Min(1f, (duration - t) / .035f);
                samples[i] = Mathf.Sin(2f * Mathf.PI * 660f * t) * Mathf.Clamp01(envelope);
            }
            var clip = AudioClip.Create("PriceBoardTick", count, 1, sampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }

        private static Rect RoundPriceBoardBounds(float canvasHeight)
        {
            // A real board has fixed proportions; shorter menus don't change the metalwork.
            float scale = Mathf.Clamp01((canvasHeight - 24f) / PriceBoardHeight);
            float boardHeight = PriceBoardHeight * scale;
            return new Rect((W - PriceBoardWidth * scale) * .5f, (canvasHeight - boardHeight) * .55f,
                PriceBoardWidth * scale, boardHeight);
        }

        private void DrawRoundPriceBoard()
        {
            if (!RoundPriceBoardActive || Event.current.type != EventType.Repaint) return;
            Rect viewport = CanvasViewport(new Vector2(Screen.width, Screen.height), Screen.safeArea);
            if (viewport.width <= 0f || Screen.width <= 0) return;
            Rect board = RoundPriceBoardBounds(CanvasLogicalHeight(viewport));
            if (board.width <= 0f) return;
            float canvasScale = viewport.width / W;
            float scale = board.width / PriceBoardWidth * canvasScale;
            Matrix4x4 previousMatrix = GUI.matrix;
            Color previousColor = GUI.color;

            try
            {
                if (roundPriceBoardDefenseBackdrop != null)
                {
                    // Same TD mural art and street layers as the active round, but no HUD or mode initialization.
                    float screenScale = Screen.width / W;
                    float fullHeight = Screen.height / screenScale;
                    GUI.matrix = Matrix4x4.Scale(new Vector3(screenScale, screenScale, 1));
                    GUI.color = Color.white;
                    DrawTowerDefenseSceneLayers(fullHeight, roundPriceBoardDefenseBackdrop,
                        roundPriceBoardSimulation.LevelIndex, fullHeight);
                }
                else DrawGameplayScreenFill(sceneryOnly: true);

                GUI.matrix = Matrix4x4.identity;
                GUI.color = new Color(.05f, .05f, .06f, .13f);
                GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), Texture2D.whiteTexture);
                GUI.matrix = Matrix4x4.TRS(viewport.position + board.position * canvasScale, Quaternion.identity,
                    new Vector3(scale, scale, 1f));
                GUI.color = Color.white;
                roundPriceBoardChalk.DrawShadow(new Rect(28f, 660f, 423f, 64f));
                roundPriceBoardChalk.DrawShadow(new Rect(66f, 691f, 49f, 25f));
                roundPriceBoardChalk.DrawShadow(new Rect(381f, 691f, 49f, 25f));
                GUI.color = PriceBoardIronTint;
                GUI.DrawTexture(new Rect(0f, 0f, PriceBoardWidth, PriceBoardHeight),
                    roundPriceBoardArt != null ? roundPriceBoardArt : Texture2D.blackTexture);

                const float left = 111f, right = 379f, middle = (left + right) * .5f;
                GUI.color = PriceBoardChalk;
                roundPriceBoardChalk.Write("PRECIOS", middle, 56f, 56f, TextAnchor.MiddleCenter);
                roundPriceBoardChalk.Rule(new Rect(left + 17f, 119f, right - left - 34f, 8f));

                float rowHeight = Mathf.Min(60f, 298f / Mathf.Max(1, roundPriceBoardProducts.Length));
                float firstY = 150f + (298f - roundPriceBoardProducts.Length * rowHeight) * .4f;
                for (int i = 0; i < roundPriceBoardProducts.Length; i++)
                {
                    float y = firstY + i * rowHeight;
                    roundPriceBoardChalk.Write(PriceBoardProductNames[roundPriceBoardProducts[i]], left, y, 34f, TextAnchor.MiddleLeft);
                    roundPriceBoardChalk.Write(roundPriceBoardPrices[i], right, y, 34f, TextAnchor.MiddleRight);
                }
                roundPriceBoardChalk.Rule(new Rect(left + 11f, 460f, right - left - 22f, 8f));
                roundPriceBoardChalk.Write(RoundPriceBoardNumber.ToString(), middle, 482f, 99f, TextAnchor.MiddleCenter);
            }
            finally
            {
                GUI.color = previousColor;
                GUI.matrix = previousMatrix;
            }
        }
    }
}
