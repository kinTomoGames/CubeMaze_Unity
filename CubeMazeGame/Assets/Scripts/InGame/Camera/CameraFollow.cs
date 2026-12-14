using System.Collections.Generic;
using Cinemachine;
using UnityEngine;

public interface ICamera
{
    void OnCameraDirection(Direction direction);
}

/// <summary>
/// カメラ設定
/// </summary>
public class CameraFollow : MonoBehaviour, ICrossKeyPad
{
    [SerializeField]
    private CinemachineVirtualCamera virtualCamera;

    [SerializeField]
    private InGameManager gameManager = default;

    // カメラの追従スピード
    [SerializeField]
    private float followSpeed = 1f;

    // プレイヤーオブジェクト
    private Player player = null;

    // カメラの回転スピード
    [SerializeField]
    private float rotationSpeed = 1f;

    // 前進する時のカメラとプレイヤーの距離
    private Vector3 forwordDiff;

    // 後退する時のカメラとプレイヤーの距離
    private Vector3 backDiff;

    // 右折する時のカメラとプレイヤーの距離
    private Vector3 rightDiff;

    // 左折する時のカメラとプレイヤーの距離
    private Vector3 leftDiff;

    // カメラインターフェース
    private ICamera cameraInterface;

    // 現在方向の初期化
    private Direction nowDirection = Direction.Forward;

    // 方向を定義する
    public Dictionary<Direction, Quaternion> cameraDirection = new Dictionary<Direction, Quaternion>
        {
            { Direction.Forward, new Quaternion(0.18911f, 0.00000f, 0.00000f, 0.98196f) },
            { Direction.Back, new Quaternion(0.00000f, 0.98196f, -0.18911f, 0.00000f) },
            { Direction.Right, new Quaternion(0.13372f, 0.69435f, -0.13372f, 0.69435f) },
            { Direction.Left, new Quaternion(0.13372f, -0.69435f, 0.13372f, 0.69435f) }
        };

    public void SetPlayer(Player playerTmp)
    {
        player = playerTmp;

        cameraInterface = player.GetComponent<ICamera>();

        // VirtualCameraをプレイヤーに向ける対応
        virtualCamera.LookAt = player.transform;
    }

    public void SetCameraTransform()
    {
        // 前進する時のカメラとプレイヤーの初期の距離を指定
        forwordDiff = player.transform.position - this.transform.position;
        // 後退する時のカメラとプレイヤーの初期の距離を指定
        backDiff = player.transform.position - this.transform.position - new Vector3(0.0f, 0.0f, 5.0f);

        // 右折する時のカメラとプレイヤーの初期の距離を指定
        rightDiff = player.transform.position - this.transform.position - new Vector3(-2.5f, 0.0f, 2.5f);

        // 左折する時のカメラとプレイヤーの初期の距離を指定
        leftDiff = player.transform.position - this.transform.position - new Vector3(2.5f, 0.0f, 2.5f);
    }

    void Update()
    {
        if (player == null)
        {
            return;
        }
        if (!gameManager.IsStart || gameManager.IsGoal)
        {
            // スタート前またはゴール後は何もしない
            return;
        }

        if (Input.GetKeyDown(KeyCode.W))
        {
            // 前進のキーは廃止なので何もしなくてよい
        }
        else if (Input.GetKeyDown(KeyCode.S))
        {
            // 後方
            // カメラの回転処理開始
            RotateCameraProcess(Direction.Back);
        }
        else if (Input.GetKeyDown(KeyCode.D))
        {
            // 右側
            // カメラの回転処理開始
            RotateCameraProcess(Direction.Right);
        }
        else if (Input.GetKeyDown(KeyCode.A))
        {
            //左側
            // カメラの回転処理開始
            RotateCameraProcess(Direction.Left);
        }
    }

    private void LateUpdate()
    {
        if (player == null)
        {
            return;
        }
        if (!gameManager.IsStart || gameManager.IsGoal)
        {
            // スタート前またはゴール後は何もしない
            return;
        }
        if (gameManager.IsOpenFullScreenMap)
        {
            // マップ表示中は何もしない
            return;
        }

        // 前進か後退かで距離間隔を設定
        Vector3 distance = default;

        switch (nowDirection)
        {
            case Direction.Forward:
                distance = player.transform.position - forwordDiff;
                break;
            case Direction.Back:
                distance = player.transform.position - backDiff;
                break;
            case Direction.Right:
                distance = player.transform.position - rightDiff;
                break;
            case Direction.Left:
                distance = player.transform.position - leftDiff;
                break;
        }

        // アニメーションのスピードを設定
        float animationSpeed = player.IsForwardPlayer ? Time.deltaTime * followSpeed : Time.deltaTime * rotationSpeed;

        // 線形補間関数によるカメラの移動
        transform.position = Vector3.Lerp(this.transform.position, distance, animationSpeed);
    }

