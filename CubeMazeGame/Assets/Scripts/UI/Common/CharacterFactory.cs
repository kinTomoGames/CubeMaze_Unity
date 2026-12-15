using UnityEngine;

public static class CharacterFactory
{
    public static Player CreatePlayer(string name, Transform spawn)
    {
        var prefab = Resources.Load<Player>("Player/InGame/Player_" + (string.IsNullOrEmpty(name) ? "Gray" : name));
        if (!prefab) prefab = Resources.Load<Player>("Player/InGame/Player_Gray");
        return spawn ? Object.Instantiate(prefab, spawn.position, spawn.rotation)
            : Object.Instantiate(prefab, new Vector3(2f, 3f, 2.5f), Quaternion.identity);
    }

    public static GameObject Create(string name, bool right)
    {
        var prefab = Resources.Load<GameObject>("Player/OutGame/Player_" + name);
        if (!prefab) return null;
        float side = right ? 1f : -1f;
        return Object.Instantiate(prefab, new Vector3(side * 1.3f, 0.7f, 0f),
            Quaternion.Euler(0f, -side * 130f, 0f));
    }
}

public abstract class CharacterScreenView : AnimatedScreenView
{
    private GameObject character;

    public void SetCharacter(string name, bool right = false, bool visible = false)
    {
        if (character) Destroy(character);
        character = CharacterFactory.Create(name, right);
        ShowCharacter(visible);
    }

    public void ShowCharacter(bool visible)
    {
        if (character) character.SetActive(visible);
    }
}
