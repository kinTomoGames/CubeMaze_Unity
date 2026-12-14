using System;

public static class ExperienceCalculator
{
    // Missing or non-positive thresholds stop progression without dropping earned XP.
    public static (int level, int exp) Add(int level, int exp, int earned, Func<int, int> threshold)
    {
        long remaining = (long)exp + earned;
        while (level < int.MaxValue)
        {
            int required = threshold(level);
            if (required <= 0 || remaining < required) break;
            remaining -= required;
            level++;
        }
        return (level, (int)Math.Min(int.MaxValue, remaining));
    }
}
