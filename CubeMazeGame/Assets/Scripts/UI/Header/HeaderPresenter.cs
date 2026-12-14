using GoogleMobileAds.Api;
using UnityEngine;

namespace Header
{
    public interface IHeaderEventDelegate
    {
        void Back();
    }

    public interface IHeaderProcessDelegate
    {
        public void OnCompleteHeaderProcessInitialize(bool isSuccess);
    }

    public class HeaderPresenter : MonoBehaviour, IHeaderEventDelegate
    {
        [SerializeField] private HeaderPresenterView view;
        private readonly HeaderModel model = new HeaderModel();

        private bool isRankingScene;
        private IHeaderProcessDelegate listener;
        private bool? initialized;

        private void Start()
        {
            view.Init(model.GetPlayerName(), model.GetPlayerLevel());
            view.SetEventDelegate(this);
            view.SetStamina(model.Stamina);
            model.Refresh((ok, count) =>
            {
                if (!this) return;
                if (!ok) { Complete(false); return; }
                view.SetStamina(count);
                model.GetSeason((success, season) =>
                {
                    if (!this) return;
                    if (success)
                        view.SetSeasonView(season.season, season.start_date, season.end_date);
                    Complete(success);
                });
            });
        }

        public void SetHeaderProcessDelegate(IHeaderProcessDelegate processDelegate)
        {
            listener = processDelegate;
            if (initialized.HasValue) Complete(initialized.Value);
        }

        private void Complete(bool success)
        {
            initialized = success;
            if (listener is UnityEngine.Object target && !target) return;
            listener?.OnCompleteHeaderProcessInitialize(success);
        }

        public void SetIsRankingScene(bool ranking)
        {
            isRankingScene = ranking;
            if (ranking) view.SetBackButtonImage();
        }

        public void Back()
        {
            if (isRankingScene)
            {
                view.ShowBanner(AdPosition.BottomRight);
                isRankingScene = false;
                SceneLoader.Instance.UnloadAdditiveScene(OutGameScenes.RankingScene.ToString());
                return;
            }
            view.HideBanner();
            SceneLoader.Instance.LoadSceneAsync(OutGameScenes.HomeScene.ToString());
        }
    }
}
