using System;

// PlayFab stores negative M...MSScc, not elapsed centiseconds.
public readonly struct ClearTime
{
    public int Minutes { get; }
    public int Seconds { get; }
    public int Centiseconds { get; }
    public int Score => checked(-(Minutes * 10000 + Seconds * 100 + Centiseconds));

    public ClearTime(int minutes, int seconds, int centiseconds)
    {
        if (minutes < 0 || (uint)seconds >= 60 || (uint)centiseconds >= 100 ||
            minutes * 10000L + seconds * 100 + centiseconds > int.MaxValue)
            throw new ArgumentOutOfRangeException();

        Minutes = minutes;
        Seconds = seconds;
        Centiseconds = centiseconds;
    }

    public static bool TryFromScore(int score, out ClearTime time)
    {
        time = default;
        long value = -(long)score;
        if (score > 0 || value % 10000 >= 6000 || value > int.MaxValue)
            return false;

        time = new ClearTime((int)(value / 10000), (int)(value / 100 % 100), (int)(value % 100));
        return true;
    }

    public static string FormatScore(int score) =>
        TryFromScore(score, out var time) ? time.ToString() : "00:00.00";

    public bool Beats(ClearTime? best) => !best.HasValue || Score > best.Value.Score;

    public override string ToString() => $"{Minutes}:{Seconds:D2}.{Centiseconds:D2}";
}
