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
    [SerializeField, UnityEngine.Serialization.FormerlySerializedAs("gameObject")]
    private GameObject buttonTarget = default;

    // ロングボタン用インターフェース
    private ILongButton longButtonInterface;

    /// <summary>
    /// GameObjectを設定する(UnityEditorからでも設定可能)
    /// </summary>
    /// <param name="go"></param>
    public void SetGameObject(GameObject go)
    {
        buttonTarget = go;

        longButtonInterface = buttonTarget.GetComponent<ILongButton>();
    }

    void Start()
    {
        if (buttonTarget == null)
        {
            return;
        }
        longButtonInterface = buttonTarget.GetComponent<ILongButton>();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        longButtonInterface?.OnLongClick(true);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        longButtonInterface?.OnLongClick(false);
    }
}
