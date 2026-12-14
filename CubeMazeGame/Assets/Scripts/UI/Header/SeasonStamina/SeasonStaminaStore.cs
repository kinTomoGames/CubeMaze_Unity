using System;
using API;

namespace SeasonStamina
{
    public sealed class SeasonStaminaStore : ISeasonStaminaStore
    {
        public int Cached => InternalData.GetNowSeasonStamina();
        public void ReadTime(Action<bool, DateTime, DateTime?> done) => ServerTimeApi.GetServerNowTime(done);
        public void Read(Action<bool, int> done) => SeasonApi.GetSeasonStamina(done);
        public void Save(int value, Action<bool> done) => SeasonApi.SaveSeasonStamina(value, done);

        public void Synchronize(DateTime now, int value)
        {
            InternalData.SaveNowSeasonStamina(value);
            InternalData.SaveNewTime(now);
        }
    }
}
