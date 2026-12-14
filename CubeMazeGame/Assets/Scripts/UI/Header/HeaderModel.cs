using PlayFab.ClientModels;
using PlayFab;
using UnityEngine;
using System;
using API;
using Data;

namespace Header
{
    public class HeaderModel : MonoBehaviour
    {
        // シーズンを取得する
        public void GetSeason(Action<bool, SeasonData> callback)
        {
            SeasonApi.GetSeason((isSuccess, seasonDataList, seasonData) =>
            {
                callback.Invoke(isSuccess, seasonData);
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
