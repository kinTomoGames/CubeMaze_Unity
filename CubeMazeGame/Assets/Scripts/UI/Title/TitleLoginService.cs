using System;
using PlayFab;
using PlayFab.ClientModels;
using UnityEngine;

namespace Title
{
    public class TitleLoginService
    {
        public void LoginWithCustomId(string customId, bool createAccount, Action<LoginResult> onSuccess, Action<PlayFabError> onError)
        {
            PlayFabSettings.TitleId = Debug.isDebugBuild ? "56BCD" : "C4DA2";

            var param = new GetPlayerCombinedInfoRequestParams()
            {
                GetUserData = true,
                GetTitleData = true
            };

            var request = new LoginWithCustomIDRequest
            {
                CustomId = customId,
                CreateAccount = createAccount,
                InfoRequestParameters = param
            };

            PlayFabClientAPI.LoginWithCustomID(request, onSuccess, onError);
        }
    }
}
