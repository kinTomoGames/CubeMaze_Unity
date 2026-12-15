using System;
using System.Collections.Generic;
using Data;
using UnityEngine;

[CreateAssetMenu(menuName = "Cube Maze/Stage Catalog")]
public sealed class StageCatalog : ScriptableObject
{
    [Serializable]
    public sealed class Entry
    {
        public MazeTerrain terrain;
        [Min(1)] public int level;
        public string legacyScene;
        public string resourcePath;
    }

    public List<Entry> entries = new List<Entry>();
    public static StageCatalog Load() => Resources.Load<StageCatalog>("StageCatalog");

    public Entry Resolve(MazeTerrain terrain, int level, string legacyScene = null)
    {
        if (level < 1) return null;
        Entry match = null;
        foreach (var entry in entries)
        {
            if (entry == null || entry.terrain != terrain || entry.level != level) continue;
            if (match != null || string.IsNullOrWhiteSpace(entry.resourcePath)) return null;
            if (!string.IsNullOrEmpty(legacyScene) && legacyScene != entry.legacyScene) return null;
            match = entry;
        }
        return match;
    }
}
