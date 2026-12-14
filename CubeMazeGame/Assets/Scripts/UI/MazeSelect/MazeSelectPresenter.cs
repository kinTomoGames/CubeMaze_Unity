using System.Collections.Generic;
using AnimationHander;
using Data;
using Error;
using GoogleMobileAds.Api;
using Header;
using SeasonStamina;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace MazeSelect
{
    public interface IMazeSelectEventDelegate
    {
        public bool IsChangeThumbnail(int changeIndex);
        public void SetSelectedThumbnailIndex(int index);
        public string GetMazeTerrainSpriteName(int dataIndex);
        public int GetLevelCountFromIndex(int dataIndex);
        public bool IsAnimation();
        public void SelectMaze(int dataIndex);
        public bool GetIsOpenMaze(int dataIndex);
    }

    public class MazeSelectPresenter : MonoBehaviour
        , IMazeSelectEventDelegate
        , IAnimationHandler
        , IMazeSelectInfoDialogDelegate
        , IMazeSelectNotOpenDialogDelegate
        , IHeaderProcessDelegate
        , IAdMobRewardDialog
        , IErrorDialog
    {
        [SerializeField] private MazeSelectPresenterView view;
        [SerializeField] private HeaderPresenter headerPresenter;
        private readonly MazeSelectModel model = new MazeSelectModel();

        private int selectedThumbnailIndex;
        private int inSeasonNumber;
        private bool isOverViewAnimation;
        private bool isCompletedHeaderInitProcess;
        private bool isCompletedMazeSelectInitProcess;
        private bool entering;

        public bool IsAnimation() => isOverViewAnimation;
        public void SetSelectedThumbnailIndex(int index) => selectedThumbnailIndex = index;

        void Start()
        {
            isCompletedHeaderInitProcess = false;
            isCompletedMazeSelectInitProcess = false;
            view.Begin();
            view.HideInfo();
            view.HideReward();
            view.SetEventDelegate(this);
            headerPresenter.SetHeaderProcessDelegate(this);
            model.GetMazeData(OnMazeData);
            view.BindAnimation(this);
        }

        public bool IsChangeThumbnail(int changeIndex)
        {
            return selectedThumbnailIndex != changeIndex;
        }

        private void OnMazeData(bool isSuccess, int season)
        {
            if (!this) return;
            if (!isSuccess)
            {
                view.ShowError(this);
                return;
            }
            int thumbnailMaxCount = model.Stages.GetMazeTerrainCount();
            int levelMaxCount = GetLevelCountFromIndex(0);
            view.Init(thumbnailMaxCount, levelMaxCount);
            isCompletedMazeSelectInitProcess = true;
            inSeasonNumber = season;
            FinishLoadingView();
        }

        private void FinishLoadingView()
        {
            if (isCompletedHeaderInitProcess && isCompletedMazeSelectInitProcess)
            {
                isOverViewAnimation = true;
                view.ShowContent();
            }
        }

        public string GetMazeTerrainSpriteName(int dataIndex)
        {
            var terrain = model.Stages.GetMazeTerrainFromIndex(dataIndex);
            return MazeRules.Name(terrain);
        }

        public int GetLevelCountFromIndex(int dataIndex)
        {
            var terrain = model.Stages.GetMazeTerrainFromIndex(dataIndex);
            return model.Stages.GetLevelCount(terrain);
        }

        public void OnAnimationComplete()
        {
            isOverViewAnimation = false;
            view.ShowBanner(AdPosition.BottomRight);
        }

        public bool GetIsOpenMaze(int dataIndex)
        {
            return model.Stages.Stage(selectedThumbnailIndex, dataIndex).isOpen;
        }

        public void SelectMaze(int dataIndex)
        {
            var stage = model.Stages.Stage(selectedThumbnailIndex, dataIndex);
            if (!stage.isOpen)
            {
                view.ShowLocked(this, stage.openCondition);
                return;
            }
            var name = MazeSelectManager.GetMazeTextName(stage.terrain, dataIndex + 1);
            view.ShowInfo(this, stage.terrain, name, dataIndex, stage.fullScreenMaxCount,
                model.CostsStamina(dataIndex, inSeasonNumber), stage.rankingRewards);
        }

        public void OnClickDialogButton(bool isOk, int dataIndex)
        {
            if (!isOk)
            {
                view.HideInfo();
                return;
            }
            if (entering) return;
            entering = true;
            view.HideBanner();
            view.SetLoading(true);
            if (!model.IsSeason(selectedThumbnailIndex, dataIndex))
            {
                LoadInGameScene(dataIndex);
                return;
            }
            model.EnterSeason(dataIndex + 1, entry =>
            {
                if (!this) return;
                if (entry == SeasonEntry.Start) { LoadInGameScene(dataIndex); return; }
                entering = false;
                if (entry == SeasonEntry.Failed) { view.ShowError(this); return; }
                view.SetLoading(false);
                view.ShowBanner(AdPosition.BottomRight);
                view.ShowReward(this, dataIndex + 1);
            });
        }

        public void OnClickCloseButton()
        {
            view.HideInfo();
        }

        public void OnClickRankingButton(MazeTerrain terrain, int level, List<MazeRankingReward> mazeRankingRewards)
        {
            view.HideBanner();
            model.PrepareRanking(terrain, level, mazeRankingRewards);
            LoadScene(OutGameScenes.RankingScene.ToString(), LoadSceneMode.Additive);
        }

        public void LoadScene(string sceneName, LoadSceneMode mode = LoadSceneMode.Single)
        {
            SceneLoader.Instance.LoadSceneAsync(sceneName, mode);
        }

        public void LoadInGameScene(int dataIndex)
        {
            BgmManager.Instance.StopPlayingBgm();
            view.HideBanner();
            var sceneName = model.PrepareGame(selectedThumbnailIndex, dataIndex);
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

        public void OnClickAdMobRewardDialogButton(bool isOk, int selectSeason)
        {
            if (!isOk)
            {
                view.HideReward();
                return;
            }
            BgmManager.Instance.StopPlayingBgm();
            view.HideBanner();
            view.PlayReward(success =>
            {
                if (!this) return;
                if (!success)
                {
                    BgmManager.Instance.PlayOutGameBgm(false);
                    view.ShowBanner(AdPosition.BottomRight);
                    view.ShowError(this);
                    return;
                }
                LoadInGameScene(selectSeason - 1);
            });
        }

        public void OnClickErrorDialogButton()
        {
            LoadScene(OutGameScenes.TitleScene.ToString());
        }
    }
}
