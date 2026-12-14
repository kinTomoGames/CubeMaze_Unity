using System;
using System.Collections.Generic;
using API;
using Data;
using SeasonStamina;

namespace MazeSelect
{
    public sealed class MazeSelectModel
    {
        public MazeSelectManager Stages { get; } = new MazeSelectManager();
        private readonly SeasonStaminaService stamina = new SeasonStaminaService(new SeasonStaminaStore());

        public void GetMazeData(Action<bool, int> done)
        {
            MazeDataManager.LoadData((ok, stages, season) =>
            {
                if (ok)
                {
                    Stages.Init();
                    foreach (var stage in stages) Stages.Add(stage);
                }
                done(ok, season);
            });
        }

        public void EnterSeason(int selected, Action<SeasonEntry> done)
        {
            SeasonApi.GetSeason((success, _, current) =>
            {
                if (!success) { done(SeasonEntry.Failed); return; }
                stamina.Enter(selected, current.season, done);
            });
        }

        public bool CostsStamina(int index, int current) =>
            SeasonStaminaService.RequiresStamina(index + 1, current);

        public bool IsSeason(int terrain, int index) => Stages.Stage(terrain, index).sceneName.Contains("Season");

        public void PrepareRanking(MazeTerrain terrain, int level, List<MazeRankingReward> rewards) =>
            RankingDataTransfer.Set(terrain, level, rewards);

        public string PrepareGame(int terrain, int index)
        {
            var stage = Stages.Stage(terrain, index);
            InGameDataTransfer.mazeTerrain = stage.terrain;
            InGameDataTransfer.mazeLevel = index + 1;
            InGameDataTransfer.useCharacter = InternalData.GetUseCharacterName();
            InGameDataTransfer.mazeExp = stage.exp;
            InGameDataTransfer.fullScreenMaxCount = stage.fullScreenMaxCount;
            InGameDataTransfer.mazeRankingRewards = stage.rankingRewards;
            return stage.sceneName;
        }
    }
}
