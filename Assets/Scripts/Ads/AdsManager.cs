using System;
using UnityEngine;

namespace HayChoriYPaty.Ads
{
    /// <summary>
    /// Owns the Editor simulator or the expressly enabled LevelPlay provider for eligible sessions.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class AdsManager : MonoBehaviour
    {
        private static AdsManager instance;
        private static bool quitting;

        private AdsController controller;
        private IRewardedAdProvider provider;
        private AdsMode mode;
        private int providerSessionRevision;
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

        // Preload as soon as an eligible session is established, not on the player's first tap.
        // On revocation, discard the real provider immediately, even if Android won't send another frame yet.
        internal static void RefreshVerifiedSession()
        {
            if (!Application.isPlaying || quitting) return;
            if (instance != null && instance.mode == AdsMode.LevelPlay)
                instance.EnsureProvider();
            else if (AdsSettings.ResolveMode() == AdsMode.LevelPlay)
                GetOrCreate();
        }

        public static AdsManager GetOrCreate()
        {
            if (AdsSettings.ResolveMode() == AdsMode.Disabled || quitting) return null;
            if (instance != null)
            {
                instance.EnsureProvider();
                return instance;
            }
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
            EnsureProvider();
        }

        private void EnsureProvider()
        {
            if (!CanUseCurrentProvider) ReleaseProvider();
            if (controller != null) return;
            mode = AdsSettings.ResolveMode();
            providerSessionRevision = AdsPrivacy.SessionRevision;
            if (mode == AdsMode.Simulated)
                Attach(new SimulatedRewardedProvider());
            else if (mode == AdsMode.LevelPlay)
                Attach(new LevelPlayRewardedProvider(AdsSettings.AndroidAppKey, AdsSettings.RewardedAdUnitId, testMode: false));
            controller?.Begin();
        }

        private bool CanUseCurrentProvider => mode == AdsSettings.ResolveMode() &&
            (mode != AdsMode.LevelPlay || providerSessionRevision == AdsPrivacy.SessionRevision);

        private void Attach(IRewardedAdProvider newProvider)
        {
            ReleaseProvider();
            provider = newProvider;
            controller = new AdsController(newProvider, () => Application.internetReachability != NetworkReachability.NotReachable);
            controller.Log += message => Debug.Log("[Ads] " + message);
            controller.VisibilityChanged += OnAdVisibilityChanged;
        }

        private void ReleaseProvider()
        {
            controller?.Dispose();
            (provider as IDisposable)?.Dispose();
            controller = null;
            provider = null;
            RestoreAudio();
        }

#if UNITY_EDITOR
        /// <summary>Tests swap in a deterministic provider (typically an instant simulator) and start it.</summary>
        public void ReplaceProviderForTesting(IRewardedAdProvider replacement)
        {
            Attach(replacement);
            controller.Begin();
        }
#endif

        private void Update()
        {
            // The ad runs in its own Android activity and the game is paused meanwhile: the first frame back must not carry the
            // whole ad's duration, or the show/grace timers would expire before the queued reward callback is delivered.
            if (controller == null) return;
            if (!CanUseCurrentProvider) { ReleaseProvider(); return; }
            controller.Tick(Mathf.Min(Time.unscaledDeltaTime, .1f));
        }

        private void OnApplicationPause(bool paused)
        {
            if (!paused && CanUseCurrentProvider) controller?.Nudge();
        }

        private void OnApplicationQuit() => quitting = true;

        private void OnDestroy()
        {
            if (instance == this) { ReleaseProvider(); instance = null; }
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
            if (controller == null || !CanUseCurrentProvider)
            {
                onCompleted?.Invoke(RewardedAdOutcome.NotAvailable);
                return false;
            }
            return controller.TryShowRewarded(onRewarded, onCompleted);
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
