using System;
using System.Collections.Generic;
using Data;
using PlayFab;
using PlayFab.ClientModels;

namespace Api
{
    public struct MazeClearLevel
    {
        public string key;
        public int level;

        public MazeClearLevel(string key, int level)
        {
            this.key = key;
            this.level = level;
        }
    }

    /// <summary>
    /// 迷路のクリアレベルを取得するAPIクライアント
    /// (現在は使用していない)
    /// </summary>
    public class MazeClearApiClient
    {
        public static void GetUserClearLevelFromTerrain(string playFabId, Action<bool, List<MazeClearLevel>> callback)
        {
            var clearLevelKeyList = new List<string>();
            foreach (MazeTerrain terrain in Enum.GetValues(typeof(MazeTerrain)))
            {
                clearLevelKeyList.Add(MazeRules.LevelKey(terrain));
            }

            var request = new GetUserDataRequest
            {
                PlayFabId = playFabId,
                Keys = clearLevelKeyList // 必要なキーを指定
            };

            PlayFabClientAPI.GetUserData(request, result =>
            {
                int clearLevel;
                List<MazeClearLevel> mazeClearLevelList = new List<MazeClearLevel>();

                foreach (var key in clearLevelKeyList)
                {
                    // 成功時
                    if (result.Data != null && result.Data.ContainsKey(key))
                    {
                        // クリアレベルがある場合
                        if (!int.TryParse(result.Data[key]?.Value, out clearLevel)) { callback(false, null); return; }
                    }
                    else
                    {
                        // クリアレベルがない場合
                        clearLevel = 1;
                    }

                    mazeClearLevelList.Add(new MazeClearLevel(key, clearLevel));
                }

                callback.Invoke(true, mazeClearLevelList);
            }, Error =>
            {
                //エラー時
                callback.Invoke(false, new List<MazeClearLevel>());
            });
        }
    }
}
