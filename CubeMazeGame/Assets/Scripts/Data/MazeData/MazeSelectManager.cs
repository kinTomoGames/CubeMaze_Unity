using System.Collections.Generic;

namespace Data
{
    public class MazeSelectManager
    {
        // Preserve the order of both terrains and stages as delivered by TitleData.
        private readonly List<MazeTerrain> order = new List<MazeTerrain>();
        private readonly Dictionary<MazeTerrain, List<MazeData>> groups = new Dictionary<MazeTerrain, List<MazeData>>();

        public void Init()
        {
            order.Clear();
            groups.Clear();
        }

        public void Add(MazeData stage)
        {
            if (!groups.TryGetValue(stage.terrain, out var group))
            {
                order.Add(stage.terrain);
                group = new List<MazeData>();
                groups.Add(stage.terrain, group);
            }
            group.Add(stage);
        }

        public int GetMazeTerrainCount() => order.Count;
        public MazeTerrain GetMazeTerrainFromIndex(int index) => order[index];
        public int GetLevelCount(MazeTerrain terrain) => groups.TryGetValue(terrain, out var group) ? group.Count : 0;
        public MazeData Stage(int terrain, int index) => groups[order[terrain]][index];

        public static string GetMazeTextName(MazeTerrain terrain, int levelIndex)
        {
            switch (terrain)
            {
                case MazeTerrain.RedBrick:
                    return "赤レンガ";
                case MazeTerrain.WhiteBrick:
                    return "白レンガ";
                case MazeTerrain.Sky:
                    return "スカイ";
                case MazeTerrain.Grass:
                    return "グラス";
                case MazeTerrain.Season:
                    return string.Format("シーズン {0}", levelIndex);
                case MazeTerrain.AsterRelay:
                    return "星の回廊";
                case MazeTerrain.CrownSpire:
                    return "天空の城";
                case MazeTerrain.NovaOrbit:
                    return "星環基地";
                case MazeTerrain.CoralVault:
                    return "深海都市";
                case MazeTerrain.SakuraGrid:
                    return "電脳桜庭";
                case MazeTerrain.HelioForge:
                    return "太陽炉";
                default:
                    return "";
            }
        }
    }
}
