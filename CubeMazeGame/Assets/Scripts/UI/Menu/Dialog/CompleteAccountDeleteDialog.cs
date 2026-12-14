using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Menu
{
    public interface ICompleteAccountDeleteDialog
    {
        public void OnCompleteAccountDeleteDialog();
    }

    public class CompleteAccountDeleteDialog : DialogBase
    {
        private ICompleteAccountDeleteDialog eventDelegate;

        public void Init(ICompleteAccountDeleteDialog eventDelegate)
        {
            // ダイアログ基盤の初期化
            this.Init("アカウント削除完了", OnOkButton, OnCancelButton);

            this.eventDelegate = eventDelegate;
        }

        private void OnOkButton()
        {
            eventDelegate.OnCompleteAccountDeleteDialog();
        }

        private void OnCancelButton()
        {
        }
    }
}