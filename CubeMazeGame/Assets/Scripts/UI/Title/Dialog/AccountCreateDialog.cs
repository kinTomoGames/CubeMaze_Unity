using TMPro;
using UnityEngine;

namespace Title
{
    public interface IAccountCreateDialog
    {
        void OnAccountCreateButton(string name);
    }
    public class AccountCreateDialog : DialogBase
    {
        [SerializeField]
        private TMP_InputField nameInputField = default;

        [SerializeField]
        private GameObject errorMessage = default;

        private IAccountCreateDialog accountCreateDialogDelegate;

        public void Init(IAccountCreateDialog loginDialogDelegate)
        {
            // ダイアログ基盤の初期化
            this.Init("アカウント作成", OnLoginButton, OnCancelButton);

            // OKボタンを非活性化
            inactiveOkButton();

            this.accountCreateDialogDelegate = loginDialogDelegate;

            nameInputField.onValueChanged.AddListener(OnNameValueChanged);
        }

        private void OnLoginButton()
        {
            var name = nameInputField.text;
            if (string.IsNullOrEmpty(name))
            {
                // 名前が入力されていない場合、エラーメッセージ表示
                errorMessage.SetActive(true);
                return;
            }

            accountCreateDialogDelegate.OnAccountCreateButton(name);
        }

        /// <summary>
        /// キャンセルボタンは使用しないので何もしない
        /// </summary>
        private void OnCancelButton() { }

        private void OnNameValueChanged(string name)
        {
            if (name.Length >= 3)
            {
                // OKボタンを活性化
                activeOkButton();
            }
            else
            {
                // OKボタンを非活性化
                inactiveOkButton();
            }
        }
    }
}
