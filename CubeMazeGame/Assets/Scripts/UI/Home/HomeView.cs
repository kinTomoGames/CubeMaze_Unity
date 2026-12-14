using UnityEngine;
using UnityEngine.UI;

namespace Home
{
    public abstract class HomePresenterView : CharacterScreenView
    {
        public abstract void Init();
        public abstract void SetEventDelegate(IHomeEventDelegate eventDelegate);

    }

    public class HomeView : HomePresenterView
    {
        [SerializeField]
        private Button mazeGameButton = default;

        [SerializeField]
        private Button charChangeButton = default;

        [SerializeField]
        private Button charTrainingButton = default;

        [SerializeField]
        private Button menuButton = default;

        private IHomeEventDelegate homeEventDelegate;

        public override void Init()
        {
            mazeGameButton.onClick.AddListener(OnMazeGameButton);
            charChangeButton.onClick.AddListener(OnCharChangeButton);
            charTrainingButton.onClick.AddListener(OnCharTrainingButton);
            menuButton.onClick.AddListener(OnMenuButton);
        }

        public override void SetEventDelegate(IHomeEventDelegate eventDelegate)
        {
            homeEventDelegate = eventDelegate;
        }

        private void OnMazeGameButton()
        {
            if (homeEventDelegate.IsAnimation())
            {
                return;
            }
            Debug.Log("迷路");
            homeEventDelegate.OnMazeSelect();
        }

        private void OnCharChangeButton()
        {
            if (homeEventDelegate.IsAnimation())
            {
                return;
            }
            Debug.Log("キャラ変更");
            homeEventDelegate.OnChangeCharacter();
        }

        private void OnCharTrainingButton()
        {
            if (homeEventDelegate.IsAnimation())
            {
                return;
            }
            Debug.Log("キャラ育成");
        }

        private void OnMenuButton()
        {
            if (homeEventDelegate.IsAnimation())
            {
                return;
            }
            Debug.Log("メニュー");
            homeEventDelegate.OnMenu();
        }
    }
}
