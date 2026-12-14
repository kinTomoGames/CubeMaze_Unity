using System;
using System.Collections.Generic;

namespace Data
{
    /// <summary>
    /// クライアント側のキャラクターデータ
    /// </summary>
    [Serializable]
    public class CharacterData
    {
        public string id;
        public string name;
        public int levelNumber;
        public string skillId;
        public bool isUsing;

        public CharacterData(string id, string name, int levelNumber, string skillId, bool isUsing)
        {
            this.id = id;
            this.name = name;
            this.levelNumber = levelNumber;
            this.skillId = skillId;
            this.isUsing = isUsing;
        }
    }

    /// <summary>
    /// サーバー側のキャラクターデータ
    /// </summary>
    [Serializable]
    public class CharacterDataJson
    {
        public string id;
        public string name;
        public string skill_id;
    }

    /// <summary>
    /// サーバー側のキャラクターデータリスト
    /// </summary>
    [Serializable]
    public class CharacterDataJsonList
    {
        public List<CharacterDataJson> CharacterData;
    }
}
