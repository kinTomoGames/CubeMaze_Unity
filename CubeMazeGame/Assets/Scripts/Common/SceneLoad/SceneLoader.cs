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
        if (!TryLoadSceneAsync(sceneName, mode))
            Debug.LogError($"Scene {sceneName} cannot be loaded.");
    }

    public bool TryLoadSceneAsync(string sceneName, LoadSceneMode mode = LoadSceneMode.Single)
    {
        if (!Application.CanStreamedLevelBeLoaded(sceneName)) return false;
        try
        {
            return SceneManager.LoadSceneAsync(sceneName, mode) != null;
        }
        catch (System.Exception error)
        {
            Debug.LogException(error);
            return false;
        }
    }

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
