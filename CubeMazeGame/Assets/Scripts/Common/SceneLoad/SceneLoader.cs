using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    // シングルトンインスタンス
    public static SceneLoader Instance { get; private set; }

    private void Awake()
    {
        // シングルトンの設定
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(this.gameObject); // シーン遷移しても破棄されない
        }
        else
        {
            Destroy(this.gameObject);
        }
    }

    /// <summary>
    /// シーンを遷移する
    /// </summary>
    /// <param name="sceneName">遷移先のシーン名</param>
    public void LoadScene(string sceneName)
    {
        if (SceneManager.GetSceneByName(sceneName) != null)
        {
            SceneManager.LoadScene(sceneName);
        }
        else
        {
            Debug.LogError($"Scene {sceneName} is not.");
        }
    }

    /// <summary>
    /// 非同期でシーンを遷移する
    /// </summary>
    /// <param name="sceneName">遷移先のシーン名</param>
    public void LoadSceneAsync(string sceneName, LoadSceneMode mode = LoadSceneMode.Single)
    {
        if (SceneManager.GetSceneByName(sceneName) != null)
        {
            StartCoroutine(LoadSceneCoroutine(sceneName, mode));
        }
        else
        {
            Debug.LogError($"Scene {sceneName} is not.");
        }
    }

    private IEnumerator LoadSceneCoroutine(string sceneName, LoadSceneMode mode = LoadSceneMode.Single)
    {
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneName, mode);
        while (!asyncLoad.isDone)
        {
            yield return null; // ロードが完了するまで待つ
        }
    }

    // シーンを閉じる（アンロードする）
    public void UnloadAdditiveScene(string sceneName)
    {
        if (SceneManager.GetSceneByName(sceneName).isLoaded)
        {
            SceneManager.UnloadSceneAsync(sceneName).completed += operation =>
            {
                Debug.Log($"Scene {sceneName} unloaded.");
            };
        }
        else
        {
            Debug.LogWarning($"Scene {sceneName} is not loaded.");
        }
    }
}