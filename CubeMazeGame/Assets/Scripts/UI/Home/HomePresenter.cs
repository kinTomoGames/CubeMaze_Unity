using AnimationHander;
using Error;
using GoogleMobileAds.Api;
using Header;
using UnityEngine;

namespace Home
{
    // HomeViewからHomePresenterに依頼する処理のインターフェース
    public interface IHomeEventDelegate
    {
        public bool IsAnimation();
        public void LoadScene(string sceneName);
    }

    public abstract class HomePresenterView : MonoBehaviour
    {
        // HomeViewの初期化用抽象メソッド
        public abstract void Init();
        // HomeViewにインターフェースを引継ぎする抽象メソッド
        public abstract void SetEventDelegate(IHomeEventDelegate eventDelegate);
    }

    public class HomePresenter : MonoBehaviour, IHomeEventDelegate, IAnimationHandler, IHeaderProcessDelegate, IErrorDialog
    {
        [SerializeField]
        private HomeView view = default;

        [SerializeField]
        private HomeModel model = default;

        [SerializeField]
        private AnimationHandler overViewAnimationHander = default;

        [SerializeField]
        private GameObject overView = default;

        [SerializeField]
        private GameObject loadingView = default;

        [SerializeField]
        private HeaderPresenter headerPresenter = default;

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
            // ロード画面の表示
            loadingView.SetActive(true);

            // HomeViewの初期化
            view.Init();
            // HomeViewにインターフェースを渡す
            view.SetEventDelegate(this);
            // HeaderPresenterにインターフェースを渡す
            headerPresenter.SetHeaderProcessDelegate(this);

            overViewAnimationHander.SetHandler(this);

            // 使用しているキャラクターを生成する
            useCharacter = model.InstantiateUseCharacter();

            // OverView中は使用キャラクターを隠す
            useCharacter.SetActive(false);
        }

        /// <summary>
        /// ロード画面の終了処理
        /// </summary>
        private void FinishLoadingView()
        {
            // overViewのアニメーション開始
            overView.SetActive(true);
            isOverViewAnimation = true;

            // ロード画面の非表示
            loadingView.SetActive(false);
        }

        /// <summary>
        /// シーン移動する
        /// </summary>
        /// <param name="sceneName"></param>
        public void LoadScene(string sceneName)
        {
            // 広告バナーの破棄
            banner.DestroyBanner();

            SceneLoader.Instance.LoadSceneAsync(sceneName);
        }

        /// <summary>
        /// OverViewアニメーションの終了イベント
        /// </summary>
        public void OnAnimationComplete()
        {
            // 広告バナーの表示
            banner.ShowBanner(AdPosition.BottomLeft);

            isOverViewAnimation = false;

            // 使用キャラクターを表示させる
            useCharacter.SetActive(true);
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
                errorDialog.Init(this);
                errorDialogBackground.SetActive(true);
                return;
            }
            // ロード画面を終了する
            FinishLoadingView();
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
