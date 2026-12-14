using AnimationHander;
using Error;
using GoogleMobileAds.Api;
using Header;
using UnityEngine;

namespace Home
{
    public interface IHomeEventDelegate
    {
        public bool IsAnimation();
        void OnMazeSelect();
        void OnChangeCharacter();
        void OnMenu();
    }

    public class HomePresenter : MonoBehaviour, IHomeEventDelegate, IAnimationHandler, IHeaderProcessDelegate, IErrorDialog
    {
        [SerializeField] private HomePresenterView view;
        [SerializeField] private HeaderPresenter headerPresenter;
        private readonly HomeModel model = new HomeModel();
        private bool isOverViewAnimation;
        public bool IsAnimation() => isOverViewAnimation;
        public void OnMazeSelect() => LoadScene(OutGameScenes.MazeSelectScene.ToString());
        public void OnChangeCharacter() => LoadScene(OutGameScenes.ChangeCharacterScene.ToString());
        public void OnMenu() => LoadScene(OutGameScenes.MenuScene.ToString());

        void Start()
        {
            view.Begin();
            view.Init();
            view.SetEventDelegate(this);
            headerPresenter.SetHeaderProcessDelegate(this);
            view.BindAnimation(this);
            view.SetCharacter(model.Character);
        }

        private void FinishLoadingView()
        {
            isOverViewAnimation = true;
            view.ShowContent();
        }

        public void LoadScene(string sceneName)
        {
            view.HideBanner();
            SceneLoader.Instance.LoadSceneAsync(sceneName);
        }

        public void OnAnimationComplete()
        {
            view.ShowBanner(AdPosition.BottomLeft);
            isOverViewAnimation = false;
            view.ShowCharacter(true);
        }

        public void OnCompleteHeaderProcessInitialize(bool isSuccess)
        {
            if (!isSuccess)
            {
                view.ShowError(this);
                return;
            }
            FinishLoadingView();
        }

        public void OnClickErrorDialogButton()
        {
            LoadScene(OutGameScenes.TitleScene.ToString());
        }
    }
}
