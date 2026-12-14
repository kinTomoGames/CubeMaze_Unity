using System.Collections.Generic;
using System;


namespace Data
{
    [Serializable]
    public class NotificationData
    {
        public int id;
        public string title;
        public string message;
    }

    [Serializable]
    public class NotificationDataList
    {
        public List<NotificationData> NotificationData;
    }
}
