using System;
using PlayFab;
using PlayFab.ClientModels;

namespace API
{
    public static class AccountDeleteApi
    {
        public static void AccountDelete(Action<bool> callback)
        {
            var request = new ExecuteCloudScriptRequest
            {
                FunctionName = "deletePlayerAccount",
                FunctionParameter = new { },
                GeneratePlayStreamEvent = true
            };
            PlayFabClientAPI.ExecuteCloudScript(request,
                result => callback(result != null && result.Error == null),
                _ => callback(false));
        }
    }
}
