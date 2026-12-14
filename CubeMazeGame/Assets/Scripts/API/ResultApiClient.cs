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
        public static void UpdateResult(int updateExp, int updateLevel, bool isUpdateLevel, string clearLevelKey, int clearLevel, string clearLevelCountKey, int clearLevelCount, bool isMaxClearLevel, Action<bool> callback)
        {
            var request = new UpdateUserDataRequest();

            request.Permission = UserDataPermission.Public;

            var requestData = new Dictionary<string, string>();
            requestData.Add("Exp", updateExp.ToString());
            requestData.Add(clearLevelCountKey, clearLevelCount.ToString());

            if (isUpdateLevel)
            {
                requestData.Add("Level", updateLevel.ToString());
            }

            if (isMaxClearLevel)
            {
                requestData.Add(clearLevelKey, clearLevel.ToString());
            }

            request.Data = requestData;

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
