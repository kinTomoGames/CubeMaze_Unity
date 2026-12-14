using System;
using System.Collections.Generic;
using Data;
using PlayFab;
using PlayFab.ClientModels;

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
                var items = TitleJson.Read<CharacterDataJsonList>(result?.Data, "CharacterData")?.CharacterData;
                if (items == null)
                {
                    callback(false, new List<CharacterData>());
                    return;
                }

                var catalog = new Dictionary<string, CharacterDataJson>();
                foreach (var item in items)
                {
                    if (!string.IsNullOrEmpty(item?.id)) catalog.TryAdd(item.id, item);
                }

                CharacterApi.GetOwnedCharacterNames((success, names) =>
                {
                    var owned = new List<CharacterData>();
                    if (success)
                    {
                        string selected = InternalData.GetUseCharacterName();
                        foreach (string name in names)
                        {
                            if (catalog.TryGetValue(name + "_Character", out var item))
                                owned.Add(new CharacterData(item.id, name, 1, item.skill_id, name == selected));
                        }
                    }
                    callback(success, owned);
                });
            }, _ => callback(false, new List<CharacterData>()));
        }
    }
}
