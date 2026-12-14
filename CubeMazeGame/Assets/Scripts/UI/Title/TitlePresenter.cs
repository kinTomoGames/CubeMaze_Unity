using System;
using System.Collections;
using Error;
using UnityEngine;

namespace Title
{
    // TitleViewからHomePresenterに依頼する処理のインターフェース
    public interface ITitleEventDelegate
    {
        public void OnStartButton();
        public void LoadScene(string sceneName);
    }

    public abstract class TitlePresenterView : MonoBehaviour
    {
        // TitleViewの初期化用抽象メソッド
        public abstract void Init();
        // TitleViewにインターフェースを引継ぎする抽象メソッド
        public abstract void SetEventDelegate(ITitleEventDelegate eventDelegate);
        public abstract void SetStartButton();
    }

    public class TitlePresenter : MonoBehaviour, ITitleEventDelegate, IAccountCreateDialog, IErrorDialog
    {
        [SerializeField]
        private TitleView titleView = default;

        [SerializeField]
        private TitleModel titleModel = default;

        [SerializeField]
        private GameObject dialog = default;

        [SerializeField]
        private AccountCreateDialog accountCreateDialog = default;

        [SerializeField]
        private GameObject loadingScreen = default;

        [SerializeField]
        private GameObject errorDialogBackground = default;

        //[SerializeField]
        //private AdMelManager adMelManager = default;

        [SerializeField]
        private ErrorDialog errorDialog = default;

        void Start()
        {
            errorDialogBackground.SetActive(false);
            loadingScreen.SetActive(false);

            titleView.Init();
            titleView.SetEventDelegate(this);

            dialog.gameObject.SetActive(false);
            accountCreateDialog.Init(this);

            // AdMel SDKの初期化
            //adMelManager.InitializeAdMelSdk();
            //adMelManager.ShowAd(AdMel.AdPosition.CenterRight);

            // アウトゲーム用のBGMを再生
            BgmManager.Instance.PlayOutGameBgm(false);

            // コルーチンの起動
            StartCoroutine(DelayCoroutine(1, () =>
            {
                // 1秒後にここの処理が実行される
                titleView.SetStartButton();
            }));
        }

        /// <summary>
        /// 一定時間後に処理を呼び出すコルーチン
        /// </summary>
        /// <param name="seconds"></param>
        /// <param name="action"></param>
        /// <returns></returns>
        private IEnumerator DelayCoroutine(float seconds, Action action)
        {
            yield return new WaitForSeconds(seconds);
            action?.Invoke();
        }

        public void OnStartButton()
        {
            if (titleModel.IsCreateAccount())
            {
                // アカウントを新規作成する場合
                // アカウント作成ダイアログを表示させる
                dialog.gameObject.SetActive(true);
            }
            else
            {
                // 既にアカウントがある場合、ログインを行う
                LoginProcess();
            }
        }

        public void OnAccountCreateButton(string name)
        {
            LoginProcess(name);
        }

        private void LoginProcess(string name = "")
        {
            // ロード画面を表示
            loadingScreen.SetActive(true);

            titleModel.LoginApiProcess(OnResultLoginProcess, name);
        }

        public void OnResultLoginProcess(bool isSuccess)
        {
            if (isSuccess)
            {
                // ログイン成功した場合はホーム画面に遷移する
                LoadScene(OutGameScenes.HomeScene.ToString());
                return;
            }
            // エラー時
            errorDialog.Init(this);
            errorDialogBackground.SetActive(true);
        }

        public void LoadScene(string sceneName)
        {
            SceneLoader.Instance.LoadSceneAsync(sceneName);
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
