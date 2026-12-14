using Data;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

namespace Result
{
    public abstract class ResultPresenterView : CharacterScreenView
    {
        public abstract void SetView(int level, int exp, int maxExp, int mazeExp, string bestTime, bool isNewRecord);
        public abstract void Init(string timerText, string mazeNameText, int mazeLevel, MazeTerrain terrain);
        public abstract void SetEventDelegate(IResultEventDelegate eventDelegate);
#if UNITY_EDITOR
        public abstract void ShowPreview();
#endif

    }

    public class ResultView : ResultPresenterView
    {
        [SerializeField]
        private TMP_Text mazeNameText;

        [SerializeField]
        private TMP_Text clearTimeText;

        [SerializeField]
        private TMP_Text bestTimeText;

        [SerializeField]
        private TMP_Text levelText;

        [SerializeField]
        private TMP_Text expText;

        [SerializeField]
        private TMP_Text expPlusText;

        [SerializeField]
        private Slider expSlider;

        [SerializeField]
        private Image sliderFill;

        [SerializeField]
        private GameObject newRecordImage;

        [SerializeField]
        private Button homeButton;

        [SerializeField]
        private Button mazeSelectButton;

        [SerializeField]
        private Button rankingButton;

        private IResultEventDelegate resultEventDelegate;

#if UNITY_EDITOR
        public override void ShowPreview()
        {
            newRecordImage.SetActive(false);
            bestTimeText.text = "--:--.--";
            levelText.text = "Preview";
            expText.text = expPlusText.text = "";
            expSlider.value = 0;
            homeButton.interactable = mazeSelectButton.interactable = rankingButton.interactable = false;
        }
#endif

        public override void Init(string timerText, string mazeNameText, int mazeLevel, MazeTerrain terrain)
        {
            this.mazeNameText.text = terrain == MazeTerrain.Season
                ? mazeNameText
                : string.Format("{0} Lv.{1}", mazeNameText, mazeLevel);
            clearTimeText.text = timerText;

            homeButton.onClick.AddListener(OnHomeButton);
            mazeSelectButton.onClick.AddListener(OnMazeSelectButton);
            rankingButton.onClick.AddListener(OnRankingButton);
        }

        public override void SetEventDelegate(IResultEventDelegate eventDelegate)
        {
            resultEventDelegate = eventDelegate;
        }

        /// <summary>
        /// レベルと経験値をセットする
        /// </summary>
        public override void SetView(int level, int exp, int maxExp, int mazeExp, string bestTime, bool isNewRecord)
        {
            // New Recordのフラグ設定
            newRecordImage.SetActive(isNewRecord);

            // テキストをセット
            levelText.text = string.Format("Lv. {0}", level.ToString());
            expText.text = string.Format("{0}/{1}", exp.ToString(), maxExp);
            expPlusText.text = string.Format("+{0}", mazeExp);
            bestTimeText.text = bestTime;

            // 経験値スライダーをセット
            var sliderValue = maxExp > 0 ? (float)exp / maxExp : 0f;
            expSlider.value = sliderValue;

            if (sliderValue == 0)
            {
                // 経験値が0の場合、メーターを非表示
                sliderFill.gameObject.SetActive(false);
            }
        }

        private void OnHomeButton()
        {
            resultEventDelegate.OnHome();
        }

        private void OnRankingButton()
        {
            resultEventDelegate.OnRanking();
        }

        private void OnMazeSelectButton()
        {
            resultEventDelegate.OnMazeSelect();
        }
    }
}
