using System;
using System.Collections.Generic;
using Data;
using PlayFab.ClientModels;

namespace Title
{
    public class TitleMazeProgressService
    {
        private readonly TitleUserDataStore dataStore;

        public TitleMazeProgressService(TitleUserDataStore dataStore)
        {
            this.dataStore = dataStore;
        }

        public void SaveMazeClearLevel(Dictionary<string, UserDataRecord> userData)
        {
            foreach (MazeTerrain terrain in Enum.GetValues(typeof(MazeTerrain)))
            {
                var key = MazeRules.LevelKey(terrain);

                if (userData != null && userData.TryGetValue(key, out var value)
                    && int.TryParse(value?.Value, out var clearLevel) && clearLevel >= 0)
                    dataStore.SaveMazeClearLevel(terrain, clearLevel);
            }
        }

        public void SaveMazeClearCount(Dictionary<string, string> titleData, Dictionary<string, UserDataRecord> userData)
        {
            var mazeDataList = TitleJson.Read<MazeDataForJsonList>(titleData, "MazeData");
            if (mazeDataList == null || mazeDataList.MazeData == null)
            {
                return;
            }

            foreach (var mazeData in mazeDataList.MazeData)
            {
                if (!MazeRules.TryTerrain(mazeData?.terrain, out var terrain)) continue;
                var level = mazeData.level_number;
                var key = MazeRules.CountKey(terrain, level);

                if (userData != null && userData.TryGetValue(key, out UserDataRecord clearLevelCount))
                {
                    if (!int.TryParse(clearLevelCount?.Value, out var count)) continue;
                    dataStore.SaveMazeLevelClearCount(terrain, level, count);
                }
            }
        }

    }
}
