using AnimationHander;
using Data;
using Error;
using GoogleMobileAds.Api;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Result
{
    // ResultViewからResultPresenterに依頼する処理のインターフェース
    public interface IResultEventDelegate
    {
        public bool IsAnimation();
        public void LoadScene(string sceneName, bool isRankingScene);
    }

    public abstract class ResultPresenterView : MonoBehaviour
    {
        // ResultViewの初期化用抽象メソッド
        public abstract void Init(string timerText, string mazeNameText, int mazeLevel, MazeTerrain terrain);
        // ResultViewにインターフェースを引継ぎする抽象メソッド
        public abstract void SetEventDelegate(IResultEventDelegate eventDelegate);
    }

    public class ResultPresenter : MonoBehaviour, IAnimationHandler, IResultEventDelegate, IErrorDialog
    {
        [SerializeField]
        private ResultView view = default;

        [SerializeField]
        private ResultModel model = default;

        [SerializeField]
        private GameObject loadingView = default;

        [SerializeField]
        private AnimationHandler overViewAnimationHander = default;

        [SerializeField]
        private GameObject overView = default;

        [SerializeField]
        private AdmobUnitBanner banner = default;

        [SerializeField]
        private GameObject errorDialogBackground = default;

        [SerializeField]
        private ErrorDialog errorDialog = default;

        private GameObject useCharacter = default;

        private bool isOverViewAnimation = false;

        public bool IsAnimation()
        {
            return isOverViewAnimation;
        }

        void Start()
        {
            errorDialogBackground.SetActive(false);
            // ロード画面を表示
            loadingView.SetActive(true);

            // リザルト画面のメイン処理
            ResultProcess();

            // ResultViewの初期化
            ViewInit();

            overViewAnimationHander.SetHandler(this);

            // 使用しているキャラクターを生成する
            useCharacter = model.InstantiateUseCharacter();

            // OverView中は使用キャラクターを隠す
            useCharacter.SetActive(false);

            // BGMの再生
            PlayOutGameBgm();
        }
        
        /// <summary>
        /// BGMの再生
        /// </summary>
        private void PlayOutGameBgm()
        {
            BgmManager.Instance.PlayOutGameBgm(false);
        }

        private void ResultProcess()
        {
            // 現在の自分のランキングを取得する
            model.GetMyRankingTime((isSuccess, myRankingTime) =>
            {
                if (!isSuccess)
                {
                    // エラー時
                    ShowErrorDialog();
                    return;
                }
                // New Recordかどうかを取得する
                bool isNewRecord = model.IsNewRecord(model.GetTimerText(), myRankingTime);

                // ランキングを更新する
                model.UpdateRanking(isSuccess =>
                {
                    if (!isSuccess)
                    {
                        // エラー時
                        ShowErrorDialog();
                        return;
                    }
                    // 続いて経験値を更新する
                    model.UpdateResult((isSuccess, updateLevel, updateExp, mazeExp) =>
                    {
                        if (!isSuccess)
                        {
                            // エラー時
                            ShowErrorDialog();
                            return;
                        }
                        // Viewのレベルと経験値表示更新
                        view.SetView(updateLevel, updateExp, model.GetMaxExpForCurrentLevel(), mazeExp, myRankingTime, isNewRecord);

                        // ロード画面の終了処理
                        FinishLoadingView();
                    });
                });
            });
        }

        /// <summary>
        /// Viewの初期化
        /// </summary>
        private void ViewInit()
        {
            // タイマーテキストを取得する
            var timerText = model.GetTimerText();
            // 迷路名を取得する
            var mazeName = model.GetMazeName();
            // 迷路のレベルを取得する
            var mazeLevel = model.GetMazeLevel();
            // 迷路の地形を取得する
            var terrain = model.GetMazeTerrain();

            // ResultViewの初期化
            view.Init(timerText, mazeName, mazeLevel, terrain);
            // ResultViewにインターフェースを渡す
            view.SetEventDelegate(this);
        }

        /// <summary>
        /// ロード画面の終了
        /// </summary>
        private void FinishLoadingView()
        {
            // ロード画面の非表示
            loadingView.SetActive(false);

            // オーバー画面の表示
            overView.SetActive(true);
            isOverViewAnimation = true;
        }

        /// <summary>
        /// OverViewアニメーションの終了イベント
        /// </summary>
        public void OnAnimationComplete()
        {
            isOverViewAnimation = false;

            // 広告バナーの表示
            banner.ShowBanner(AdPosition.BottomRight);

            // 使用キャラクターを表示させる
            useCharacter.SetActive(true);
        }

        public void LoadScene(string sceneName, bool isRankingScene)
        {
            // 広告バナーの破棄
            banner.DestroyBanner();

            if (isRankingScene)
            {
                // ランキング画面に遷移する場合、ランキング表示情報のデータを格納する
                RankingDataTransfer.mazeTerrain = model.GetMazeTerrain();
                RankingDataTransfer.mazeLevel = model.GetMazeLevel();
                RankingDataTransfer.mazeRankingReward = model.GetMazeRankingRewards();
            }
            
            SceneLoader.Instance.LoadSceneAsync(sceneName, isRankingScene ? LoadSceneMode.Additive : LoadSceneMode.Single);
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
            LoadScene(OutGameScenes.TitleScene.ToString(), false);
        }
    }
}
