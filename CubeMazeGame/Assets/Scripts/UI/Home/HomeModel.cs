using UnityEngine;

namespace Home
{
    public class HomeModel : MonoBehaviour
    {
        /// <summary>
        /// 使用しているキャラクターを生成する
        /// </summary>
        /// <returns></returns>
        public GameObject InstantiateUseCharacter()
        {
            // PlayerプレハブをGameObject型で取得
            GameObject obj = (GameObject)Resources.Load("Player/OutGame/Player_" + InternalData.GetUseCharacterName());
            // Playerプレハブを元に、インスタンスを生成、
            var character = Instantiate(obj, new Vector3(-1.3f, 0.7f, 0f), Quaternion.identity);

            // characterの角度を右に120度に設定 (Y軸を基準に回転)
            character.transform.rotation = Quaternion.Euler(0f, 130f, 0f);

            return character;
        }
    }
}
