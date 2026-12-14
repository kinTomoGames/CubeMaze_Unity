using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using Api;
using Data;
using PlayFab;
using PlayFab.ClientModels;
using UnityEngine;

namespace Ranking
{
    public class RankingModel : MonoBehaviour
    {
        /// <summary>
        /// ランキングを取得する
        /// </summary>
        /// <param name="callback"></param>
        public void GetRanking(Action<bool, List<PlayerLeaderboardEntry>> callback)
        {
            RankingApiClient.GetRanking(GetMazeTerrain(), GetMazeLevel(), 0, 100, (isSuccess, data) =>
            {
                callback.Invoke(isSuccess, data);
            });
        }

        public Task<(int level, string useCharacterName)> GetUserLevelUseCharacterAsync(string playFabId)
        {
            var taskCompletionSource = new TaskCompletionSource<(int, string)>();

            GetUserLevelUseCharacter(playFabId, (level, useCharacterName) =>
            {
                taskCompletionSource.SetResult((level, useCharacterName));
            });

            return taskCompletionSource.Task;
        }

        public void GetUserLevelUseCharacter(string playFabId, Action<int, string> callback)
        {
            // プレイヤーデータからキャラクター情報を取得
            PlayFabClientAPI.GetUserData(new GetUserDataRequest
            {
                PlayFabId = playFabId,
                Keys = new List<string> { "Level", "UseCharacter" } // 必要なキーを指定
            },
            userDataResult =>
            {
                string characterName = "";
                int level = 0;
                if (userDataResult.Data != null && userDataResult.Data.ContainsKey("UseCharacter"))
                {
                    characterName = userDataResult.Data["UseCharacter"].Value;
                }
                if (userDataResult.Data != null && userDataResult.Data.ContainsKey("Level"))
                {
                    level = int.Parse(userDataResult.Data["Level"].Value);
                }

                callback.Invoke(level, characterName);
            },
            error => {
                Debug.LogError($"Failed to get user data for {playFabId}: {error.ErrorMessage}");
                callback.Invoke(1, "");
            });
        }

        public string GetTime(int scoreTime)
        {
            // スコアに-1を掛けて元のタイムの値に変更
            string timeString = (scoreTime * (-1)).ToString();

            var timeList = SplitStringFromEnd(timeString, 2);

            string clearTimeText = FormatTimeString(timeList);

            return clearTimeText;
        }

        public List<string> SplitStringFromEnd(string input, int chunkSize)
        {
            List<string> chunks = new List<string>();
            for (int i = input.Length; i > 0; i -= chunkSize)
            {
                int startIndex = Mathf.Max(0, i - chunkSize); // 範囲を超えないように調整
                chunks.Add(input.Substring(startIndex, i - startIndex));
            }
            return chunks;
        }
        public string FormatTimeString(List<string> chunks)
        {
            // 必要な値を初期化
            string milliseconds = chunks[0]; // 最後の要素がミリ秒
            string seconds = chunks.Count > 1 ? chunks[1] : "00"; // 秒
            string minutes = chunks.Count > 2 ? chunks[2] : "0"; // 分

            // フォーマットされた文字列を生成
            return string.Format("{0}:{1:D2}.{2:D2}", int.Parse(minutes), int.Parse(seconds), int.Parse(milliseconds));
        }

        public MazeTerrain GetMazeTerrain()
        {
            return RankingDataTransfer.mazeTerrain;
        }

        public int GetMazeLevel()
        {
            return RankingDataTransfer.mazeLevel;
        }

        public List<MazeRankingReward> GetMazeRankingRewards()
        {
            return RankingDataTransfer.mazeRankingReward;
        }
    }
}
