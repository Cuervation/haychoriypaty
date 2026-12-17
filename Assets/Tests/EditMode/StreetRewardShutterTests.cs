using NUnit.Framework;
using System;
using UnityEngine;

public class StreetRewardShutterTests
{
    [TestCase(-1f, 0f)]
    [TestCase(0f, 0f)]
    [TestCase(.27f, .5f)]
    [TestCase(.54f, 1f)]
    [TestCase(.84f, 1f)]
    [TestCase(1.14f, 1f)]
    [TestCase(1.41f, .5f)]
    [TestCase(1.68f, 0f)]
    [TestCase(3f, 0f)]
    public void ShutterClosesHoldsAndOpens(float elapsed, float expected)
    {
        Type view = Type.GetType("HayChoriYPaty.StreetView, Assembly-CSharp", true);
        float progress = (float)view.GetMethod("RewardShutterProgress").Invoke(null, new object[] { elapsed });
        Assert.That(progress, Is.EqualTo(expected).Within(.0001f));
    }
    [TestCase(false, 2, 0)]
    [TestCase(true, 0, 0)] // Previously locked ×0
    [TestCase(true, 2, 1)] // Direct collect, or previously locked ×1
    [TestCase(true, 3, 2)]
    [TestCase(true, 4, 2)] // Previously locked ×2
    [TestCase(true, 5, 2)]
    [TestCase(true, 6, 2)]
    [TestCase(true, 8, 2)]
    public void ClaimSoundMatchesPayout(bool pending, int numerator, int expected)
    {
        Type view = Type.GetType("HayChoriYPaty.StreetView, Assembly-CSharp", true);
        int kind = (int)view.GetMethod("RewardClaimSoundKind").Invoke(null, new object[] { pending, numerator });
        Assert.That(kind, Is.EqualTo(expected));
    }

    [TestCase("Audio/reward-shutter-close", .54f)]
    [TestCase("Audio/reward-shutter-slam", .38f)]
    [TestCase("Audio/reward-shutter-open", .56f)]
    [TestCase("Audio/reward-claim-coins", .60f)]
    [TestCase("Audio/reward-claim-coins-bright", .85f)]
    public void ShutterSoundsLoadWithExpectedLength(string path, float seconds)
    {
        AudioClip clip = Resources.Load<AudioClip>(path);
        Assert.That(clip, Is.Not.Null, path);
        Assert.That(clip.length, Is.EqualTo(seconds).Within(.02f), path);
    }

    // Festejo de insignia nueva sobre la persiana (2026-12-15): nombres, detección, tiempos y caída.
    static Type View => Type.GetType("HayChoriYPaty.StreetView, Assembly-CSharp", true);
    static object Call(string method, params object[] args) => View.GetMethod(method).Invoke(null, args);

    [TestCase(1, "¡CHORIS DE PLATA!", "INSIGNIA NUEVA · VENDISTE 2.500 CHORIS")]
    [TestCase(3, "¡PATYS DE BRONCE!", "INSIGNIA NUEVA · VENDISTE 500 PATYS")]
    [TestCase(14, "¡COCAS DE ORO!", "INSIGNIA NUEVA · VENDISTE 5.000 COCAS")]
    [TestCase(21, "¡COPA DE PLATA!", "PASASTE TODOS LOS NIVELES")]
    [TestCase(22, "¡COPA DE ORO!", "TODOS LOS NIVELES SIN EXTRAS")]
    public void BadgeCelebrationNamesProductAndMetal(int id, string title, string subtitle)
    {
        Assert.That(Call("BadgeCelebrationTitle", new object[] { new[] { id } }), Is.EqualTo(title));
        Assert.That(Call("BadgeCelebrationSubtitle", new object[] { new[] { id } }), Is.EqualTo(subtitle));
    }

    [Test]
    public void SeveralBadgesShareOneBanner()
    {
        int[] ids = { 0, 13 };
        Assert.That(Call("BadgeCelebrationTitle", new object[] { ids }), Is.EqualTo("¡2 INSIGNIAS NUEVAS!"));
        Assert.That(Call("BadgeCelebrationSubtitle", new object[] { ids }), Is.EqualTo("CHORIS DE BRONCE · COCAS DE PLATA"));
        Assert.That(Call("BadgeCelebrationSubtitle", new object[] { new[] { 0, 3, 6, 9 } }), Does.EndWith(" Y MÁS"));
    }

    [Test]
    public void OnlyBadgesThatFlipToEarnedAreCelebrated()
    {
        Type game = Type.GetType("HayChoriYPaty.StreetGame, Assembly-CSharp", true);
        var before = new bool[23]; var after = new bool[23];
        before[0] = after[0] = true; after[1] = true; after[22] = true;
        var earned = (System.Collections.Generic.List<int>)game.GetMethod("NewlyEarnedBadges").Invoke(null, new object[] { before, after });
        Assert.That(earned, Is.EqualTo(new[] { 1, 22 }));
        Assert.That((int)game.GetField("BadgeCelebrationIdCount").GetRawConstantValue(), Is.EqualTo(23), "21 sales badges plus the two campaign cups");
    }

    [Test]
    public void CelebrationStretchesOnlyTheClosedPartOfTheShutter()
    {
        float hold = (float)View.GetField("BadgeCelebrationHold", System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic).GetRawConstantValue();
        Assert.That(hold, Is.InRange(2f, 3f), "Long enough to read the banner, short enough not to stall the claim");
        Assert.That((float)Call("RewardShutterProgressWithHold", .27f, hold), Is.EqualTo(.5f).Within(.0001f), "Same closing travel");
        Assert.That((float)Call("RewardShutterProgressWithHold", .54f + hold - .01f, hold), Is.EqualTo(1f));
        Assert.That((float)Call("RewardShutterProgressWithHold", .54f + hold + .27f, hold), Is.EqualTo(.5f).Within(.0001f), "Same opening travel");
        Assert.That((float)Call("RewardShutterProgressWithHold", 1.08f + hold, hold), Is.EqualTo(0f));
    }

    [Test]
    public void StatuetteFallsBouncesAndRests()
    {
        Assert.That((float)Call("BadgeDropOffset", 0f), Is.LessThan(-500f), "Starts above the screen");
        Assert.That((float)Call("BadgeDropOffset", .42f), Is.EqualTo(0f).Within(.01f), "Lands");
        Assert.That((float)Call("BadgeDropOffset", .52f), Is.LessThan(-30f), "First bounce");
        Assert.That((float)Call("BadgeDropOffset", .68f), Is.LessThan(0f), "Second, smaller bounce");
        Assert.That((float)Call("BadgeDropOffset", 1f), Is.EqualTo(0f), "Rests on the shutter");
        Assert.That((float)Call("BadgeBannerScale", .18f), Is.GreaterThan(1f), "Banner overshoots");
        Assert.That((float)Call("BadgeBannerScale", .5f), Is.EqualTo(1f));
        Assert.That(Resources.Load<AudioClip>("Audio/coin-appear-classic"), Is.Not.Null, "Landing clink reuses the coin sound");
    }
}
