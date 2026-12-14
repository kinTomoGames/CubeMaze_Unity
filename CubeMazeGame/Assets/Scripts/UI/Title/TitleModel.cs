using PlayFab;
using PlayFab.ClientModels;
using UnityEngine;
using System;
using UnityEngine.Events;
using MasterData;

namespace Title
{
    public class TitleModel : MonoBehaviour
    {
        private bool isCreateAccount;
        private string customId;

        private UnityAction<bool> callback;
        private string registerPlayerName;

        private TitleLoginService loginService;
        private TitleUserDataStore dataStore;
        private TitleAdMobSettings adMobSettings;
        private TitleMazeProgressService mazeProgressService;
        private TitlePlayerProfileService playerProfileService;

        private void Awake()
        {
            dataStore = new TitleUserDataStore();
            loginService = new TitleLoginService();
            adMobSettings = new TitleAdMobSettings(dataStore);
            mazeProgressService = new TitleMazeProgressService(dataStore);
            playerProfileService = new TitlePlayerProfileService(dataStore);
        }

        public void LoginApiProcess(UnityAction<bool> action, string registerPlayerName = null)
        {
            callback = action;
            this.registerPlayerName = registerPlayerName;

            customId = LoadCustomID();

            loginService.LoginWithCustomId(customId, isCreateAccount, OnSuccessLogin, OnErrorLogin);
        }

        private void OnSuccessLogin(LoginResult result)
        {
            if (isCreateAccount && !result.NewlyCreated)
            {
                Debug.LogWarning("CustomId already used:" + customId);
                LoginApiProcess(callback, registerPlayerName);
                return;
            }

            MasterDataManager.instance.SetMasterData(result);
            adMobSettings.Apply(result);

            if (result.NewlyCreated)
            {
                Debug.Log("Create Success");
                SaveCustomID();
                SavePlayFabId(result.PlayFabId);
                playerProfileService.SetPlayerName(registerPlayerName, callback);
            }
            else
            {
                Debug.Log("Login Success");

                SaveUserDataFromLogin(result);
                callback.Invoke(true);
            }
        }

        private void OnErrorLogin(PlayFabError error)
        {
            Debug.LogError("Login Error Statas Code:" + error.Error);
            Debug.LogError("Login Error:" + error.GenerateErrorReport());
            callback.Invoke(false);
        }

        private string LoadCustomID()
        {
            string id = dataStore.LoadCustomId();
            isCreateAccount = string.IsNullOrEmpty(id);

            if (isCreateAccount)
            {
                return dataStore.CreateCustomId();
            }

            return id;
        }

        private void SaveCustomID()
        {
            dataStore.SaveCustomId(customId);
        }

        private void SavePlayFabId(string playFabId)
        {
            dataStore.SavePlayFabId(playFabId);
        }

        public bool IsCreateAccount()
        {
            string id = dataStore.LoadCustomId();
            return string.IsNullOrEmpty(id);
        }

        private void SaveUserDataFromLogin(LoginResult result)
        {
            var userData = result.InfoResultPayload.UserData;
            var titleData = result.InfoResultPayload.TitleData;

            if (userData != null)
            {
                if (userData.TryGetValue("Name", out UserDataRecord name))
                {
                    dataStore.SavePlayerName(name.Value);
                }
                if (userData.TryGetValue("Level", out UserDataRecord level))
                {
                    dataStore.SavePlayerLevel(int.Parse(level.Value));
                }
                if (userData.TryGetValue("Exp", out UserDataRecord exp))
                {
                    dataStore.SavePlayerExp(int.Parse(exp.Value));
                }
                if (userData.TryGetValue("UseCharacter", out UserDataRecord useCharacter))
                {
                    dataStore.SaveUseCharacter(useCharacter.Value);
                }
                if (userData.TryGetValue("SeasonStamina", out UserDataRecord seasonStamina))
                {
                    dataStore.SaveNowSeasonStamina(int.Parse(seasonStamina.Value));
                }
                if (userData.TryGetValue("IsBgmPlay", out UserDataRecord isBgmPlay))
                {
                    dataStore.SaveIsBgmPlay(bool.Parse(isBgmPlay.Value));
                }
            }

            mazeProgressService.SaveMazeClearLevel(userData);
            mazeProgressService.SaveMazeClearCount(titleData, userData);
        }
    }
}
