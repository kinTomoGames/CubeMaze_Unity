using System.Collections.Generic;
using Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Menu
{
    public class NotificationArea : MonoBehaviour, INotificationContentView
    {
        [SerializeField]
        private GameObject notificationScrollView = default;

        [SerializeField]
        private GameObject notificationMessageArea = default;

        [SerializeField]
        private TMP_Text messageText = default;

        [SerializeField]
        private Button backButton = default;

        [SerializeField]
        private Transform notificationScrollContentTransform = default;

        [SerializeField]
        private GameObject notificationContentViewObject = default;

        private List<GameObject> notificationContentViewList = null;

        public void Init(NotificationDataList notificationDataList)
        {
            // お知らせリストを表示
            UpdateNotificationBody(true);

            if (notificationContentViewList != null)
            {
                // リストが既にある場合は何もしない
                return;
            }

            notificationContentViewList = new List<GameObject> ();
            backButton.onClick.AddListener(OnBackButton);

            // コンテンツの追加
            foreach (var notificationData in notificationDataList.NotificationData)
            {
                AddScrollContent(notificationData);
            }
        }

        /// <summary>
        /// お知らせ内容の更新
        /// </summary>
        /// <param name="isActive"></param>
        public void UpdateNotificationBody(bool isActive)
        {
            // お知らせ内容の更新
            notificationScrollView.SetActive(isActive);
            notificationMessageArea.SetActive(!isActive);
        }

        /// <summary>
        /// コンテンツの追加
        /// </summary>
        private void AddScrollContent(NotificationData notificationData)
        {
            // プレハブをインスタンス化
            GameObject content = Instantiate(notificationContentViewObject, notificationScrollContentTransform);

            // コンテンツの追加
            var notificationContentView = content.GetComponentInChildren<NotificationContentView>();
            if (notificationContentView != null)
            {
                // コンテンツを初期化
                notificationContentView.Init(notificationData, this);
            }

            notificationContentViewList.Add(content);
        }

        /// <summary>
        /// お知らせをクリックしたときのコールバック
        /// </summary>
        /// <param name="notificationData"></param>
        public void OnClickNotification(NotificationData notificationData)
        {
            messageText.text = notificationData.message;

            // お知らせ内容の更新
            UpdateNotificationBody(false);
        }

        public void OnBackButton()
        {
            // お知らせ内容の更新
            UpdateNotificationBody(true);
        }
    }
}
