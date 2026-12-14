using System;
using System.Collections.Generic;
using Api;
using Data;
using MasterData;
using UnityEngine;

namespace Result
{
    public class ResultModel : MonoBehaviour
    {
        public static string defaultTime = "00:00.00";

        public void GetMyRankingTime(Action<bool, string> callback)
        {
            RankingApiClient.GetMyRanking(GetMazeTerrain(), GetMazeLevel(), 0, 100, (isSuccess, myRanking, name, score) =>
            {
                if (!isSuccess)
                {
                    // エラー時
                    callback.Invoke(false, defaultTime);
                    return;
                }
                if (myRanking < 0)
                {
                    // ランキング圏外の場合
                    callback.Invoke(true, defaultTime);
                    return;
                }
                // スコアに-1を掛けて元のタイムの値に変更
                string timeString = (score * (-1)).ToString();

                var timeList = SplitStringFromEnd(timeString, 2);

                string clearTimeText = FormatTimeString(timeList);
                Debug.Log(clearTimeText);

                // 自分のランキングを返却する
                callback.Invoke(true, clearTimeText);
            });
        }

        /// <summary>
        /// ランキングを更新する
        /// </summary>
        public void UpdateRanking(Action<bool> callback)
        {
            // ランキング更新APIリクエスト
            RankingApiClient.UpdateRanking(GetMazeTerrain(), GetMazeLevel(), GetTimerMinutes(), GetTimerSeconds(), GetTimerMilliseconds(), (isSuccess) =>
            {
                Debug.Log("Complete UpdateRanking IsSuccess:" + isSuccess);
                callback.Invoke(isSuccess);
            });
        }

        /// <summary>
        /// リザルトから情報を更新する
        /// </summary>
        public void UpdateResult(Action<bool, int, int, int> callback)
        {
            // 現在のユーザーレベル
            var currentLevel = InternalData.GetPlayerLevel();

            // ユーザーレベルからレベル毎の最大経験値数を取得する
            var maxExp = MasterDataManager.instance.GetMaxExpForLevel(currentLevel);

            // 現在の経験値
            var currentExp = InternalData.GetPlayerExp();

            // 迷路の獲得経験値
            var mazeExp = GetMazeExp();

            // 経験値の合計
            var plusExp = currentExp + mazeExp;

            int updateExp = 0;
            int updateLevel = 0;
            bool isUpdateLevel = maxExp <= plusExp;
            if (isUpdateLevel)
            {
                // 最大値を超えている場合レベルアップ
                updateExp = plusExp - maxExp;
                updateLevel = currentLevel + 1;

                // ユーザーレベルからレベル毎の最大経験値数を取得する
                var nextMaxExp = MasterDataManager.instance.GetMaxExpForLevel(updateLevel);

                var isUpdateLevelNext = nextMaxExp <= updateExp;

                var sumNextMaxExp = nextMaxExp;
                // さらに最大値を超えている場合レベルアップ
                while (isUpdateLevelNext)
                {
                    updateExp = updateExp - (nextMaxExp);
                    updateLevel += 1;

                    nextMaxExp = MasterDataManager.instance.GetMaxExpForLevel(updateLevel);

                    isUpdateLevelNext = nextMaxExp <= updateExp;
                }
            }
            else
            {
                // 最大値を超えていない場合
                updateExp = plusExp;
                updateLevel = currentLevel;
            }

            var mazeTerrain = GetMazeTerrain();

            string clearLevelKey = string.Format("{0}_ClearLevel", mazeTerrain.ToString());
            int clearLevel = GetMazeLevel();

            int maxClearLevel = InternalData.GetMazeClearLevel(mazeTerrain);

            string clearLevelCountKey = string.Format("{0}_{1}_ClearLevelCount", mazeTerrain.ToString(), clearLevel);
            // クリア回数をインクリメントする
            int clearLevelCount = InternalData.GetMazeLevelClearCount(mazeTerrain, clearLevel) + 1;

            bool isMaxClearLevel = clearLevel > maxClearLevel;

            // リザルトから情報を更新する
            ResultApiClient.UpdateResult(updateExp, updateLevel, isUpdateLevel, clearLevelKey, clearLevel, clearLevelCountKey, clearLevelCount, isMaxClearLevel, isSuccess =>
            {
                Debug.Log("Complete UpdateExp isSuccess:" + isSuccess);
                if (!isSuccess)
                {
                    // エラー時
                    callback.Invoke(isSuccess, updateLevel, updateExp, mazeExp);
                    return;
                }

                // 更新後のレベルと経験値のアプリ内データを更新しておく
                InternalData.SavePlayerLevel(updateLevel);
                InternalData.SavePlayerExp(updateExp);
                // クリア回数の更新
                InternalData.SaveMazeLevelClearCount(mazeTerrain, clearLevel, clearLevelCount);
                if (isMaxClearLevel)
                {
                    InternalData.SaveMazeClearLevel(GetMazeTerrain(), GetMazeLevel());
                }

                callback.Invoke(isSuccess, updateLevel, updateExp, mazeExp);
            });
        }

