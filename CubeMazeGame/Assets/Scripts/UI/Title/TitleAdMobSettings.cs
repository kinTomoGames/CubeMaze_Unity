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
#if UNITY_EDITOR || UNITY_ANDROID
            ApplyUnits(result, "Android", "6300978111", "5224354917");
#elif UNITY_IPHONE
            ApplyUnits(result, "iOS", "2934735716", "1712485313");
#endif
        }

        private void ApplyUnits(LoginResult result, string platform, string banner, string reward)
        {
            string Unit(string type, string fallback)
            {
                if (!Application.isEditor && !Debug.isDebugBuild &&
                    result.InfoResultPayload.TitleData.TryGetValue(platform + type + "UnitId", out string id))
                    return id;
                return "ca-app-pub-3940256099942544/" + fallback;
            }
            dataStore.SaveAdMobBannerId(Unit("Banner", banner));
            dataStore.SaveAdMobRewardId(Unit("Reward", reward));
        }
    }
}
