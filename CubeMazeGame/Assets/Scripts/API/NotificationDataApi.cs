using System;
using System.Collections;
using System.Collections.Generic;
using Data;
using PlayFab;
using PlayFab.ClientModels;
using UnityEngine;

namespace Menu
{
    public class NotificationDataApi
    {
        /// <summary>
        /// 通知データを取得する
        /// </summary>
        /// <param name="callback"></param>
        public static void GetNotificationData(Action<bool, NotificationDataList> callback)
        {
            var request = new GetTitleDataRequest()
            {
                Keys = new List<string> { "NotificationData" }
            };

            // 通知データを取得する
            PlayFabClientAPI.GetTitleData(request, result =>
            {
                Debug.Log("Success GetNotificationData");
                var notificationResultData = result.Data["NotificationData"];

                // エスケープ文字を正常なJSONに変換
                string decodedJsonString = notificationResultData.Replace("\\\"", "\"");

                // JSON配列をラップしてパース
                var notificationDataList = JsonUtility.FromJson<NotificationDataList>(decodedJsonString);

                callback.Invoke(true, notificationDataList);
            }, error =>
            {
                Debug.LogError("Failed GetNotificationData statusCode:" + error.HttpStatus + " errorMessage:" + error.GenerateErrorReport());
                callback.Invoke(false, new NotificationDataList());
            });
        }
    }
}
