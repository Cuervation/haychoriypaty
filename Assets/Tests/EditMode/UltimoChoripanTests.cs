using NUnit.Framework;
using System;

// specs/features/ultimo-choripan.md — C1: only the claim of the first win of the last level (Boca, ID8) plays the ending.
// The test asmdef cannot reference Assembly-CSharp, so game types are reached by reflection.
public class UltimoChoripanTests
{
    private const int Boca = 8, Lujan = 14;

    private static Type Game(string name) => Type.GetType("HayChoriYPaty." + name + ", Assembly-CSharp", true);

    private static bool ShouldPlay(int levelId, object statistics) =>
        (bool)Game("StreetView").GetMethod("ShouldPlayUltimoChoripan").Invoke(null, new[] { (object)levelId, statistics });

    private static object Statistics(long[] winsByLevel)
    {
        object statistics = Activator.CreateInstance(Game("StreetPlayerStatistics"));
        statistics.GetType().GetField("winsByLevel").SetValue(statistics, winsByLevel);
        return statistics;
    }

    private static object WithBocaWins(long wins, int alsoWonLevel = -1)
    {
        var winsByLevel = new long[15];
        winsByLevel[Boca] = wins;
        if (alsoWonLevel >= 0) winsByLevel[alsoWonLevel] = 1;
        return Statistics(winsByLevel);
    }

    [Test]
    public void LujanIsSecondToLastAndBocaClosesTheCampaign()
    {
        Type simulation = Game("StreetSimulation");
        Assert.That((int)simulation.GetField("PeregrinacionTowerDefenseCampaignLevelId").GetValue(null), Is.EqualTo(Lujan));
        int[] order = (int[])simulation.GetField("CampaignOrder").GetValue(null);
        Assert.That(order.Length, Is.EqualTo(15));
        Assert.That(order[order.Length - 3], Is.EqualTo(7), "River");
        Assert.That(order[order.Length - 2], Is.EqualTo(Lujan));
        Assert.That(order[order.Length - 1], Is.EqualTo(Boca));
    }

    [TestCase(0L, false)]
    [TestCase(1L, true)]
    [TestCase(2L, false)]
    [TestCase(9L, false)]
    public void OnlyTheFirstBocaWinPlaysTheEnding(long wins, bool expected)
    {
        Assert.That(ShouldPlay(Boca, WithBocaWins(wins)), Is.EqualTo(expected));
    }

    [TestCase(0)]
    [TestCase(7)]
    [TestCase(13)]
    [TestCase(Lujan)]
    [TestCase(-1)]
    public void OtherLevelsNeverPlayTheEnding(int levelId)
    {
        Assert.That(ShouldPlay(levelId, WithBocaWins(1, levelId)), Is.False);
    }

    [Test]
    public void MissingOrShortStatisticsNeverPlayTheEnding()
    {
        Assert.That(ShouldPlay(Boca, null), Is.False);
        Assert.That(ShouldPlay(Boca, Statistics(new long[Boca])), Is.False);
        Assert.That(ShouldPlay(Boca, Statistics(null)), Is.False);
    }
}
