

using System.Collections.Generic;
using Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MazeSelect
{
    public interface IMazeSelectInfoDialogDelegate
    {
        public void OnClickDialogButton(bool isOk, int dataIndex);
        public void OnClickRankingButton(MazeTerrain terrain, int level, List<MazeRankingReward> mazeRankingRewards);
    }

    public class MazeSelectInfoDialog : DialogBase
    {
        [SerializeField]
        private Image mazeImage = default;

        [SerializeField]
        private TMP_Text terrainText = default;

        [SerializeField]
        private TMP_Text levelText = default;

        [SerializeField]
        private TMP_Text mapFullScreenMaxCountText = default;

        [SerializeField]
        private Button rankingButton = default;

        [SerializeField]
        private GameObject mazeLevelTextArea = default;

        [SerializeField]
        private GameObject seasonStaminaConsumingTextArea = default;

        [SerializeField]
        private TMP_Text seasonStaminaConsumingText = default;

        private IMazeSelectInfoDialogDelegate dialogDelegate;

        private MazeTerrain mazeTerrain;
        private int dataIndex = -1;
        private List<MazeRankingReward> mazeRankingRewards;

        public void Init(IMazeSelectInfoDialogDelegate dialogDelegate, MazeTerrain terrain, string terrainText, int dataIndex, int fullScreenMaxCount, int inSeasonNumber, List<MazeRankingReward> mazeRankingRewards)
        {
            // ダイアログ基盤の初期化
            this.Init("迷路選択", OnOkButton, OnCancelButton);

            rankingButton.onClick.AddListener(OnRankingButton);

            bool isSeason = terrain == MazeTerrain.Season;
            int mazeLevel = dataIndex + 1;

            this.mazeRankingRewards = mazeRankingRewards;

            this.terrainText.text = terrainText;

            this.mapFullScreenMaxCountText.text = string.Format("マップ拡大上限回数 {0}", fullScreenMaxCount.ToString());

            string mazeIamgePath = string.Format("Texture/MazeImage/{0}/{0}_{1}", terrain.ToString(), mazeLevel);

            if (isSeason)
            {
                // シーズンの場合
                mazeLevelTextArea.SetActive(false);
                seasonStaminaConsumingTextArea.SetActive(true);
                // シーズン中の迷路の場合、消費数を1とする
                seasonStaminaConsumingText.text = inSeasonNumber == mazeLevel ? "1" : "0";
            }
            else
            {
                // シーズン以外の場合
                mazeLevelTextArea.SetActive(true);
                seasonStaminaConsumingTextArea.SetActive(false);
                this.levelText.text = string.Format("Lv. {0}", mazeLevel.ToString());
            }

            this.mazeImage.sprite = Resources.Load<Sprite>(mazeIamgePath);

            this.dialogDelegate = dialogDelegate;
            this.mazeTerrain = terrain;
            this.dataIndex = dataIndex;
        }

        private void OnDisable()
        {
            rankingButton.onClick.RemoveListener(OnRankingButton);
        }

        private void OnRankingButton()
        {
            dialogDelegate.OnClickRankingButton(mazeTerrain, dataIndex + 1, mazeRankingRewards);
        }

        /// <summary>
        /// OKボタン押下時
        /// </summary>
        private void OnOkButton()
        {
            dialogDelegate.OnClickDialogButton(true, dataIndex);
        }

        /// <summary>
        /// キャンセルボタン押下時
        /// </summary>
        private void OnCancelButton()
        {
            dialogDelegate.OnClickDialogButton(false, dataIndex);
        }
    }
}
