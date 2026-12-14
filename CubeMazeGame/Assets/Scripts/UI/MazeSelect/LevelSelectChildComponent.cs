using UnityEngine;
using UnityEngine.UI;

namespace MazeSelect
{
    public interface ILevelSelectChildComponent
    {
        public void OnSelectLevel(int level);
    }

    public class LevelSelectChildComponent : MonoBehaviour
    {
        [SerializeField]
        private Button button = default;

        [SerializeField]
        private Text text = default;

        [SerializeField]
        private GameObject lockImageObject = default;

        private ILevelSelectChildComponent mazeSelectView = default;

        private int levelNumber;

        public void Init(ILevelSelectChildComponent mazeSelectView, int levelNumber, bool isOpen)
        {
            this.mazeSelectView = mazeSelectView;
            this.levelNumber = levelNumber;

            this.text.text = levelNumber.ToString();
            lockImageObject.SetActive(!isOpen);

            button.onClick.AddListener(OnClick);
        }

        private void OnClick()
        {
            mazeSelectView.OnSelectLevel(levelNumber);
        }
    }
}
