using AnimationHander;
using Data;
using Error;
using GoogleMobileAds.Api;
using Header;
using UnityEngine;

namespace Menu
{
    public interface IMenuEventDelegate : IMenuContentView
    {
        void LoadScene(string sceneName);
    }

    public class MenuPresenter : MonoBehaviour, IMenuEventDelegate, IHeaderProcessDelegate, IMenuDetailDialogDelegate, IAnimationHandler, IErrorDialog, ICompleteAccountDeleteDialog
    {
        [SerializeField] private MenuPresenterView view;
        [SerializeField] private HeaderPresenter headerPresenter;
        private readonly MenuModel model = new MenuModel();

        private const string PRIVACY_POLICY_URL = "https://kintomogames.github.io/index.html";
        private NotificationDataList notificationDataList;
        private bool isCompletedHeaderInitProcess;
        private bool isCompletedMenuInitProcess;

        void Start()
        {
            isCompletedHeaderInitProcess = false;
            isCompletedMenuInitProcess = false;
            view.Begin();
            view.HideDeletion();
            view.HideContent();
            view.SetEventDelegate(this);
            view.Init();
            headerPresenter.SetHeaderProcessDelegate(this);
            view.BindAnimation(this);
            GetNotificationData();
        }

        private void GetNotificationData()
        {
            model.GetNotificationData((isSuccess, dataList) =>
            {
                if (!this) return;
                if (!isSuccess)
                {
                    view.ShowError(this);
                    return;
                }
                notificationDataList = dataList;
                isCompletedMenuInitProcess = true;
                FinishLoadingView();
            });
        }

        public void LoadScene(string sceneName)
        {
            view.HideBanner();
            SceneLoader.Instance.LoadSceneAsync(sceneName);
        }

        public void OnCompleteHeaderProcessInitialize(bool isSuccess)
        {
            if (!isSuccess)
            {
                view.ShowError(this);
                return;
            }
            isCompletedHeaderInitProcess = true;
            FinishLoadingView();
        }

        private void FinishLoadingView()
        {
            if (isCompletedHeaderInitProcess && isCompletedMenuInitProcess)
            {
                view.ShowContent();
            }
        }

        public void OnClickMenu(MenuType menuType)
        {
            if (menuType == MenuType.PrivacyPolicy)
            {
                Application.OpenURL(PRIVACY_POLICY_URL);
                return;
            }
            view.ShowDetails(this, menuType, notificationDataList, model.IsBgmPlaying);
        }

        public void OnClickCloseDialogButton(MenuType menuType, MenuPlayBgmData bgmData)
        {
            if (menuType == MenuType.BgmSetting && bgmData.isChange)
            {
                view.SetLoading(true);
                model.SavePlayBgmSetting(bgmData.isPlaying, isSuccess =>
                {
                    if (!this) return;
                    if (!isSuccess)
                    {
                        view.ShowError(this);
                        return;
                    }
                    view.SetLoading(false);
                    view.HideDetails();
                });
                return;
            }
            view.HideDetails();
        }

        public void OnAnimationComplete()
        {
            view.ShowBanner(AdPosition.BottomLeft);
        }

        public void OnClickErrorDialogButton()
        {
            LoadScene(OutGameScenes.TitleScene.ToString());
        }

        public void OnAccountDeleteButton()
        {
            view.SetLoading(true);
            model.AccountDeleteProcess(isSuccess =>
            {
                if (!this) return;
                if (!isSuccess)
                {
                    view.ShowError(this);
                    return;
                }
                view.ShowDeletion(this);
            });
        }

        public void OnCompleteAccountDeleteDialog()
        {
            view.HideDeletion();
            LoadScene(OutGameScenes.TitleScene.ToString());
        }
    }
}
