using UnityEngine;
using UnityEngine.UI;

public interface ICrossKeyPad
{
    void OnClick(Direction direction);
}

/// <summary>
/// 十字キーの設定
/// </summary>
public class CrossKeyPad : MonoBehaviour
{
    [SerializeField]
    private CameraFollow cameraFollow = default;

    [SerializeField]
    private Button rightButton = default;

    [SerializeField]
    private Button leftButton = default;

    [SerializeField]
    private Button backButton = default;

    // 十字キーインターフェース
    private ICrossKeyPad crossKeyPadInterface;

    void Start()
    {
        // ボタンの登録
        rightButton.onClick.AddListener(OnClickRightButton);
        leftButton.onClick.AddListener(OnClickLeftButton);
        backButton.onClick.AddListener(OnClickBackButton);

        crossKeyPadInterface = cameraFollow.GetComponent<ICrossKeyPad>();
    }

    private void OnClickRightButton()
    {
        SendClickInterface(Direction.Right);
    }

    private void OnClickLeftButton()
    {
        SendClickInterface(Direction.Left);
    }

    private void OnClickBackButton()
    {
        SendClickInterface(Direction.Back);
    }

    /// <summary>
    /// クリックイベントインターフェース送信
    /// </summary>
    /// <param name="direction">方向</param>
    private void SendClickInterface(Direction direction)
    {
        crossKeyPadInterface.OnClick(direction);
    }
}
