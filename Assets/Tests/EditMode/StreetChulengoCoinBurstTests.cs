using NUnit.Framework;
using System;
using System.Reflection;
using UnityEngine;

// 2026-12-03: coins fly from the stopped needle to the prize amount, which counts up to the multiplied prize.
public class StreetChulengoCoinBurstTests
{
    private static readonly Type View = Type.GetType("HayChoriYPaty.StreetView, Assembly-CSharp", true);
    private static object Call(string name, params object[] args) =>
        View.GetMethod(name, BindingFlags.Public | BindingFlags.Static).Invoke(null, args);

    [TestCase(3, 7)]
    [TestCase(5, 9)]
    [TestCase(6, 10)]
    [TestCase(8, 12)]
    public void BiggerMultipliersThrowMoreCoins(int numerator, int coins)
    {
        Assert.AreEqual(coins, (int)Call("ChulengoCoinBurstCount", numerator));
    }

    [TestCase(3)]
    [TestCase(5)]
    [TestCase(6)]
    [TestCase(8)]
    public void AmountCountsUpFromTheBasePrizeToExactlyTheFinalPrize(int numerator)
    {
        const long baseCents = 693500L;
        long finalCents = (long)Type.GetType("HayChoriYPaty.StreetChulengo, Assembly-CSharp", true).GetMethod("ScaleCents").Invoke(null, new object[] { baseCents, numerator });
        int count = (int)Call("ChulengoCoinBurstCount", numerator);
        float duration = (float)Call("ChulengoCoinBurstDuration", count);
        Assert.Less(duration, 1.8f, "The burst stays short.");
        Assert.AreEqual(baseCents, (long)Call("ChulengoCoinBurstDisplayedCents", baseCents, finalCents, 0f, count));
        long previous = baseCents;
        int previousLanded = 0;
        for (float t = 0f; t <= duration + .1f; t += .01f)
        {
            long shown = (long)Call("ChulengoCoinBurstDisplayedCents", baseCents, finalCents, t, count);
            int landed = (int)Call("ChulengoCoinsLanded", t, count);
            Assert.GreaterOrEqual(shown, previous, "Never counts down");
            Assert.LessOrEqual(shown, finalCents);
            Assert.GreaterOrEqual(landed, previousLanded);
            previous = shown;
            previousLanded = landed;
        }
        Assert.AreEqual(count, previousLanded, "Every coin lands (one clink each).");
        Assert.AreEqual(finalCents, previous, "Ends on the exact multiplied prize.");
    }

    [Test]
    public void ClinkSoundIsTheExistingStreetCoin()
    {
        Assert.IsNotNull(Resources.Load<AudioClip>("Audio/coin-appear-classic"));
    }
}
