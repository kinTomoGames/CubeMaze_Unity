using System;
using API;
using Data;

namespace Menu
{
    public sealed class MenuModel
    {
        public void GetNotificationData(Action<bool, NotificationDataList> callback) =>
            NotificationDataApi.GetNotificationData(callback);

        public bool IsBgmPlaying => InternalData.GetIsBgmPlay();

        public void SavePlayBgmSetting(bool isPlayBgm, Action<bool> callback)
        {
            PlayBgmSettingApi.SavePlayBgmSetting(isPlayBgm, isSuccess =>
            {
                if (isSuccess) InternalData.SaveIsBgmPlay(isPlayBgm);
                callback.Invoke(isSuccess);
            });
        }

        /// <summary>
        /// アカウント削除処理
        /// </summary>
        public void AccountDeleteProcess(Action<bool> callback)
        {
            AccountDeleteApi.AccountDelete(isSuccess =>
            {
                if (isSuccess)
                {
                    // 成功時
                    // 全ての内部データを削除する
                    InternalData.AllDeleteData();
                }

                callback.Invoke(isSuccess);
            });
        }
    }
}
