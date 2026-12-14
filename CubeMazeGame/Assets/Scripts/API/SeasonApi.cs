using System;
using System.Collections.Generic;
using System.Globalization;
using Data;
using PlayFab;
using PlayFab.ClientModels;
using UnityEngine;

namespace API
{
    public class SeasonApi
    {
        private const string SEASON_STAMINA_KEY = "SeasonStamina";
        private const string SEASON_KEY = "Season";
        private const string SEASON_FORMAT = "yyyy/MM/dd";

        /// <summary>
        /// シーズンの取得
        /// </summary>
        /// <param name="callback"></param>
        public static void GetSeason(Action<bool, SeasonDataList, SeasonData> callback)
        {
            var request = new GetTitleDataRequest()
            {
                Keys = new List<string>{ SEASON_KEY }
            };

            PlayFabClientAPI.GetTitleData(request, result =>
            {
                Debug.Log("Success GetSeason");
                var seasonResultData = result.Data[SEASON_KEY];

                Debug.Log("season:" + seasonResultData);

                // エスケープ文字を正常なJSONに変換
                string decodedJsonString = seasonResultData.Replace("\\\"", "\"");

                // JSON配列をラップしてパース
                var seasonDataList = JsonUtility.FromJson<SeasonDataList>(decodedJsonString);

                // サーバー時間を取得する
                ServerTimeApi.GetServerNowTime((isSuccess, nowTime, beforeTime) =>
                {
                    if (!isSuccess)
                    {
                        // エラー時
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
                            // シーズン中の場合
                            callback.Invoke(true, seasonDataList, seasonData);
                            return;
                        }
                    }

                    callback.Invoke(false, null, null);
                });
            },error =>
            {
                Debug.LogError("Failed GetSeason statusCode:" + error.HttpCode + " errorMessage:" + error.GenerateErrorReport());
                callback.Invoke(false, null, null);
            });
        }

        /// <summary>
        /// シーズンスタミナを取得する
        /// </summary>
        public static void GetSeasonStamina(Action<bool, int> callback)
        {
            var request = new GetUserDataRequest
            {
                PlayFabId = InternalData.GetPlayFabId(),
                Keys = new List<string> { SEASON_STAMINA_KEY } // シーズンスタミナを指定
            };

            PlayFabClientAPI.GetUserData(request, result =>
            {
                Debug.Log("Success GetSeasonStamina");
                int seasonStamina = 0;
                if (result.Data != null && result.Data.ContainsKey(SEASON_STAMINA_KEY))
                {
                    // シーズンスタミナを取得する
                    seasonStamina = int.Parse(result.Data[SEASON_STAMINA_KEY].Value);
                }

                callback.Invoke(true, seasonStamina);
            }, error =>
            {
                Debug.Log("Failed GetSeasonStamina statusCode:" + error.HttpCode + " errorMessage:" + error.GenerateErrorReport());
                callback.Invoke(false, -1);
            });
        }

        /// <summary>
        /// シーズンスタミナを保存する
        /// </summary>
        public static void SaveSeasonStamina(int stamina, Action<bool> callback)
        {
            var request = new UpdateUserDataRequest()
            {
                Data = new Dictionary<string, string>
            {
                { SEASON_STAMINA_KEY, stamina.ToString() }
                },
                Permission = UserDataPermission.Private
            };

            PlayFabClientAPI.UpdateUserData(request, result =>
            {
                Debug.Log("Success SaveSeasonStamina");
                callback.Invoke(true);
            }, error =>
            {
                // エラー時
                Debug.LogError("Failed SaveSeasonStamina statusCode:" + error.HttpCode + " errorMessage:" + error.GenerateErrorReport());
                callback.Invoke(false);
            });
        }
    }
}
