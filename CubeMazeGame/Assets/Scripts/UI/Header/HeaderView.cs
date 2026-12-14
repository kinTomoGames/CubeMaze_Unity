using Home;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Header
{
    public class HeaderView : HeaderPresenterView
    {
        [SerializeField]
        private Text levelText = default;

        [SerializeField]
        private Text nameText = default;

        [SerializeField]
        private Button backButton = default;

        [SerializeField]
        private Image backButtonImage = default;

        [SerializeField]
        private Sprite backButtonSprite = default;

        [SerializeField]
        private TMP_Text seasonText = default;

        [SerializeField]
        private TMP_Text seasonDateText = default;

        private IHeaderEventDelegate headerEventDelegate;

        public override void Init(string playerName, int playerLevel)
        {
            // ホーム画面かどうか
            bool isHomeScene = SceneManager.GetActiveScene().name == OutGameScenes.HomeScene.ToString();
            // ホーム画面の場合、ホームボタンを非表示にする
            backButton.gameObject.SetActive(!isHomeScene);

            nameText.text = playerName;
            levelText.text = "Lv. " + playerLevel;

            backButton.onClick.AddListener(OnBackButton);
        }

        public override void SetEventDelegate(IHeaderEventDelegate eventDelegate)
        {
            headerEventDelegate = eventDelegate;
        }

        public override void SetBackButtonImage()
        {
            backButtonImage.sprite = backButtonSprite;
        }

        /// <summary>
        /// シーズンの表示設定
        /// </summary>
        /// <param name="season"></param>
        /// <param name="seasonDate"></param>
        public void SetSeasonView(int season, string seasonDate)
        {
            seasonText.text = string.Format("Season {0}", season.ToString());
            seasonDateText.text = seasonDate;
        }

        private void OnBackButton()
        {
            headerEventDelegate.LoadScene(OutGameScenes.HomeScene.ToString());
        }
    }
}
