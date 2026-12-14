using PlayFab.ClientModels;
using System;
using UnityEngine.Events;
using MasterData;

namespace Title
{
    public sealed class TitleModel
    {
        private readonly TitleLoginService loginService;
        private readonly TitleUserDataStore dataStore;
        private readonly TitleAdMobSettings adMobSettings;
        private readonly TitleMazeProgressService mazeProgressService;
        private readonly TitlePlayerProfileService playerProfileService;

        public TitleModel()
        {
            dataStore = new TitleUserDataStore();
            loginService = new TitleLoginService();
            adMobSettings = new TitleAdMobSettings(dataStore);
            mazeProgressService = new TitleMazeProgressService(dataStore);
            playerProfileService = new TitlePlayerProfileService(dataStore);
        }

        public void LoginApiProcess(UnityAction<bool> action, string registerPlayerName = null, int attemptsLeft = 3)
        {
            string id = dataStore.LoadCustomId();
            bool create = string.IsNullOrEmpty(id);
            if (create) id = dataStore.CreateCustomId();

            loginService.LoginWithCustomId(id, create, result =>
            {
                if (result?.InfoResultPayload?.TitleData == null || MasterDataManager.instance == null)
                {
                    action(false);
                    return;
                }
                if (create && !result.NewlyCreated)
                {
                    if (attemptsLeft > 1) LoginApiProcess(action, registerPlayerName, attemptsLeft - 1);
                    else action(false);
                    return;
                }
                MasterDataManager.instance.SetMasterData(result);
                adMobSettings.Apply(result);
                if (result.NewlyCreated)
                {
                    dataStore.SaveCustomId(id);
                    dataStore.SavePlayFabId(result.PlayFabId);
                    playerProfileService.SetPlayerName(registerPlayerName, action);
                    return;
                }
                SaveUserDataFromLogin(result);
                action(true);
            }, _ => action(false));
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
                if (userData.TryGetValue("Name", out UserDataRecord name) && name?.Value != null)
                {
                    dataStore.SavePlayerName(name.Value);
                }
                if (userData.TryGetValue("Level", out UserDataRecord level) && int.TryParse(level?.Value, out var levelValue))
                {
                    dataStore.SavePlayerLevel(levelValue);
                }
                if (userData.TryGetValue("Exp", out UserDataRecord exp) && int.TryParse(exp?.Value, out var expValue))
                {
                    dataStore.SavePlayerExp(expValue);
                }
                if (userData.TryGetValue("UseCharacter", out UserDataRecord useCharacter) && useCharacter?.Value != null)
                {
                    dataStore.SaveUseCharacter(useCharacter.Value);
                }
                if (userData.TryGetValue("SeasonStamina", out UserDataRecord seasonStamina) && int.TryParse(seasonStamina?.Value, out var seasonStaminaValue))
                {
                    dataStore.SaveNowSeasonStamina(seasonStaminaValue);
                }
                if (userData.TryGetValue("IsBgmPlay", out UserDataRecord isBgmPlay) && bool.TryParse(isBgmPlay?.Value, out var isBgmPlayValue))
                {
                    dataStore.SaveIsBgmPlay(isBgmPlayValue);
                }
            }

            mazeProgressService.SaveMazeClearLevel(userData);
            mazeProgressService.SaveMazeClearCount(titleData, userData);
        }
    }
}
