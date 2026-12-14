using System;
using AnimationHander;
using Data;
using Error;
using GoogleMobileAds.Api;
using Header;
using UnityEngine;

namespace Menu
{
    // MenuViewからMenuPresenterに依頼する処理のインターフェース
    public interface IMenuEventDelegate
    {
        public void LoadScene(string sceneName);
    }

    public abstract class MenuPresenterView : MonoBehaviour
    {
        // MenuViewの初期化用抽象メソッド
        public abstract void Init();
        // MenuViewにインターフェースを引継ぎする抽象メソッド
        public abstract void SetEventDelegate(IMenuEventDelegate eventDelegate);
    }

    public class MenuPresenter : MonoBehaviour, IMenuEventDelegate, IHeaderProcessDelegate, IMenuContentView, IMenuDetailDialogDelegate, IAnimationHandler, IErrorDialog, ICompleteAccountDeleteDialog
    {
        [SerializeField]
        private MenuView view = default;

        [SerializeField]
        private MenuModel model = default;

        [SerializeField]
        private Transform menuScrollContentTransform = default;

        [SerializeField]
        private GameObject menuContentViewObject = default;

        [SerializeField]
        private GameObject loadingView = default;

        [SerializeField]
        private AnimationHandler overViewAnimationHander = default;

        [SerializeField]
        private GameObject overView = default;

        [SerializeField]
        private HeaderPresenter headerPresenter = default;

        [SerializeField]
        private GameObject menuDetailDialogBackground = default;

        [SerializeField]
        private MenuDetailDialog menuDetailDialog = default;

        [SerializeField]
        private AdmobUnitBanner banner = default;

        [SerializeField]
        private GameObject completeAccountDeleteDialogBackground = default;

        [SerializeField]
        private CompleteAccountDeleteDialog completeAccountDeleteDialog = default;

        [SerializeField]
        private GameObject errorDialogBackground = default;

        [SerializeField]
        private ErrorDialog errorDialog = default;

        private const string PRIVACY_POLICY_URL = "https://kintomogames.github.io/index.html";

        private NotificationDataList notificationDataList;

        private bool isCompletedHeaderInitProcess = false;

        private bool isCompletedMenuInitProcess = false;

        void Start()
        {
            isCompletedHeaderInitProcess = false;
            isCompletedMenuInitProcess = false;

            errorDialogBackground.SetActive(false);
            completeAccountDeleteDialogBackground.SetActive(false);

            // ロード画面を表示
            loadingView.SetActive(true);
            overView.SetActive(false);

            view.Init();
            view.SetEventDelegate(this);

            headerPresenter.SetHeaderProcessDelegate(this);

            overViewAnimationHander.SetHandler(this);

            // メニューコンテンツの追加処理
            AddScrollContentViewProcess();

            // 通知データを取得する
            GetNotificationData();
        }

        /// <summary>
        /// コンテンツの追加処理
        /// </summary>
        private void AddScrollContentViewProcess()
        {
            foreach (MenuType type in Enum.GetValues(typeof(MenuType)))
            {
                AddScrollContent(type);
            }
        }

        /// <summary>
        /// 通知データを取得
        /// </summary>
        private void GetNotificationData()
        {
            // 通知データを取得する
            model.GetNotificationData((isSuccess, dataList) =>
            {
                if (!isSuccess)
                {
                    // エラー時
                    ShowErrorDialog();
                    return;
                }
                // 成功時
                notificationDataList = dataList;

                isCompletedMenuInitProcess = true;

                // ロード画面の終了処理
                FinishLoadingView();
            });
        }

        /// <summary>
        /// コンテンツの追加
        /// </summary>
        private void AddScrollContent(MenuType menuType)
        {
            // プレハブをインスタンス化
            GameObject content = Instantiate(menuContentViewObject, menuScrollContentTransform);

            // コンテンツの追加
            var menuContentView = content.GetComponentInChildren<MenuContentView>();
            if (menuContentView != null)
            {
                // コンテンツを初期化
                menuContentView.Init(menuType, this);
            }
        }

