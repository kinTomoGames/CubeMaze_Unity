using Firebase.Extensions;
using UnityEngine;
using Firebase;

public class FirebaseInitializer
{
#if !UNITY_EDITOR
    [RuntimeInitializeOnLoadMethod]
    static void Initialize()
    {
        Debug.Log("入ったよ1");
        FirebaseApp.CheckAndFixDependenciesAsync().ContinueWithOnMainThread(task => {
            Debug.Log("入ったよ2");
            var dependencyStatus = task.Result;
            if (dependencyStatus == DependencyStatus.Available)
            {
                Debug.Log("入ったよ3");
                FirebaseApp app = FirebaseApp.DefaultInstance;
            }
            else
            {
                Debug.Log("入ったよ3");
                Debug.LogError(System.String.Format(
                  "Could not resolve all Firebase dependencies: {0}", dependencyStatus));
            }
        });
    }
#endif
}
