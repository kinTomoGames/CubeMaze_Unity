using UnityEngine;

namespace Menu
{
    public class MenuView : MenuPresenterView
    {
        public IMenuEventDelegate menuEventDelegate;
        public override void Init()
        {
        }

        public override void SetEventDelegate(IMenuEventDelegate eventDelegate)
        {
            menuEventDelegate = eventDelegate;
        }
    }
}
