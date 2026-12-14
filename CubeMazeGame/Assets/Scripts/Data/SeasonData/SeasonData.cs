using System;
using System.Collections.Generic;

namespace Data
{
    [Serializable]
    public class SeasonData
    {
        public int season;
        public string start_date;
        public string end_date;
    }

    [Serializable]
    public class SeasonDataList
    {
        public List<SeasonData> SeasonData;
    }
}
