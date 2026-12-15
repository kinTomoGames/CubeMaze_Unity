using System;
using System.Collections.Generic;
using API;
using Data;
using PlayFab;
using PlayFab.ClientModels;
using System.Linq;
using UnityEngine;

public static class MazeDataManager
{
    public const string AsterRelayScene = "AsterRelay_Stage_1";

    // 選択画面とログイン時のクリア回数復元で同じステージ一覧を使用する。
    public static List<MazeDataForJson> ReadStages(Dictionary<string, string> titleData)
    {
        var stages = TitleJson.Read<MazeDataForJsonList>(titleData, "MazeData")?.MazeData;
        if (stages == null || stages.Count == 0) return stages;

        // 未配信のローカルコースだけを補完し、配信済みの報酬設定を優先する。
        foreach (var course in MazeRules.LocalCourses)
        {
            string terrain = MazeRules.Name(course);
            for (int level = 1; level <= MazeRules.LocalLevelCount; level++)
            {
                string scene = $"{terrain}_Stage_{level}";
                if (stages.Exists(s => s?.scene_name == scene ||
                    (s?.terrain == terrain && s.level_number == level))) continue;

                var sky = stages.Find(s => s?.terrain == MazeRules.Name(MazeTerrain.Sky) && s.level_number == level);
                stages.Add(new MazeDataForJson
                {
                    id = scene,
                    terrain = terrain,
                    level_number = level,
                    scene_name = scene,
                    exp = sky?.exp ?? 0,
                    full_screen_max_count = sky?.full_screen_max_count ?? 1,
                    open_condition = level == 1 ? string.Empty :
                        $"{MazeSelectManager.GetMazeTextName(course, level)} Lv.{level - 1}をクリアで解放"
                });
            }
        }
        return stages;
    }

    public static void LoadData(Action<bool, List<MazeData>, int> callback)
    {
        PlayFabClientAPI.GetTitleData(new GetTitleDataRequest(), result =>
        {
            var stages = ReadStages(result?.Data);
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

                var catalog = StageCatalog.Load();
                if (!catalog) { callback(false, null, -1); return; }
                var duplicates = stages.Where(s => s != null)
                    .GroupBy(s => (s.terrain, s.level_number))
                    .Where(group => group.Count() > 1).Select(group => group.Key).ToHashSet();
                var available = new List<MazeData>(stages.Count);
                foreach (var stage in stages)
                {
                    if (!MazeRules.TryTerrain(stage?.terrain, out var terrain)
                        || !MazeRules.Visible(terrain, stage.level_number, current.season)) continue;

                    if (duplicates.Contains((stage.terrain, stage.level_number)) ||
                        catalog.Resolve(terrain, stage.level_number, stage.scene_name) == null)
                    {
                        Debug.LogWarning($"未収録・重複または設定不一致: {terrain} Lv.{stage.level_number}");
                        continue;
                    }

                    bool open = MazeRules.CanSelect(terrain, stage.level_number, InternalData.GetMazeClearLevel);
                    available.Add(new MazeData(stage.id, stage.level_number, stage.scene_name, terrain,
                        stage.exp, stage.full_screen_max_count, open, stage.open_condition,
                        terrain == MazeTerrain.Season ? stage.ranking_Rewards : null));
                }
                callback(available.Count > 0, available, current.season);
            });
        }, _ => callback(false, null, -1));
    }
}
