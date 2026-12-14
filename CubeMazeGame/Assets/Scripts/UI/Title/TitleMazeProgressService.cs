using System;
using System.Collections.Generic;
using UnityEngine;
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
                var key = string.Format("{0}_ClearLevel", terrain.ToString());

                var clearLevel = 0;
                if (userData != null && userData.TryGetValue(key, out UserDataRecord clearLevelValue))
                {
                    clearLevel = int.Parse(clearLevelValue.Value);
                }

                dataStore.SaveMazeClearLevel(terrain, clearLevel);
            }
        }

        public void SaveMazeClearCount(Dictionary<string, string> titleData, Dictionary<string, UserDataRecord> userData)
        {
            if (titleData == null || !titleData.TryGetValue("MazeData", out string mazeResultData))
            {
                return;
            }

            string decodedMazeJsonString = mazeResultData.Replace("\\\"", "\"");

            var mazeDataList = JsonUtility.FromJson<MazeDataForJsonList>(decodedMazeJsonString);
            if (mazeDataList == null || mazeDataList.MazeData == null)
            {
                return;
            }

            foreach (var mazeData in mazeDataList.MazeData)
            {
                if (!TryConvertTerrain(mazeData.terrain, out MazeTerrain terrain))
                {
                    return;
                }

                var level = mazeData.level_number;
                var key = string.Format("{0}_{1}_ClearLevelCount", terrain.ToString(), level);

                if (userData != null && userData.TryGetValue(key, out UserDataRecord clearLevelCount))
                {
                    var count = int.Parse(clearLevelCount.Value);
                    dataStore.SaveMazeLevelClearCount(terrain, level, count);
                }
            }
        }

        private bool TryConvertTerrain(string terrainName, out MazeTerrain terrain)
        {
            switch (terrainName)
            {
                case "Red_Brick":
                    terrain = MazeTerrain.RedBrick;
                    return true;
                case "White_Brick":
                    terrain = MazeTerrain.WhiteBrick;
                    return true;
                case "Sky":
                    terrain = MazeTerrain.Sky;
                    return true;
                case "Grass":
                    terrain = MazeTerrain.Grass;
                    return true;
                case "Season":
                    terrain = MazeTerrain.Season;
                    return true;
                default:
                    terrain = MazeTerrain.RedBrick;
                    return false;
            }
        }
    }
}
