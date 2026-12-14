using System.Collections;
using UnityEngine;
using GoogleMobileAds.Common;

public abstract class AdmobUnitBase : MonoBehaviour
{
    private void OnAppStateChangedBase(AppState state)
    {
        Debug.Log("App State changed to : " + state);
        OnAppStateChanged(state);
    }

    private IEnumerator Start()
    {
#if UNITY_EDITOR
        if (!AdmobManager.Instance) yield break;
#endif
        while (AdmobManager.Instance.IsReady == false)
        {
            yield return null;
        }
        Initialize();
    }
    protected virtual void Initialize()
    {
        // AdsManagerの初期化が終わったあとに呼ばれる
    }
    protected virtual void OnAppStateChanged(AppState state)
    {
    }
}