        /// <summary>
        /// シーン移動する
        /// </summary>
        /// <param name="sceneName"></param>
        public void LoadScene(string sceneName)
        {
            // 広告バナーの破棄
            banner.DestroyBanner();

            SceneLoader.Instance.LoadSceneAsync(sceneName);
        }

        public void OnCompleteHeaderProcessInitialize(bool isSuccess)
        {
            if (!isSuccess)
            {
                // エラー時
                ShowErrorDialog();
                return;
            }
            // 成功時
            isCompletedHeaderInitProcess = true;

            // ロード画面の終了処理
            FinishLoadingView();
        }

        /// <summary>
        /// ロード画面の終了処理
        /// </summary>
        private void FinishLoadingView()
        {
            if (isCompletedHeaderInitProcess && isCompletedMenuInitProcess)
            {
                // ヘッダーと迷路選択画面の初期プロセスが完了した場合

                // overViewのアニメーション開始
                overView.SetActive(true);

                // ロード画面の非表示
                loadingView.SetActive(false);
            }
        }

        /// <summary>
        /// メニュークリック時のコールバック
        /// </summary>
        /// <param name="menuType"></param>
        public void OnClickMenu(MenuType menuType)
        {
            if (menuType == MenuType.PrivacyPolicy)
            {
                // プライバシーポリシーの場合、外部リンクに飛ばす
                Application.OpenURL(PRIVACY_POLICY_URL);
                return;
            }
            menuDetailDialog.Init(this, menuType, notificationDataList);

            menuDetailDialogBackground.SetActive(true);
        }

        /// <summary>
        /// ダイアログの閉じるボタンコールバック
        /// </summary>
        public void OnClickCloseDialogButton(MenuType menuType, MenuPlayBgmData bgmData)
        {
            if (menuType == MenuType.BgmSetting && bgmData.isChange)
            {
                // BGM設定を変更している場合

                // ロード画面の表示
                loadingView.SetActive(true);

                // 設定を保存する
                model.SavePlayBgmSetting(bgmData.isPlaying, isSuccess =>
                {
                    if (!isSuccess)
                    {
                        // エラー時
                        ShowErrorDialog();
                        return;
                    }
                    // 成功時
                    InternalData.SaveIsBgmPlay(bgmData.isPlaying);

                    // ロード画面の非表示
                    loadingView.SetActive(false);
                    // ダイアログの非表示
                    menuDetailDialogBackground.SetActive(false);
                });
                return;
            }
            menuDetailDialogBackground.SetActive(false);
        }

        public void OnAnimationComplete()
        {
            // 広告バナーの表示
            banner.ShowBanner(AdPosition.BottomLeft);
        }

        /// <summary>
        /// エラーダイアログ表示
        /// </summary>
        private void ShowErrorDialog()
        {
            if (errorDialogBackground.activeSelf)
            {
                // 既に表示している場合は何もしない
                return;
            }
            errorDialog.Init(this);
            errorDialogBackground.SetActive(true);
        }

        /// <summary>
        /// エラーダイアログのボタンクリックハンドリング
        /// </summary>
        public void OnClickErrorDialogButton()
        {
            // 再起動
            LoadScene(OutGameScenes.TitleScene.ToString());
        }

        /// <summary>
        /// アカウント削除ボタンのコールバック
        /// </summary>
        public void OnAccountDeleteButton()
        {
            // ロード画面表示
            loadingView.SetActive(true);

            model.AccountDeleteProcess(isSuccess =>
            {
                if (!isSuccess)
                {
                    // エラー時
                    ShowErrorDialog();
                    return;
                }
                // 成功時
                // アカウント削除完了ダイアログを表示
                completeAccountDeleteDialog.Init(this);

                completeAccountDeleteDialogBackground.SetActive(true);
            });
        }

        /// <summary>
        /// アカウント削除完了ダイアログの完了処理
        /// </summary>
        public void OnCompleteAccountDeleteDialog()
        {
            // ダイアログを閉じる
            completeAccountDeleteDialogBackground.SetActive(false);
            
            // タイトル画面に遷移する
            LoadScene(OutGameScenes.TitleScene.ToString());
        }
    }
}
