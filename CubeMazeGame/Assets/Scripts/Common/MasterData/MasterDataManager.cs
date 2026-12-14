using System;
using System.Collections.Generic;
using PlayFab.ClientModels;
using UnityEngine;

namespace MasterData
{
    [Serializable]
    public class MasterData
    {
        public Dictionary<int, int> LevelMasterDataDictionary;
    }

    [Serializable]
    public class LevelMasterDataList
    {
        public List<DataItem> LevelMasterData;
    }

    [Serializable]
    public class DataItem
    {
        public int level;
        public int max_exp;
    }

    /// <summary>
    /// マスターデータ管理クラス
    /// </summary>
    public class MasterDataManager : MonoBehaviour
    {
        // シングルトンインスタンス
        public static MasterDataManager instance { get; private set; }

        public MasterData masterData { get; private set; }

        private void Awake()
        {
            // シングルトンの設定
            if (instance == null)
            {
                instance = this;

                masterData = new MasterData
                {
                    LevelMasterDataDictionary = new Dictionary<int, int>()
                };

                DontDestroyOnLoad(this.gameObject); // シーン遷移しても破棄されない
            }
            else
            {
                Destroy(this.gameObject);
            }
        }

        public void SetMasterData(LoginResult result)
        {
            var levels = TitleJson.Read<LevelMasterDataList>(result?.InfoResultPayload?.TitleData, "LevelMasterData");
            if (levels?.LevelMasterData != null)
            {
                masterData.LevelMasterDataDictionary.Clear();
                foreach (var dataItem in levels.LevelMasterData)
                {
                    if (dataItem == null) continue;
                    int level = dataItem.level;

                    if (!masterData.LevelMasterDataDictionary.ContainsKey(level))
                    {
                        masterData.LevelMasterDataDictionary.Add(level, dataItem.max_exp);
                    }
                    else
                    {
                        Debug.LogWarning($"Duplicate level detected: {level}. Skipping.");
                    }
                }

                Debug.Log($"Loaded {masterData.LevelMasterDataDictionary.Count} Level Exp from PlayFab.");
            }
            else
            {
                Debug.LogError("MasterData key not found in PlayFab TitleData.");
            }
        }

        public int GetMaxExpForLevel(int level)
        {
            if (masterData?.LevelMasterDataDictionary != null &&
                masterData.LevelMasterDataDictionary.TryGetValue(level, out int maxExp))
            {
                return maxExp;
            }

            Debug.LogWarning($"level '{level}' not found in LevelMasterData.");
            return -1; // デフォルト値（適宜変更可能）
        }
    }
}
