using Data;
using TMPro;
using UnityEngine;

namespace Ranking
{
    public class RankingRewardContentView : MonoBehaviour
    {
        [SerializeField]
        private TMP_Text rankingText;

        [SerializeField]
        private Transform rankingRewardListScrollContentTransform;

        [SerializeField]
        private GameObject rankingRewardListContentViewObject;

        public void Init(MazeRankingReward mazeRankingReward)
        {
            // 順位の設定
            rankingText.text = string.Format("{0}～{1}位", mazeRankingReward.start_place.ToString(), mazeRankingReward.end_place.ToString());

            // 報酬一覧コンテンツを追加
            foreach (var itemInfo in mazeRankingReward.item_info)
            {
                if (itemInfo?.item_id != null) AddScrollContent(itemInfo);
            }
        }

        /// <summary>
        /// コンテンツの追加処理
        /// </summary>
        private void AddScrollContent(MazeRankingRewardItemInfo itemInfo)
        {
            // プレハブをインスタンス化
            GameObject content = Instantiate(rankingRewardListContentViewObject, rankingRewardListScrollContentTransform);

            // 報酬アイテムの設定
            var rankingRewardListContentView = content.GetComponentInChildren<RankingRewardListContentView>();
            if (rankingRewardListContentView != null)
            {
                // コンテンツを初期化
                rankingRewardListContentView.Init(itemInfo);
            }
        }
    }
}
