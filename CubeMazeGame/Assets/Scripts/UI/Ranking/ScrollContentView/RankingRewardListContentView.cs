using Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Ranking
{
    public class RankingRewardListContentView : MonoBehaviour
    {
        [SerializeField]
        private Image rewardItemImage;

        [SerializeField]
        private TMP_Text quantilyText;

        public void Init(MazeRankingRewardItemInfo itemInfo)
        {
            // アイテムID
            var itemId = itemInfo.item_id;


            string itemIconPath = null;
            if (itemId.Contains("Character"))
            {
                // キャラクターの場合
                itemIconPath = string.Format("Texture/CharacterIcon/{0}", itemId);
            }

            if (itemIconPath == null)
            {
                rewardItemImage.gameObject.SetActive(false);
                quantilyText.gameObject.SetActive(false);
                return;
            }

            rewardItemImage.sprite = Resources.Load<Sprite>(itemIconPath);
            quantilyText.text = string.Format("× {0}", itemInfo.number.ToString());
        }
    }
}