        public GameObject InstantiateUseCharacter()
        {
            // PlayerプレハブをGameObject型で取得
            GameObject obj = (GameObject)Resources.Load("Player/OutGame/Player_" + InternalData.GetUseCharacterName());
            // Playerプレハブを元に、インスタンスを生成、
            var character = Instantiate(obj, new Vector3(1.3f, 0.7f, 0f), Quaternion.identity);

            // characterの角度を右に-120度に設定 (Y軸を基準に回転)
            character.transform.rotation = Quaternion.Euler(0f, -130f, 0f);

            return character;
        }

        private List<string> SplitStringFromEnd(string input, int chunkSize)
        {
            List<string> chunks = new List<string>();
            for (int i = input.Length; i > 0; i -= chunkSize)
            {
                int startIndex = Mathf.Max(0, i - chunkSize); // 範囲を超えないように調整
                chunks.Add(input.Substring(startIndex, i - startIndex));
            }
            return chunks;
        }

        private string FormatTimeString(List<string> chunks)
        {
            // 必要な値を初期化
            string milliseconds = chunks[0]; // 最後の要素がミリ秒
            string seconds = chunks.Count > 1 ? chunks[1] : "00"; // 秒
            string minutes = chunks.Count > 2 ? chunks[2] : "0"; // 分

            // フォーマットされた文字列を生成
            return string.Format("{0}:{1:D2}.{2:D2}", int.Parse(minutes), int.Parse(seconds), int.Parse(milliseconds));
        }

        public int GetMaxExpForCurrentLevel()
        {
            return MasterDataManager.instance.GetMaxExpForLevel(InternalData.GetPlayerLevel());
        }

        public string GetUseCharacter()
        {
            return InGameDataTransfer.useCharacter;
        }

        public MazeTerrain GetMazeTerrain()
        {
            return InGameDataTransfer.mazeTerrain;
        }

        public List<MazeRankingReward> GetMazeRankingRewards()
        {
            return InGameDataTransfer.mazeRankingRewards;
        }

        public int GetMazeLevel()
        {
            return InGameDataTransfer.mazeLevel;
        }

        public int GetMazeExp()
        {
            return InGameDataTransfer.mazeExp;
        }

        public int GetTimerMinutes()
        {
            return InGameDataTransfer.timerMinutes;
        }

        public int GetTimerSeconds()
        {
            return InGameDataTransfer.timerSeconds;
        }

        public int GetTimerMilliseconds()
        {
            return InGameDataTransfer.timerMilliseconds;
        }

        /// <summary>
        /// タイマーテキストをフォーマットして返却
        /// </summary>
        /// <returns></returns>
        public string GetTimerText()
        {
            return string.Format("{0}:{1:D2}.{2:D2}", GetTimerMinutes(), GetTimerSeconds(), GetTimerMilliseconds());
        }

        /// <summary>
        /// 迷路の名前を取得する
        /// </summary>
        /// <returns></returns>
        public string GetMazeName()
        {
             return MazeSelectManager.GetMazeTextName(GetMazeTerrain(), GetMazeLevel());
        }

        /// <summary>
        /// タイム比較を行い、New Recordの場合true。
        /// </summary>
        /// <param name="time1">比較対象のタイム文字列 (分:秒.ミリ秒)</param>
        /// <param name="time2">比較対象のタイム文字列 (分:秒.ミリ秒)</param>
        /// <returns>clearTimeが早ければtrue、遅ければfalse</returns>
        public bool IsNewRecord(string clearTime, string bestTime)
        {
            if (bestTime == defaultTime)
            {
                // ベストタイムがまだない場合、問答無用でtrue
                return true;
            }

            float seconds1 = ConvertTimeToSeconds(clearTime);
            float seconds2 = ConvertTimeToSeconds(bestTime);

            return seconds1 < seconds2;
        }

        /// <summary>
        /// タイム文字列 (分:秒.ミリ秒) を秒数に変換する。
        /// </summary>
        /// <param name="time">タイム文字列 (分:秒.ミリ秒)</param>
        /// <returns>秒数に変換した値</returns>
        private float ConvertTimeToSeconds(string time)
        {
            string[] parts = time.Split(':'); // 分と秒に分割
            if (parts.Length != 2) throw new FormatException($"Invalid time format: {time}");

            int minutes = int.Parse(parts[0]);
            string[] secondParts = parts[1].Split('.'); // 秒とミリ秒に分割
            if (secondParts.Length != 2) throw new FormatException($"Invalid time format: {time}");

            int seconds = int.Parse(secondParts[0]);
            int milliseconds = int.Parse(secondParts[1]);

            // 分を秒に変換して足し合わせる
            return minutes * 60 + seconds + milliseconds / 100f;
        }
    }
}
