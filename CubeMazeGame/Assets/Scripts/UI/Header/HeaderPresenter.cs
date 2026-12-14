using System;
using GoogleMobileAds.Api;
using SeasonStamina;
using UnityEngine;

namespace Header
{
    // HeaderViewからHomePresenterに依頼する処理のインターフェース
    public interface IHeaderEventDelegate
    {
        public void LoadScene(string sceneName);
    }

    public interface IHeaderProcessDelegate
    {
        public void OnCompleteHeaderProcessInitialize(bool isSuccess);
    }

    public abstract class HeaderPresenterView : MonoBehaviour
    {
        // HeaderViewの初期化用抽象メソッド
        public abstract void Init(string playerName, int playerLevel);
        // HeaderViewにインターフェースを引継ぎする抽象メソッド
        public abstract void SetEventDelegate(IHeaderEventDelegate eventDelegate);

        public abstract void SetBackButtonImage();
    }

    public class HeaderPresenter : MonoBehaviour, IHeaderEventDelegate, ISeasonStaminaController
    {
        [SerializeField]
        private HeaderView view = default;

        [SerializeField]
        private HeaderModel model = default;

        [SerializeField]
        private SeasonStaminaController seasonStaminaController = default;

        [SerializeField]
        private AdmobUnitBanner banner = default;

        private bool isRankingScene = false;

        private IHeaderProcessDelegate headerProcessDelegate;

        void Start()
        {
            // HeaderViewの初期化
            view.Init(model.GetPlayerName(), model.GetPlayerLevel());
            // HeaderViewにインターフェースを渡す
            view.SetEventDelegate(this);

            // シーズンスタミナを更新する
            seasonStaminaController.SetDelegate(this);
        }

        public void SetHeaderProcessDelegate(IHeaderProcessDelegate processDelegate)
        {
            headerProcessDelegate = processDelegate;
        }

        
        public void UpdateSeasonStamina(Action<bool, bool> callback)
        {
            // シーズンスタミナを更新
            seasonStaminaController.UpdateSeasonStamina((isSuccess, isUpdatingMaxSeasonStamina) =>
            {
                callback.Invoke(isSuccess, isUpdatingMaxSeasonStamina);
            });
        }

        /// <summary>
        /// ランキングシーンかどうかをセット
        /// </summary>
        /// <param name="isRanking"></param>
        public void SetIsRankingScene(bool isRanking)
        {
            isRankingScene = isRanking;

            if (isRanking)
            {
                // ランキング画面の場合、ヘッダーの戻るボタンを設定
                view.SetBackButtonImage();
            }
        }

        /// <summary>
        /// シーン移動する
        /// </summary>
        /// <param name="sceneName"></param>
        public void LoadScene(string sceneName)
        {
            if (isRankingScene)
            {
                if (banner == null)
                {
                    banner = GameObject.Find("AdMobBanner").GetComponent<AdmobUnitBanner>();
                }
                // 広告バナーの破棄
                banner.ShowBanner(AdPosition.BottomRight);

                // ランキング画面の場合
                SetIsRankingScene(false);

                // ランキングシーンをアンロードする
                SceneLoader.Instance.UnloadAdditiveScene(OutGameScenes.RankingScene.ToString());
            }
            else
            {
                // 広告バナーの破棄
                banner.DestroyBanner();

                SceneLoader.Instance.LoadSceneAsync(sceneName);
            }
        }

        /// <summary>
        /// シーズンスタミナ更新処理が完了した時のコールバック
        /// </summary>
        /// <param name="isSuccess"></param>
        public void OnCompleteUpdatingSeasonStamina(bool isSuccess)
        {
            if (!isSuccess)
            {
                // エラー時
                headerProcessDelegate.OnCompleteHeaderProcessInitialize(isSuccess);
                return;
            }
            // 成功時、シーズンを取得する
            model.GetSeason((isSuccessGetSeason, seasonData) =>
            {
                if (isSuccessGetSeason)
                {
                    // 成功時
                    // シーズン開始日と終了日を取得する
                    var startDateString = seasonData.start_date.Split(' ')[0];
                    var endDateString = seasonData.end_date.Split(' ')[0];

                    // シーズン表示用のテキストを作成
                    var seasonDateText = string.Format("{0}～{1}", startDateString, endDateString);
                    
                    view.SetSeasonView(seasonData.season, seasonDateText);

                    InternalData.SaveNowSeason(seasonData.season);
                }

                // 返却する
                headerProcessDelegate.OnCompleteHeaderProcessInitialize(isSuccessGetSeason);
            });
        }
    }
}
