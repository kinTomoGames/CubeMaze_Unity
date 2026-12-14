using PlayFab.ClientModels;
using PlayFab;
using System;

namespace API
{
    public class ServerTimeApi
    {
        /// <summary>
        /// サーバーの現在時間を取得する
        /// </summary>
        /// <param name="callback"></param>
        public static void GetServerNowTime(Action<bool, DateTime, DateTime?> callback)
        {
            PlayFabClientAPI.GetTime(new GetTimeRequest(), result =>
            {
                if (result == null || result.Time > DateTime.MaxValue.AddHours(-9))
                {
                    callback(false, default, null);
                    return;
                }
                // UTCでサーバー時間を取得する
                var nowUtcTime = result.Time;
                // JSTに変換する
                var nowJstTime = nowUtcTime.AddHours(9);

                // 前回の時間を取得する
                var beforeJstTime = InternalData.GetNewTime();

                callback.Invoke(true, nowJstTime, beforeJstTime);
            },
            error =>
            {
                // エラー時
                callback.Invoke(false, new DateTime(), null);
            });
        }
    }
}
