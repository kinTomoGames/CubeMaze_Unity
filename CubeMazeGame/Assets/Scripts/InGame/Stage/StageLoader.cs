using System;
using System.Collections;
using Data;
using UnityEngine;

public static class StageLoader
{
    public const string SceneName = "MazePlayScene";
    private static MazeStage pending;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Reset()
    {
        pending = null;
        InGameDataTransfer.isPreview = false;
    }

    public static IEnumerator Load(MazeTerrain terrain, int level, Action<MazeStage> done)
    {
        var catalog = StageCatalog.Load();
        var entry = catalog ? catalog.Resolve(terrain, level) : null;
        if (entry == null)
        {
            Debug.LogError($"コース未登録または重複: {terrain} Lv.{level}");
            done(null);
            yield break;
        }

        var request = Resources.LoadAsync<GameObject>(entry.resourcePath);
        yield return request;
        var root = request.asset as GameObject;
        var stage = root ? root.GetComponent<MazeStage>() : null;
        if (!stage || !stage.IsValid || !root.activeSelf)
        {
            Debug.LogError($"コースを読み込めません: {terrain} Lv.{level} ({entry.resourcePath})");
            done(null);
            yield break;
        }
        done(stage);
    }

    // SceneManagerのSingle遷移中だけPrefabを保持する。
    public static void Prepare(MazeStage stage) => pending = stage;

    public static MazeStage Take()
    {
        var stage = pending;
        pending = null;
        return stage;
    }
}
