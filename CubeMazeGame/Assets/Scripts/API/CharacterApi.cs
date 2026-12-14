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
                var response = TitleJson.Parse<GrantedItemsResponse>(result?.FunctionResult?.ToString());
                callback(result?.Error == null && response?.grantedItems == true);
            }, error =>
            {
                callback.Invoke(false);
            });
        }

        /// <summary>
        /// 所持キャラクター名リストを取得する
        /// </summary>
        public static void GetOwnedCharacterNames(Action<bool, List<string>> callback)
        {
            PlayFabClientAPI.GetUserInventory(new GetUserInventoryRequest(), result =>
            {
                Debug.Log("Success GetCharaccterList");

                List<string> characterList = new List<string>();
                // 所持アイテムの情報を取得
                if (result?.Inventory == null) { callback(false, characterList); return; }
                foreach (var item in result.Inventory)
                {
                    if (item?.ItemId?.Contains("_Character") == true)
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
                callback.Invoke(false);
            });
        }
    }
}
