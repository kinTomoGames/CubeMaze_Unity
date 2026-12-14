using PlayFab.ClientModels;
using UnityEngine;

namespace Title
{
    public class TitleAdMobSettings
    {
        private readonly TitleUserDataStore dataStore;

        public TitleAdMobSettings(TitleUserDataStore dataStore)
        {
            this.dataStore = dataStore;
        }

        public void Apply(LoginResult result)
        {
#if UNITY_EDITOR
            dataStore.SaveAdMobBannerId("ca-app-pub-3940256099942544/6300978111");
            dataStore.SaveAdMobRewardId("ca-app-pub-3940256099942544/5224354917");
#elif UNITY_ANDROID
            if (result.InfoResultPayload.TitleData.TryGetValue("AndroidBannerUnitId", out string androidBannerUnitId))
            {
                dataStore.SaveAdMobBannerId(Debug.isDebugBuild ? "ca-app-pub-3940256099942544/6300978111" : androidBannerUnitId);
            }
            else
            {
                dataStore.SaveAdMobBannerId("ca-app-pub-3940256099942544/6300978111");
            }
            if (result.InfoResultPayload.TitleData.TryGetValue("AndroidRewardUnitId", out string androidRewardUnitId))
            {
                dataStore.SaveAdMobRewardId(Debug.isDebugBuild ? "ca-app-pub-3940256099942544/5224354917" : androidRewardUnitId);
            }
            else
            {
                dataStore.SaveAdMobRewardId("ca-app-pub-3940256099942544/5224354917");
            }
#elif UNITY_IPHONE
            if (result.InfoResultPayload.TitleData.TryGetValue("iOSBannerUnitId", out string iOSBannerUnitId))
            {
                dataStore.SaveAdMobBannerId(Debug.isDebugBuild ? "ca-app-pub-3940256099942544/2934735716" : iOSBannerUnitId);
            }
            else
            {
                dataStore.SaveAdMobBannerId("ca-app-pub-3940256099942544/2934735716");
            }
            if (result.InfoResultPayload.TitleData.TryGetValue("iOSRewardUnitId", out string iOSRewardUnitId))
            {
                dataStore.SaveAdMobRewardId(Debug.isDebugBuild ? "ca-app-pub-3940256099942544/1712485313" : iOSRewardUnitId);
            }
            else
            {
                dataStore.SaveAdMobRewardId("ca-app-pub-3940256099942544/1712485313");
            }
#endif
        }
    }
}
