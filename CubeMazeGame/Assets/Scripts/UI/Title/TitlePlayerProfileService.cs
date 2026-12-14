using System.Collections.Generic;
using PlayFab;
using PlayFab.ClientModels;
using UnityEngine;
using API;
using UnityEngine.Events;

namespace Title
{
    public class TitlePlayerProfileService
    {
        private readonly TitleUserDataStore dataStore;

        public TitlePlayerProfileService(TitleUserDataStore dataStore)
        {
            this.dataStore = dataStore;
        }

        public void SetPlayerName(string registerPlayerName, UnityAction<bool> callback)
        {
            if (string.IsNullOrEmpty(registerPlayerName))
            {
                callback?.Invoke(true);
                return;
            }

            var request = new UpdateUserDataRequest()
            {
                Data = new Dictionary<string, string>
                {
                    { "Name", registerPlayerName },
                    { "Level", "1" },
                    { "Exp" , "0" },
                    { "UseCharacter", "Gray" },
                    { "SeasonStamina", "3" },
                    { "IsBgmPlay", "true" }
                },
                Permission = UserDataPermission.Public
            };

            PlayFabClientAPI.UpdateUserData(
                request,
                result => OnSuccessSetPlayerName(registerPlayerName, callback),
                error => OnErrorSetPlayerName(error, callback)
            );
        }

        private void OnSuccessSetPlayerName(string registerPlayerName, UnityAction<bool> callback)
        {
            Debug.Log("Success SetPlayerName");
            dataStore.SavePlayerName(registerPlayerName);
            dataStore.SavePlayerLevel(1);
            dataStore.SavePlayerExp(0);
            dataStore.SaveUseCharacter("Gray");
            dataStore.SaveNowSeasonStamina(3);
            dataStore.SaveIsBgmPlay(true);

            var request = new UpdateUserTitleDisplayNameRequest
            {
                DisplayName = registerPlayerName
            };

            PlayFabClientAPI.UpdateUserTitleDisplayName(
                request,
                result => RegisterDefaultCharacters(callback),
                error => OnErrorSetDisplayPlayerName(error, callback)
            );
        }

        private void OnErrorSetPlayerName(PlayFabError error, UnityAction<bool> callback)
        {
            Debug.LogError("Error SetPlayerName Statas Code:" + error.Error);
            Debug.LogError("Error SetPlayerName:" + error.GenerateErrorReport());
            callback?.Invoke(false);
        }

        private void OnErrorSetDisplayPlayerName(PlayFabError error, UnityAction<bool> callback)
        {
            Debug.LogError("Error SetDisplayPlayerName Statas Code:" + error.Error);
            Debug.LogError("Error SetDisplayPlayerName:" + error.GenerateErrorReport());
            callback?.Invoke(false);
        }

        private void RegisterDefaultCharacters(UnityAction<bool> callback)
        {
            CharacterApi.RegisterCharacter("Main", "Gray_Character", isSuccess =>
            {
                if (!isSuccess)
                {
                    callback?.Invoke(false);
                    return;
                }

                CharacterApi.RegisterCharacter("Main", "Black_Character", isSuccess2 =>
                {
                    callback?.Invoke(isSuccess2);
                });
            });
        }
    }
}
