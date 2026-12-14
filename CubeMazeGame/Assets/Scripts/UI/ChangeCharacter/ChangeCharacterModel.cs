using System;
using System.Collections.Generic;
using API;
using Data;

namespace ChangeCharacter
{
    public sealed class ChangeCharacterModel
    {
        public void GetCharacterDataList(Action<bool, List<CharacterData>> callback) =>
            CharacterDataApi.GetMyCharacterData(callback);

        public string Character => InternalData.GetUseCharacterName();

        public void SaveUseCharacter(string name, Action<bool> done)
        {
            CharacterApi.UpdateUseCharacterName(name, ok =>
            {
                if (ok) InternalData.SaveUseCharacterName(name);
                done(ok);
            });
        }
    }
}
