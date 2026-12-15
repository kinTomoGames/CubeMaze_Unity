namespace MazeSelect
{
    public interface IAdMobRewardDialog
    {
        public void OnClickAdMobRewardDialogButton(bool isOk, int selectSeason);
    }

    public class AdMobRewardDialog : DialogBase
    {
        private IAdMobRewardDialog dialogDelegate = null;

        private int selectSeason = 0;

        public void Init(IAdMobRewardDialog dialogDelegate, int selectSeason)
        {
            // ダイアログ基盤の初期化
            this.Init("広告動画視聴", OnOkButton, OnCancelButton);

            activeOkButton();
            this.dialogDelegate = dialogDelegate;
            this.selectSeason = selectSeason;
        }

        private void OnOkButton()
        {
            // OKボタンを非活性化
            this.inactiveOkButton();

            dialogDelegate.OnClickAdMobRewardDialogButton(true, selectSeason);
        }

        private void OnCancelButton()
        {
            dialogDelegate.OnClickAdMobRewardDialogButton(false, selectSeason);
        }
    }
}
