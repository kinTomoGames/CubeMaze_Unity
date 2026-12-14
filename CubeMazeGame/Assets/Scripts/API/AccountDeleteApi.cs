using System.Collections;
using System.Collections.Generic;
using PlayFab.ClientModels;
using PlayFab;
using UnityEngine;
using System;

namespace API
{
    public class AccountDeleteApi
    {
        public static void AccountDelete(Action<bool> callback)
        {
            var request = new ExecuteCloudScriptRequest
            {
                FunctionName = "deletePlayerAccount", // CloudScript の関数名
                FunctionParameter = new { }, // 特に引数は不要
                GeneratePlayStreamEvent = true // PlayStream イベントを発生させるか
            };

            PlayFabClientAPI.ExecuteCloudScript(request, result =>
            {
                Debug.Log("Success AccountDelete");
                callback.Invoke(true);
            }, 
            error =>
            {
                Debug.Log("Failed AccountDelete statusCode:" + error.HttpCode + " errorMessage:" + error.GenerateErrorReport());
                callback.Invoke(false);
            });
        }
    }
}
