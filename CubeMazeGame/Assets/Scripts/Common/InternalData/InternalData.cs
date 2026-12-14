using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using Data;
using UnityEngine;
using UnityEngine.Windows;
using static Cinemachine.DocumentationSortingAttribute;
using static UnityEngine.InputSystem.LowLevel.InputStateHistory;

public class InternalData
{
    //データを保存する時のKEY
    private static readonly string KEY_CUSTOM_ID_SAVE = "KEY_CUSTOM_ID_SAVE";
    private static readonly string KEY_PLAYFAB_ID_SAVE = "KEY_PLAYFAB_ID_SAVE";
    private static readonly string KEY_PLAYER_NAME_SAVE = "KEY_PLAYER_NAME_SAVE";
    private static readonly string KEY_PLAYER_LEVEL_SAVE = "KEY_PLAYER_LEVEL_SAVE";
    private static readonly string KEY_PLAYER_EXP_SAVE = "KEY_PLAYER_EXP_SAVE";
    private static readonly string KEY_USE_CHARACTER_SAVE = "KEY_USE_CHARACTER_SAVE";
    private static readonly string KEY_CLEAR_LEVEL_SAVE = "KEY_{0}_CLEAR_LEVEL_SAVE";
    private static readonly string KEY_NEW_TIME_SAVE = "KEY_NEW_TIME_SAVE";
    private static readonly string KEY_SEASON_STAMINA_SAVE = "KEY_SEASON_STAMINA_SAVE";
    private static readonly string KEY_SEASON_SAVE = "KEY_SEASON_SAVE";
    private static readonly string KEY_IS_BGM_PLAY_SAVE = "KEY_IS_BGM_PLAY_SAVE";
    private static readonly string KEY_ADMOB_ID_SAVE = "KEY_ADMOB_ID_SAVE";
    private static readonly string KEY_ADMOB_REWARD_ID_SAVE = "KEY_ADMOB_REWARD_ID_SAVE";
    private static readonly string KEY_CLEAR_LEVEL_COUNT_SAVE = "KEY_{0}_{1}_CLEAR_LEVEL_COUNT_SAVE";

    /// <summary>
    /// カスタムIDを取得
    /// </summary>
    /// <returns></returns>
    public static string GetCustomId()
    {
        return PlayerPrefs.GetString(KEY_CUSTOM_ID_SAVE);
    }

    /// <summary>
    /// カスタムIDを保存
    /// </summary>
    public static void SaveCustomID(string customId)
    {
        PlayerPrefs.SetString(KEY_CUSTOM_ID_SAVE, customId);
    }

    /// <summary>
    /// PlayFabIDを取得する
    /// </summary>
    /// <returns></returns>
    public static string GetPlayFabId()
    {
        return PlayerPrefs.GetString(KEY_PLAYFAB_ID_SAVE);
    }

    /// <summary>
    /// PlayFabIDを保存
    /// </summary>
    /// <param name="playFabId"></param>
    public static void SavePlayFabId(string playFabId)
    {
        PlayerPrefs.SetString(KEY_PLAYFAB_ID_SAVE, playFabId);
    }

    /// <summary>
    /// プレイヤー名を取得
    /// </summary>
    /// <returns></returns>
    public static string GetPlayerName()
    {
        return PlayerPrefs.GetString(KEY_PLAYER_NAME_SAVE);
    }

    /// <summary>
    /// プレイヤー名を保存
    /// </summary>
    public static void SavePlayerName(string name)
    {
        PlayerPrefs.SetString(KEY_PLAYER_NAME_SAVE, name);
    }

    /// <summary>
    /// プレイヤーレベルを取得
    /// </summary>
    /// <returns></returns>
    public static int GetPlayerLevel()
    {
        return PlayerPrefs.GetInt(KEY_PLAYER_LEVEL_SAVE);
    }

    /// <summary>
    /// プレイヤーレベルを保存
    /// </summary>
    /// <param name="level"></param>
    public static void SavePlayerLevel(int level)
    {
        PlayerPrefs.SetInt(KEY_PLAYER_LEVEL_SAVE, level);
    }

    /// <summary>
    /// プレイヤー経験値を取得
    /// </summary>
    /// <returns></returns>
    public static int GetPlayerExp()
    {
        return PlayerPrefs.GetInt(KEY_PLAYER_EXP_SAVE);
    }

    /// <summary>
    /// プレイヤー経験値を保存
    /// </summary>
    /// <param name="level"></param>
    public static void SavePlayerExp(int level)
    {
        PlayerPrefs.SetInt(KEY_PLAYER_EXP_SAVE, level);
    }

    /// <summary>
    /// 使用キャラを取得
    /// </summary>
    /// <returns></returns>
    public static string GetUseCharacterName()
    {
        return PlayerPrefs.GetString(KEY_USE_CHARACTER_SAVE, "Gray");
    }

    /// <summary>
    /// 使用キャラを保存
    /// </summary>
    /// <param name="level"></param>
    public static void SaveUseCharacterName(string characterName)
    {
        PlayerPrefs.SetString(KEY_USE_CHARACTER_SAVE, characterName);
    }

    /// <summary>
    /// 迷路のクリアレベルを取得
    /// </summary>
    /// <param name="terrain"></param>
    /// <returns></returns>
    public static int GetMazeClearLevel(MazeTerrain terrain)
    {
        string key = string.Format(KEY_CLEAR_LEVEL_SAVE, terrain.ToString());
        return PlayerPrefs.GetInt(key);
    }

