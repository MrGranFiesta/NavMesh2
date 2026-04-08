using UnityEngine;

public class TagUtils
{
    public const string Default = "Default";
    public const string Untagged = "Untagged";
    public const string Finish = "Finish";
    public const string EditorOnly = "EditorOnly";
    public const string MainCamera = "MainCamera";
    public const string Player = "Player";
    public const string Enemy = "Enemy";
    public const string GameController = "GameController";

    public static bool IsPlayer(GameObject go)
    {
        return go.transform.CompareTag(Player);
    }

    public static bool IsEnemy(GameObject go)
    {
        return go.transform.CompareTag(Enemy);
    }
}
