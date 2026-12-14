using System.Collections.Generic;
using Menu;
using UnityEngine;

namespace Menu
{
    public class MenuString
    {
        public static string GetMenuName(MenuType type)
        {
            switch (type)
            {
                case MenuType.Notification:
                    return "お知らせ";
                case MenuType.BgmSetting:
                    return "BGM設定";
                //case MenuType.Trophy:
                //    return "トロフィー";
                case MenuType.LicenseList:
                    return "ライセンス一覧";
                case MenuType.PrivacyPolicy:
                    return "プライバシーポリシー";
                case MenuType.AccountDelete:
                    return "アカウント削除";
                default:
                    return string.Empty;
            }
        }

        public static GameObject GetMenuDetailPrefab(List<GameObject> menuPrefabList, MenuType type)
        {
            foreach (var prefab in menuPrefabList)
            {
                if (prefab.name.Contains(type.ToString()))
                {
                    // 該当するPrefabの場合
                    return prefab;
                }
            }

            return null;
        }
    }
}
