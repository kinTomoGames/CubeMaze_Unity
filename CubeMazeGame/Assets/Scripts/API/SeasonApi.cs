using System;
using System.Collections.Generic;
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
                var seasons = TitleJson.Read<SeasonDataList>(result?.Data, SEASON_KEY);
                if (seasons?.SeasonData == null)
                {
                    callback(false, null, null);
                    return;
                }
                ServerTimeApi.GetServerNowTime((ok, now, _) =>
                {
                    var active = ok ? MazeRules.ActiveSeason(seasons, now) : null;
                    callback(active != null, active == null ? null : seasons, active);
                });
            }, error =>
            {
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
                    if (!int.TryParse(result.Data[SEASON_STAMINA_KEY]?.Value, out seasonStamina) || seasonStamina < 0)
                    {
                        callback(false, -1);
                        return;
                    }
                }

                callback.Invoke(true, seasonStamina);
            }, error =>
            {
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
                callback.Invoke(false);
            });
        }
    }
}