    /// <summary>
    /// 迷路のクリアレベルを保存
    /// </summary>
    /// <param name="terrain"></param>
    /// <param name="level"></param>
    public static void SaveMazeClearLevel(MazeTerrain terrain, int level)
    {
        string key = string.Format(KEY_CLEAR_LEVEL_SAVE, terrain.ToString());
        PlayerPrefs.SetInt(key, level);
    }

    /// <summary>
    /// 最新の時間を取得
    /// </summary>
    /// <returns></returns>
    public static DateTime? GetNewTime()
    {
        var newTime = PlayerPrefs.GetString(KEY_NEW_TIME_SAVE, "None");

        if (newTime == "None")
        {
            return null;
        }
        // "."で分割
        string[] newTimes = newTime.Split('.');

        int year = int.Parse(newTimes[0]);
        int month = int.Parse(newTimes[1]);
        int day = int.Parse(newTimes[2]);
        int hour = int.Parse(newTimes[3]);
        int minute = int.Parse(newTimes[4]);
        int second = int.Parse(newTimes[5]);

        return new DateTime(year, month, day, hour, minute, second);
    }

    /// <summary>
    /// 最新時間を保存
    /// </summary>
    /// <param name="year"></param>
    /// <param name="month"></param>
    /// <param name="day"></param>
    /// <param name="hour"></param>
    /// <param name="minute"></param>
    /// <param name="second"></param>
    public static void SaveNewTime(DateTime time)
    {
        string newTime = string.Format("{0}.{1}.{2}.{3}.{4}.{5}", time.Year, time.Month, time.Day, time.Hour, time.Minute, time.Second);
        PlayerPrefs.SetString(KEY_NEW_TIME_SAVE, newTime);
    }

    /// <summary>
    /// 現在のシーズンスタミナを取得
    /// </summary>
    /// <returns></returns>
    public static int GetNowSeasonStamina()
    {
        return PlayerPrefs.GetInt(KEY_SEASON_STAMINA_SAVE, 0);
    }

    /// <summary>
    /// シーズンスタミナを保存
    /// </summary>
    /// <param name="stamina"></param>
    public static void SaveNowSeasonStamina(int stamina)
    {
        PlayerPrefs.SetInt(KEY_SEASON_STAMINA_SAVE, stamina);
    }

    /// <summary>
    /// 現在のシーズンを取得
    /// </summary>
    /// <returns></returns>
    public static int GetNowSeason()
    {
        return PlayerPrefs.GetInt(KEY_SEASON_SAVE, 0);
    }

    /// <summary>
    /// 現在のシーズンを保存
    /// </summary>
    /// <param name="season"></param>
    public static void SaveNowSeason(int season)
    {
        PlayerPrefs.SetInt(KEY_SEASON_SAVE, season);
    }

    /// <summary>
    /// BGM再生情報を取得
    /// </summary>
    /// <returns></returns>
    public static bool GetIsBgmPlay()
    {
        int isBgmPlayInt = PlayerPrefs.GetInt(KEY_IS_BGM_PLAY_SAVE, 1);
        return isBgmPlayInt == 1;
    }

    /// <summary>
    /// BGM再生情報を保存
    /// </summary>
    /// <param name="isBgmPlay"></param>
    public static void SaveIsBgmPlay(bool isBgmPlay)
    {
        int isBgmPlayInt = isBgmPlay ? 1 : 0;
        PlayerPrefs.SetInt(KEY_IS_BGM_PLAY_SAVE, isBgmPlayInt);
    }

    /// <summary>
    /// AdMobバナーIDを取得
    /// </summary>
    /// <returns></returns>
    public static string GetAdMobBannerId()
    {
        return PlayerPrefs.GetString(KEY_ADMOB_ID_SAVE, "ca-app-pub-3940256099942544/6300978111");
    }

    /// <summary>
    /// AdMobバナーIDを保存
    /// </summary>
    /// <param name="bannerId"></param>
    public static void SaveAdMobBannerId(string bannerId)
    {
        PlayerPrefs.SetString(KEY_ADMOB_ID_SAVE, bannerId);
    }

    /// <summary>
    /// AdMobリワードIDを取得
    /// </summary>
    /// <returns></returns>
    public static string GetAdMobRewardId()
    {
        return PlayerPrefs.GetString(KEY_ADMOB_REWARD_ID_SAVE, "ca-app-pub-3940256099942544/5224354917");
    }

    /// <summary>
    /// AdMobリワードIDを保存
    /// </summary>
    /// <param name="bannerId"></param>
    public static void SaveAdMobRewardId(string bannerId)
    {
        PlayerPrefs.SetString(KEY_ADMOB_REWARD_ID_SAVE, bannerId);
    }

    /// <summary>
    /// 迷路のクリア数を取得
    /// </summary>
    /// <param name="terrain"></param>
    /// <returns></returns>
    public static int GetMazeLevelClearCount(MazeTerrain terrain, int level)
    {
        string key = string.Format(KEY_CLEAR_LEVEL_COUNT_SAVE, terrain.ToString(), level);
        return PlayerPrefs.GetInt(key, 0);
    }

    /// <summary>
    /// 迷路のクリア数を保存
    /// </summary>
    /// <param name="terrain"></param>
    /// <param name="level"></param>
    public static void SaveMazeLevelClearCount(MazeTerrain terrain, int level, int count)
    {
        string key = string.Format(KEY_CLEAR_LEVEL_COUNT_SAVE, terrain.ToString(), level);
        PlayerPrefs.SetInt(key, count);
    }

    /// <summary>
    /// 全ての内部データを削除する
    /// </summary>
    public static void AllDeleteData()
    {
        PlayerPrefs.DeleteAll();
    }
}
