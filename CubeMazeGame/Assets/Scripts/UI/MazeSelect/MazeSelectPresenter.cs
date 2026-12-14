using System.Collections.Generic;
using AnimationHander;
using API;
using Data;
using Error;
using GoogleMobileAds.Api;
using Header;
using SeasonStamina;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace MazeSelect
{
    // MazeSelectViewからHomePresenterに依頼する処理のインターフェース
    public interface IMazeSelectEventDelegate
    {
        public bool IsChangeThmbnail(int changeIndex);
        public void SetSelectedThumbnailIndex(int index);
        public string GetMazeTerrainSpriteName(int dataIndex);
        public int GetLevelCountFromIndex(int dataIndex);
        public bool IsAnimation();
        public void SelectMaze(int dataIndex, bool isOpen);
        public bool GetIsOpenMaze(int dataIndex);
    }

    public abstract class MazeSelectPresenterView : MonoBehaviour
    {
        // MazeSelectViewの初期化用抽象メソッド
        public abstract void Init(int thumbnailMaxCount, int levelMaxCount);
        // MazeSelectViewにインターフェースを引継ぎする抽象メソッド
        public abstract void SetEventDelegate(IMazeSelectEventDelegate eventDelegate);
    }

    public class MazeSelectPresenter : MonoBehaviour
        , IMazeSelectEventDelegate
        , IMazeSelectModelEventDelegate
        , IAnimationHandler
        , IMazeSelectInfoDialogDelegate
        , IMazeSelectNotOpenDialogDelegate
        , IHeaderProcessDelegate
        , IAdMobRewardDialog
        , IErrorDialog
    {
        [SerializeField]
        private MazeSelectView view = default;

        [SerializeField]
        private AnimationHandler overViewAnimationHander = default;

        [SerializeField]
        private GameObject overView = default;

        [SerializeField]
        private GameObject loadingView = default;

        [SerializeField]
        private MazeSelectInfoDialog mazeSelectInfoDialog = default;

        [SerializeField]
        private MazeSelectNotOpenDialog mazeSelectNotOpenDialog = default;

        [SerializeField]
        private GameObject mazeSelectInfoDialogGameObject = default;

        [SerializeField]
        private HeaderPresenter headerPresenter = default;

        [SerializeField]
        private AdmobUnitBanner banner = default;

        [SerializeField]
        private GameObject adMobRewardDialogBackground = default;

        [SerializeField]
        private AdMobRewardDialog adMobRewardDialog = default;

        [SerializeField]
        private AdmobUnitReward admobUnitReward = default;

        [SerializeField]
        private GameObject errorDialogBackground = default;

        [SerializeField]
        private ErrorDialog errorDialog = default;

        private MazeSelectModel model = default;

        private MazeSelectManager manager = default;

        private int selectedThumbnailIndex = 0;

        private int inSeasonNumber = 0;

        private bool isOverViewAnimation = false;

        private bool isCompletedHeaderInitProcess = false;

        private bool isCompletedMazeSelectInitProcess = false;

        public bool IsAnimation()
        {
            return isOverViewAnimation;
        }

        public void SetSelectedThumbnailIndex(int index)
        {
            selectedThumbnailIndex = index;
        }

        void Start()
        {
            isCompletedHeaderInitProcess = false;
            isCompletedMazeSelectInitProcess = false;

            // ダイアログの非表示
            errorDialogBackground.SetActive(false);
            mazeSelectInfoDialogGameObject.SetActive(false);
            adMobRewardDialogBackground.SetActive(false);

            // ロード画面の表示
            loadingView.SetActive(true);

            // HeaderViewにインターフェースを渡す
            view.SetEventDelegate(this);
            headerPresenter.SetHeaderProcessDelegate(this);

            // マネージャーの生成
            manager = new MazeSelectManager();
            // マネージャーの初期化
            manager.Init();

            // Modelの生成
            model = new MazeSelectModel();
            // Modelへ迷路データ取得依頼
            model.GetMazeData(this);

            overViewAnimationHander.SetHandler(this);
        }

        /// <summary>
        /// サムネイルを変更したかどうか
        /// </summary>
        /// <param name="changeIndex">確認するサムネイルのIndex</param>
        /// <returns>trueの場合、変更</returns>
        public bool IsChangeThmbnail(int changeIndex)
        {
            return selectedThumbnailIndex != changeIndex;
        }

        /// <summary>
        /// 迷路データを取得した後のコールバック
        /// </summary>
        /// <param name="mazeData"></param>
        public void OnMazeData(bool isSuccess, List<MazeData> mazeData, int season)
        {
            if (!isSuccess)
            {
                // エラー時
                ShowErrorDialog();
                return;
            }

            // 迷路情報を管理クラスに格納する
            foreach (MazeData data in mazeData)
            {
                manager.Add(data);
            }

            // サムネイルの最大数を取得する
            int thumbnailMaxCount = manager.GetMazeTerrainCount();

            // レベルの最大数を取得する(1番最初に選択されるのはRedBrickなので固定で設定)
            int levelMaxCount = manager.GetLevelCount(MazeTerrain.RedBrick);

            // MazeSelectViewの初期化
            view.Init(thumbnailMaxCount, levelMaxCount);

            isCompletedMazeSelectInitProcess = true;
            inSeasonNumber = season;

            // ロード画面の非表示し、overViewのアニメーション開始
            FinishLoadingView();
        }

        /// <summary>
        /// ロード画面の終了処理
        /// </summary>
        private void FinishLoadingView()
        {
            if (isCompletedHeaderInitProcess && isCompletedMazeSelectInitProcess)
            {
                // ヘッダーと迷路選択画面の初期プロセスが完了した場合

                // overViewのアニメーション開始
                overView.SetActive(true);
                isOverViewAnimation = true;

                // ロード画面の非表示
                loadingView.SetActive(false);
            }
        }

        /// <summary>
        /// 迷路地形のSprite用のファイル名取得
        /// </summary>
        /// <param name="dataIndex"></param>
        /// <returns></returns>
        public string GetMazeTerrainSpriteName(int dataIndex)
        {
            var terrain = manager.GetMazeTerrainFromIndex(dataIndex);
            switch (terrain)
            {
                case MazeTerrain.RedBrick:
                    return "Red_Brick";
                case MazeTerrain.WhiteBrick:
                    return "White_Brick";
                case MazeTerrain.Sky:
                    return "Sky";
                case MazeTerrain.Grass:
                    return "Grass";
                case MazeTerrain.Season:
                    return "Season";
                default:
                    return "";
            }
        }

        /// <summary>
        /// データインデックスからレベルの最大数を取得
        /// </summary>
        /// <param name="dataIndex"></param>
        /// <returns></returns>
        public int GetLevelCountFromIndex(int dataIndex)
        {
            // データインデックスから迷路の地形を取得する
            var terrain = manager.GetMazeTerrainFromIndex(dataIndex);
            // 迷路の地形からレベルの最大値を取得する
            return manager.GetLevelCount(terrain);
        }

        /// <summary>
        /// OverViewアニメーションの終了イベント
        /// </summary>
        public void OnAnimationComplete()
        {
            isOverViewAnimation = false;

            // 広告バナーの表示
            banner.ShowBanner(AdPosition.BottomRight);
        }

        /// <summary>
        /// 迷路がオープンしているかどうかを取得
        /// </summary>
        /// <param name="dataIndex"></param>
        /// <returns></returns>
        public bool GetIsOpenMaze(int dataIndex)
        {
            return manager.GetIsOpenMaze(selectedThumbnailIndex, dataIndex);
        }

        /// <summary>
        /// 迷路を選択した場合
        /// </summary>
        /// <param name="dataIndex"></param>
        public void SelectMaze(int dataIndex, bool isOpen)
        {
            if (!isOpen)
            {
                // 解放していない場合
                // 解放条件を取得する
                var openCondition = manager.GetMazeOpenCondition(selectedThumbnailIndex, dataIndex);

                mazeSelectNotOpenDialog.Init(this, openCondition);

                // 迷路開放ダイアログの表示
                mazeSelectInfoDialog.gameObject.SetActive(false);
                mazeSelectNotOpenDialog.gameObject.SetActive(true);

                // ダイアログの表示
                mazeSelectInfoDialogGameObject.SetActive(true);
                return;
            }

            // データインデックスから迷路の地形を取得する
            var terrain = manager.GetMazeTerrainFromIndex(selectedThumbnailIndex);

            // 地形から地形表示用テキストを取得する
            var terrainText = MazeSelectManager.GetMazeTextName(terrain, dataIndex + 1);

            // マップ拡大上限を取得
            var maxCount = manager.GetMazeFullScreenMaxCount(selectedThumbnailIndex, dataIndex);

            // ランキング報酬を取得
            var mazeRankingRewards = manager.GetMazeRankingRewards(selectedThumbnailIndex, dataIndex);

            // 選択ダイアログの初期化
            mazeSelectInfoDialog.Init(this, terrain, terrainText, dataIndex, maxCount, inSeasonNumber, mazeRankingRewards);

            // 選択ダイアログの表示
            mazeSelectInfoDialog.gameObject.SetActive(true);
            mazeSelectNotOpenDialog.gameObject.SetActive(false);
            // ダイアログの表示
            mazeSelectInfoDialogGameObject.SetActive(true);
        }

        /// <summary>
        /// 選択ダイアログのボタンクリックハンドリング
        /// </summary>
        /// <param name="isOk"></param>
        public void OnClickDialogButton(bool isOk, int dataIndex)
        {
            if (!isOk)
            {
                // キャンセルの場合、ダイアログを非表示にする
                mazeSelectInfoDialogGameObject.SetActive(false);
                return;
            }
            // OKの場合
            // 広告バナーの破棄
            banner.DestroyBanner();
            // ロード画面の表示
            loadingView.SetActive(true);

            if (manager.GetMazeSceneName(selectedThumbnailIndex, dataIndex).Contains("Season"))
            {
                // シーズンの場合の処理を開始
                SeasonStartProcess(dataIndex + 1);
            }
            else
            {
                // シーズン以外の場合、シーン移動
                LoadInGameScene(dataIndex);
            }
        }

        /// <summary>
        /// シーズンの開始処理
        /// </summary>
        /// <param name="selectSeason"></param>
        private void SeasonStartProcess(int selectSeason)
        {
            // 最初に現在開催中のシーズンを取得する
            model.GetSeason((isSuccess, season) =>
            {
                if (!isSuccess)
                {
                    // エラー時
                    ShowErrorDialog();
                    return;
                }
                // 成功時
                if (season == selectSeason)
                {
                    // 選択したシーズンと現在開催中のシーズンが同じ場合
                    
                    if (InternalData.GetNowSeasonStamina() > 0)
                    {
                        // 内部データのシーズンスタミナがある場合
                        // サーバーからシーズンスタミナを取得する
                        SeasonApi.GetSeasonStamina((isSuccess, seasonStamina) =>
                        {
                            if (!isSuccess)
                            {
                                // エラー時
                                ShowErrorDialog();
                                return;
                            }
                            // 成功時
                            if (seasonStamina > 0)
                            {
                                // サーバーのシーズンスタミナがある場合
                                // 消費後のスタミナを取得する
                                var staminaAfterConsumption = seasonStamina - 1;
                                // スタミナを消費して開始する
                                StartByConsumingStamina(selectSeason, staminaAfterConsumption);
                            }
                            else
                            {
                                // サーバーのシーズンスタミナがない場合
                                // ここは通らないはず。通る場合は改ざんしている可能性あり
                                ShowErrorDialog();
                                return;
                            }
                        });
                    }
                    else
                    {
                        // シーズンスタミナがない場合
                        // 翌日になっていてシーズンスタミナが更新される場合があるので確認する
                        headerPresenter.UpdateSeasonStamina((isSuccess, isUpdatingMaxSeasonStamina) =>
                        {
                            if (!isSuccess)
                            {
                                // エラー時
                                ShowErrorDialog();
                                return;
                            }

                            if (isUpdatingMaxSeasonStamina)
                            {
                                // シーズンスタミナを最大まで更新された場合
                                // 消費後のスタミナを取得する
                                var staminaAfterConsumption = SeasonStaminaController.SEASON_STAMINA_MAX_COUNT - 1;
                                StartByConsumingStamina(selectSeason, staminaAfterConsumption);
                            }
                            else
                            {
                                // スタミナが更新されなかった場合
                                // ロード画面の非表示
                                loadingView.SetActive(false);
                                // 広告バナーの表示
                                banner.ShowBanner(AdPosition.BottomRight);

                                // 動画広告を表示してからゲームを開始するかどうかのダイアログを表示してOKの場合開始する
                                adMobRewardDialog.Init(this, selectSeason);

                                adMobRewardDialogBackground.SetActive(true);
                            }
                        });
                    }
                }
                else
                {
                    // 現在開催中ではないシーズンの場合、シーン移動
                    LoadInGameScene(selectSeason - 1);
                }
            });
        }

        /// <summary>
        /// スタミナを消費して開始する
        /// </summary>
        private void StartByConsumingStamina(int selectSeason, int staminaAfterConsumption)
        {
            // スタミナを消費する
            SeasonApi.SaveSeasonStamina(staminaAfterConsumption, isSuccess =>
            {
                if (!isSuccess)
                {
                    // エラー時
                    ShowErrorDialog();
                    return;
                }
                // 成功時、内部データのシーズンスタミナを更新する
                InternalData.SaveNowSeasonStamina(staminaAfterConsumption);

                Debug.Log("Season Maze Start!");
                // シーンをロードしてゲームを開始
                LoadInGameScene(selectSeason - 1);
            });
        }

        /// <summary>
        /// 遊べない迷路を選択した後のダイアログを閉じる場合
        /// </summary>
        /// <exception cref="System.NotImplementedException"></exception>
        public void OnClickCloseButton()
        {
            // 選択ダイアログの表示
            mazeSelectInfoDialogGameObject.SetActive(false);
        }

        public void OnClickRankingButton(MazeTerrain terrain, int level, List<MazeRankingReward> mazeRankingRewards)
        {
            // 広告バナーの破棄
            banner.DestroyBanner();

            // ランキング表示情報を引き継ぐためにデータを格納
            RankingDataTransfer.mazeTerrain = terrain;
            RankingDataTransfer.mazeLevel = level;
            RankingDataTransfer.mazeRankingReward = mazeRankingRewards;

            // ランキング画面に遷移
            LoadScene(OutGameScenes.RankingScene.ToString(), LoadSceneMode.Additive);
        }

        public void LoadScene(string sceneName, LoadSceneMode mode = LoadSceneMode.Single)
        {
            // シーン移動
            SceneLoader.Instance.LoadSceneAsync(sceneName, mode);
        }

        /// <summary>
        /// インゲームシーンに移動する
        /// </summary>
        /// <param name="dataIndex">レベル -1</param>
        public void LoadInGameScene(int dataIndex)
        {
            // GBMを止める
            BgmManager.Instance.StopPlayingBgm();

            // 広告バナーの破棄
            banner.DestroyBanner();

            // ゲーム情報を引き継ぐためにデータを格納
            // 地形データを格納
            InGameDataTransfer.mazeTerrain = manager.GetMazeTerrainFromIndex(selectedThumbnailIndex);
            // レベルを格納
            InGameDataTransfer.mazeLevel = dataIndex  + 1;
            // 使用キャラクターを格納
            InGameDataTransfer.useCharacter = model.GetUseCharacter();
            // 獲得経験値を格納
            InGameDataTransfer.mazeExp = manager.GetMazeExp(selectedThumbnailIndex, dataIndex);
            // 迷路のマップ拡大上限を格納
            InGameDataTransfer.fullScreenMaxCount = manager.GetMazeFullScreenMaxCount(selectedThumbnailIndex, dataIndex);
            // 迷路ランキング報酬
            InGameDataTransfer.mazeRankingRewards = manager.GetMazeRankingRewards(selectedThumbnailIndex, dataIndex);

            // シーン名を取得する
            var sceneName = manager.GetMazeSceneName(selectedThumbnailIndex, dataIndex);

            // シーン移動
            SceneLoader.Instance.LoadSceneAsync(sceneName);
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
        /// AdMob動画報酬ダイアログのボタンクリックコールバック
        /// </summary>
        /// <param name="isOk"></param>
        public void OnClickAdMobRewardDialogButton(bool isOk, int selectSeason)
        {
            if (!isOk)
            {
                // 動画を観ない場合、ダイアログを閉じる
                adMobRewardDialogBackground.SetActive(false);
                return;
            }
            // 動画を観る場合、
            // GBMを止める
            BgmManager.Instance.StopPlayingBgm();

            // 広告バナーの破棄
            banner.DestroyBanner();

            // 広告動画を再生する
            admobUnitReward.ShowRewardAd(result =>
            {
                if (result == null)
                {
                    // エラー時
                    // GBMを再生する
                    BgmManager.Instance.PlayOutGameBgm(false);

                    // 広告バナーの表示
                    banner.ShowBanner(AdPosition.BottomRight);

                    ShowErrorDialog();
                    return;
                }
                // 成功時、インゲームを開始する
                LoadInGameScene(selectSeason - 1);
            });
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