    private void RotateCameraProcess(Direction direction)
    {
        // 現在の方向を取得する
        nowDirection = GetNowDirection();

        switch (direction)
        {
            case Direction.Right:
                // 右側

                // 現在の方向から回転した後の方向を取得する
                switch (nowDirection)
                {
                    case Direction.Forward:
                        nowDirection = Direction.Right;
                        break;
                    case Direction.Back:
                        nowDirection = Direction.Left;
                        break;
                    case Direction.Right:
                        nowDirection = Direction.Back;
                        break;
                    case Direction.Left:
                        nowDirection = Direction.Forward;
                        break;
                }
                break;
            case Direction.Left:
                //左側

                // 現在の方向から回転した後の方向を取得する
                switch (nowDirection)
                {
                    case Direction.Forward:
                        nowDirection = Direction.Left;
                        break;
                    case Direction.Back:
                        nowDirection = Direction.Right;
                        break;
                    case Direction.Right:
                        nowDirection = Direction.Forward;
                        break;
                    case Direction.Left:
                        nowDirection = Direction.Back;
                        break;
                }
                break;
            case Direction.Back:
                // 後方

                // 現在の方向から回転した後の方向を取得する
                switch (nowDirection)
                {
                    case Direction.Forward:
                        nowDirection = Direction.Back;
                        break;
                    case Direction.Back:
                        nowDirection = Direction.Forward;
                        break;
                    case Direction.Right:
                        nowDirection = Direction.Left;
                        break;
                    case Direction.Left:
                        nowDirection = Direction.Right;
                        break;
                }
                break;
            case Direction.Forward:
            // 前進のキーは何もしなくてよい
            default:
                return;
        }

        // プレイヤーを中心にカメラを回転
        RotateCamera(nowDirection);
    }

    /// <summary>
    /// 現在の方向を取得する
    /// Note::デフォルト値に入るとバグる
    /// </summary>
    /// <returns>現在の方向</returns>
    private Direction GetNowDirection()
    {
        Quaternion direction = transform.rotation;

        if (AreQuaternionsEqual(direction, cameraDirection[Direction.Forward]))
        {
            // 前方向
            return Direction.Forward;
        }
        else if (AreQuaternionsEqual(direction, cameraDirection[Direction.Back]))
        {
            // 後ろ方向
            return Direction.Back;
        }
        else if (AreQuaternionsEqual(direction, cameraDirection[Direction.Right]))
        {
            // 右方向
            return Direction.Right;
        }
        else if (AreQuaternionsEqual(direction, cameraDirection[Direction.Left]))
        {
            // 左方向
            return Direction.Left;
        }
        else
        {
            return Direction.Forward;
        }
    }

    /// <summary>
    /// カメラを回転させる
    /// </summary>
    /// <param name="tmpNowdirection"></param>
    private void RotateCamera(Direction tmpNowdirection)
    {
        // プレイヤーを中心にカメラを回転
        transform.rotation = cameraDirection[tmpNowdirection];

        // インターフェースでカメラの方向が変わったことを通知する
        cameraInterface.OnCameraDirection(nowDirection);
    }

    /// <summary>
    /// クォータニオン比較: 小さな誤差を許容
    /// </summary>
    /// <param name="q1"></param>
    /// <param name="q2"></param>
    /// <param name="tolerance"></param>
    /// <returns></returns>
    private bool AreQuaternionsEqual(Quaternion q1, Quaternion q2, float tolerance = 0.1f)
    {
        return Mathf.Abs(q1.x - q2.x) < tolerance &&
               Mathf.Abs(q1.y - q2.y) < tolerance &&
               Mathf.Abs(q1.z - q2.z) < tolerance &&
               Mathf.Abs(q1.w - q2.w) < tolerance;
    }

    public void OnClick(Direction direction)
    {
        if (!gameManager.IsStart || gameManager.IsGoal)
        {
            // スタート前またはゴール後は何もしない
            return;
        }
        // カメラの回転処理開始
        RotateCameraProcess(direction);
    }
}
