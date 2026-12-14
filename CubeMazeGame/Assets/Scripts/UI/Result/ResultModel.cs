using System;
using System.Collections.Generic;
using Api;
using Data;
using MasterData;

namespace Result
{
    public sealed class ResultModel
    {
        public ClearTime Time => InGameDataTransfer.clearTime;

        public void GetMyRankingTime(Action<bool, ClearTime?> callback)
        {
            RankingApiClient.GetMyRanking(GetMazeTerrain(), GetMazeLevel(), 0, RankingApiClient.PageSize, (success, rank, _, score) =>
            {
                if (rank < 0) callback(success, null);
                else if (ClearTime.TryFromScore(score, out var best)) callback(true, best);
                else callback(false, null);
            });
        }

        public bool IsRecord(ClearTime? best) => Time.Beats(best);

        public void UpdateRanking(Action<bool> callback) =>
            RankingApiClient.UpdateRanking(GetMazeTerrain(), GetMazeLevel(), Time, callback);

        public void UpdateResult(Action<bool, ClearResult> callback)
        {
            var terrain = GetMazeTerrain();
            int stage = GetMazeLevel();
            int earned = GetMazeExp();
            var result = new ClearResult(terrain, stage, InternalData.GetMazeClearLevel(terrain),
                InternalData.GetMazeLevelClearCount(terrain, stage), InternalData.GetPlayerLevel(),
                InternalData.GetPlayerExp(), earned, MasterDataManager.instance.GetMaxExpForLevel);

            ResultApiClient.UpdateResult(result, success =>
            {
                if (success)
                {
                    InternalData.SavePlayerLevel(result.Level);
                    InternalData.SavePlayerExp(result.Exp);
                    InternalData.SaveMazeLevelClearCount(terrain, stage, result.Count);
                    if (result.NewStage) InternalData.SaveMazeClearLevel(terrain, stage);
                }
                callback(success, result);
            });
        }

        public string Character => InternalData.GetUseCharacterName();

        public void PrepareRanking() =>
            RankingDataTransfer.Set(GetMazeTerrain(), GetMazeLevel(), GetMazeRankingRewards());

        public int GetMaxExpForCurrentLevel()
        {
            return MasterDataManager.instance.GetMaxExpForLevel(InternalData.GetPlayerLevel());
        }

        public MazeTerrain GetMazeTerrain()
        {
            return InGameDataTransfer.mazeTerrain;
        }

        public List<MazeRankingReward> GetMazeRankingRewards()
        {
            return InGameDataTransfer.mazeRankingRewards;
        }

        public int GetMazeLevel()
        {
            return InGameDataTransfer.mazeLevel;
        }

        public int GetMazeExp()
        {
            return InGameDataTransfer.mazeExp;
        }

        public string GetTimerText() => Time.ToString();

        public string GetMazeName() => MazeSelectManager.GetMazeTextName(GetMazeTerrain(), GetMazeLevel());
    }
}
