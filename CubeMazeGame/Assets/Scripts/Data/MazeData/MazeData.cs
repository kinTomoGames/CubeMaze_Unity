using System;
using System.Collections.Generic;

namespace Data
{
    public enum MazeTerrain
    {
        // レンガ系
        RedBrick,
        WhiteBrick,

        // スカイ系
        Sky,

        // グラス系
        Grass,

        // シーズン系
        Season,
        AsterRelay,
        CrownSpire,
        NovaOrbit,
        CoralVault,
        SakuraGrid,
        HelioForge
    }

    /// <summary>
    /// クライアント側の迷路データ
    /// </summary>
    [Serializable]
    public class MazeData
    {
        public string id;
        public int levelNumber;
        public string sceneName;
        public MazeTerrain terrain;
        public int exp;
        public int fullScreenMaxCount;
        public bool isOpen;
        public string openCondition;
        public List<MazeRankingReward> rankingRewards;


        public MazeData(string id, int levelNumber, string sceneName, MazeTerrain terrain, int exp, int fullScreenMaxCount, bool isClear, string openCondition, List<MazeRankingReward> rankingRewards)
        {
            this.id = id;
            this.levelNumber = levelNumber;
            this.sceneName = sceneName;
            this.terrain = terrain;
            this.exp = exp;
            this.fullScreenMaxCount = fullScreenMaxCount;
            this.isOpen = isClear;
            this.openCondition = openCondition;
            this.rankingRewards = rankingRewards;
        }
    }

    [Serializable]
    public class MazeRankingRewardItemInfo
    {
        public string item_id;
        public int number;
    }

    [Serializable]
    public class MazeRankingReward
    {
        public List<MazeRankingRewardItemInfo> item_info;
        public int start_place;
        public int end_place;
    }

    /// <summary>
    /// サーバー側の迷路データ
    /// </summary>
    [Serializable]
    public class MazeDataForJson
    {
        public string id;
        public int level_number;
        public string scene_name;
        public string terrain;
        public int exp;
        public int full_screen_max_count;
        public string open_condition;
        public List<MazeRankingReward> ranking_Rewards;
    }

    /// <summary>
    /// サーバー側の迷路データリスト
    /// </summary>
    [Serializable]
    public class MazeDataForJsonList
    {
        public List<MazeDataForJson> MazeData;
    }
}
