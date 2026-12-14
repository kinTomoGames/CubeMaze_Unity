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

        timeText.text = ClearTime.FormatScore(scoreTime);
    }
}
