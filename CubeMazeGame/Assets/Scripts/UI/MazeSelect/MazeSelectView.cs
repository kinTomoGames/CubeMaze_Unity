using System.Collections.Generic;
using DanielLochner.Assets.SimpleScrollSnap;
using UnityEngine;
using UnityEngine.UI;

namespace MazeSelect
{
    public class MazeSelectView : MazeSelectPresenterView, ILevelSelectChildComponent
    {
        // サムネイルパネルのプレハブ
        [SerializeField]
        private GameObject thumbnailPanelPrefab;

        // スクロールスナップ
        [SerializeField]
        private SimpleScrollSnap scrollSnap;

        [SerializeField]
        private GridLayoutGroup levelSelectGridView;

        [SerializeField]
        private GameObject levelSelectChildView;

        private List<GameObject> levelSelectChildren;

        private IMazeSelectEventDelegate mazeSelectEventDelegate;

        public override void Init(int thumbnailMaxCount, int levelMaxCount)
        {
            // リストを初期化する
            levelSelectChildren = new List<GameObject>();

            // 選択された迷路サムネイルを取得する
            scrollSnap.OnPanelSelected.AddListener(OnSelectedMazeThumbnail);

            // 迷路サムネイルを生成する
            CreateMazeThumbnail(thumbnailMaxCount);

            // レベル選択の子ビューを生成する
            CreateLevelSelevtChildView(levelMaxCount);
        }

        public override void SetEventDelegate(IMazeSelectEventDelegate eventDelegate)
        {
            mazeSelectEventDelegate = eventDelegate;
        }

        /// <summary>
        /// 迷路サムネイルの変更検知した場合、コールバックされる
        /// </summary>
        /// <param name="selectIndex"></param>
        public void OnSelectedMazeThumbnail(int selectIndex)
        {
            if (!mazeSelectEventDelegate.IsChangeThmbnail(selectIndex))
            {
                // サムネイルが同じ場合、何もしない
                return;
            }
            // Presenterに選択したサムネイルのIndexを渡す
            mazeSelectEventDelegate.SetSelectedThumbnailIndex(selectIndex);

            // 選択ビューをクリアする
            ClearLevelSelevtChildView();
            
            // レベルの最大数を取得する
            var levelCount = mazeSelectEventDelegate.GetLevelCountFromIndex(selectIndex);
            // 選択ビューを生成する
            CreateLevelSelevtChildView(levelCount);
        }

        private void CreateMazeThumbnail(int thumbnailMaxCount)
        {
            for (int index = 0; index < thumbnailMaxCount; index++)
            {
                // Resourcesフォルダーからスプライトをロード
                Sprite loadedSprite = Resources.Load<Sprite>("Texture/MazeThumbnail/" + mazeSelectEventDelegate.GetMazeTerrainSpriteName(index));
                // パネルを生成する
                thumbnailPanelPrefab.GetComponent<Image>().sprite = loadedSprite;
                scrollSnap.Add(thumbnailPanelPrefab, index);
            }
        }

        private void ClearLevelSelevtChildView()
        {
            foreach (var child in levelSelectChildren)
            {
                Destroy(child.gameObject);
            }
            levelSelectChildren.Clear();
        }

        private void CreateLevelSelevtChildView(int levelMaxCount)
        {
            for (int index = 0; index < levelMaxCount; index++)
            {
                var view = Instantiate(levelSelectChildView, levelSelectGridView.transform);

                levelSelectChildren.Add(view);

                // 迷路がオープンしているかどうか
                bool isOpen = mazeSelectEventDelegate.GetIsOpenMaze(index);

                // 選択ボタンのコンポーネントを初期化
                var childComponent = view.GetComponent<LevelSelectChildComponent>();
                childComponent.Init(this, index + 1, isOpen);
            }
        }

        /// <summary>
        /// レベルを選択した場合、コールバックされる
        /// </summary>
        /// <param name="level"></param>
        public void OnSelectLevel(int level, bool isOpen)
        {
            if (mazeSelectEventDelegate.IsAnimation())
            {
                return;
            }
            Debug.Log("OnSelectLevel: " + level);
            mazeSelectEventDelegate.SelectMaze(level - 1, isOpen);
        }
    }
}
