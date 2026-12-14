using UnityEngine;
using Header;
using Data;
using Error;

namespace Ranking
{
    public interface IRankingEventDelegate
    {
        public void LoadScene(string sceneName);

        public void ShowRankingRewardDialog();
    }

    public class RankingPresenter : MonoBehaviour, IRankingEventDelegate, IHeaderProcessDelegate, IRankingRewardDialogDelegate, IErrorDialog
    {
        [SerializeField] private RankingPresenterView view;
        [SerializeField] private HeaderPresenter headerPresenter;
        private readonly RankingModel model = new RankingModel();

        private bool isCompletedHeaderInitProcess;
        private bool isCompletedRankingInitProcess;

        void Start()
        {
            isCompletedHeaderInitProcess = false;
            isCompletedRankingInitProcess = false;
            view.Begin();
            view.HideRewards();
            bool isSeason = model.Terrain == MazeTerrain.Season;
            var mazeLevel = model.Level;
            var mazeName = MazeSelectManager.GetMazeTextName(model.Terrain, mazeLevel);
            var mazeNameText = isSeason
                ? mazeName
                : string.Format("{0} Lv.{1}", mazeName, mazeLevel);
            view.Init(mazeNameText, isSeason);
            view.SetEventDelegate(this);
            headerPresenter.SetHeaderProcessDelegate(this);
            headerPresenter.SetIsRankingScene(true);
            GetRanking();
        }

        private void GetRanking()
        {
            model.Load((rank, level, name, score, character) =>
            {
                if (!this) return false;
                view.AddScrollContent(rank, level, name, score, character);
                return true;
            }, (success, rank, time) =>
            {
                if (!this) return;
                if (!success) { view.ShowError(this); return; }
                view.SetMyRankingInfo(rank, time);
                isCompletedRankingInitProcess = true;
                FinishLoadingView();
            });
        }

        private void FinishLoadingView()
        {
            if (isCompletedHeaderInitProcess && isCompletedRankingInitProcess)
            {
                view.ShowContent();
            }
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

        public void LoadScene(string sceneName)
        {
            SceneLoader.Instance.LoadSceneAsync(sceneName);
        }

        public void ShowRankingRewardDialog()
        {
            view.ShowRewards(this, model.Rewards);
        }

        public void OnClickDialogCloseButton()
        {
            view.HideRewards();
        }

        public void OnClickErrorDialogButton()
        {
            LoadScene(OutGameScenes.TitleScene.ToString());
        }
    }
}
