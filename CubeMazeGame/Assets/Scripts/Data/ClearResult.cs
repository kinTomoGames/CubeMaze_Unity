using System;
using System.Collections.Generic;
using Data;

public sealed class ClearResult
{
    public MazeTerrain Terrain { get; }
    public int Stage { get; }
    public int Count { get; }
    public int Level { get; }
    public int Exp { get; }
    public bool LevelUp { get; }
    public bool NewStage { get; }

    public ClearResult(MazeTerrain terrain, int stage, int previousMax, int previousCount,
        int level, int exp, int earned, Func<int, int> threshold)
    {
        Terrain = terrain;
        Stage = stage;
        NewStage = stage > previousMax;
        Count = previousCount + 1;
        (Level, Exp) = ExperienceCalculator.Add(level, exp, earned, threshold);
        LevelUp = Level > level;
    }

    public Dictionary<string, string> ToUserData()
    {
        var data = new Dictionary<string, string>
        {
            ["Exp"] = Exp.ToString(),
            [MazeRules.CountKey(Terrain, Stage)] = Count.ToString()
        };
        if (LevelUp) data["Level"] = Level.ToString();
        if (NewStage) data[MazeRules.LevelKey(Terrain)] = Stage.ToString();
        return data;
    }
}
