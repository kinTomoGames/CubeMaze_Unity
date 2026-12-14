using System.Collections.Generic;
using PlayFab.ClientModels;
using PlayFab;
using System;

namespace Api
{
    public class ResultApiClient
    {
        /// <summary>
        /// リザルトから情報を更新する
        /// </summary>
        /// <param name="updateExp">更新後の経験値</param>
        public static void UpdateResult(ClearResult clear, Action<bool> callback)
        {
            var request = new UpdateUserDataRequest
            {
                Permission = UserDataPermission.Public,
                Data = clear.ToUserData()
            };

            PlayFabClientAPI.UpdateUserData(request, result =>
            {
                callback.Invoke(true);
            }, error =>
            {
                callback.Invoke(false);
            });
        }
    }
}
