using System;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;

namespace Data
{
    public static class MazeRules
    {
        private static readonly string[] Names = { "Red_Brick", "White_Brick", "Sky", "Grass", "Season", "AsterRelay",
            "CrownSpire", "NovaOrbit", "CoralVault", "SakuraGrid", "HelioForge" };

        public const int LocalLevelCount = 8;
        public static readonly IReadOnlyList<MazeTerrain> LocalCourses = Array.AsReadOnly(new[]
        {
            MazeTerrain.AsterRelay, MazeTerrain.CrownSpire, MazeTerrain.NovaOrbit,
            MazeTerrain.CoralVault, MazeTerrain.SakuraGrid, MazeTerrain.HelioForge
        });
        public static string Name(MazeTerrain terrain) => Names[(int)terrain];

        public static bool TryTerrain(string name, out MazeTerrain terrain)
        {
            int index = Array.IndexOf(Names, name);
            terrain = (MazeTerrain)index;
            return index >= 0;
        }

        public static string LevelKey(MazeTerrain terrain) => $"{terrain}_ClearLevel";
        public static string CountKey(MazeTerrain terrain, int level) => $"{terrain}_{level}_ClearLevelCount";

        public static bool Visible(MazeTerrain terrain, int level, int season) =>
            terrain != MazeTerrain.Season || (level >= 1 && level <= 2 && level <= season);

        public static bool CanSelect(MazeTerrain terrain, int level, Func<MazeTerrain, int> cleared)
        {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            // テスト時は追加コースの選択だけを解放し、クリア記録は変更しない。
            if (level >= 1 && level <= LocalLevelCount && LocalCourses.Contains(terrain)) return true;
#endif
            return Open(terrain, level, cleared);
        }

        // Both existing seasons require WhiteBrick level 8.
        public static bool Open(MazeTerrain terrain, int level, Func<MazeTerrain, int> cleared) =>
            terrain == MazeTerrain.Season ? cleared(MazeTerrain.WhiteBrick) >= 8 : level <= cleared(terrain) + 1;

        private static bool TryDate(string text, out DateTime date) =>
            DateTime.TryParseExact(text?.Split(' ')[0], "yyyy/MM/dd", CultureInfo.InvariantCulture,
                DateTimeStyles.None, out date);

        public static SeasonData ActiveSeason(SeasonDataList list, DateTime now)
        {
            if (list?.SeasonData == null) return null;
            foreach (var item in list.SeasonData)
            {
                // The existing end boundary is midnight, inclusive.
                if (TryDate(item?.start_date, out var start) && TryDate(item.end_date, out var end)
                    && start <= now && now <= end) return item;
            }
            return null;
        }
    }
}
