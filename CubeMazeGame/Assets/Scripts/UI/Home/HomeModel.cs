namespace Home
{
    public sealed class HomeModel
    {
        public string Character => InternalData.GetUseCharacterName();
    }
}
