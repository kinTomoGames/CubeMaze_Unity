using TMPro;
using UnityEngine;

namespace Error
{
    public interface IErrorDialog
    {
        public void OnClickErrorDialogButton();
    }

    public class ErrorDialog : DialogBase
    {
        [SerializeField]
        private TMP_Text errorMessageText = default;

        private IErrorDialog dialogDelegate;

        public void Init(IErrorDialog dialogDelegate, string errorMessage = null)
        {
            // ダイアログ基盤の初期化
            this.Init("エラー", OnOkButton, OnCancelButton);

            this.dialogDelegate = dialogDelegate;

            if (errorMessage != null)
            {
                errorMessageText.text = errorMessage;
            }
        }

        private void OnOkButton()
        {
            dialogDelegate.OnClickErrorDialogButton();
        }

        private void OnCancelButton()
        {
        }
    }
}
