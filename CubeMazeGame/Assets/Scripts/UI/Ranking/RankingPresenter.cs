using UnityEngine;
using Header;
using Data;
using Error;
using System.Reflection;

namespace Ranking
{
    // RankingViewからRankingPresenterに依頼する処理のインターフェース
    public interface IRankingEventDelegate
    {
        public void LoadScene(string sceneName);

        public void ShowRankingRewardDialog();
    }

    public abstract class RankingPresenterView : MonoBehaviour
    {
        // RankingViewの初期化用抽象メソッド
        public abstract void Init(string mazeNameText, bool isSeason);
        // RankingViewにインターフェースを引継ぎする抽象メソッド
        public abstract void SetEventDelegate(IRankingEventDelegate eventDelegate);
    }

    public class RankingPresenter : MonoBehaviour, IRankingEventDelegate, IHeaderProcessDelegate, IRankingRewardDialogDelegate, IErrorDialog
    {
        [SerializeField]
        private RankingView view = default;

        [SerializeField]
        private RankingModel model = default;

        [SerializeField]
        private Transform rankingScrollContentTransform = default;

        [SerializeField]
        private GameObject rankingContentViewObject = default;

        [SerializeField]
        private GameObject loadingView = default;

        [SerializeField]
        private GameObject overView = default;

        [SerializeField]
        private HeaderPresenter headerPresenter = default;

        [SerializeField]
        private GameObject rankingRewardDialogBackground = default;

        [SerializeField]
        private RankingRewardDialog rankingRewardDialog = default;

        [SerializeField]
        private GameObject errorDialogBackground = default;

        [SerializeField]
        private ErrorDialog errorDialog = default;

        private bool isCompletedHeaderInitProcess = false;

        private bool isCompletedRankingInitProcess = false;

        void Start()
        {
            isCompletedHeaderInitProcess = false;
            isCompletedRankingInitProcess = false;

            errorDialogBackground.SetActive(false);

            // ランキング報酬ダイアログを閉じる
            rankingRewardDialogBackground.SetActive(false);

            // ロード画面を表示
            loadingView.SetActive(true);

            // シーズンかどうか
            bool isSeason = model.GetMazeTerrain() == MazeTerrain.Season;

            // 迷路名
            var mazeLevel = model.GetMazeLevel();
            var mazeName = MazeSelectManager.GetMazeTextName(model.GetMazeTerrain(), mazeLevel);
            var mazeNameText = isSeason
                ? mazeName
                : string.Format("{0} Lv.{1}", mazeName, mazeLevel);

            view.Init(mazeNameText, isSeason);
            view.SetEventDelegate(this);

            headerPresenter.SetHeaderProcessDelegate(this);
            headerPresenter.SetIsRankingScene(true);

            // ランキングを取得する
            GetRanking();
        }

        /// <summary>
        /// ランキングを取得する
        /// </summary>
        private void GetRanking()
        {
            // ランキングを取得する
            model.GetRanking(async (isSuccess, dataList) =>
            {
                if (!isSuccess)
                {
                    // エラー時
                    ShowErrorDialog();
                    return;
                }
                int myRank = -1;
                string myRankingTime = null;
                foreach (var data in dataList)
                {
                    var rank = data.Position + 1;
                    var name = data.DisplayName;
                    var scoreTime = data.StatValue;

                    string playFabId = data.PlayFabId;

                    if (name == InternalData.GetPlayerName())
                    {
                        // 自分の場合
                        myRank = rank;
                        myRankingTime = model.GetTime(scoreTime);
                    }

                    // ユーザーのレベルと使用キャラを非同期で取得し、完了を待つ
                    var (level, useCharacterName) = await model.GetUserLevelUseCharacterAsync(playFabId);

                    // スクロールコンテンツを追加
                    AddScrollContent(rank, level, name, scoreTime, useCharacterName);
                }

                view.SetMyRankingInfo(myRank, myRankingTime);

                isCompletedRankingInitProcess = true;

                // ロード画面の終了
                FinishLoadingView();
            });
        }

        /// <summary>
        /// コンテンツの追加処理
        /// </summary>
        /// <param name="rank"></param>
        /// <param name="level"></param>
        /// <param name="name"></param>
        /// <param name="scoreTime"></param>
        /// <param name="useCharacterName"></param>
        private void AddScrollContent(int rank, int level, string name, int scoreTime, string useCharacterName)
        {
            // プレハブをインスタンス化
            GameObject content = Instantiate(rankingContentViewObject, rankingScrollContentTransform);

            // アイテムの名前を設定 (UIの場合はテキストなどの変更)
            var rankingContentView = content.GetComponentInChildren<RankingContentView>();
            if (rankingContentView != null)
            {
                // コンテンツを初期化
                rankingContentView.Init(rank, level, name, scoreTime, useCharacterName);
            }
        }

        /// <summary>
        /// ロード画面の終了処理
        /// </summary>
        private void FinishLoadingView()
        {
            if (isCompletedHeaderInitProcess && isCompletedRankingInitProcess)
            {
                // ヘッダーと迷路選択画面の初期プロセスが完了した場合

                // overViewのアニメーション開始
                overView.SetActive(true);

                // ロード画面の非表示
                loadingView.SetActive(false);
            }
        }

        /// <summary>
        /// Headerプロセスが完了した時のコールバック
        /// </summary>
        /// <param name="isSuccess"></param>
        public void OnCompleteHeaderProcessInitialize(bool isSuccess)
        {
            if (!isSuccess)
            {
                // エラー時
                ShowErrorDialog();
                return;
            }
            isCompletedHeaderInitProcess = true;

            // ロード画面を終了する
            FinishLoadingView();
        }

        /// <summary>
        /// シーン移動する
        /// </summary>
        /// <param name="sceneName"></param>
        public void LoadScene(string sceneName)
        {
            SceneLoader.Instance.LoadSceneAsync(sceneName);
        }

        /// <summary>
        /// ランキング報酬ダイアログを表示する
        /// </summary>
        public void ShowRankingRewardDialog()
        {
            // ランキング報酬ダイアログの初期化
            rankingRewardDialog.Init(this, model.GetMazeRankingRewards());
            // ランキング報酬ダイアログの表示
            rankingRewardDialogBackground.SetActive(true);
        }

        /// <summary>
        /// ランキング報酬ダイアログを閉じる
        /// </summary>
        public void OnClickDialogCloseButton()
        {
            // ランキング報酬ダイアログを閉じる
            rankingRewardDialogBackground.SetActive(false);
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
    }
}
