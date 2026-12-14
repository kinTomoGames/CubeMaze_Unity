using System;
using API;
using Data;

namespace Header
{
    public sealed class HeaderModel
    {
        // シーズンを取得する
        private readonly SeasonStamina.SeasonStaminaStore store = new SeasonStamina.SeasonStaminaStore();
        public int Stamina => store.Cached;
        public void Refresh(Action<bool, int> done) => new SeasonStamina.SeasonStaminaService(store).Refresh(done);

        public void GetSeason(Action<bool, SeasonData> callback)
        {
            SeasonApi.GetSeason((isSuccess, seasonDataList, seasonData) =>
            {
                if (isSuccess) InternalData.SaveNowSeason(seasonData.season);
                callback(isSuccess, seasonData);
            });
        }

        public string GetPlayerName()
        {
            return InternalData.GetPlayerName();
        }

        public int GetPlayerLevel()
        {
            return InternalData.GetPlayerLevel();
        }
    }
}
