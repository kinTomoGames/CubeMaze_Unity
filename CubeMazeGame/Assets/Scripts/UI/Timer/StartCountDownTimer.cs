using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System;

public class StartCountDownTimer : MonoBehaviour
{
    // UIのTextコンポーネント（表示する数字）
    [SerializeField] private Text countDownText;

    // カウントダウンの開始値
    [SerializeField] private int startCount = 3;

    // アニメーションの降下速度
    [SerializeField] private float fallSpeed = 500f;

    // カウントダウン終了後のコールバック（必要に応じて）
    private Action onCountDownEnd;

    private Action onCallback;

    /// <summary>
    /// スタートカウントダウン開始
    /// </summary>
    /// <param name="endCallback">終了用のコールバック関数</param>
    public void OnStartCoundDown(Action endCallback)
    {
        onCallback = endCallback;
        onCountDownEnd = OnEnd;

        countDownText.gameObject.SetActive(true);

        // カウントダウンを開始
        StartCoroutine(CountdownCoroutine());
    }

    private void OnEnd()
    {
        countDownText.gameObject.SetActive(false);

        onCallback?.Invoke();
    }

    private IEnumerator CountdownCoroutine()
    {
        // ゲーム開始時、1秒待機
        yield return new WaitForSeconds(1f);

        for (int i = startCount; i >= 0; i--)
        {
            if (i == 0)
            {
                countDownText.text = "GO!";
            }
            else
            {
                // 数字を設定
                countDownText.text = i.ToString();
            }

            // 数字の降下アニメーション
            yield return StartCoroutine(PlayDropAnimation());

            // 次の数字まで1秒待機
            yield return new WaitForSeconds(1f);
        }

        // 最後の数字を非表示
        countDownText.text = "";

        // カウントダウン終了後の処理
        onCountDownEnd?.Invoke();
    }

    private IEnumerator PlayDropAnimation()
    {
        RectTransform rect = countDownText.rectTransform;

        // 初期位置を画面上部に設定
        rect.anchoredPosition = new Vector2(0, 300);

        // 降下アニメーション
        while (rect.anchoredPosition.y > 200)
        {
            rect.anchoredPosition += new Vector2(0, -fallSpeed * Time.deltaTime);
            yield return null;
        }

        // 最終位置を0に揃える
        rect.anchoredPosition = new Vector2(0, 200);
    }
}