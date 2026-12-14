using GoogleMobileAds.Api;
using SeasonStamina;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Header
{
    public abstract class HeaderPresenterView : MonoBehaviour
    {
        public abstract void SetSeasonView(int season, string start, string end);
        public void SetStamina(int count) => seasonStaminaController.Display(count);
        public abstract void Init(string playerName, int playerLevel);
        public abstract void SetEventDelegate(IHeaderEventDelegate eventDelegate);

        public abstract void SetBackButtonImage();

        [SerializeField] private SeasonStaminaController seasonStaminaController;
        [SerializeField] private AdmobUnitBanner banner;
        public void HideBanner() => banner?.DestroyBanner();
        public void ShowBanner(AdPosition position)
        {
            if (!banner) banner = GameObject.Find("AdMobBanner")?.GetComponent<AdmobUnitBanner>();
            if (banner) banner.ShowBanner(position);
        }
    }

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
        public override void SetSeasonView(int season, string start, string end)
        {
            seasonText.text = string.Format("Season {0}", season.ToString());
            seasonDateText.text = $"{start.Split(' ')[0]}～{end.Split(' ')[0]}";
        }

        private void OnBackButton()
        {
            headerEventDelegate.Back();
        }
    }
}
