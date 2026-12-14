using TMPro;
using UnityEngine;

namespace MazeSelect
{
    public interface IMazeSelectNotOpenDialogDelegate
    {
        public void OnClickCloseButton();
    }

    public class MazeSelectNotOpenDialog : DialogBase
    {
        [SerializeField]
        private TMP_Text messageText = default;

        private IMazeSelectNotOpenDialogDelegate dialogDelegate = null;

        public void Init(IMazeSelectNotOpenDialogDelegate dialogDelegate, string openCondition)
        {
            // ダイアログ基盤の初期化
            this.Init("迷路選択", OnOkButton, OnCancelButton);

            this.messageText.text = openCondition;

            this.dialogDelegate = dialogDelegate;
        }

        private void OnOkButton()
        {
        }

        private void OnCancelButton()
        {
            dialogDelegate.OnClickCloseButton();
        }
    }
}
