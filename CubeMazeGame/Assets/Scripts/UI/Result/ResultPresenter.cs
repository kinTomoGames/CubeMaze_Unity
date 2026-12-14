using AnimationHander;
using Error;
using GoogleMobileAds.Api;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Result
{
    public interface IResultEventDelegate
    {
        public bool IsAnimation();
        void OnHome();
        void OnRanking();
        void OnMazeSelect();
    }

    public class ResultPresenter : MonoBehaviour, IAnimationHandler, IResultEventDelegate, IErrorDialog
    {
        [SerializeField] private ResultPresenterView view;
        private readonly ResultModel model = new ResultModel();
        private bool isOverViewAnimation;
        public bool IsAnimation() => isOverViewAnimation;
        public void OnHome() => LoadScene(OutGameScenes.HomeScene.ToString(), false);
        public void OnRanking() => LoadScene(OutGameScenes.RankingScene.ToString(), true);
        public void OnMazeSelect() => LoadScene(OutGameScenes.MazeSelectScene.ToString(), false);

        void Start()
        {
            view.Begin();
            ViewInit();
            view.BindAnimation(this);
            view.SetCharacter(model.Character, right: true);
#if UNITY_EDITOR
            if (!SceneLoader.Instance && model.GetMazeTerrain() == Data.MazeTerrain.AsterRelay)
            {
                // シーン単体再生では未ログインのため、記録の送信や経験値の保存を行わない。
                view.ShowPreview();
                FinishLoadingView();
                return;
            }
#endif
            ResultProcess();
            PlayOutGameBgm();
        }

        private void PlayOutGameBgm()
        {
            BgmManager.Instance.PlayOutGameBgm(false);
        }

        private void ResultProcess()
        {
            model.GetMyRankingTime((ok, best) =>
            {
                if (!this) return;
                if (!ok) { view.ShowError(this); return; }
                model.UpdateRanking(saved => OnRankingSaved(saved, best));
            });
        }

        private void OnRankingSaved(bool saved, ClearTime? best)
        {
            if (!this) return;
            if (!saved) { view.ShowError(this); return; }
            model.UpdateResult((ok, result) =>
            {
                if (!this) return;
                if (!ok) { view.ShowError(this); return; }
                view.SetView(result.Level, result.Exp, model.GetMaxExpForCurrentLevel(), model.GetMazeExp(),
                    best?.ToString() ?? "00:00.00", model.IsRecord(best));
                FinishLoadingView();
            });
        }

        private void ViewInit()
        {
            var timerText = model.GetTimerText();
            var mazeName = model.GetMazeName();
            var mazeLevel = model.GetMazeLevel();
            var terrain = model.GetMazeTerrain();
            view.Init(timerText, mazeName, mazeLevel, terrain);
            view.SetEventDelegate(this);
        }

        private void FinishLoadingView()
        {
            view.ShowContent();
            isOverViewAnimation = true;
        }

        public void OnAnimationComplete()
        {
            isOverViewAnimation = false;
            view.ShowBanner(AdPosition.BottomRight);
            view.ShowCharacter(true);
        }

        public void LoadScene(string sceneName, bool isRankingScene)
        {
            view.HideBanner();
            if (isRankingScene)
            {
                model.PrepareRanking();
            }
            SceneLoader.Instance.LoadSceneAsync(sceneName, isRankingScene ? LoadSceneMode.Additive : LoadSceneMode.Single);
        }

        public void OnClickErrorDialogButton()
        {
            LoadScene(OutGameScenes.TitleScene.ToString(), false);
        }
    }
}
