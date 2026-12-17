using System;
using UnityEngine;

namespace HayChoriYPaty.Ads
{
    /// <summary>
    /// Single, persistent owner of the rewarded ad (LevelPlay). It is created before the first scene loads, initializes
    /// LevelPlay right away, keeps one rewarded ad preloaded and shows it only when the player presses MULTIPLICAR.
    /// If ads cannot run (offline, no fill, SDK error) the game keeps working: only the multiplier is unavailable.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class AdsManager : MonoBehaviour
    {
        private static AdsManager instance;
        private static bool quitting;

        private AdsController controller;
        private IRewardedAdProvider provider;
        private AdsMode mode;
        private bool previousAudioPause;
        private bool audioPausedByAd;

        public static AdsManager Instance => instance;
        public AdsMode Mode => mode;
        public AdsController Controller => controller;
        public bool IsBusy => controller != null && controller.IsBusy;
        public bool IsRewardedAdReady => controller != null && controller.IsRewardedAdReady;
        /// <summary>The Editor's fake provider (null with the real SDK), so QA can pick its outcome.</summary>
        public SimulatedRewardedProvider Simulator => provider as SimulatedRewardedProvider;

        // With domain reload disabled in the Editor, statics survive a Play session: without this, `quitting` stays true.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() { quitting = false; instance = null; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Bootstrap() => GetOrCreate();

        public static AdsManager GetOrCreate()
        {
            if (instance != null || quitting) return instance;
            var host = new GameObject("AdsManager");
            DontDestroyOnLoad(host);
            instance = host.AddComponent<AdsManager>();
            return instance;
        }

        private void Awake()
        {
            if (instance != null && instance != this) { Destroy(gameObject); return; }
            instance = this;
            DontDestroyOnLoad(gameObject);
            mode = AdsSettings.ResolveMode();
            provider = CreateProvider(mode);
            if (provider == null) { Debug.Log("[Ads] Disabled in this build."); return; }
            Attach(provider);
            Debug.Log("[Ads] Mode " + mode + (mode == AdsMode.AndroidTest ? " (LevelPlay test mode: test suite enabled)" : "") +
                "; Meta Audience Network " + (AdsSettings.MetaAudienceNetworkEnabled ? "enabled" : "not enabled"));
            controller.Begin();
        }

        private static IRewardedAdProvider CreateProvider(AdsMode mode)
        {
            switch (mode)
            {
                case AdsMode.Simulated: return new SimulatedRewardedProvider();
                case AdsMode.AndroidTest: return new LevelPlayRewardedProvider(AdsSettings.AndroidAppKey, AdsSettings.RewardedAdUnitId, true);
                case AdsMode.Production: return new LevelPlayRewardedProvider(AdsSettings.AndroidAppKey, AdsSettings.RewardedAdUnitId, false);
                default: return null;
            }
        }

        private void Attach(IRewardedAdProvider newProvider)
        {
            provider = newProvider;
            controller?.Dispose();
            controller = new AdsController(newProvider, () => Application.internetReachability != NetworkReachability.NotReachable);
            controller.Log += message => Debug.Log("[Ads] " + message);
            controller.VisibilityChanged += OnAdVisibilityChanged;
        }

        /// <summary>Tests swap in a deterministic provider (typically an instant simulator) and start it.</summary>
        public void ReplaceProviderForTesting(IRewardedAdProvider replacement)
        {
            if (mode == AdsMode.Disabled) mode = AdsMode.Simulated;
            Attach(replacement);
            controller.Begin();
        }

        private void Update()
        {
            // The ad runs in its own Android activity and the game is paused meanwhile: the first frame back must not carry the
            // whole ad's duration, or the show/grace timers would expire before the queued reward callback is delivered.
            if (controller != null) controller.Tick(Mathf.Min(Time.unscaledDeltaTime, .1f));
        }

        private void OnApplicationPause(bool paused)
        {
            if (!paused && controller != null) controller.Nudge();
        }

        private void OnApplicationQuit() => quitting = true;

        private void OnDestroy()
        {
            if (instance == this) { RestoreAudio(); instance = null; }
        }

        /// <summary>The game is muted while the ad is on screen and restored when it goes away.</summary>
        private void OnAdVisibilityChanged(bool visible)
        {
            if (visible)
            {
                if (audioPausedByAd) return;
                previousAudioPause = AudioListener.pause;
                AudioListener.pause = true;
                audioPausedByAd = true;
            }
            else RestoreAudio();
        }

        private void RestoreAudio()
        {
            if (!audioPausedByAd) return;
            AudioListener.pause = previousAudioPause;
            audioPausedByAd = false;
        }

        /// <summary>
        /// Shows the rewarded ad for MULTIPLICAR. <paramref name="onRewarded"/> applies the existing multiplier and runs only on
        /// the SDK's reward event; <paramref name="onCompleted"/> reports how it ended so the screen can explain failures.
        /// </summary>
        public bool TryShowRewarded(Action onRewarded, Action<RewardedAdOutcome> onCompleted)
        {
            if (controller == null)
            {
                onCompleted?.Invoke(RewardedAdOutcome.NotAvailable);
                return false;
            }
            return controller.TryShowRewarded(onRewarded, onCompleted);
        }

        /// <summary>Opens the LevelPlay Integration Test Suite (Android development builds only).</summary>
        public void LaunchIntegrationTestSuite()
        {
            if (mode == AdsMode.AndroidTest && provider is LevelPlayRewardedProvider real) real.LaunchTestSuite();
            else Debug.Log("[Ads] The Integration Test Suite is only available in Android development builds.");
        }

        /// <summary>Text for the player when the ad did not give the multiplier (null when nothing needs saying).</summary>
        public static string MessageFor(RewardedAdOutcome outcome)
        {
            switch (outcome)
            {
                case RewardedAdOutcome.NotAvailable: return "ANUNCIO NO DISPONIBLE · PROBÁ DE NUEVO EN UNOS SEGUNDOS";
                case RewardedAdOutcome.ClosedWithoutReward: return "MIRÁ EL ANUNCIO COMPLETO PARA MULTIPLICAR";
                case RewardedAdOutcome.DisplayFailed: return "NO SE PUDO MOSTRAR EL ANUNCIO";
                default: return null;
            }
        }
    }
}
