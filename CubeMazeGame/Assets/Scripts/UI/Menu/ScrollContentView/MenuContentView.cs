using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Menu
{
    public enum MenuType
    {
        Notification,
        BgmSetting,
        // Trophy, トロフィー機能は後々で良い
        LicenseList,
        PrivacyPolicy,
        AccountDelete
    }

    public interface IMenuContentView
    {
        public void OnClickMenu(MenuType menuType);
    }

    public class MenuContentView : MonoBehaviour
    {
        [SerializeField]
        private Button menuButton = default;

        [SerializeField]
        private TMP_Text menuText = default;

        private MenuType menuType;

        private IMenuContentView callback;

        public void Init(MenuType type, IMenuContentView callback)
        {
            menuType = type;

            menuButton.onClick.AddListener(OnMenuButton);

            this.callback = callback;

            // テキストを表示
            SetText(type);
        }

        private void OnMenuButton()
        {
            callback.OnClickMenu(menuType);
        }

        /// <summary>
        /// テキストを設定
        /// </summary>
        /// <param name="type"></param>
        private void SetText(MenuType type)
        {
            menuText.text = MenuString.GetMenuName(type);
        }
    }
}
