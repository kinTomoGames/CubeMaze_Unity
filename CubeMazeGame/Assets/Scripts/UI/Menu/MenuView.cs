using System;
using Data;
using UnityEngine;

namespace Menu
{
    public abstract class MenuPresenterView : AnimatedScreenView
    {
        public abstract void Init();
        public abstract void SetEventDelegate(IMenuEventDelegate eventDelegate);

        [SerializeField] private Transform menuScrollContentTransform;
        [SerializeField] private GameObject menuContentViewObject;
        [SerializeField] private GameObject menuDetailDialogBackground;
        [SerializeField] private MenuDetailDialog menuDetailDialog;
        [SerializeField] private GameObject completeAccountDeleteDialogBackground;
        [SerializeField] private CompleteAccountDeleteDialog completeAccountDeleteDialog;
        public void Populate(IMenuContentView listener)
        {
            foreach (MenuType type in Enum.GetValues(typeof(MenuType)))
            {
                var row = Instantiate(menuContentViewObject, menuScrollContentTransform);
                row.GetComponentInChildren<MenuContentView>().Init(type, listener);
            }
        }

        public void ShowDetails(IMenuDetailDialogDelegate listener, MenuType type, NotificationDataList news, bool bgm)
        {
            menuDetailDialog.Init(listener, type, news, bgm);
            menuDetailDialogBackground.SetActive(true);
        }

        public void HideDetails() => menuDetailDialogBackground.SetActive(false);
        public void HideDeletion() => completeAccountDeleteDialogBackground.SetActive(false);

        public void ShowDeletion(ICompleteAccountDeleteDialog listener)
        {
            SetLoading(false);
            completeAccountDeleteDialog.Init(listener);
            completeAccountDeleteDialogBackground.SetActive(true);
        }

    }

    public class MenuView : MenuPresenterView
    {
        private IMenuEventDelegate menuEventDelegate;
        public override void Init() => Populate(menuEventDelegate);

        public override void SetEventDelegate(IMenuEventDelegate eventDelegate)
        {
            menuEventDelegate = eventDelegate;
        }
    }
}
