using System;
using System.Collections.Generic;
using System.Linq;
using Data;
using PlayFab;
using PlayFab.ClientModels;

namespace Api
{
    public class RankingApiClient
    {
        public const int PageSize = 100;

        public static void ReadProfile(string id, Action<int, string> done)
        {
            PlayFabClientAPI.GetUserData(new GetUserDataRequest
            {
                PlayFabId = id,
                Keys = new List<string> { "Level", "UseCharacter" }
            }, result =>
            {
                int level = 0;
                string character = "";
                var data = result?.Data;
                if (data != null && data.TryGetValue("Level", out var value))
                    int.TryParse(value?.Value, out level);
                if (data != null && data.TryGetValue("UseCharacter", out var name))
                    character = name?.Value ?? "";
                done(level, character);
            }, _ => done(1, ""));
        }

        public static void UpdateRanking(MazeTerrain terrain, int mazeLevel, ClearTime time, Action<bool> callback)
        {
            var rankingName = GetRankingName(terrain, mazeLevel);
            int score = time.Score;
            var request = new UpdatePlayerStatisticsRequest
            {
                Statistics = new List<StatisticUpdate>
                {
                    new StatisticUpdate
                    {
                        StatisticName = rankingName,
                        Value = score
                    }
                }
            };

            // ランキングAPIリクエスト
            PlayFabClientAPI.UpdatePlayerStatistics(request, _ => callback(true), _ => callback(false));
        }

        public static void GetMyRanking(MazeTerrain terrain, int mazeLevel, int startPosition, int maxResultCount, Action<bool, int, string, int> callback)
        {
            var playerName = InternalData.GetPlayerName();

            GetRanking(terrain, mazeLevel, startPosition, maxResultCount, (isSuccess, dataList) =>
            {
                if (!isSuccess)
                {
                    // エラー時
                    callback.Invoke(false, -1, "", 0);
                    return;
                }
                // 成功時

                // 自分のランキングを検索する
                foreach(var data in dataList)
                {
                    if (data.DisplayName == playerName)
                    {
                        // 自分のランキングの場合、返却
                        callback.Invoke(true, data.Position + 1, data.DisplayName, data.StatValue);
                        return;
                    }
                }

                // ランキングにない場合
                callback.Invoke(true, -1, "", 0);
            });
        }

        /// <summary>
        /// ランキングを取得する
        /// </summary>
        /// <param name="terrain"></param>
        /// <param name="mazeLevel"></param>
        public static void GetRanking(MazeTerrain terrain, int mazeLevel, int startPosition, int maxResultCount, Action<bool, List<PlayerLeaderboardEntry>> callback)
        {

            // ランキング名を取得
            var rankingName = GetRankingName(terrain, mazeLevel);

            // リクエストパラメータを
            var request = new GetLeaderboardRequest
            {
                // 統計情報名の指定（LeaderBoards(Legace)で設定した名前）
                StatisticName = rankingName,
                // 何位以降のランキングを取得するか指定する
                StartPosition = startPosition,
                // 何件分のランキングデータを取得するか指定する
                MaxResultsCount = maxResultCount
            };

            // ランキング取得リクエスト
            PlayFabClientAPI.GetLeaderboard(request,
                result => callback(result?.Leaderboard != null && !result.Leaderboard.Exists(row => string.IsNullOrEmpty(row?.PlayFabId)), result?.Leaderboard),
                error =>
                {
                    // 新規コースは最初の記録が登録されるまで統計が存在しない場合がある。
                    bool empty = MazeRules.LocalCourses.Contains(terrain) &&
                        (error.Error == PlayFabErrorCode.StatisticNotFound || error.Error == PlayFabErrorCode.LeaderboardNotFound);
                    callback(empty, empty ? new List<PlayerLeaderboardEntry>() : null);
                });
        }

        private static string GetRankingName(MazeTerrain terrain, int mazeLevel)
        {
            if (terrain == MazeTerrain.Season)
            {
                // シーズンの場合
                return string.Format("{0}_{1}", terrain.ToString(), mazeLevel);
            }
            return string.Format("{0}_Level{1}", terrain.ToString(), mazeLevel);
        }

    }
}
