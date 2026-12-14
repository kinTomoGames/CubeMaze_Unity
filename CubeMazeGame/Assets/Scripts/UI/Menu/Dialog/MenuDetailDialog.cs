using System.Collections.Generic;
using Data;
using UnityEngine;

namespace Menu
{
    public struct MenuPlayBgmData
    {
        public bool isChange;
        public bool isPlaying;

        public MenuPlayBgmData(bool isChange, bool isPlaying)
        {
            this.isChange = isChange;
            this.isPlaying = isPlaying;
        }
    }

    public interface IMenuDetailDialogDelegate
    {
        public void OnClickCloseDialogButton(MenuType menuType, MenuPlayBgmData bgmData);
        public void OnAccountDeleteButton();
    }

    public class MenuDetailDialog : DialogBase, IBgmSettingArea, IAccountDeleteArea
    {
        [SerializeField]
        private Transform menuDetailTransform = default;

        [SerializeField]
        private List<GameObject> menuDetailPrefabList = default;

        private IMenuDetailDialogDelegate dialogDelegate = null;

        private List<GameObject> menuDetailGameObjectList = null;

        private NotificationDataList notificationDataList;

        private bool initIsPlayBgm = false;

        private bool isPlayBgm = false;

        private MenuType menuType;

        public void Init(IMenuDetailDialogDelegate dialogDelegate, MenuType type, NotificationDataList notificationDataList)
        {
            // ダイアログ基盤の初期化
            this.Init(MenuString.GetMenuName(type), OnOkButton, OnCancelButton);

            this.dialogDelegate = dialogDelegate;
            this.notificationDataList = notificationDataList;
            menuType = type;

            SetMenuDitail(type);
        }

        /// <summary>
        /// メニュー詳細の設定
        /// </summary>
        /// <param name="type"></param>
        private void SetMenuDitail(MenuType type)
        {
            if (type == MenuType.BgmSetting)
            {
                initIsPlayBgm = InternalData.GetIsBgmPlay();
                isPlayBgm = initIsPlayBgm;
            }

            if (menuDetailGameObjectList != null)
            {
                bool isFind = false;
                switch (type)
                {
                    case MenuType.Notification:
                        foreach (var menuDetailGameObject in menuDetailGameObjectList)
                        {
                            var notificationArea = menuDetailGameObject.GetComponentInChildren<NotificationArea>();
                            if (notificationArea != null)
                            {
                                menuDetailGameObject.SetActive(true);
                                notificationArea.UpdateNotificationBody(true);
                                isFind = true;
                            }
                            else
                            {
                                menuDetailGameObject.SetActive(false);
                            }
                        }
                        break;
                    case MenuType.BgmSetting:
                        foreach (var menuDetailGameObject in menuDetailGameObjectList)
                        {
                            var bgmSettingArea = menuDetailGameObject.GetComponentInChildren<BgmSettingArea>();
                            if (bgmSettingArea != null)
                            {
                                menuDetailGameObject.SetActive(true);
                                isFind = true;
                            }
                            else
                            {
                                menuDetailGameObject.SetActive(false);
                            }
                        }
                        break;
                    //case MenuType.Trophy:
                    //    break;
                    case MenuType.LicenseList:
                        foreach (var menuDetailGameObject in menuDetailGameObjectList)
                        {
                            var licenseListArea = menuDetailGameObject.GetComponentInChildren<LicenseListArea>();
                            if (licenseListArea != null)
                            {
                                menuDetailGameObject.SetActive(true);
                                isFind = true;
                            }
                            else
                            {
                                menuDetailGameObject.SetActive(false);
                            }
                        }
                        break;
                    case MenuType.PrivacyPolicy:
                        break;
                    case MenuType.AccountDelete:
                        foreach (var menuDetailGameObject in menuDetailGameObjectList)
                        {
                            var accountDeleteArea = menuDetailGameObject.GetComponentInChildren<AccountDeleteArea>();
                            if (accountDeleteArea != null)
                            {
                                menuDetailGameObject.SetActive(true);
                                isFind = true;
                            }
                            else
                            {
                                menuDetailGameObject.SetActive(false);
                            }
                        }
                        break;
                    default:
                        break;
                }

                if (isFind)
                {
                    // 見つかった場合
                    return;
                }
            }

            // メニューのPrefabを取得
            var menuPrefab = MenuString.GetMenuDetailPrefab(menuDetailPrefabList, type);

            if (menuPrefab == null)
            {
                // Prefabを取得できなかった場合、何もしない
                return;
            }

            // プレハブをインスタンス化
            GameObject content = Instantiate(menuPrefab, menuDetailTransform);

            // 各コンテンツの追加
            switch (type)
            {
                case MenuType.Notification:
                    var notificationArea = content.GetComponentInChildren<NotificationArea>();
                    // お知らせ情報の初期化
                    notificationArea.Init(notificationDataList);
                    break;
                case MenuType.BgmSetting:
                    var ggmSettingArea = content.GetComponentInChildren<BgmSettingArea>();

                    // BGM情報の初期化
                    ggmSettingArea.Init(this, initIsPlayBgm);
                    break;
                //case MenuType.Trophy:
                //    break;
                case MenuType.LicenseList:
                    var licenseListArea = content.GetComponentInChildren<LicenseListArea>();

                    // ライセンスの初期化
                    licenseListArea.Init();
                    break;
                case MenuType.PrivacyPolicy:
                    break;
                case MenuType.AccountDelete:
                    var accountDeleteArea = content.GetComponentInChildren<AccountDeleteArea>();

                    // アカウント削除の初期化
                    accountDeleteArea.Init(this);
                    break;
                default:
                    break;
            }

            if (menuDetailGameObjectList == null)
            {
                menuDetailGameObjectList = new List<GameObject>();
            }
            menuDetailGameObjectList.Add(content);
        }

        private void OnOkButton()
        {
        }

        private void OnCancelButton()
        {
            bool isChangePlayBgm = initIsPlayBgm != isPlayBgm;
            var menuPlayBgmData = new MenuPlayBgmData(isChangePlayBgm, isPlayBgm);

            dialogDelegate.OnClickCloseDialogButton(menuType, menuPlayBgmData);
        }

        /// <summary>
        /// BGM再生トグルの状態変更コールバック
        /// </summary>
        /// <param name="isPlayBgm"></param>
        public void OnValueChangedBgmPlayToggle(bool isPlayBgm)
        {
            this.isPlayBgm = isPlayBgm;
        }

        /// <summary>
        /// アカウント削除ボタンのコールバック
        /// </summary>
        public void OnAccountDeleteButton()
        {
            dialogDelegate.OnAccountDeleteButton();
        }
    }
}
