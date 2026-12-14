using UnityEngine;
using UnityEngine.UI;

public class Timer : MonoBehaviour
{
    [SerializeField]
    private InGameManager gameManager = default;

    [SerializeField]
    private Text timerTextMilliseconds = default;

    [SerializeField]
    private Text timerTextSeconds = default;

    [SerializeField]
    private Text timerTextMinutes = default;

    private float startTime = 0.0f; // タイマー開始時刻
    private float pausedTime = 0.0f; // 一時停止中の経過時間

    private bool isRunning = false;

    void Start()
    {
        ResetTimer(); // タイマーを初期化
    }

    void Update()
    {
        if (gameManager.IsStart && !gameManager.IsGoal)
        {
            if (!isRunning)
            {
                StartTimer();
            }

            UpdateTimerDisplay(); // タイマーの表示を更新
        }
        else
        {
            if (isRunning)
            {
                PauseTimer(); // タイマーを停止
            }
        }
    }

    /// <summary>
    /// タイマーの表示を更新する
    /// </summary>
    private void UpdateTimerDisplay()
    {
        // 現在の経過時間を計算
        float elapsedTime = (isRunning ? Time.realtimeSinceStartup : pausedTime) - startTime;

        var time = new ClearTime(Mathf.FloorToInt(elapsedTime / 60f),
            Mathf.FloorToInt(elapsedTime % 60f), Mathf.FloorToInt(elapsedTime * 100f % 100f));
        if (time.Centiseconds != Current.Centiseconds) timerTextMilliseconds.text = time.Centiseconds.ToString("D2");
        if (time.Seconds != Current.Seconds) timerTextSeconds.text = time.Seconds.ToString("D2");
        if (time.Minutes != Current.Minutes) timerTextMinutes.text = time.Minutes.ToString("D2");
        Current = time;
    }

    /// <summary>
    /// タイマーを開始する
    /// </summary>
    private void StartTimer()
    {
        if (!isRunning)
        {
            isRunning = true;
            startTime = Time.realtimeSinceStartup - pausedTime;
        }
    }

    /// <summary>
    /// タイマーを停止する
    /// </summary>
    private void PauseTimer()
    {
        if (isRunning)
        {
            isRunning = false;
            pausedTime = Time.realtimeSinceStartup - startTime;
        }
    }

    /// <summary>
    /// タイマーをリセットする
    /// </summary>
    public void ResetTimer()
    {
        Current = default;
        startTime = Time.realtimeSinceStartup;
        pausedTime = 0.0f;
        isRunning = false;

        // フォーマットして表示
        timerTextMilliseconds.text = "00";
        timerTextSeconds.text = "00";
        timerTextMinutes.text = "00";
    }

    public ClearTime Current { get; private set; }
}
