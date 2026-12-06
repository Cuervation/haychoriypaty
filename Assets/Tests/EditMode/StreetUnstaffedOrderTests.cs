using System;
using System.Collections;
using System.Reflection;
using NUnit.Framework;

namespace HayChoriYPaty.Tests
{
    /// <summary>
    /// 2026-12-05: front customers with no line any hired worker can serve leave after 5 s, and a round with no
    /// possible income nor affordable missing hire ends early as a normal loss (street-automation contract).
    /// </summary>
    public sealed class StreetUnstaffedOrderTests
    {
        private const BindingFlags PublicInstance = BindingFlags.Instance | BindingFlags.Public;
        private const BindingFlags PrivateInstance = BindingFlags.Instance | BindingFlags.NonPublic;

        private static Type TypeOf(string name) => Type.GetType("HayChoriYPaty." + name + ", Assembly-CSharp", true);
        private static object NewBalance() => Activator.CreateInstance(TypeOf("StreetBalance"));
        private static object Make(int level, object balance) =>
            Activator.CreateInstance(TypeOf("StreetSimulation"), new[] { balance, (object)level, 5f, 0, 1, 0 });
        private static object Get(object value, string property) =>
            value.GetType().GetProperty(property, PublicInstance).GetValue(value, null);
        private static object Call(object value, string method, params object[] args)
        {
            foreach (MethodInfo candidate in value.GetType().GetMethods(PublicInstance))
                if (candidate.Name == method && candidate.GetParameters().Length == args.Length)
                    return candidate.Invoke(value, args);
            throw new MissingMethodException(value.GetType().FullName, method);
        }
        private static object Role(string name) => Enum.Parse(TypeOf("StreetWorkerRole"), name);
        private static void Set(object value, string field, object contents) =>
            value.GetType().GetField(field, PublicInstance).SetValue(value, contents);
        private static void SetProperty(object value, string property, object contents) =>
            value.GetType().GetProperty(property, PublicInstance).GetSetMethod(true).Invoke(value, new[] { contents });
        private static void AdvanceCustomers(object sim, float seconds) =>
            sim.GetType().GetMethod("AdvanceCustomers", PrivateInstance).Invoke(sim, new object[] { seconds });

        /// <summary>Starts a passive Independiente round (catalog 0,2,4,5,6) with one settled front customer.</summary>
        private static object StartWithFrontCustomer(int[] products, out object customer)
        {
            object balance = NewBalance();
            Set(balance, "maxCustomers", 1);
            object sim = Make(4, balance);
            Call(sim, "StartRound");
            Assert.IsTrue((bool)Call(sim, "SpawnCustomerWithProducts", products, new int[products.Length].Fill(2)));
            customer = ((IList)Get(sim, "Customers"))[0];
            SetProperty(customer, "State", Enum.Parse(TypeOf("StreetCustomerState"), "Waiting"));
            SetProperty(customer, "Position", Get(customer, "Target"));
            return sim;
        }

        [Test]
        public void FrontCustomerWithOnlyUnstaffedLinesLeavesAfterFiveSecondsWithoutASale()
        {
            object sim = StartWithFrontCustomer(new[] { 5 }, out object customer);
            Assert.IsFalse((bool)Call(sim, "CanStaffServe", 5), "No Fernetero is hired at the start of Independiente.");

            AdvanceCustomers(sim, 4.9f);
            Assert.AreEqual("Waiting", Get(customer, "State").ToString(), "The customer waits up to five seconds.");
            Assert.IsTrue((bool)Get(customer, "WaitingForMissingWorker"), "The bubble flags the line without specialist.");

            AdvanceCustomers(sim, .2f);
            Assert.AreEqual("Leaving", Get(customer, "State").ToString());
            Assert.AreEqual(0, Get(sim, "Delivered"));
            Assert.AreEqual(0, Get(sim, "CoinsEarned"));
            Assert.AreEqual(0, Get(sim, "OrdersCompleted"));
            Assert.AreEqual(2, Get(customer, "Remaining"), "Leaving never fakes deliveries or touches the order.");
        }

