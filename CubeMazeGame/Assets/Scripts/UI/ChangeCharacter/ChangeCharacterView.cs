using UnityEngine;

namespace ChangeCharacter
{
    public class ChangeCharacterView : ChangeCharacterPresenterView
    {
        private IChangeCharacterEventDelegate changeCharacterEventDelegate;

        public override void Init()
        {
        }

        public override void SetEventDelegate(IChangeCharacterEventDelegate eventDelegate)
        {
            changeCharacterEventDelegate = eventDelegate;
        }
    }
}
