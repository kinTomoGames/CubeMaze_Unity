using System;
using System.Collections.Generic;
using API;
using Data;
using PlayFab;
using PlayFab.ClientModels;

public static class MazeDataManager
{
    public static void LoadData(Action<bool, List<MazeData>, int> callback)
    {
        PlayFabClientAPI.GetTitleData(new GetTitleDataRequest(), result =>
        {
            var stages = TitleJson.Read<MazeDataForJsonList>(result?.Data, "MazeData")?.MazeData;
            var seasons = TitleJson.Read<SeasonDataList>(result?.Data, "Season");
            if (stages == null || seasons?.SeasonData == null)
            {
                callback(false, null, -1);
                return;
            }

            ServerTimeApi.GetServerNowTime((success, now, _) =>
            {
                var current = success ? MazeRules.ActiveSeason(seasons, now) : null;
                if (current == null)
                {
                    callback(false, null, -1);
                    return;
                }

                var available = new List<MazeData>(stages.Count);
                foreach (var stage in stages)
                {
                    if (!MazeRules.TryTerrain(stage?.terrain, out var terrain)
                        || string.IsNullOrWhiteSpace(stage.scene_name) || !MazeRules.Visible(terrain, stage.level_number, current.season)) continue;

                    bool open = MazeRules.Open(terrain, stage.level_number, InternalData.GetMazeClearLevel);
                    available.Add(new MazeData(stage.id, stage.level_number, stage.scene_name, terrain,
                        stage.exp, stage.full_screen_max_count, open, stage.open_condition,
                        terrain == MazeTerrain.Season ? stage.ranking_Rewards : null));
                }
                callback(available.Count > 0, available, current.season);
            });
        }, _ => callback(false, null, -1));
    }
}
