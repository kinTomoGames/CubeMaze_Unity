using System.Collections;
using TMPro;
using UnityEngine;

public class InGameManager : MonoBehaviour
{
    [SerializeField]
    private CameraFollow cameraFollow = default;

    [SerializeField]
    private StartCountDownTimer startCountDownTimer = default;

    [SerializeField]
    private LongButtonComponent forwardButoon = default;

    [SerializeField]
    private Timer timer = default;

    [SerializeField]
    private bl_MiniMap miniMap = default;

    [SerializeField]
    private GameObject fullScreenMapBackground = default;

    [SerializeField]
    private GameObject mapPlusButtonObject = default;

    [SerializeField]
    private GameObject mapMinusButtonObject = default;

    [SerializeField]
    private GameObject fullScreenButtonObject = default;

    [SerializeField]
    private GameObject fullScreenCountTextArea = default;

    [SerializeField]
    private TMP_Text fullScreenCountText = default;

    [SerializeField]
    private GameObject debugObject = default;

    private Player player = default;

    private int fullScreenMaxCount = 0;

    private int fullScreenCount = 0;

    // スタートしているかどうか
    private bool isStart = false;

    public bool IsStart { get { return isStart; } }

    // ゴールしているかどうか
    private bool isGoal = false;

    public bool IsGoal {
        get { return isGoal; }
        set {
            isGoal = value;

            if (value)
            {
                // ゴールした場合、ゴール用のBGMを再生する
                PlayGoalBgm();
            }
        }
    }

    private bool isOpenFullScreenMap = false;

    public bool IsOpenFullScreenMap
    {
        get { return isOpenFullScreenMap; }
        set {
            isOpenFullScreenMap = value;

            if (!value && (fullScreenCount == fullScreenMaxCount))
            {
                // マップを閉じてマップ拡大上限の場合
                mapPlusButtonObject.SetActive(false);
                mapMinusButtonObject.SetActive(false);
                fullScreenButtonObject.SetActive(false);
                fullScreenMapBackground.SetActive(false);

                fullScreenCountText.color = Color.red;
                fullScreenCountTextArea.SetActive(true);
                return;
            }
            
            if (value)
            {
                // マップ拡大時
                fullScreenCount++;

                fullScreenCountText.text = string.Format("{0} / {1}", fullScreenCount, fullScreenMaxCount);
            }

            mapPlusButtonObject.SetActive(value);
            mapMinusButtonObject.SetActive(value);

            fullScreenMapBackground.SetActive(value);

            fullScreenCountTextArea.SetActive(!value);
        }
    }

    private void Awake()
    {
        debugObject.SetActive(false);
    }

    void Start()
    {
        startCountDownTimer.OnStartCoundDown(OnEndStartCountDownTimer);

        fullScreenMaxCount = InGameDataTransfer.fullScreenMaxCount;
        fullScreenCountText.text = string.Format("{0} / {1}", fullScreenCount, fullScreenMaxCount);

        mapPlusButtonObject.SetActive(false);
        mapMinusButtonObject.SetActive(false);

        if (fullScreenMaxCount == 0)
        {
            fullScreenButtonObject.SetActive(false);
            fullScreenCountTextArea.SetActive(false);
        }
        else
        {
            fullScreenButtonObject.SetActive(true);
            fullScreenCountTextArea.SetActive(true);
        }

        // PlayerプレハブをGameObject型で取得
        GameObject obj = (GameObject)Resources.Load("Player/InGame/Player_" + (string.IsNullOrEmpty(InGameDataTransfer.useCharacter) ? "Gray" : InGameDataTransfer.useCharacter));
        // Playerプレハブを元に、インスタンスを生成、
        GameObject playerInstance = Instantiate(obj, new Vector3(2.0f, 3f, 2.5f), Quaternion.identity);

        // プレイヤー情報を取得する
        player = playerInstance.GetComponent<Player>();
        // プレイヤーにInGameManagerインスタンスを渡す
        player.SetGameManager(this);
        
        // ミニマップにプレイヤーを登録する
        miniMap.Target = player.transform;

        // プレイヤー情報が必要なクラスに共有
        forwardButoon.SetGameObject(player.gameObject);

        // BGMの再生
        PlayInGameBgm();

        // カメラ設定
        StartCoroutine(CameraInitSetting());
    }

    /// <summary>
    /// インゲームBGMの再生
    /// </summary>
    private void PlayInGameBgm()
    {
        // BGMの再生
        if (BgmManager.Instance == null)
        {
            return;
        }

        BgmManager.Instance.PlayInGameBgm();
    }

    private void PlayGoalBgm()
    {
        if (BgmManager.Instance == null)
        {
            return;
        }

        BgmManager.Instance.PlayGoalBgm();
    }

    /// <summary>
    /// カメラ初期設定の遅延処理
    /// </summary>
    /// <returns></returns>
    private IEnumerator CameraInitSetting()
    {
        // プレイヤー情報をカメラクラスに共有
        cameraFollow.SetPlayer(player);

        // 3秒待つ
        yield return new WaitForSeconds(3f);

        // プレイヤー位置からカメラの位置を設定するための距離を設定
        cameraFollow.SetCameraTransform();
    }

    /// <summary>
    /// スタートカウントダウンタイマーが終了した時にコールバック
    /// </summary>
    private void OnEndStartCountDownTimer()
    {
        isStart = true;
    }

    /// <summary>
    /// ゲームが終了した時にコールバック
    /// </summary>
    public void OnFinishGame()
    {
        // タイムを取得する
        string[] times = timer.GetTime();

        // マジックナンバーになってしまっているが、00:00.00の順で配列に入れている
        string minutes = times[0];
        string seconds = times[1];
        string Milliseconds = times[2];

        // クリアタイムを引き継ぐためにデータを格納
        InGameDataTransfer.timerMinutes = int.Parse(minutes);
        InGameDataTransfer.timerSeconds = int.Parse(seconds);
        InGameDataTransfer.timerMilliseconds = int.Parse(Milliseconds);

        // シーン移動
        SceneLoader.Instance.LoadSceneAsync(OutGameScenes.ResultScene.ToString());
    }
}
