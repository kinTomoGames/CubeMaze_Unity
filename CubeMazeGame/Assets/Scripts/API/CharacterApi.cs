using System;
using System.Collections.Generic;
using PlayFab;
using PlayFab.ClientModels;
using UnityEngine;

namespace API
{
    public class CharacterApi
    {
        // JSONデータを扱うクラス
        [Serializable]
        public class GrantedItemsResponse
        {
            public bool grantedItems;
        }

        private const string USE_CHARACTER_KEY = "UseCharacter";

        /// <summary>
        /// キャラクター登録
        /// </summary>
        public static void RegisterCharacter(string catalogVersion, string itemId, Action<bool> callback)
        {
            // キャラクター登録用のサーバースクリプトリクエスト
            var request = new ExecuteCloudScriptRequest
            {
                FunctionName = "grantItem", // クラウドスクリプトの関数名
                FunctionParameter = new
                {
                    catalogVersion = catalogVersion,
                    itemId = itemId
                },
                GeneratePlayStreamEvent = true // イベントログを有効化
            };

            // キャラクター登録をサーバースクリプトに依頼
            PlayFabClientAPI.ExecuteCloudScript(request, result =>
            {
                Debug.Log("Success RegisterCharacter");
                bool isSuccess = false;
                if (result.FunctionResult != null)
                {
                    // JSON文字列をパース
                    GrantedItemsResponse response = JsonUtility.FromJson<GrantedItemsResponse>(result.FunctionResult.ToString());
                    
                    isSuccess = response.grantedItems;
                }
                Debug.Log("Server Response isSuccess:" + isSuccess);
                callback.Invoke(isSuccess);
            }, error =>
            {
                Debug.Log("Failed RegisterCharacter statusCode:" + error.HttpCode + " errorMessage:" + error.GenerateErrorReport());
                callback.Invoke(false);
            });
        }

        /// <summary>
        /// 所持キャラクター名リストを取得する
        /// </summary>
        public static void GetHavingCharaccterNameList(Action<bool, List<string>> callback)
        {
            PlayFabClientAPI.GetUserInventory(new GetUserInventoryRequest(), result =>
            {
                Debug.Log("Success GetCharaccterList");

                List<string> characterList = new List<string>();
                // 所持アイテムの情報を取得
                foreach (var item in result.Inventory)
                {
                    Debug.Log($"GetCharaccterList ItemID: {item.ItemId}, ItemName: {item.DisplayName}, ItemRemaining: {item.RemainingUses}");
                    if (item.ItemId.Contains("_Character"))
                    {
                        // キャラクターの場合
                        // _Character部分を排除した個所をキャラクター名とする
                        var characterName = item.ItemId.Split("_");
                        characterList.Add(characterName[0]);
                    }
                }

                callback.Invoke(true, characterList);
            }, error =>
            {
                Debug.LogError("Failed GetCharaccterList statusCode:" + error.HttpCode + " errorMessage:" + error.GenerateErrorReport());
                callback.Invoke(false, new List<string>());
            });
        }

        /// <summary>
        /// 使用キャラクターの更新
        /// </summary>
        /// <param name="useCharacterName"></param>
        /// <param name="callback"></param>
        public static void UpdateUseCharacterName(string useCharacterName, Action<bool> callback)
        {
            var request = new UpdateUserDataRequest()
            {
                Data = new Dictionary<string, string>
            {
                { USE_CHARACTER_KEY, useCharacterName }
                },
                Permission = UserDataPermission.Public
            };

            PlayFabClientAPI.UpdateUserData(request, result =>
            {
                // 成功時
                Debug.Log("Success SaveUseCharacterName");
                callback.Invoke(true);
            }, error =>
            {
                // エラー時
                Debug.LogError("Failed SaveUseCharacterName statusCode:" + error.HttpCode + " errorMessage:" + error.GenerateErrorReport());
                callback.Invoke(false);
            });
        }
    }
}
