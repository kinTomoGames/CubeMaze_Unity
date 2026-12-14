using AnimationHander;
using Data;
using Error;
using GoogleMobileAds.Api;
using Header;
using UnityEngine;

namespace ChangeCharacter
{
    public interface IChangeCharacterEventDelegate
    {
        void ConfirmSelection();
    }

    public interface ICharacterContentViewDelegate
    {
        public void OnClickCharacter(CharacterData characterData);
    }

    public class ChangeCharacterPresenter : MonoBehaviour, IChangeCharacterEventDelegate, IAnimationHandler, IHeaderProcessDelegate, ICharacterContentViewDelegate, IErrorDialog
    {
        [SerializeField] private ChangeCharacterPresenterView view;
        [SerializeField] private HeaderPresenter headerPresenter;
        private readonly ChangeCharacterModel model = new ChangeCharacterModel();

        private string selected;
        private bool headerReady;
        private bool listReady;
        private bool saving;

        private void Start()
        {
            view.Begin();
            view.SetEventDelegate(this);
            view.Init();
            view.BindAnimation(this);
            view.SetCharacter(model.Character);
            headerPresenter.SetHeaderProcessDelegate(this);
            model.GetCharacterDataList((ok, characters) =>
            {
                if (!this) return;
                if (!ok) { view.ShowError(this); return; }
                view.Populate(characters, this);
                listReady = true;
                if (headerReady) view.ShowContent();
            });
        }

        public void OnCompleteHeaderProcessInitialize(bool success)
        {
            if (!success) { view.ShowError(this); return; }
            headerReady = true;
            if (listReady) view.ShowContent();
        }

        public void OnAnimationComplete()
        {
            view.ShowBanner(AdPosition.BottomLeft);
            view.ShowCharacter(true);
        }

        public void OnClickCharacter(CharacterData data)
        {
            if (saving) return;
            selected = data.name;
            view.Select(data.id, selected != model.Character);
            view.SetCharacter(selected, visible: true);
        }

        public void ConfirmSelection()
        {
            if (saving || string.IsNullOrEmpty(selected) || selected == model.Character) return;
            saving = true;
            view.ShowCharacter(false);
            view.SetLoading(true);
            model.SaveUseCharacter(selected, ok =>
            {
                if (!this) return;
                saving = false;
                if (!ok) { view.ShowError(this); return; }
                view.SetLoading(false);
                view.ShowCharacter(true);
                view.EnableConfirmation(false);
            });
        }

        public void OnClickErrorDialogButton()
        {
            view.HideBanner();
            SceneLoader.Instance.LoadSceneAsync(OutGameScenes.TitleScene.ToString());
        }
    }
}
