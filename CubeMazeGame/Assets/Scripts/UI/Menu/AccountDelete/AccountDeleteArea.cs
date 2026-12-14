using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Menu
{
    public interface IAccountDeleteArea
    {
        public void OnAccountDeleteButton();
    }

    public class AccountDeleteArea : MonoBehaviour
    {
        [SerializeField]
        private Button accountDeleteButton = default;

        private IAccountDeleteArea accountDeleteAreaDelegate;

        public void Init(IAccountDeleteArea eventDelegate)
        {
            accountDeleteAreaDelegate = eventDelegate;

            accountDeleteButton.onClick.AddListener(OnAccountDeleteButton);
        }

        private void OnAccountDeleteButton()
        {
            accountDeleteAreaDelegate.OnAccountDeleteButton();
        }
    }
}
