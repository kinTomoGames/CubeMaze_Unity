using System.Collections.Generic;
using Data;
using UnityEngine;
using UnityEngine.UI;

namespace ChangeCharacter
{
    public abstract class ChangeCharacterPresenterView : CharacterScreenView
    {
        public abstract void Init();
        public abstract void SetEventDelegate(IChangeCharacterEventDelegate eventDelegate);

        [SerializeField] private Transform characterScrollContentTransform;
        [SerializeField] private GameObject characterContentViewObject;
        [SerializeField] private Button selectOkButton;
        private readonly List<CharacterContentView> rows = new List<CharacterContentView>();

        public void Populate(List<CharacterData> characters, ICharacterContentViewDelegate listener)
        {
            foreach (var character in characters)
            {
                var row = Instantiate(characterContentViewObject, characterScrollContentTransform)
                    .GetComponentInChildren<CharacterContentView>();
                row.Init(listener, character);
                rows.Add(row);
            }
        }

        public void Select(string id, bool changed)
        {
            foreach (var row in rows) row.UpdateSelectFrame(row.GetCharacterData().id == id);
            EnableConfirmation(changed);
        }

        public void EnableConfirmation(bool active) => selectOkButton.interactable = active;
        protected void BindConfirmation(IChangeCharacterEventDelegate listener) =>
            selectOkButton.onClick.AddListener(listener.ConfirmSelection);

    }

    public class ChangeCharacterView : ChangeCharacterPresenterView
    {
        private IChangeCharacterEventDelegate changeCharacterEventDelegate;

        public override void Init()
        {
            BindConfirmation(changeCharacterEventDelegate);
            EnableConfirmation(false);
        }

        public override void SetEventDelegate(IChangeCharacterEventDelegate eventDelegate)
        {
            changeCharacterEventDelegate = eventDelegate;
        }
    }
}
