using System.Collections.Generic;
using Data;
using UnityEngine;

namespace Ranking
{
    public interface IRankingRewardDialogDelegate
    {
        public void OnClickDialogCloseButton();
    }

    public class RankingRewardDialog : DialogBase
    {
        [SerializeField]
        private Transform rankingRewardScrollContentTransform;

        [SerializeField]
        private GameObject rankingRewardContentViewObject;

        private IRankingRewardDialogDelegate rankingRewardDialogDelegate;

        private List<GameObject> contentList;

        public void Init(IRankingRewardDialogDelegate eventDelegate, List<MazeRankingReward> mazeRankingRewardList)
        {
            this.Init("ランキング報酬", OnOkButton, OnCancelButton);

            rankingRewardDialogDelegate = eventDelegate;

            if (contentList == null && mazeRankingRewardList != null)
            {
                // リストが0の場合場合
                // 報酬リストを追加する
                contentList = new List<GameObject>();

                foreach (var reward in mazeRankingRewardList)
                {
                    if (reward?.item_info != null) AddScrollContent(reward);
                }
            }
        }

        /// <summary>
        /// コンテンツの追加処理
        /// </summary>
        private void AddScrollContent(MazeRankingReward mazeRankingReward)
        {
            // プレハブをインスタンス化
            GameObject content = Instantiate(rankingRewardContentViewObject, rankingRewardScrollContentTransform);

            // 報酬リストの設定
            var rankingRewardContentView = content.GetComponentInChildren<RankingRewardContentView>();
            if (rankingRewardContentView != null)
            {
                // コンテンツを初期化
                rankingRewardContentView.Init(mazeRankingReward);
            }

            contentList.Add(content);
        }

        /// <summary>
        /// OKボタン押下時
        /// </summary>
        private void OnOkButton()
        {
        }

        /// <summary>
        /// キャンセルボタン押下時
        /// </summary>
        private void OnCancelButton()
        {
            rankingRewardDialogDelegate.OnClickDialogCloseButton();
        }
    }
}
