using System;
using NUnit.Framework;
using SeasonStamina;

public class SeasonStaminaTests
{
    private class Store : ISeasonStaminaStore
    {
        public int Cached { get; set; }
        public int Server;
        public int Writes;
        public int Reads;
        public bool ClockOk = true;
        public bool ReadOk = true;
        public bool SaveOk = true;
        public DateTime Now = new DateTime(2025, 4, 1);
        public DateTime? Previous = new DateTime(2025, 4, 1);

        public void ReadTime(Action<bool, DateTime, DateTime?> done) => done(ClockOk, Now, Previous);
        public void Read(Action<bool, int> done)
        {
            Reads++;
            done(ReadOk, Server);
        }
        public void Save(int value, Action<bool> done)
        {
            Writes++;
            if (SaveOk) Server = value;
            done(SaveOk);
        }
        public void Synchronize(DateTime now, int value)
        {
            Previous = now;
            Cached = value;
        }
    }

    private Store store;
    private SeasonStaminaService service;

    [SetUp]
    public void Setup()
    {
        store = new Store();
        service = new SeasonStaminaService(store);
    }

    private SeasonEntry Enter(int selected = 2)
    {
        int calls = 0;
        SeasonEntry result = SeasonEntry.Failed;
        service.Enter(selected, 2, value => { calls++; result = value; });
        Assert.AreEqual(1, calls);
        return result;
    }

    [Test]
    public void PreviousSeasonIsFree()
    {
        Assert.AreEqual(SeasonEntry.Start, Enter(1));
        Assert.AreEqual(0, store.Reads + store.Writes);
    }

    [TestCase(0, 2, 1)]
    [TestCase(3, 1, 0)]
    [TestCase(3, 3, 2)]
    public void ServerWins(int cached, int server, int remaining)
    {
        store.Cached = cached;
        store.Server = server;
        Assert.AreEqual(SeasonEntry.Start, Enter());
        Assert.AreEqual(remaining, store.Server);
        Assert.AreEqual(remaining, store.Cached);
        Assert.AreEqual(1, store.Writes);
    }

    [Test]
    public void EmptyServerRequiresReward()
    {
        store.Cached = 3;
        Assert.AreEqual(SeasonEntry.RewardRequired, Enter());
        Assert.AreEqual(0, store.Writes);
        Assert.AreEqual(0, store.Cached);
    }

    [Test]
    public void NewDayRefillsOnlyOnce()
    {
        store.Now = store.Now.AddDays(1);
        int count = -1;
        service.Refresh((ok, value) => { Assert.IsTrue(ok); count = value; });
        Assert.AreEqual(3, count);
        Assert.AreEqual(SeasonEntry.Start, Enter());
        Assert.AreEqual(2, store.Server);
        Assert.AreEqual(2, store.Writes);
    }

    [Test]
    public void FailedWriteDoesNotCommitOrStart()
    {
        store.Now = store.Now.AddDays(1);
        store.SaveOk = false;
        Assert.AreEqual(SeasonEntry.Failed, Enter());
        Assert.AreEqual(0, store.Cached);
        Assert.AreNotEqual(store.Now, store.Previous);
        store.SaveOk = true;
        Assert.AreEqual(SeasonEntry.Start, Enter());
        Assert.AreEqual(2, store.Server);
    }

    [Test]
    public void ClockFailureStopsEntry()
    {
        store.ClockOk = false;
        Assert.AreEqual(SeasonEntry.Failed, Enter());
        Assert.AreEqual(0, store.Writes);
    }

    [Test]
    public void ReadFailureStopsEntry()
    {
        store.ReadOk = false;
        Assert.AreEqual(SeasonEntry.Failed, Enter());
        Assert.AreEqual(0, store.Writes);
    }
}
