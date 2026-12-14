using System;
using System.Collections.Generic;
using API;
using Data;
using UnityEngine;

namespace ChangeCharacter
{
    public class ChangeCharacterModel : MonoBehaviour
    {
        /// <summary>
        /// キャラクターを取得する
        /// </summary>
        public void GetCharacterDataList(Action<bool, List<CharacterData>> callback)
        {
            // キャラクター取得APIをリクエスト
            CharacterDataApi.GetMyCharacterData((isSuccess, characterList) =>
            {
                callback.Invoke(isSuccess, characterList);
            });
        }

        /// <summary>
        /// 使用しているキャラクターを生成する
        /// </summary>
        /// <returns></returns>
        public GameObject InstantiateUseCharacter(string useCharacterName)
        {
            // PlayerプレハブをGameObject型で取得
            GameObject obj = (GameObject)Resources.Load("Player/OutGame/Player_" + useCharacterName);
            // Playerプレハブを元に、インスタンスを生成、
            var character = Instantiate(obj, new Vector3(-1.3f, 0.7f, 0f), Quaternion.identity);

            // characterの角度を右に120度に設定 (Y軸を基準に回転)
            character.transform.rotation = Quaternion.Euler(0f, 130f, 0f);

            return character;
        }
    }
}
