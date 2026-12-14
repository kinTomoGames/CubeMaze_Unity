using System;
using System.Collections.Generic;
using PlayFab;
using PlayFab.ClientModels;
using UnityEngine;

namespace Menu
{
    public class PlayBgmSettingApi
    {
        private const string PLAY_BGM_SETtING_KEY = "IsBgmPlay";

        /// <summary>
        /// BGM再生の設定保存
        /// </summary>
        /// <param name="isPlayBgm"></param>
        public static void SavePlayBgmSetting(bool isPlayBgm, Action<bool> callback)
        {
            var request = new UpdateUserDataRequest()
            {
                Data = new Dictionary<string, string>
            {
                { PLAY_BGM_SETtING_KEY, isPlayBgm.ToString() }
                },
                Permission = UserDataPermission.Private
            };

            PlayFabClientAPI.UpdateUserData(request, result =>
            {
                // 成功時
                Debug.Log("Success SavePlayBgmSetting");
                callback.Invoke(true);
            }, error =>
            {
                // エラー時
                Debug.LogError("Failed SavePlayBgmSetting statusCode:" + error.HttpCode + " errorMessage:" + error.GenerateErrorReport());
                callback.Invoke(false);
            });
        }
    }
}
