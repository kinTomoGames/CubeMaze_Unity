using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class TestStart : MonoBehaviour
{
    [SerializeField]
    private Button button_First = default;

    [SerializeField]
    private Button button_Second = default;

    [SerializeField]
    private Button button_Third = default;

    void Start()
    {
        button_First.onClick.AddListener(OnClickFirst);
        button_Second.onClick.AddListener(OnClickSecond);
        button_Third.onClick.AddListener(OnClickThird);
    }

    private void OnClickFirst()
    {
        SceneManager.LoadScene("Stage_1");
    }

    private void OnClickSecond()
    {
        SceneManager.LoadScene("Stage_2");
    }

    private void OnClickThird()
    {
        SceneManager.LoadScene("Stage_3");
    }
}
