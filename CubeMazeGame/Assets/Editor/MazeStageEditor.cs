using System.IO;
using System.Linq;
using Data;
using UnityEditor;
using UnityEngine;

public static class MazeStageEditor
{
    private const string Register = "Assets/Cube Maze/Register Stage";
    private const string Root = "Assets/Resources/MazeStages/";

    [MenuItem(Register, true)]
    private static bool CanRegister()
    {
        return Selection.activeObject is GameObject go && go.GetComponent<MazeStage>() &&
               AssetDatabase.GetAssetPath(go).StartsWith(Root);
    }

    [MenuItem(Register)]
    private static void RegisterStage()
    {
        var prefab = (GameObject)Selection.activeObject;
        var path = AssetDatabase.GetAssetPath(prefab);
        var parts = path.Substring(Root.Length).Split('/');
        var stage = prefab.GetComponent<MazeStage>();
        if (parts.Length != 2 || !MazeRules.TryTerrain(parts[0], out var terrain) ||
            !int.TryParse(Path.GetFileNameWithoutExtension(path), out var level) || level < 1 ||
            parts[1] != $"{level:D2}.prefab" || !stage.IsValid || !prefab.activeSelf)
        {
            Debug.LogError("地形名/01.prefab の形式と、MazeStageのマーカー・ライト・床を確認してください。", prefab);
            return;
        }

        var catalog = StageCatalog.Load();
        if (!catalog || catalog.entries.Any(e => e.terrain == terrain && e.level == level))
        {
            Debug.LogError("カタログがないか、同じ地形とレベルがすでに登録されています。", catalog);
            return;
        }

        Undo.RecordObject(catalog, "Register Maze Stage");
        catalog.entries.Add(new StageCatalog.Entry
        {
            terrain = terrain,
            level = level,
            legacyScene = $"{parts[0]}_Stage_{level}",
            resourcePath = $"MazeStages/{parts[0]}/{level:D2}"
        });
        EditorUtility.SetDirty(catalog);
        AssetDatabase.SaveAssetIfDirty(catalog);
        Debug.Log($"登録しました: {terrain} Lv.{level}", catalog);
    }

    [DrawGizmo(GizmoType.Selected | GizmoType.Active)]
    private static void Markers(MazeStage stage, GizmoType type)
    {
        if (stage.spawn)
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireCube(stage.spawn.position, Vector3.one);
            Gizmos.DrawRay(stage.spawn.position, stage.spawn.forward * 2f);
            Handles.Label(stage.spawn.position, "Spawn");
        }
        if (!stage.goalAnchor) return;
        var matrix = Gizmos.matrix;
        Gizmos.matrix = stage.goalAnchor.localToWorldMatrix;
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(Vector3.zero, new Vector3(10f, 0.1f, 10f));
        Gizmos.matrix = matrix;
        Handles.Label(stage.goalAnchor.position, "Goal");
    }
}
