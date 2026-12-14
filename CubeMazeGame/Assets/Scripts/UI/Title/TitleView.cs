using UnityEngine;
using UnityEngine.UI;

namespace Title
{
    public abstract class TitlePresenterView : ScreenView
    {
        public abstract void Init();
        public abstract void SetEventDelegate(ITitleEventDelegate eventDelegate);
        public abstract void SetStartButton();

        [SerializeField] private GameObject dialog;
        [SerializeField] private AccountCreateDialog accountCreateDialog;
        public void ShowRegistration(bool visible) => dialog.SetActive(visible);
        public void BindRegistration(IAccountCreateDialog listener) => accountCreateDialog.Init(listener);
    }

    public class TitleView : TitlePresenterView
    {
        [SerializeField]
        private Button startButton;

        [SerializeField]
        private Animator checkImageAnimator;

        private ITitleEventDelegate titleEventDelegate;

        private bool isClicked = false;

        public override void Init()
        {
            checkImageAnimator.enabled = false;
            checkImageAnimator.gameObject.SetActive(false);
        }

        public override void SetEventDelegate(ITitleEventDelegate eventDelegate)
        {
            titleEventDelegate = eventDelegate;
        }

        public override void SetStartButton()
        {
            startButton.onClick.AddListener(OnStartButton);

            checkImageAnimator.gameObject.SetActive(true);
            checkImageAnimator.enabled = true;
        }

        private void OnStartButton()
        {
            if (isClicked) return;

            isClicked = true;

            titleEventDelegate.OnStartButton();
        }
    }
}
