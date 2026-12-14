using System;
using System.Collections.Generic;
using UnityEngine;

public static class TitleJson
{
    public static T Read<T>(Dictionary<string, string> data, string key) where T : class =>
        data != null && data.TryGetValue(key, out var json) ? Parse<T>(json) : null;

    public static T Parse<T>(string json) where T : class
    {
        if (string.IsNullOrWhiteSpace(json)) return null;
        try
        {
            // Decode only escaped wrappers. Quoted values in regular JSON must stay escaped.
            int quote = json.IndexOf('"');
            if (quote > 0 && json[quote - 1] == '\\') json = json.Replace("\\\"", "\"");
            return JsonUtility.FromJson<T>(json);
        }
        catch (ArgumentException)
        {
            return null;
        }
    }
}
