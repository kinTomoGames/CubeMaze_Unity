using AnimationHander;
using GoogleMobileAds.Api;
using Error;
using UnityEngine;
using UnityEngine.Serialization;

public abstract class ScreenView : MonoBehaviour
{
    [SerializeField, FormerlySerializedAs("loadingScreen")] private GameObject loadingView;
    [SerializeField] private GameObject errorDialogBackground;
    [SerializeField] private ErrorDialog errorDialog;

    public void Begin(bool loading = true)
    {
        errorDialogBackground.SetActive(false);
        SetLoading(loading);
    }

    public void SetLoading(bool active) => loadingView.SetActive(active);

    public void HideError() => errorDialogBackground.SetActive(false);

    public void ShowError(IErrorDialog listener) => ShowError(listener, null);

    public void ShowError(IErrorDialog listener, string message)
    {
        SetLoading(false);
        if (errorDialogBackground.activeSelf) return;
        errorDialog.Init(listener, message);
        errorDialogBackground.SetActive(true);
    }
}

public abstract class ContentScreenView : ScreenView
{
    [SerializeField] private GameObject overView;

    public void ShowContent()
    {
        overView.SetActive(true);
        SetLoading(false);
    }

    public void HideContent() => overView.SetActive(false);
}

public abstract class AnimatedScreenView : ContentScreenView
{
    [SerializeField] private AnimationHandler overViewAnimationHander;
    [SerializeField] private AdmobUnitBanner banner;

    public void BindAnimation(IAnimationHandler listener) => overViewAnimationHander.SetHandler(listener);
    public void HideBanner() => banner.DestroyBanner();
    public void ShowBanner(AdPosition position) => banner.ShowBanner(position);
}
