using System;
using System.Collections.Generic;
using Data;
using PlayFab;
using PlayFab.ClientModels;
using UnityEngine;

namespace API
{
    public class CharacterDataApi
    {
        /// <summary>
        /// 自分のキャラクターデータを取得する
        /// </summary>
        /// <param name="callback"></param>
        public static void GetMyCharacterData(Action<bool, List<CharacterData>> callback)
        {
            var request = new GetTitleDataRequest()
            {
                Keys = new List<string> { "CharacterData" }
            };

            // キャラクターのマスターデータを取得する
            PlayFabClientAPI.GetTitleData(request, result =>
            {
                Debug.Log("Success GetMyCharacterData");
                var characterResultData = result.Data["CharacterData"];

                // エスケープ文字を正常なJSONに変換
                string decodedJsonString = characterResultData.Replace("\\\"", "\"");

                // JSON配列をラップしてパース
                var characterDataList = JsonUtility.FromJson<CharacterDataJsonList>(decodedJsonString);

                // 所持キャラクターリストを取得する
                CharacterApi.GetHavingCharaccterNameList((isSuccess, characterNameList) =>
                {
                    if (!isSuccess)
                    {
                        // エラー時
                        callback.Invoke(false, new List<CharacterData>());
                        return;
                    }
                    // 成功時

                    Debug.Log("GetMyCharacterData characterNameList:" + characterNameList.Count);
                    List<CharacterData> myCharacterDataList = new List<CharacterData>();

                    var useCharacter = InternalData.GetUseCharacterName();

                    foreach (var characterName in characterNameList)
                    {
                        // 現在使用しているキャラクターかどうか
                        bool isUseCharacter = characterName == useCharacter;

                        // 名前に_Characterを付けるとIDになる
                        var characterId = characterName + "_Character";

                        foreach (var characterData in characterDataList.CharacterData)
                        {
                            if (characterId == characterData.id)
                            {
                                // 所持キャラクター時
                                Debug.Log("GetMyCharacterData having item ID:" + characterData.id);
                                myCharacterDataList.Add(new CharacterData(characterData.id, characterName, 1, characterData.skill_id, isUseCharacter));
                            }
                        }
                    }

                    callback.Invoke(true, myCharacterDataList);
                });
            }, error =>
            {
                Debug.LogError("Failed GetMyCharacterData statusCode:" + error.HttpCode + " errorMessage:" + error.GenerateErrorReport());
                callback.Invoke(false, new List<CharacterData>());
            });
        }
    }
}
