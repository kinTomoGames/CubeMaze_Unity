using System.Collections.Generic;
using UnityEngine;
using PlayFab;
using PlayFab.ClientModels;
using Data;
using System;
using API;
using System.Globalization;

public class MazeDataManager
{
    private const string SEASON_FORMAT = "yyyy/MM/dd";

    private static Action<bool, List<MazeData>, int> callback;

    // PlayFabから迷路データを取得
    public static void LoadData(Action<bool, List<MazeData>, int> action)
    {
        callback = action;

        PlayFabClientAPI.GetTitleData(new GetTitleDataRequest(), OnSuccess, OnError);
    }

    private static void OnSuccess(GetTitleDataResult result)
    {
        Debug.Log("Success LoadData");
        var mazeResultData = result.Data["MazeData"];
        var seasonResultData = result.Data["Season"];

        // エスケープ文字を正常なJSONに変換
        string decodedMazeJsonString = mazeResultData.Replace("\\\"", "\"");

        // JSON配列をラップしてパース
        var mazeDataList = JsonUtility.FromJson<MazeDataForJsonList>(decodedMazeJsonString);

        // エスケープ文字を正常なJSONに変換
        string decodedSeasonJsonString = seasonResultData.Replace("\\\"", "\"");

        // JSON配列をラップしてパース
        var seasonDataList = JsonUtility.FromJson<SeasonDataList>(decodedSeasonJsonString);

        int redBrickClearLevel = InternalData.GetMazeClearLevel(MazeTerrain.RedBrick);
        int whiteBrickClearLevel = InternalData.GetMazeClearLevel(MazeTerrain.WhiteBrick);
        int skyClearLevel = InternalData.GetMazeClearLevel(MazeTerrain.Sky);
        int grassClearLevel = InternalData.GetMazeClearLevel(MazeTerrain.Grass);

        // サーバー時間を取得する
        ServerTimeApi.GetServerNowTime((isSuccess, nowTime, beforeTime) =>
        {
            if (!isSuccess)
            {
                // エラー時
                callback.Invoke(false, null, -1);
                return;
            }
            // 成功時
            foreach (var seasonData in seasonDataList.SeasonData)
            {
                var seasonStartDateString = seasonData.start_date.Split(" ")[0];
                var seasonEndDateString = seasonData.end_date.Split(" ")[0];

                DateTime seasonStartDate = DateTime.ParseExact(seasonStartDateString, SEASON_FORMAT, CultureInfo.InvariantCulture);
                DateTime seasonEndDate = DateTime.ParseExact(seasonEndDateString, SEASON_FORMAT, CultureInfo.InvariantCulture);

                if (seasonStartDate <= nowTime && nowTime <= seasonEndDate)
                {
                    // シーズン中の場合、返却する
                    ReturnProcess(mazeDataList, redBrickClearLevel, whiteBrickClearLevel, skyClearLevel, grassClearLevel, seasonData.season);
                    return;
                }
            }

            callback.Invoke(false, null, -1);
        });
    }

    private static void OnError(PlayFabError error)
    {
        Debug.LogError("Failed to retrieve title data: " + error.GenerateErrorReport());
        callback.Invoke(false, null, -1);
    }

    /// <summary>
    /// 返却処理
    /// </summary>
    /// <param name="mazeDataList"></param>
    /// <param name="redBrickClearLevel"></param>
    /// <param name="whiteBrickClearLevel"></param>
    /// <param name="season"></param>
    private static void ReturnProcess(MazeDataForJsonList mazeDataList, int redBrickClearLevel, int whiteBrickClearLevel, int skyClearLevel, int grassClearLevel,int season)
    {
        List<MazeData> returnMazeData = new List<MazeData>();
        // 迷路データを追加
        foreach (var mazeData in mazeDataList.MazeData)
        {
            switch (mazeData.terrain)
            {
                case "Red_Brick":
                    bool isOpenRedBrick = mazeData.level_number <= (redBrickClearLevel + 1);
                    returnMazeData.Add(new MazeData(mazeData.id, mazeData.level_number, mazeData.scene_name, MazeTerrain.RedBrick, mazeData.exp, mazeData.full_screen_max_count, isOpenRedBrick, mazeData.open_condition, null));
                    break;
                case "White_Brick":
                    bool isOpenWhiteBrick = mazeData.level_number <= (whiteBrickClearLevel + 1);
                    returnMazeData.Add(new MazeData(mazeData.id, mazeData.level_number, mazeData.scene_name, MazeTerrain.WhiteBrick, mazeData.exp, mazeData.full_screen_max_count, isOpenWhiteBrick, mazeData.open_condition, null));
                    break;
                case "Sky":
                    bool isOpenSky = mazeData.level_number <= (skyClearLevel + 1);
                    returnMazeData.Add(new MazeData(mazeData.id, mazeData.level_number, mazeData.scene_name, MazeTerrain.Sky, mazeData.exp, mazeData.full_screen_max_count, isOpenSky, mazeData.open_condition, null));
                    break;
                case "Grass":
                    bool isOpenGrass = mazeData.level_number <= (grassClearLevel + 1);
                    returnMazeData.Add(new MazeData(mazeData.id, mazeData.level_number, mazeData.scene_name, MazeTerrain.Grass, mazeData.exp, mazeData.full_screen_max_count, isOpenGrass, mazeData.open_condition, null));
                    break;
                case "Season":
                    if (season < mazeData.level_number)
                    {
                        // シーズン以上の場合迷路データに含めない
                        break;
                    }
                    switch (mazeData.level_number)
                    {
                        case 1:
                            // シーズン1の場合
                            bool isOpenSeason1 = whiteBrickClearLevel >= 8 && whiteBrickClearLevel >= 8;

                            returnMazeData.Add(new MazeData(mazeData.id, mazeData.level_number, mazeData.scene_name, MazeTerrain.Season, mazeData.exp, mazeData.full_screen_max_count, isOpenSeason1, mazeData.open_condition, mazeData.ranking_Rewards));
                            break;
                        case 2:
                            // シーズン2の場合
                            // TODO:: 適当なデータで作成しているので本実装をする
                            bool isOpenSeason2 = whiteBrickClearLevel >= 8 && whiteBrickClearLevel >= 8;

                            returnMazeData.Add(new MazeData(mazeData.id, mazeData.level_number, mazeData.scene_name, MazeTerrain.Season, mazeData.exp, mazeData.full_screen_max_count, isOpenSeason2, mazeData.open_condition, mazeData.ranking_Rewards));
                            break;
                        default:
                            break;
                    }
                    break;
                default:
                    break;
            }
        }

        // 返却
        callback.Invoke(true, returnMazeData, season);
    }
}
