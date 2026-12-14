using System;
using Data;

namespace Title
{
    public class TitleUserDataStore
    {
        public string LoadCustomId()
        {
            return InternalData.GetCustomId();
        }

        public string CreateCustomId()
        {
            Guid guid = Guid.NewGuid();
            return guid.ToString("N");
        }

        public void SaveCustomId(string customId)
        {
            InternalData.SaveCustomID(customId);
        }

        public void SavePlayFabId(string playFabId)
        {
            InternalData.SavePlayFabId(playFabId);
        }

        public void SavePlayerName(string name)
        {
            InternalData.SavePlayerName(name);
        }

        public void SavePlayerLevel(int level)
        {
            InternalData.SavePlayerLevel(level);
        }

        public void SavePlayerExp(int exp)
        {
            InternalData.SavePlayerExp(exp);
        }

        public void SaveUseCharacter(string characterName)
        {
            InternalData.SaveUseCharacterName(characterName);
        }

        public void SaveNowSeasonStamina(int stamina)
        {
            InternalData.SaveNowSeasonStamina(stamina);
        }

        public void SaveIsBgmPlay(bool isBgmPlay)
        {
            InternalData.SaveIsBgmPlay(isBgmPlay);
        }

        public void SaveAdMobBannerId(string bannerId)
        {
            InternalData.SaveAdMobBannerId(bannerId);
        }

        public void SaveAdMobRewardId(string rewardId)
        {
            InternalData.SaveAdMobRewardId(rewardId);
        }

        public void SaveMazeClearLevel(MazeTerrain terrain, int level)
        {
            InternalData.SaveMazeClearLevel(terrain, level);
        }

        public void SaveMazeLevelClearCount(MazeTerrain terrain, int level, int count)
        {
            InternalData.SaveMazeLevelClearCount(terrain, level, count);
        }
    }
}
