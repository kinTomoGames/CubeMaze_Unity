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
        int GetLevelNumber(int index);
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
        private bool stageError;
        private bool awaitingReward;
        private MazeData selected;
        private MazeStage prepared;
        private string character;

        public int GetLevelNumber(int index) => model.Stages.Stage(selectedThumbnailIndex, index).levelNumber;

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
            if (entering) return;
            var stage = model.Stages.Stage(selectedThumbnailIndex, dataIndex);
            if (!stage.isOpen)
            {
                view.ShowLocked(this, stage.openCondition);
                return;
            }
            if (selected != stage) prepared = null;
            selected = stage;
            var name = MazeSelectManager.GetMazeTextName(stage.terrain, stage.levelNumber);
            view.ShowInfo(this, stage.terrain, name, stage.levelNumber, stage.fullScreenMaxCount,
                model.CostsStamina(stage.levelNumber, inSeasonNumber), stage.rankingRewards);
        }

        public void OnClickDialogButton(bool isOk, int level)
        {
            if (entering || selected == null || selected.levelNumber != level) return;
            if (!isOk)
            {
                prepared = null;
                selected = null;
                view.HideInfo();
                return;
            }

            entering = true;
            if (prepared)
            {
                view.HideBanner();
                view.SetLoading(true);
                EnterPreparedStage();
                return;
            }
            character = InternalData.GetUseCharacterName();
            view.HideBanner();
            view.SetLoading(true);
            if (!SceneLoader.Instance || !Application.CanStreamedLevelBeLoaded(StageLoader.SceneName))
            {
                FailStage();
                return;
            }

            // 入場処理より先にPrefabを確保し、未収録コースでの消費を防ぐ。
            StartCoroutine(StageLoader.Load(selected.terrain, level, OnPrepared));
        }

        private void OnPrepared(MazeStage stage)
        {
            if (!this || !entering) return;
            if (!stage) { FailStage(); return; }
            prepared = stage;
            if (selected.terrain != MazeTerrain.Season)
            {
                EnterPreparedStage();
                return;
            }

            model.EnterSeason(selected.levelNumber, entry =>
            {
                if (!this || !entering) return;
                if (entry == SeasonEntry.Start) { EnterPreparedStage(); return; }
                if (entry == SeasonEntry.Failed)
                {
                    prepared = null;
                    entering = false;
                    view.ShowError(this);
                    return;
                }
                awaitingReward = true;
                view.SetLoading(false);
                view.ShowBanner(AdPosition.BottomRight);
                view.ShowReward(this, selected.levelNumber);
            });
        }

        private void FailStage()
        {
            stageError = true;
            view.ShowError(this, prepared ? "迷路を開始できませんでした。もう一度スタートを押してください。"
                : "迷路を読み込めませんでした。別の迷路を選択してください。");
        }

        private void EnterPreparedStage()
        {
            model.PrepareGame(selected, character);
            StageLoader.Prepare(prepared);
            if (!SceneLoader.Instance.TryLoadSceneAsync(StageLoader.SceneName))
            {
                StageLoader.Take();
                FailStage();
                return;
            }
            BgmManager.Instance.StopPlayingBgm();
            prepared = null;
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
            if (!awaitingReward || selectSeason != selected.levelNumber) return;
            awaitingReward = false;
            view.HideReward();
            if (!isOk)
            {
                entering = false;
                prepared = null;
                return;
            }

            view.SetLoading(true);
            BgmManager.Instance.StopPlayingBgm();
            view.HideBanner();
            view.PlayReward(success =>
            {
                if (!this || !prepared) return;
                if (!success)
                {
                    BgmManager.Instance.PlayOutGameBgm(false);
                    prepared = null;
                    stageError = true;
                    view.ShowError(this, "広告を視聴できませんでした。もう一度お試しください。");
                    return;
                }
                EnterPreparedStage();
            });
        }

        public void OnClickErrorDialogButton()
        {
            if (stageError)
            {
                stageError = false;
                view.HideError();
                // 同じ選択の再試行では許可済みの入場を使い、広告・スタミナ判定を繰り返さない。
                entering = false;
                if (!prepared) view.HideInfo();
                view.ShowBanner(AdPosition.BottomRight);
                return;
            }
            LoadScene(OutGameScenes.TitleScene.ToString());
        }
    }
}
