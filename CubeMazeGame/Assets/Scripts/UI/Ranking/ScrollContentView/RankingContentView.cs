using System.Collections;
using System.Collections.Generic;
using Data;
using TMPro;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;
using UnityEngine.UI;

public class RankingContentView : MonoBehaviour
{
    [SerializeField]
    private TMP_Text rankText = default;

    [SerializeField]
    private TMP_Text userLevelText = default;

    [SerializeField]
    private TMP_Text userNameText = default;

    [SerializeField]
    private TMP_Text timeText = default;

    [SerializeField]
    private Image useCharacterIcon = default;

    public void Init(int rank, int level, string name, int scoreTime, string useCharacterName)
    {
        rankText.text = rank.ToString();
        userLevelText.text = string.Format("Lv. {0}", level.ToString());
        userNameText.text = name;

        // キャラクターアイコンパスを取得する
        string characterIconPath = string.Format("Texture/CharacterIcon/{0}_Character", useCharacterName);
        // アイコンを設定
        useCharacterIcon.sprite = Resources.Load<Sprite>(characterIconPath);

        timeText.text = GetTime(scoreTime);
    }

    private string GetTime(int scoreTime)
    {
        // スコアに-1を掛けて元のタイムの値に変更
        string timeString = (scoreTime * (-1)).ToString();

        var timeList = SplitStringFromEnd(timeString, 2);

        string clearTimeText = FormatTimeString(timeList);

        return clearTimeText;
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

}
