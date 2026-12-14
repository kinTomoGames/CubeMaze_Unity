using System;
using System.Collections.Generic;
using Data;
using PlayFab;
using PlayFab.ClientModels;

namespace Api
{
    public class RankingApiClient
    {
        private static Action<bool> updateRankingCallback;

        private static Action<bool, List<PlayerLeaderboardEntry>> getRankingCallback;

        /// <summary>
        /// ランキング更新
        /// </summary>
        /// <param name="terrain">迷路地形</param>
        /// <param name="mazeLeval">迷路レベル</param>
        /// <param name="clearTimerMinutes">分</param>
        /// <param name="clearTimerSeconds">秒</param>
        /// <param name="clearTimerMilliseconds">ミリ秒</param>
        public static void UpdateRanking(MazeTerrain terrain, int mazeLeval, int clearTimerMinutes, int clearTimerSeconds, int clearTimerMilliseconds, Action<bool> callback)
        {
            updateRankingCallback = callback;

            // ランキング名を取得する
            var rankingName = GetRankingName(terrain, mazeLeval);

            // 昇順にするためタイムではなく一旦スコアにしてランキングを送信するため計算
            int score = GetScoreFromTimer(clearTimerMinutes, clearTimerSeconds, clearTimerMilliseconds);

            // リクエストパラメータを作成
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
            PlayFabClientAPI.UpdatePlayerStatistics(request, OnSuccessUpdateRanking, OnErrorUpdateRanking);
        }

        /// <summary>
        /// ランキング更新API成功時
        /// </summary>
        /// <param name="result"></param>
        private static void OnSuccessUpdateRanking(UpdatePlayerStatisticsResult result)
        {
            updateRankingCallback.Invoke(true);
        }

        /// <summary>
        /// ランキング更新APIエラー時
        /// </summary>
        /// <param name="error"></param>
        private static void OnErrorUpdateRanking(PlayFabError error)
        {
            updateRankingCallback.Invoke(false);
        }

        public static void GetMyRanking(MazeTerrain terrain, int mazeLeval, int startPosition, int maxResultCount, Action<bool, int, string, int> callback)
        {
            var playerName = InternalData.GetPlayerName();

            GetRanking(terrain, mazeLeval, startPosition, maxResultCount, (isSuccess, dataList) =>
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
        /// <param name="mazeLeval"></param>
        public static void GetRanking(MazeTerrain terrain, int mazeLeval, int startPosition, int maxResultCount, Action<bool, List<PlayerLeaderboardEntry>> callback)
        {
            getRankingCallback = callback;

            // ランキング名を取得
            var rankingName = GetRankingName(terrain, mazeLeval);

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
            PlayFabClientAPI.GetLeaderboard(request, OnSuccessGetRanking, OnErrorGetRanking);
        }

        /// <summary>
        /// ランキング取得API成功時
        /// </summary>
        /// <param name="result"></param>
        private static void OnSuccessGetRanking(GetLeaderboardResult result)
        {
            getRankingCallback.Invoke(true, result.Leaderboard);
        }

        /// <summary>
        /// ランキング取得APIエラー時
        /// </summary>
        /// <param name="error"></param>
        private static void OnErrorGetRanking(PlayFabError error)
        {
            getRankingCallback.Invoke(false, new List<PlayerLeaderboardEntry>());
        }

        /// <summary>
        /// ランキング名を取得
        /// </summary>
        /// <param name="terrain"></param>
        /// <param name="mazeLeval"></param>
        /// <returns></returns>
        private static string GetRankingName(MazeTerrain terrain, int mazeLeval)
        {
            if (terrain == MazeTerrain.Season)
            {
                // シーズンの場合
                return string.Format("{0}_{1}", terrain.ToString(), mazeLeval);
            }
            return string.Format("{0}_Level{1}", terrain.ToString(), mazeLeval);
        }


        /// <summary>
        /// タイマータイムからスコアを計算
        /// </summary>
        /// <param name="clearTimerMinutes"></param>
        /// <param name="clearTimerSeconds"></param>
        /// <param name="clearTimerMilliseconds"></param>
        /// <returns></returns>
        private static int GetScoreFromTimer(int clearTimerMinutes, int clearTimerSeconds, int clearTimerMilliseconds)
        {
            // 一旦stringでスコアをフォーマット
            string scoreString = string.Format("{0}{1:D2}{2:D2}", clearTimerMinutes, clearTimerSeconds, clearTimerMilliseconds);

            // 昇順のため、スコアに-1にして返却
            return int.Parse(scoreString) * (-1);
        }
    }
}
