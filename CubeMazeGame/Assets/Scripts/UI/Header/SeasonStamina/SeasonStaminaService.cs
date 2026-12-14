using System;

namespace SeasonStamina
{
    public interface ISeasonStaminaStore
    {
        int Cached { get; }
        void ReadTime(Action<bool, DateTime, DateTime?> done);
        void Read(Action<bool, int> done);
        void Save(int value, Action<bool> done);
        void Synchronize(DateTime now, int value);
    }

    public enum SeasonEntry { Failed, Start, RewardRequired }

    public sealed class SeasonStaminaService
    {
        public const int Maximum = 3;
        private readonly ISeasonStaminaStore store;

        public SeasonStaminaService(ISeasonStaminaStore store) => this.store = store;

        public static bool RequiresStamina(int selected, int current) => selected == current;

        public void Refresh(Action<bool, int> done) => Resolve(false, done);

        public void Enter(int selected, int current, Action<SeasonEntry> done)
        {
            if (!RequiresStamina(selected, current))
            {
                done(SeasonEntry.Start);
                return;
            }
            Resolve(true, (ok, available) => done(!ok ? SeasonEntry.Failed :
                available == 0 ? SeasonEntry.RewardRequired : SeasonEntry.Start));
        }

        private void Resolve(bool consume, Action<bool, int> done)
        {
            store.ReadTime((ok, now, previous) =>
            {
                if (!ok) { done(false, 0); return; }
                bool reset = previous.HasValue && now.Date > previous.Value.Date;
                if (!consume && !reset)
                {
                    store.Synchronize(now, store.Cached);
                    done(true, store.Cached);
                    return;
                }

                store.Read((success, server) =>
                {
                    if (!success || server < 0) { done(false, 0); return; }
                    int available = reset ? Math.Max(Maximum, server) : server;
                    int remaining = consume && available > 0 ? available - 1 : available;
                    void Complete(bool saved)
                    {
                        // Only advance the day marker once the corresponding write succeeds.
                        if (saved) store.Synchronize(now, remaining);
                        done(saved, consume ? available : remaining);
                    }
                    if (remaining == server) Complete(true);
                    else store.Save(remaining, Complete);
                });
            });
        }
    }
}
