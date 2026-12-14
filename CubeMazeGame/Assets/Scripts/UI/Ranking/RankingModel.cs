using System;
using System.Collections.Generic;
using Api;
using Data;

namespace Ranking
{
    public sealed class RankingModel
    {
        public MazeTerrain Terrain => RankingDataTransfer.mazeTerrain;
        public int Level => RankingDataTransfer.mazeLevel;
        public List<MazeRankingReward> Rewards => RankingDataTransfer.mazeRankingReward;

        // Read profiles sequentially to keep leaderboard order and stop when the screen is gone.
        public void Load(Func<int, int, string, int, string, bool> addRow, Action<bool, int, string> done)
        {
            string player = InternalData.GetPlayerName();
            RankingApiClient.GetRanking(Terrain, Level, 0, RankingApiClient.PageSize, (success, entries) =>
            {
                if (!success) { done(false, -1, null); return; }
                int ownRank = -1;
                string ownTime = null;
                void ReadNext(int index)
                {
                    if (index == entries.Count) { done(true, ownRank, ownTime); return; }
                    var entry = entries[index];
                    int rank = entry.Position + 1;
                    if (entry.DisplayName == player)
                    {
                        ownRank = rank;
                        ownTime = ClearTime.FormatScore(entry.StatValue);
                    }
                    RankingApiClient.ReadProfile(entry.PlayFabId, (level, character) =>
                    {
                        if (addRow(rank, level, entry.DisplayName, entry.StatValue, character))
                            ReadNext(index + 1);
                    });
                }
                ReadNext(0);
            });
        }
    }
}
