using System;
using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;

namespace HayChoriYPaty.Tests
{
    /// <summary>
    /// Rewarded-ad flow (LevelPlay wrapper): the reward callback runs only on the reward event (even after the close),
    /// never twice, and a failed or closed ad leaves the game untouched. Uses the simulated provider; the test assembly
    /// reaches the game assembly by reflection like the other EditMode tests.
    /// </summary>
    public sealed class AdsControllerTests
    {
        private static Type Ads(string name) => Type.GetType("HayChoriYPaty.Ads." + name + ", Assembly-CSharp", true);

        [Test]
        public void EveryPlayerGetsChildSafeAdRequests()
        {
            const BindingFlags member = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
            Type privacy = Ads("AdsPrivacy");
            Assert.IsTrue((bool)privacy.GetProperty("ChildDirected", member).GetValue(null));
            Assert.IsFalse((bool)privacy.GetProperty("GdprConsentToSend", member).GetValue(null));
            Assert.IsTrue((bool)privacy.GetProperty("DoNotSellToSend", member).GetValue(null));
        }

        private sealed class Harness
        {
            public object Provider, Controller;
            public bool Online = true;
            public int Rewards;
            public readonly List<string> Outcomes = new List<string>();
            private readonly Type providerType = Ads("SimulatedRewardedProvider"), controllerType = Ads("AdsController");

            public Harness(string outcome, bool instant)
            {
                Provider = Activator.CreateInstance(providerType);
                SetOutcome(outcome);
                providerType.GetField("Instant").SetValue(Provider, instant);
                Func<bool> online = () => Online;
                Controller = Activator.CreateInstance(controllerType, Provider, online);
            }

            public void SetOutcome(string outcome) =>
                providerType.GetField("Outcome").SetValue(Provider, Enum.Parse(Ads("SimulatedAdOutcome"), outcome));
            public void Begin() => controllerType.GetMethod("Begin").Invoke(Controller, null);
            public void Tick(float seconds) => controllerType.GetMethod("Tick").Invoke(Controller, new object[] { seconds });
            public void Run(float seconds, float step = .1f) { for (float t = 0f; t < seconds; t += step) Tick(step); }
            public bool Busy => (bool)controllerType.GetProperty("IsBusy").GetValue(Controller);
            public bool Ready => (bool)controllerType.GetProperty("IsRewardedAdReady").GetValue(Controller);
            public int Granted => (int)controllerType.GetProperty("RewardsGranted").GetValue(Controller);
            public int Started => (int)controllerType.GetProperty("RequestsStarted").GetValue(Controller);
            public string InitState => controllerType.GetProperty("Init").GetValue(Controller).ToString();
            public string LoadState => controllerType.GetProperty("Load").GetValue(Controller).ToString();

            public bool Show()
            {
                Type outcomeType = Ads("RewardedAdOutcome");
                Action reward = () => Rewards++;
                // Action<RewardedAdOutcome> built by reflection: the handler only records the outcome name.
                Delegate completed = Delegate.CreateDelegate(typeof(Action<>).MakeGenericType(outcomeType),
                    this, typeof(Harness).GetMethod(nameof(RecordOutcome), BindingFlags.Instance | BindingFlags.NonPublic)
                        .MakeGenericMethod(outcomeType));
                return (bool)controllerType.GetMethod("TryShowRewarded").Invoke(Controller, new object[] { reward, completed });
            }

            private void RecordOutcome<T>(T outcome) => Outcomes.Add(outcome.ToString());

            /// <summary>Raises a provider event again (the SDK can repeat or delay its callbacks).</summary>
            public void RaiseProvider(string eventName)
            {
                var field = providerType.GetField(eventName, BindingFlags.Instance | BindingFlags.NonPublic);
                ((Action)field.GetValue(Provider))?.Invoke();
            }
        }

        private static Harness ReadyHarness(string outcome, bool instant = true)
        {
            var h = new Harness(outcome, instant);
            h.Begin();
            h.Run(3f);
            Assert.AreEqual("Initialized", h.InitState);
            Assert.IsTrue(h.Ready, "the rewarded ad must be preloaded after initialization");
            return h;
        }

        [Test]
        public void RewardEventAppliesTheMultiplierOnce()
        {
            Harness h = ReadyHarness("Reward");
            Assert.IsTrue(h.Show());
            Assert.AreEqual(1, h.Rewards);
            CollectionAssert.AreEqual(new[] { "Rewarded" }, h.Outcomes);
            Assert.IsFalse(h.Busy);
            Assert.IsTrue(h.Ready, "the next ad is preloaded as soon as the request ends");
        }

        [Test]
        public void RewardArrivingAfterCloseStillCounts()
        {
            Harness h = ReadyHarness("RewardAfterClose", instant: false);
            Assert.IsTrue(h.Show());
            h.Run(1.5f); // watch → close → reward right after
            Assert.AreEqual(1, h.Rewards);
            CollectionAssert.AreEqual(new[] { "Rewarded" }, h.Outcomes);
        }

