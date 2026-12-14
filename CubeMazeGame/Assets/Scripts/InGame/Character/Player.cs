using System.Collections.Generic;
using UnityEngine;


/// <summary>
/// プレイヤー設定
/// </summary>
public class Player : MonoBehaviour, ICamera, ILongButton
{
    [SerializeField]
    private float speed = 5f;

    private float goalSpeed = 0.0f;

    private float timer = 0.0f;

    private bool isFinish = false;

    private InGameManager gameManager = null;

    // 現在方向の初期化
    private Direction nowDirection = Direction.Forward;

    // 方向を定義する
    public Dictionary<Direction, Quaternion> playerDirection = new Dictionary<Direction, Quaternion>
        {
            { Direction.Forward, new Quaternion(0.0f, 0.0f, 0.0f, 1.0f) },
            { Direction.Back, new Quaternion(0.0f, 1f, 0.0f, 0.0f) },
            { Direction.Right, new Quaternion(0.0f, 0.7071068f, 0.0f, 0.7071068f) },
            { Direction.Left, new Quaternion(0.0f, -0.7071068f, 0.0f, 0.7071068f) }
        };

    // プレイヤーが移動中かどうか
    private bool isForwardPlayer = false;

    public bool IsForwardPlayer { get { return isForwardPlayer; } }

    public void SetGameManager(InGameManager gm)
    {
        gameManager = gm;
    }

    void Start()
    {
        // ゴール後のスピード設定
        goalSpeed = speed / 2;
    }

    void Update()
    {
        if (gameManager == null)
        {
            return;
        }
        if (!gameManager.IsStart)
        {
            // スタートしていない場合
            return;
        }
        if (gameManager.IsOpenFullScreenMap)
        {
            // マップ表示中は何もしない
            return;
        }
        if (gameManager.IsGoal)
        {
            // ゴールした場合は1秒前進する
            GoalForward();
            return;
        }
        if (isForwardPlayer || Input.GetKey(KeyCode.L))
        {
            // 前進する
            Forword();
        }
    }

    /// <summary>
    /// ゴール後の前進
    /// </summary>
    private void GoalForward()
    {
        if (!isFinish)
        {
            // 経過時間を加算
            timer += Time.deltaTime;

            if (timer >= 1.0f)
            {
                // 6秒経過した場合
                if (timer >= 6.0f)
                {
                    // 5秒経過した場合
                    // タイマーをリセット
                    timer = 0.0f;

                    isFinish = true;

                    // ゲームマネージャーに終了を通達
                    gameManager.OnFinishGame();
                }
            }
            else
            {
                // スピードをゴール後用に設定
                speed = goalSpeed;
                // 前進する
                Forword();
            }
        }
    }

    /// <summary>
    /// プレイヤーを移動させる
    /// </summary>
    private void Forword()
    {
        Vector3 pos = transform.position;

        switch (nowDirection)
        {
            case Direction.Forward:
                // 前
                pos.z += speed * Time.deltaTime;
                break;
            case Direction.Back:
                // 後ろ
                pos.z -= speed * Time.deltaTime;
                break;
            case Direction.Left:
                // 左
                pos.x -= speed * Time.deltaTime;
                break;
            case Direction.Right:
                // 右
                pos.x += speed * Time.deltaTime;
                break;
        }

        transform.position = pos;
    }

    /// <summary>
    /// カメラ方向が変更された時にコールバック
    /// </summary>
    /// <param name="direction">カメラ方向</param>
    public void OnCameraDirection(Direction direction)
    {
        // プレイヤーを回転させる
        SetPlayerRotation(direction);
    }

    /// <summary>
    /// 前進ボタンのロングクリックハンドリングコールバック
    /// </summary>
    /// <param name="isClicking">ロングクリック時、true</param>
    public void OnLongClick(bool isClicking)
    {
        isForwardPlayer = isClicking;
    }

    /// <summary>
    /// プレイヤーを回転させる
    /// </summary>
    /// <param name="tmpNowDirection">現在の方向</param>
    private void SetPlayerRotation(Direction tmpNowDirection)
    {
        // プレイヤーを回転
        transform.rotation = playerDirection[tmpNowDirection];

        nowDirection = tmpNowDirection;
    }
}
