using UnityEngine;

public class Goal : MonoBehaviour
{
    [SerializeField]
    private GameObject goalGround = default;

    [SerializeField]
    private InGameManager gameManager = default;

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.name.Contains("Player"))
        {
            // クリアした場合、ゴールテキストを表示させる
            goalGround.SetActive(true);

            gameManager.IsGoal = true;
        }
    }
}
