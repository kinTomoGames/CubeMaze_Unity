using System.Collections.Generic;
using UnityEngine;

public class BgmManager : MonoBehaviour
{
    [SerializeField]
    private AudioSource audioSource = default;

    [SerializeField]
    private AudioClip outGameBgm = default;

    [SerializeField]
    private AudioClip goalBgm = default;

    [SerializeField]
    private List<AudioClip> inGameBgm = default;

    // シングルトンインスタンス
    public static BgmManager Instance { get; private set; }

    private void Awake()
    {
        // シングルトンの設定
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(this.gameObject); // シーン遷移しても破棄されない
        }
        else
        {
            Destroy(this.gameObject);
        }
    }

    /// <summary>
    /// アウトゲーム系のBGMを再生
    /// </summary>
    public void PlayOutGameBgm(bool isSetting)
    {
        if (!isSetting)
        {
            if (!InternalData.GetIsBgmPlay())
            {
                // 再生しない設定の場合
                return;
            }
        }
        StopPlayingBgm();

        audioSource.pitch = 1.0f;

        // BGM音源設定
        audioSource.clip = outGameBgm;

        // BGM再生
        audioSource.Play();
    }

    /// <summary>
    /// インゲーム系のBGMを再生
    /// </summary>
    public void PlayInGameBgm()
    {
        if (!InternalData.GetIsBgmPlay())
        {
            // 再生しない設定の場合
            return;
        }

        StopPlayingBgm();

        audioSource.pitch = 1.0f;

        int randomValue = Random.Range(0, inGameBgm.Count);
        audioSource.clip = inGameBgm[randomValue];

        // BGM再生
        audioSource.Play();
    }

    /// <summary>
    /// ゴール時のBGM再生
    /// </summary>
    public void PlayGoalBgm()
    {
        if (!InternalData.GetIsBgmPlay())
        {
            // 再生しない設定の場合
            return;
        }

        StopPlayingBgm();

        // ゴール時のBGMは1.5倍速にする
        audioSource.pitch = 1.5f;

        // BGM音源設定
        audioSource.clip = goalBgm;

        // BGM再生
        audioSource.Play();
    }

    // 再生のチェック
    public void StopPlayingBgm()
    {
        if (audioSource.isPlaying)
        {
            audioSource.Stop();
        }
    }
}
