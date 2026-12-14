using System;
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
                var list = TitleJson.Read<NotificationDataList>(result?.Data, "NotificationData");
                callback(list?.NotificationData != null && !list.NotificationData.Contains(null), list);
            }, error =>
            {
                callback.Invoke(false, new NotificationDataList());
            });
        }
    }
}