        [Test]
        public void CloseWithoutRewardKeepsTheBaseAmount()
        {
            Harness h = ReadyHarness("CloseWithoutReward", instant: false);
            Assert.IsTrue(h.Show());
            h.Run(1.5f);
            Assert.AreEqual(0, h.Rewards, "no OnAdRewarded: the multiplier must not be applied");
            Assert.IsTrue(h.Busy, "after the close the controller waits a grace window for a late reward");
            h.Run(6f);
            Assert.AreEqual(0, h.Rewards);
            CollectionAssert.AreEqual(new[] { "ClosedWithoutReward" }, h.Outcomes);
            Assert.IsFalse(h.Busy);
        }

        [Test]
        public void DuplicatedRewardEventIsIgnored()
        {
            Harness h = ReadyHarness("Reward");
            Assert.IsTrue(h.Show());
            h.RaiseProvider("AdRewarded"); // late/duplicated SDK callback with no request in progress
            Assert.AreEqual(1, h.Rewards);
            Assert.AreEqual(1, h.Granted);
        }

        [Test]
        public void DuplicatedRewardInsideOneRequestGrantsOnce()
        {
            Harness h = ReadyHarness("CloseWithoutReward", instant: false);
            Assert.IsTrue(h.Show());
            h.Run(.5f);
            h.RaiseProvider("AdRewarded");
            h.RaiseProvider("AdRewarded");
            h.Run(6f);
            Assert.AreEqual(1, h.Rewards);
            Assert.AreEqual(1, h.Granted);
        }

        [Test]
        public void SecondPressWhileAnAdIsInProgressIsIgnored()
        {
            Harness h = ReadyHarness("Reward", instant: false);
            Assert.IsTrue(h.Show());
            Assert.IsTrue(h.Busy);
            Assert.IsFalse(h.Show(), "a second press must not start another ad");
            Assert.AreEqual(1, h.Started);
            h.Run(2f);
            Assert.AreEqual(1, h.Rewards);
            CollectionAssert.AreEqual(new[] { "Busy", "Rewarded" }, h.Outcomes);
        }

        [Test]
        public void DisplayFailureNeverRewards()
        {
            Harness h = ReadyHarness("DisplayFail");
            Assert.IsFalse(h.Show() && h.Rewards > 0);
            Assert.AreEqual(0, h.Rewards);
            CollectionAssert.AreEqual(new[] { "DisplayFailed" }, h.Outcomes);
            Assert.IsFalse(h.Busy);
        }

        [Test]
        public void NoAdLoadedReportsNotAvailableWithoutBlockingTheGame()
        {
            var h = new Harness("NoFill", instant: true);
            h.Begin();
            h.Run(1f);
            Assert.AreEqual("Initialized", h.InitState);
            Assert.AreEqual("Failed", h.LoadState);
            Assert.IsFalse(h.Show());
            Assert.AreEqual(0, h.Rewards);
            CollectionAssert.AreEqual(new[] { "NotAvailable" }, h.Outcomes);
            Assert.IsFalse(h.Busy);
        }

        [Test]
        public void LoadRetriesWithBackoffAndRecoversWhenFillReturns()
        {
            var h = new Harness("NoFill", instant: true);
            h.Begin();
            h.Run(1f);
            Assert.AreEqual("Failed", h.LoadState);
            h.SetOutcome("Reward");
            h.Run(6f); // first backoff step is 5 s
            Assert.IsTrue(h.Ready);
            Assert.IsTrue(h.Show());
            Assert.AreEqual(1, h.Rewards);
        }

        [Test]
        public void OfflineAtStartIsRetriedAndGameStillPlays()
        {
            var h = new Harness("Reward", instant: true) { Online = false };
            h.Begin();
            Assert.AreEqual("Failed", h.InitState);
            Assert.IsFalse(h.Show());
            CollectionAssert.AreEqual(new[] { "NotAvailable" }, h.Outcomes);
            h.Online = true;
            h.Run(16f); // the press above also retried once, so the next backoff step is 15 s
            Assert.AreEqual("Initialized", h.InitState);
            Assert.IsTrue(h.Ready);
        }

        [Test]
        public void InitializationFailureRetriesAndDoesNotThrow()
        {
            var h = new Harness("InitFail", instant: true);
            h.Begin();
            Assert.AreEqual("Failed", h.InitState);
            Assert.IsFalse(h.Show());
            Assert.AreEqual(0, h.Rewards);
            h.SetOutcome("Reward");
            h.Run(16f); // the press above also retried once, so the next backoff step is 15 s
            Assert.AreEqual("Initialized", h.InitState);
            Assert.IsTrue(h.Show());
            Assert.AreEqual(1, h.Rewards);
        }

        [Test]
        public void ThrowingCallbackDoesNotBreakTheController()
        {
            Harness h = ReadyHarness("Reward");
            Type controllerType = Ads("AdsController");
            Action bad = () => throw new InvalidOperationException("boom");
            Assert.DoesNotThrow(() => controllerType.GetMethod("TryShowRewarded").Invoke(h.Controller, new object[] { bad, null }));
            Assert.IsFalse(h.Busy);
            Assert.IsTrue(h.Ready);
        }
    }
}
