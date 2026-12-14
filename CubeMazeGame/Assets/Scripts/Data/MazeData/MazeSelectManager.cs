using System.Collections.Generic;
using UnityEngine;

namespace Data
{
    public class MazeSelectManager
    {
        public class MazeSelectData
        {
            public MazeTerrain mazeTerrain;
            public List<MazeData> mazeDataList;

            public MazeSelectData(MazeTerrain mazeTerrain)
            {
                this.mazeTerrain = mazeTerrain;
                this.mazeDataList = new List<MazeData>();
            }
        }

        // リストで管理
        private List<MazeSelectData> dataList;

        public void Init()
        {
            dataList = new List<MazeSelectData>();
        }

        public void Add(MazeData data)
        {
            if (dataList.Count > 0)
            {
                // リストに複数ある場合、重複チェックする
                for (int index = 0; index < dataList.Count; index++)
                {
                    if (dataList[index].mazeTerrain == data.terrain)
                    {
                        // 同じ地形が既にリストにある場合
                        dataList[index].mazeDataList.Add(data);
                        return;
                    }
                }
            }
            // 初回の場合または地形データがまだない場合
            // 地形データをセットして迷路選択データを新規作成
            MazeSelectData mazeSelectData = new MazeSelectData(data.terrain);
            // 迷路データを追加
            mazeSelectData.mazeDataList.Add(data);

            dataList.Add(mazeSelectData);
        }

        /// <summary>
        /// 迷路の地形の数を取得
        /// </summary>
        /// <returns></returns>
        public int GetMazeTerrainCount()
        {
            return dataList.Count;
        }

        /// <summary>
        /// 地形から最大のレベル数を取得する
        /// </summary>
        /// <returns></returns>
        public int GetLevelCount(MazeTerrain terrain)
        {
            foreach (var data in dataList)
            {
                if (data.mazeTerrain == terrain)
                {
                    // 同じ地形の場合の迷路データの数(最大レベル数)を返す
                    return data.mazeDataList.Count;
                }
            }
            return 0;
        }

        /// <summary>
        /// データインデックスから迷路の地形情報を取得する
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        public MazeTerrain GetMazeTerrainFromIndex(int index)
        {
            return dataList[index].mazeTerrain;
        }

        /// <summary>
        /// 迷路のシーン名を取得する
        /// </summary>
        /// <param name="selectedThumbnailIndex">サムネイルのインデックス</param>
        /// <param name="levelIndex">レベルのインデックス</param>
        /// <returns></returns>
        public string GetMazeSceneName(int selectedThumbnailIndex, int levelIndex)
        {
            return dataList[selectedThumbnailIndex].mazeDataList[levelIndex].sceneName;
        }

        /// <summary>
        /// 迷路の獲得経験値を取得する
        /// </summary>
        /// <param name="selectedThumbnailIndex">サムネイルのインデックス</param>
        /// <param name="levelIndex">レベルのインデックス</param>
        /// <returns></returns>
        public int GetMazeExp(int selectedThumbnailIndex, int levelIndex)
        {
            return dataList[selectedThumbnailIndex].mazeDataList[levelIndex].exp;
        }

        /// <summary>
        /// 迷路のマップ拡大上限を取得する
        /// </summary>
        /// <param name="selectedThumbnailIndex">サムネイルのインデックス</param>
        /// <param name="levelIndex">レベルのインデックス</param>
        /// <returns></returns>
        public int GetMazeFullScreenMaxCount(int selectedThumbnailIndex, int levelIndex)
        {
            return dataList[selectedThumbnailIndex].mazeDataList[levelIndex].fullScreenMaxCount;
        }

        /// <summary>
        /// 迷路が解放しているかどうか
        /// </summary>
        /// <param name="selectedThumbnailIndex">サムネイルのインデックス</param>
        /// <param name="levelIndex">レベルのインデックス</param>
        /// <returns></returns>
        public bool GetIsOpenMaze(int selectedThumbnailIndex, int levelIndex)
        {
            return dataList[selectedThumbnailIndex].mazeDataList[levelIndex].isOpen;
        }

        /// <summary>
        /// 迷路が解放条件
        /// </summary>
        /// <param name="selectedThumbnailIndex">サムネイルのインデックス</param>
        /// <param name="levelIndex">レベルのインデックス</param>
        /// <returns></returns>
        public string GetMazeOpenCondition(int selectedThumbnailIndex, int levelIndex)
        {
            return dataList[selectedThumbnailIndex].mazeDataList[levelIndex].openCondition;
        }

        /// <summary>
        /// 迷路ランキング報酬を取得する
        /// </summary>
        /// <param name="selectedThumbnailIndex">サムネイルのインデックス</param>
        /// <param name="levelIndex">レベルのインデックス</param>
        /// <returns></returns>
        public List<MazeRankingReward> GetMazeRankingRewards(int selectedThumbnailIndex, int levelIndex)
        {
            return dataList[selectedThumbnailIndex].mazeDataList[levelIndex].rankingRewards;
        }

        /// <summary>
        /// 迷路の地形表示用テキストを取得する
        /// </summary>
        /// <param name="terrain"></param>
        /// <returns></returns>
        public static string GetMazeTextName(MazeTerrain terrain, int levelIndex)
        {
            switch (terrain)
            {
                case MazeTerrain.RedBrick:
                    return "赤レンガ";
                case MazeTerrain.WhiteBrick:
                    return "白レンガ";
                case MazeTerrain.Sky:
                    return "スカイ";
                case MazeTerrain.Grass:
                    return "グラス";
                case MazeTerrain.Season:
                    return string.Format("シーズン {0}", levelIndex);
                default:
                    return "";
            }
        }
    }
}
