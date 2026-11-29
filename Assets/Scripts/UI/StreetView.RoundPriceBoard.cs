using System;
using UnityEngine;

namespace HayChoriYPaty
{
    public sealed partial class StreetView
    {
        private const float RoundPriceBoardSeconds = 3f;
        private const float RoundPriceBoardShortTickSeconds = .12f;
        private const float RoundPriceBoardZeroSeconds = .30f;
        private const string PriceBoardResource = "Menu/street-price-board-iron-v1";
        private const float PriceBoardWidth = 476f, PriceBoardHeight = PriceBoardWidth * 1.5f;
        private static readonly string[] PriceBoardProductNames = { "CHORI", "PATY", "BONDIOLA", "VACÍO", "COCA", "FERNET", "CERVEZA" };
        private static readonly Color PriceBoardIronTint = new Color(.52f, .52f, .53f);
        private static readonly Color PriceBoardChalk = new Color(1f, .985f, .945f);
        private Action roundStartAfterPrices;
        private StreetSimulation roundPriceBoardSimulation;
        private int[] roundPriceBoardProducts;
        private float roundPriceBoardRemaining, roundPriceBoardZeroUntil;
        private bool roundPriceBoardPaused;
        private string[] roundPriceBoardPrices;
        private Texture2D roundPriceBoardArt, roundPriceBoardDefenseBackdrop;
        private RoundPriceBoardChalk roundPriceBoardChalk;
        private AudioSource roundPriceBoardAudio;
        private AudioClip roundPriceBoardTick, roundPriceBoardFinalTick;
        private int roundPriceBoardLastSound;

        private bool RoundPriceBoardActive => roundStartAfterPrices != null;
        private int RoundPriceBoardNumber => RoundPriceBoardActive ? Mathf.Clamp(Mathf.CeilToInt(roundPriceBoardRemaining), 1, 3) : 0;
        private bool RoundPriceBoardZeroVisible => !RoundPriceBoardActive && !roundPriceBoardPaused && !RewardShutterActive &&
            roundPriceBoardZeroUntil > Time.unscaledTime && game != null && game.IsPlayerActive && game.Sim?.Phase == RoundPhase.Playing;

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
                roundPriceBoardPrices[i] = "$" + Mathf.RoundToInt(game.Sim.GetProductPrice(roundPriceBoardProducts[i]));
            roundPriceBoardArt ??= Resources.Load<Texture2D>(PriceBoardResource);
            var defenseConfig = PriceBoardDefenseConfig(game.Sim.LevelIndex);
            roundPriceBoardDefenseBackdrop = defenseConfig != null
                ? Resources.Load<Texture2D>(defenseConfig.BackgroundResource)
                : null;
            roundPriceBoardChalk ??= new RoundPriceBoardChalk();
            roundPriceBoardRemaining = RoundPriceBoardSeconds;
            roundPriceBoardZeroUntil = 0f;
            roundPriceBoardLastSound = -1;
            roundStartAfterPrices = start;
            pressedAction = 0;
            marketPointerHeld = marketDragging = levelSelectPointerHeld = levelSelectDragging = false;
        }

        private void StartTraditionalWithPriceBoard(Action onStarted = null)
        {
            StartAfterRoundPriceBoard(() =>
            {
                if (game.TryStartRound()) onStarted?.Invoke();
            });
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
            roundPriceBoardZeroUntil = 0f;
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
            PlayRoundPriceBoardTick(RoundPriceBoardNumber);
            roundPriceBoardRemaining -= Mathf.Max(0f, delta);
            if (roundPriceBoardRemaining > 0f)
            {
                // Play the next tone on the same frame its digit changes.
                PlayRoundPriceBoardTick(RoundPriceBoardNumber);
                return;
            }

            Action start = roundStartAfterPrices;
            var simulation = roundPriceBoardSimulation;
            ClearRoundPriceBoard(); // Revalidate and run the existing start path exactly once.
            start();
            if (!isActiveAndEnabled || game == null || !ReferenceEquals(game.Sim, simulation) ||
                simulation.Phase != RoundPhase.Playing) return;
            roundPriceBoardZeroUntil = Time.unscaledTime + RoundPriceBoardZeroSeconds;
            PlayRoundPriceBoardTick(0);
        }

        private void PlayRoundPriceBoardTick(int digit)
        {
            if (digit == roundPriceBoardLastSound) return;
            roundPriceBoardLastSound = digit;
            bool final = digit == 0;
            if (roundPriceBoardAudio == null)
            {
                var audioObject = new GameObject("RoundPriceBoardAudio");
                audioObject.transform.SetParent(transform, false);
                roundPriceBoardAudio = audioObject.AddComponent<AudioSource>();
                roundPriceBoardAudio.playOnAwake = false;
                roundPriceBoardAudio.spatialBlend = 0f;
            }
            if (final && roundPriceBoardFinalTick == null) roundPriceBoardFinalTick = MakeRoundPriceBoardTick(RoundPriceBoardZeroSeconds);
            if (!final && roundPriceBoardTick == null) roundPriceBoardTick = MakeRoundPriceBoardTick(RoundPriceBoardShortTickSeconds);
            roundPriceBoardAudio.PlayOneShot(final ? roundPriceBoardFinalTick : roundPriceBoardTick, .18f);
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

        private void DrawRoundPriceBoardZero()
        {
            if (Event.current.type != EventType.Repaint || !RoundPriceBoardZeroVisible || roundPriceBoardChalk == null) return;
            Rect viewport = CanvasViewport(new Vector2(Screen.width, Screen.height), Screen.safeArea);
            if (viewport.width <= 0f || viewport.height <= 0f) return;

            float scale = viewport.width / W;
            float height = CanvasLogicalHeight(viewport);
            float size = Mathf.Min(108f, height * .30f);
            float x = W * .5f, y = (height - size) * .5f;
            float alpha = Mathf.Clamp01((roundPriceBoardZeroUntil - Time.unscaledTime) / (RoundPriceBoardZeroSeconds * .5f));
            Matrix4x4 previousMatrix = GUI.matrix;
            Color previousColor = GUI.color;
            try
            {
                // Draw on top of the live game without creating a control or reserving any space.
                GUI.matrix = Matrix4x4.TRS(viewport.position, Quaternion.identity, new Vector3(scale, scale, 1f));
                GUI.color = new Color(.05f, .04f, .03f, alpha);
                for (int i = -1; i <= 1; i++)
                for (int j = -1; j <= 1; j++)
                    if (i != 0 || j != 0)
                        roundPriceBoardChalk.Write("0", x + 2f * i, y + 2f * j, size, TextAnchor.MiddleCenter);
                GUI.color = new Color(PriceBoardChalk.r, PriceBoardChalk.g, PriceBoardChalk.b, alpha);
                roundPriceBoardChalk.Write("0", x, y, size, TextAnchor.MiddleCenter);
            }
            finally
            {
                GUI.color = previousColor;
                GUI.matrix = previousMatrix;
            }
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
