using Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Menu
{
    public interface INotificationContentView
    {
        public void OnClickNotification(NotificationData notificationData);
    }

    public class NotificationContentView : MonoBehaviour
    {
        [SerializeField]
        private TMP_Text title = default;

        [SerializeField]
        private Button notificationButton = default;

        private INotificationContentView callback;

        private NotificationData notificationData;

        public void Init(NotificationData notificationData, INotificationContentView callback)
        {
            this.notificationData = notificationData;
            this.callback = callback;

            title.text = notificationData.title;

            notificationButton.onClick.AddListener(OnNotificationButton);
        }

        private void OnNotificationButton()
        {
            callback.OnClickNotification(notificationData);
        }
    }
}
