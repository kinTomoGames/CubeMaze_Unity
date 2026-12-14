using System;
using System.Collections;
using Title;
using UnityEngine;

public class BouncingObject : MonoBehaviour
{
    [SerializeField]
    private Rigidbody rb = default;

    [SerializeField]
    private float bounceForce = 2f; // 跳ねる力

    private Vector3 initVector = Vector3.zero;

    private bool isInit = false;

    private bool isActiveBounching = false;

    private void Start()
    {
        initVector = rb.transform.position;

        rb.useGravity = true;
        isInit = true;

        // コルーチンの起動
        StartCoroutine(DelayCoroutine(1, () =>
        {
            // 3秒後にここの処理が実行される
            isInit = false;
            rb.useGravity = false;
        }));
    }

    void Update()
    {
        if (isInit)
            return;

        if (Input.GetMouseButtonDown(0)) // タップまたはマウスクリック
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit))
            {
                GameObject tappedObject = hit.collider.gameObject;

                if (rb.useGravity)
                {
                    // 止める場合
                    isActiveBounching = false;

                    rb.useGravity = false;

                    rb.transform.position = initVector;
                    rb.isKinematic = true;
                }
                else
                {
                    // 開始の場合
                    isActiveBounching = true;

                    rb.useGravity = true;

                    rb.transform.position = initVector;
                    rb.isKinematic = false;
                }
            }
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (isInit)
            return;

        if (!isActiveBounching)
            return;

        rb.velocity = Vector3.zero; // 速度をリセットして安定させる
        rb.AddForce(Vector3.up * bounceForce, ForceMode.Impulse); // 上方向に力を加える
    }

    /// <summary>
    /// 一定時間後に処理を呼び出すコルーチン
    /// </summary>
    /// <param name="seconds"></param>
    /// <param name="action"></param>
    /// <returns></returns>
    private IEnumerator DelayCoroutine(float seconds, Action action)
    {
        yield return new WaitForSeconds(seconds);
        action?.Invoke();
    }
}