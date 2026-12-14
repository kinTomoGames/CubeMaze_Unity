using System;
using System.Collections;
using Error;
using UnityEngine;

namespace Title
{
    public interface ITitleEventDelegate
    {
        public void OnStartButton();

    }

    public class TitlePresenter : MonoBehaviour, ITitleEventDelegate, IAccountCreateDialog, IErrorDialog
    {
        [SerializeField] private TitlePresenterView titleView;
        private readonly TitleModel titleModel = new TitleModel();

        private bool loggingIn;

        void Start()
        {
            titleView.Begin(false);
            titleView.Init();
            titleView.SetEventDelegate(this);
            titleView.ShowRegistration(false);
            titleView.BindRegistration(this);
            BgmManager.Instance.PlayOutGameBgm(false);
            StartCoroutine(DelayCoroutine(1, () =>
            {
                if (!this) return;
                titleView.SetStartButton();
            }));
        }

        private IEnumerator DelayCoroutine(float seconds, Action action)
        {
            yield return new WaitForSeconds(seconds);
            action?.Invoke();
        }

        public void OnStartButton()
        {
            if (titleModel.IsCreateAccount())
            {
                titleView.ShowRegistration(true);
            }
            else
            {
                LoginProcess();
            }
        }

        public void OnAccountCreateButton(string name)
        {
            LoginProcess(name);
        }

        private void LoginProcess(string name = "")
        {
            if (loggingIn) return;
            loggingIn = true;
            titleView.SetLoading(true);
            titleModel.LoginApiProcess(OnResultLoginProcess, name);
        }

        public void OnResultLoginProcess(bool isSuccess)
        {
            if (!this) return;
            loggingIn = false;
            if (isSuccess)
            {
                LoadScene(OutGameScenes.HomeScene.ToString());
                return;
            }
            titleView.ShowError(this);
        }

        public void LoadScene(string sceneName)
        {
            SceneLoader.Instance.LoadSceneAsync(sceneName);
        }

        public void OnClickErrorDialogButton()
        {
            LoadScene(OutGameScenes.TitleScene.ToString());
        }
    }
}
