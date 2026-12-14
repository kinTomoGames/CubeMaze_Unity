using UnityEngine;
using UnityEngine.EventSystems;

public interface ILongButton
{
    void OnLongClick(bool isClicking);
}

/// <summary>
/// ロングクリック用ボタンコンポーネント
/// </summary>
public class LongButtonComponent : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    // インターフェースを返却するゲームオブジェクト
    [SerializeField]
    private GameObject gameObject = default;

    // ロングボタン用インターフェース
    private ILongButton longButtonInterface;

    /// <summary>
    /// GameObjectを設定する(UnityEditorからでも設定可能)
    /// </summary>
    /// <param name="go"></param>
    public void SetGameObject(GameObject go)
    {
        gameObject = go;

        longButtonInterface = gameObject.GetComponent<ILongButton>();
    }

    void Start()
    {
        if (gameObject == null)
        {
            return;
        }
        longButtonInterface = gameObject.GetComponent<ILongButton>();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        longButtonInterface.OnLongClick(true);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        longButtonInterface.OnLongClick(false);
    }
}
