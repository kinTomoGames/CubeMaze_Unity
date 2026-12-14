using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace MazeSelect
{
    public interface ILevelSelectChildComponent
    {
        public void OnSelectLevel(int level, bool isOpen);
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

        private bool isOpen = false;
        
        public void Init(ILevelSelectChildComponent mazeSelectView, int levelNumber, bool isOpen)
        {
            this.mazeSelectView = mazeSelectView;
            this.levelNumber = levelNumber;
            this.isOpen = isOpen;

            this.text.text = levelNumber.ToString();
            lockImageObject.SetActive(!isOpen);

            button.onClick.AddListener(OnClick);
        }

        private void OnClick()
        {
            mazeSelectView.OnSelectLevel(levelNumber, isOpen);
        }
    }
}
