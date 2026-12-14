using AdMel;
using UnityEngine;

public class AdMelManager : MonoBehaviour
{
    private const string AD_MEL_ID = "6153277";
    private const string AD_SLOT_ID = "236174195";

    // 最初の広告が表示されるまでの時間
    private const float DELAY_TIME = 10f;
    // インターバル時間
    private const float INTERVAL_TIME = 10f;

    /// <summary>
    /// AdMel SDKの初期化
    /// </summary>
    public void InitializeAdMelSdk()
    {
        // コールバックの設定
        AdMelSdkCallbacks.onSdkInitialized = OnSdkInitialized;
        AdMelSdkCallbacks.onSdkInitializationFailed = OnSdkInitializationFailed;

        AdMelSdkCallbacks.onAudioAdLoaded = OnAudioAdLoaded;
        AdMelSdkCallbacks.onAudioAdLoadFailed = OnAudioAdLoadFailed;

        AdMelSdkCallbacks.onAudioAdShowStarted = OnAudioAdShowStarted;
        AdMelSdkCallbacks.onAudioAdShowCompleted = OnAudioAdShowCompleted;

        AdMelSdkCallbacks.onAudioAdClicked = OnAudioAdClicked;
        AdMelSdkCallbacks.onAudioAdClosed = OnAudioAdClosed;

        // メディアIDの設定
        AdMelSdk.SetMediaId(AD_MEL_ID);

        // SDKの初期化
        AdMelSdk.Initialize(AdMelSdkEnvironment.Production);

        // 最初の広告が表示されるまでの時間を設定
        //AdMelSdk.SetInitialRefreshInterval(DELAY_TIME);

        // 2回目以降のリフレッシュ間隔を設定
        //AdMelSdk.SetRefreshInterval(INTERVAL_TIME);
    }

    /// <summary>
    /// 広告の表示
    /// </summary>
    public void ShowAd(AdPosition position)
    {
        // 広告の表示
        AdMelSdk.ShowAd(AD_SLOT_ID, position);
    }

    /// <summary>
    /// 広告の位置更新
    /// </summary>
    /// <param name="position"></param>
    public static void UpdatePosition(AdPosition position)
    {
        AdMelSdk.UpdateAdPosition(position);
    }

    private void OnSdkInitialized()
    {
        Debug.Log("SDKの初期化が完了しました。");
    }

    private void OnSdkInitializationFailed(int errorCode, string errorMessage)
    {
        Debug.Log($"SDKの初期化が失敗しました。エラーコード: {errorCode}, メッセージ: {errorMessage}");
    }

    private void OnAudioAdLoaded()
    {
        Debug.Log("音声広告がロードされました。");
    }

    private void OnAudioAdLoadFailed(int errorCode, string errorMessage)
    {
        Debug.Log($"音声広告のロードが失敗しました。エラーコード: {errorCode}, メッセージ: {errorMessage}");
    }

    private void OnAudioAdShowStarted()
    {
        Debug.Log("音声広告の表示が開始されました。");
    }

    private void OnAudioAdShowCompleted()
    {
        Debug.Log("音声広告の表示が完了しました。");
    }

    private void OnAudioAdClicked()
    {
        Debug.Log("音声広告がクリックされました。");
    }

    private void OnAudioAdClosed()
    {
        Debug.Log("音声広告が閉じました。");
    }
}
