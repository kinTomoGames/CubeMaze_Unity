using System.Collections.Generic;
using Data;

/// <summary>
/// ランキング表示データを引き渡す用のクラス
/// </summary>
public static class RankingDataTransfer
{
    // 迷路の地形
    public static MazeTerrain mazeTerrain;

    // 迷路のレベル
    public static int mazeLevel;

    // ランキング報酬
    public static List<MazeRankingReward> mazeRankingReward;

    public static void Set(MazeTerrain terrain, int level, List<MazeRankingReward> rewards)
    {
        mazeTerrain = terrain;
        mazeLevel = level;
        mazeRankingReward = rewards;
    }
}