        [Test]
        public void HiringTheMissingRoleBeforeTheWaitEndsKeepsTheCustomer()
        {
            object sim = StartWithFrontCustomer(new[] { 5 }, out object customer);
            AdvanceCustomers(sim, 4f);
            SetProperty(sim, "Coins", 10000);
            Assert.IsTrue((bool)Call(sim, "TryHire", Role("Fernetero")));
            AdvanceCustomers(sim, 4.9f);
            Assert.AreEqual("Waiting", Get(customer, "State").ToString());
            Assert.IsFalse((bool)Get(customer, "WaitingForMissingWorker"), "A served-able line resets the wait.");
        }

        [Test]
        public void MixedTicketStaysWhileAnyLineIsStaffedAndLeavesOnlyWithTheUnstaffedRest()
        {
            object sim = StartWithFrontCustomer(new[] { 0, 5 }, out object customer);
            AdvanceCustomers(sim, 30f);
            Assert.AreEqual("Waiting", Get(customer, "State").ToString(), "The free Parrillero can still serve the Chori line.");
            Assert.IsFalse((bool)Get(customer, "WaitingForMissingWorker"));

            object choriLine = ((IList)Get(customer, "OrderLines"))[0];
            Assert.AreEqual(0, Get(choriLine, "Product"));
            SetProperty(choriLine, "Remaining", 0); // The Chori part was delivered (and already paid).
            AdvanceCustomers(sim, 5.1f);
            Assert.AreEqual("Leaving", Get(customer, "State").ToString());
        }

        [Test]
        public void RoundWithNoIncomeAndNoAffordableMissingHireEndsAsLossAfterThreeSeconds()
        {
            object sim = StartWithFrontCustomer(new[] { 0 }, out _);
            // Nobody can serve anything and the round's coins cannot hire the missing Parrillero.
            ((IList)sim.GetType().GetField("workers", PrivateInstance).GetValue(sim)).Clear();
            SetProperty(sim, "Coins", 0);

            Call(sim, "Step", 2.9f);
            Assert.AreEqual("Playing", Get(sim, "Phase").ToString(), "Detection must hold for three seconds.");
            Call(sim, "Step", .2f);
            Assert.AreEqual("Lost", Get(sim, "Phase").ToString());
            Assert.IsTrue((bool)Get(sim, "EndedStalled"));
            Assert.AreEqual("Parrillero", Get(sim, "StalledRole").ToString());
            Assert.Less((float)Get(sim, "Elapsed"), 5f, "The round ends long before its time limit.");
        }

        [Test]
        public void AffordableMissingHireOrPossibleIncomeNeverEndsTheRoundEarly()
        {
            object sim = StartWithFrontCustomer(new[] { 0 }, out _);
            ((IList)sim.GetType().GetField("workers", PrivateInstance).GetValue(sim)).Clear();
            SetProperty(sim, "Coins", 100000);
            Call(sim, "Step", 10f);
            Assert.AreEqual("Playing", Get(sim, "Phase").ToString(), "The player can still hire the missing role.");
            Assert.IsFalse((bool)Get(sim, "EndedStalled"));

            object staffed = StartWithFrontCustomer(new[] { 5 }, out _);
            SetProperty(staffed, "Coins", 0);
            Call(staffed, "Step", 10f);
            Assert.AreEqual("Playing", Get(staffed, "Phase").ToString(),
                "Without a Fernetero but with a Parrillero and unlimited stock, income is still possible.");
        }

        [Test]
        public void NoCampaignLevelStartsStalled([Values(0, 1, 2, 3, 4, 5, 6, 7, 8, 11, 12)] int level)
        {
            object sim = Make(level, NewBalance());
            Call(sim, "StartRound");
            Assert.AreEqual("Playing", Get(sim, "Phase").ToString());
            MethodInfo detect = sim.GetType().GetMethod("TryFindStalledRole", PrivateInstance);
            object[] args = { null };
            Assert.IsFalse((bool)detect.Invoke(sim, args), "Level " + level + " would end at once: " + args[0]);
        }
    }

    internal static class StreetUnstaffedOrderTestArrays
    {
        public static int[] Fill(this int[] values, int value)
        {
            for (int i = 0; i < values.Length; i++) values[i] = value;
            return values;
        }
    }
}
