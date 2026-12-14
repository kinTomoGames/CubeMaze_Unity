using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

/// <summary>
/// ダイアログの基盤クラス
/// </summary>
public class DialogBase : MonoBehaviour
{
    [SerializeField]
    private TMP_Text title = default;

    [SerializeField]
    private Button okButton = default;

    [SerializeField]
    private Button cancelButton = default;

    [SerializeField]
    private Animator animator = default;

    protected void Init(string title, UnityAction okButtonCallback, UnityAction cancelButtonCallback)
    {
        if (animator != null)
            animator.enabled = false;

        if (title != null)
            // タイトル設定
            this.title.text = title;

        RemoveListener();

        // ボタンクリックハンドリング登録
        okButton?.onClick.AddListener(okButtonCallback);
        // キャンセルボタンはOptionなのでこちらで管理する
        cancelButton?.onClick.AddListener(cancelButtonCallback);
    }

    void OnEnable()
    {
        if (animator != null)
            animator.enabled = true;
    }

    private void RemoveListener()
    {
        okButton?.onClick.RemoveAllListeners();
        cancelButton?.onClick.RemoveAllListeners();
    }

    protected void inactiveOkButton()
    {
        okButton.interactable = false;
    }

    protected void activeOkButton()
    {
        okButton.interactable = true;
    }
}
