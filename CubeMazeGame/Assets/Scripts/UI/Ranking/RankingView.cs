using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Ranking
{
    public class RankingView : RankingPresenterView
    {
        [SerializeField]
        private TMP_Text mazeNameText = default;

        [SerializeField]
        private TMP_Text myRankingText = default;

        [SerializeField]
        private TMP_Text myRankingTimeText = default;

        [SerializeField]
        private Button rankingRewardButton = default;

        private IRankingEventDelegate rankingEventDelegate;
        public override void Init(string mazeNameText, bool isSeason)
        {
            this.mazeNameText.text = mazeNameText;

            // シーズン中のみランキング報酬ボタンを表示する
            rankingRewardButton.gameObject.SetActive(isSeason);

            if (isSeason)
            {
                // コールバック設定
                rankingRewardButton.onClick.AddListener(OnRankingRewardButton);
            }
        }

        public override void SetEventDelegate(IRankingEventDelegate eventDelegate)
        {
            rankingEventDelegate = eventDelegate;
        }

        public void SetMyRankingInfo(int myRank, string myRankingTimeText)
        {
            myRankingText.text = myRank > 0 ? string.Format("{0}位", myRank.ToString()) : "圏外";
            this.myRankingTimeText.text = myRankingTimeText != null ? myRankingTimeText : "-";
        }

        /// <summary>
        /// ランキング報酬ボタン押下時
        /// </summary>
        private void OnRankingRewardButton()
        {
            // ランキング報酬ダイアログを表示する
            rankingEventDelegate.ShowRankingRewardDialog();
        }
    }
}
