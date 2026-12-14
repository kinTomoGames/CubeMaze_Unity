using System;
using System.Collections.Generic;
using Data;
using NUnit.Framework;

public class GameRulesTests
{
    [TestCase(0, 0, 1, -1, "0:00.01")]
    [TestCase(2, 59, 99, -25999, "2:59.99")]
    [TestCase(100, 1, 5, -1000105, "100:01.05")]
    public void ScoreRoundTrip(int m, int s, int c, int score, string text)
    {
        var time = new ClearTime(m, s, c);
        Assert.AreEqual(score, time.Score);
        Assert.IsTrue(ClearTime.TryFromScore(score, out var restored));
        Assert.AreEqual(time, restored);
        Assert.AreEqual(text, restored.ToString());
        Assert.IsFalse(time.Beats(restored));
        Assert.IsTrue(time.Beats(null));
    }

    [Test]
    public void FasterTimeHasHigherScore()
    {
        var fast = new ClearTime(99, 59, 99);
        var slow = new ClearTime(100, 0, 0);
        Assert.IsTrue(fast.Beats(slow));
        Assert.IsFalse(slow.Beats(fast));
        Assert.IsFalse(ClearTime.TryFromScore(-6060, out _));
    }

    [TestCase(3, 1, 8)]
    [TestCase(5, 2, 0)]
    [TestCase(29, 3, 4)]
    public void ExperienceCarriesOver(int earned, int level, int exp)
    {
        Assert.AreEqual((level, exp), ExperienceCalculator.Add(1, 5, earned, l => l * 10));
    }

    [TestCase(-1)]
    [TestCase(0)]
    public void InvalidThresholdStopsProgression(int missing)
    {
        Assert.AreEqual((2, 12), ExperienceCalculator.Add(1, 2, 20, l => l == 1 ? 10 : missing));
    }

    [Test]
    public void ClearWritesOnlyChangedFields()
    {
        var first = new ClearResult(MazeTerrain.RedBrick, 1, 0, 0, 1, 9, 2, _ => 10).ToUserData();
        Assert.AreEqual("1", first["RedBrick_ClearLevel"]);
        Assert.AreEqual("1", first["RedBrick_1_ClearLevelCount"]);
        Assert.AreEqual("2", first["Level"]);
        Assert.AreEqual("1", first["Exp"]);
        var replay = new ClearResult(MazeTerrain.RedBrick, 1, 2, 1, 2, 1, 2, _ => 10).ToUserData();
        Assert.AreEqual("2", replay["RedBrick_1_ClearLevelCount"]);
        Assert.AreEqual("3", replay["Exp"]);
        Assert.AreEqual(2, replay.Count);
    }

    [TestCase("Red_Brick", MazeTerrain.RedBrick)]
    [TestCase("White_Brick", MazeTerrain.WhiteBrick)]
    [TestCase("Sky", MazeTerrain.Sky)]
    [TestCase("Grass", MazeTerrain.Grass)]
    [TestCase("Season", MazeTerrain.Season)]
    public void TerrainRoundTrip(string name, MazeTerrain terrain)
    {
        Assert.AreEqual(name, MazeRules.Name(terrain));
        Assert.IsTrue(MazeRules.TryTerrain(name, out var parsed));
        Assert.AreEqual(terrain, parsed);
    }

    [Test]
    public void StageUnlocks()
    {
        Assert.IsTrue(MazeRules.Open(MazeTerrain.Sky, 3, _ => 2));
        Assert.IsFalse(MazeRules.Open(MazeTerrain.Sky, 4, _ => 2));
        Assert.IsTrue(MazeRules.Open(MazeTerrain.Season, 1, t => t == MazeTerrain.WhiteBrick ? 8 : 0));
        Assert.IsFalse(MazeRules.Open(MazeTerrain.Season, 2, _ => 7));
        Assert.IsFalse(MazeRules.Visible(MazeTerrain.Season, 2, 1));
        Assert.IsTrue(MazeRules.Visible(MazeTerrain.Season, 2, 2));
        Assert.IsFalse(MazeRules.Visible(MazeTerrain.Season, 3, 3));
    }

    [TestCase(-1, false)]
    [TestCase(0, true)]
    [TestCase(86400, true)]
    [TestCase(86401, false)]
    public void MidnightBoundaries(int seconds, bool active)
    {
        var item = new SeasonData { start_date = "2025/01/01 12:34", end_date = "2025/01/02 23:59" };
        var list = new SeasonDataList { SeasonData = new List<SeasonData> { item } };
        Assert.AreEqual(active, MazeRules.ActiveSeason(list, new DateTime(2025, 1, 1).AddSeconds(seconds)) != null);
    }

    [Test]
    public void ReadsLegacyDatesWithoutChangingPlayerPrefs()
    {
        Assert.AreEqual(new DateTime(2025, 1, 3, 5, 7, 9), InternalData.ParseSavedTime("2025.1.3.5.7.9"));
        Assert.AreEqual(new DateTime(2024, 12, 31, 23, 59, 59), InternalData.ParseSavedTime("2024.12.31.23.59.59"));
        Assert.IsNull(InternalData.ParseSavedTime("None"));
        Assert.IsNull(InternalData.ParseSavedTime("2025.2.29.0.0.0"));
        Assert.IsNull(InternalData.ParseSavedTime("2025.2"));
    }

    [Test]
    public void ReadsNormalAndEscapedTitleData()
    {
        const string raw = "{\"SeasonData\":[{\"season\":2}]}";
        Assert.AreEqual(2, TitleJson.Parse<SeasonDataList>(raw).SeasonData[0].season);
        Assert.AreEqual(2, TitleJson.Parse<SeasonDataList>(raw.Replace("\"", "\\\"")).SeasonData[0].season);
        Assert.IsNull(TitleJson.Parse<SeasonDataList>("{broken"));
        Assert.IsNull(TitleJson.Read<SeasonDataList>(null, "Season"));
    }

    [Test]
    public void KeepsMasterOrder()
    {
        var stages = new MazeSelectManager();
        stages.Init();
        foreach (var name in new[] { "Sky", "Grass", "Sky" })
        {
            Assert.IsTrue(MazeRules.TryTerrain(name, out var terrain));
            var level = stages.GetLevelCount(terrain) + 1;
            stages.Add(new MazeData(name, level, name + level, terrain, 1, 1, true, "", null));
        }
        Assert.AreEqual(2, stages.GetMazeTerrainCount());
        Assert.AreEqual("Sky2", stages.Stage(0, 1).sceneName);
        Assert.AreEqual("Grass1", stages.Stage(1, 0).sceneName);
    }
}
