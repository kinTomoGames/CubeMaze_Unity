using System;
using System.Collections;
using System.Collections.Generic;
using API;
using Data;
using UnityEngine;

namespace MazeSelect
{
    public interface IMazeSelectModelEventDelegate
    {
        public void OnMazeData(bool isSuccess, List<MazeData> mazeData, int season);
    }

    public class MazeSelectModel
    {
        private IMazeSelectModelEventDelegate eventDelegate;

        /// <summary>
        /// 迷路データを取得する
        /// </summary>
        /// <param name="eventDelegate">コールバック</param>
        public void GetMazeData(IMazeSelectModelEventDelegate eventDelegate)
        {
            this.eventDelegate = eventDelegate;

            MazeDataManager.LoadData(OnLoadData);
        }

        /// <summary>
        /// 迷路データを取得した後のコールバック
        /// </summary>
        /// <param name="data">迷路データリスト</param>
        private void OnLoadData(bool isSuccess, List<MazeData> data, int season)
        {
            eventDelegate.OnMazeData(isSuccess, data, season);
        }

        /// <summary>
        /// シーズンの取得
        /// </summary>
        /// <param name="callback"></param>
        public void GetSeason(Action<bool, int> callback)
        {
            SeasonApi.GetSeason((isSuccess, seasonDateList, seasonData) =>
            {
                var season = seasonData != null ? seasonData.season : 0;
                callback.Invoke(isSuccess, season);
            });
        }

        /// <summary>
        /// 使用キャラクターを取得する
        /// </summary>
        /// <returns></returns>
        public string GetUseCharacter()
        {
            return InternalData.GetUseCharacterName();
        }
    }
}
