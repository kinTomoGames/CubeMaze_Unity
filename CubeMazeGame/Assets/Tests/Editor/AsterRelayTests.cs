using System.Collections.Generic;
using System.Linq;
using Data;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public class AsterRelayTests
{
    private const string Path = "Assets/Scenes/InGameScenes/MazePlayScene.unity";

    private static List<MazeDataForJson> Catalog(params MazeDataForJson[] stages)
    {
        var data = new MazeDataForJsonList { MazeData = new List<MazeDataForJson>(stages) };
        return MazeDataManager.ReadStages(new Dictionary<string, string> { ["MazeData"] = JsonUtility.ToJson(data) });
    }

    [Test]
    public void LocalCourseUsesSkySettingsAndIndependentProgress()
    {
        var stages = Catalog(new MazeDataForJson
        {
            terrain = "Sky", level_number = 1, scene_name = "Sky_Stage_1", exp = 17, full_screen_max_count = 2
        });
        Assert.AreEqual(2, stages.Count);
        Assert.AreEqual("Sky", stages[0].terrain);
        var stage = stages[1];
        Assert.AreEqual(MazeDataManager.AsterRelayScene, stage.scene_name);
        Assert.AreEqual(17, stage.exp);
        Assert.AreEqual(2, stage.full_screen_max_count);
        Assert.IsTrue(MazeRules.TryTerrain(stage.terrain, out var terrain));
        Assert.AreEqual(MazeTerrain.AsterRelay, terrain);
        Assert.IsTrue(MazeRules.Open(terrain, stage.level_number, _ => 0));
        Assert.AreEqual("AsterRelay_ClearLevel", MazeRules.LevelKey(terrain));
        Assert.AreEqual("AsterRelay_1_ClearLevelCount", MazeRules.CountKey(terrain, 1));
        Assert.AreEqual(4, (int)MazeTerrain.Season);
    }

    [Test]
    public void PublishedCourseTakesPriority()
    {
        var stages = Catalog(new MazeDataForJson
        {
            terrain = "AsterRelay", level_number = 1, scene_name = MazeDataManager.AsterRelayScene, exp = 29
        });
        Assert.AreEqual(1, stages.Count);
        Assert.AreEqual(29, stages[0].exp);
    }

    [Test]
    public void SceneHasGoalAndSelectionSprites()
    {
        Assert.IsTrue(EditorBuildSettings.scenes.Any(s => s.enabled && s.path == Path));
        Assert.IsNotNull(Resources.Load<Sprite>("Texture/MazeThumbnail/AsterRelay"));
        Assert.IsNotNull(Resources.Load<Sprite>("Texture/MazeImage/AsterRelay/AsterRelay_1"));

        var scene = SceneManager.GetSceneByPath(Path);
        bool opened = !scene.isLoaded;
        if (opened) scene = EditorSceneManager.OpenScene(Path, OpenSceneMode.Additive);
        try
        {
            Assert.AreEqual(StageLoader.SceneName, scene.name);
            var roots = scene.GetRootGameObjects();
            var bootstrap = roots.Select(r => r.GetComponent<MazePlayBootstrap>()).Single(b => b);
            Assert.IsFalse(bootstrap.gameFunction.activeSelf);
            var goal = bootstrap.goal;
            var entry = StageCatalog.Load().Resolve(MazeTerrain.AsterRelay, 1);
            var stage = Resources.Load<GameObject>(entry.resourcePath).GetComponent<MazeStage>();
            var marker = stage.transform.Find("AsterRelay_Stage/Goal");
            Assert.AreEqual(marker.position.x, stage.goalAnchor.position.x);
            Assert.AreEqual(marker.position.z, stage.goalAnchor.position.z);
            Assert.IsTrue(goal.GetComponent<Collider>().enabled);
            Assert.IsFalse(stage.showGoalFloor);
            using (var serialized = new SerializedObject(goal))
            {
                Assert.IsNotNull(serialized.FindProperty("gameManager").objectReferenceValue);
                Assert.IsNotNull(serialized.FindProperty("goalGround").objectReferenceValue);
            }
            foreach (var root in roots)
            foreach (var component in root.GetComponentsInChildren<MonoBehaviour>(true))
                Assert.IsTrue(component, root.name);
        }
        finally
        {
            if (opened) EditorSceneManager.CloseScene(scene, true);
        }
    }
}
