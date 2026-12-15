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
        Assert.AreEqual(1 + MazeRules.LocalCourses.Count * MazeRules.LocalLevelCount, stages.Count);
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
        Assert.AreEqual(MazeRules.LocalCourses.Count * MazeRules.LocalLevelCount, stages.Count);
        Assert.AreEqual(29, stages[0].exp);
    }

    [Test]
    public void EditorUnlocksOnlyLocalCoursesWithoutProgress()
    {
        foreach (var terrain in MazeRules.LocalCourses)
        {
            for (int level = 1; level <= 8; level++)
                Assert.IsTrue(MazeRules.CanSelect(terrain, level, _ => 0), $"{terrain} Lv.{level}");
        }
        Assert.IsFalse(MazeRules.CanSelect(MazeTerrain.Sky, 2, _ => 0));
        Assert.IsFalse(MazeRules.CanSelect(MazeTerrain.Season, 1, _ => 0));
    }

    [Test]
    public void LocalCoursesHaveUniquePlayableLevelsAndSelectionImages()
    {
        var stages = Catalog(Enumerable.Range(1, 8).Select(level => new MazeDataForJson
        {
            terrain = "Sky", level_number = level, exp = 10 * level, full_screen_max_count = level
        }).ToArray());
        var catalog = StageCatalog.Load();
        foreach (var terrain in MazeRules.LocalCourses)
        {
            var key = MazeRules.Name(terrain);
            Assert.IsNotNull(Resources.Load<Sprite>($"Texture/MazeThumbnail/{key}"));
            for (int level = 1; level <= 8; level++)
            {
                var row = stages.Single(s => s.terrain == key && s.level_number == level);
                Assert.AreEqual(10 * level, row.exp);
                Assert.AreEqual(level, row.full_screen_max_count);
                Assert.IsTrue(MazeRules.Open(terrain, level, _ => level - 1));
                if (level > 1)
                {
                    Assert.IsFalse(MazeRules.Open(terrain, level, _ => level - 2));
                    StringAssert.Contains($"Lv.{level - 1}", row.open_condition);
                }
                StringAssert.IsMatch("[一-龯ぁ-ん]", MazeSelectManager.GetMazeTextName(terrain, level));
                Assert.IsNotNull(catalog.Resolve(terrain, level, row.scene_name));
                Assert.IsNotNull(Resources.Load<Sprite>($"Texture/MazeImage/{key}/{key}_{level}"));
            }
        }
    }

    [TestCase(MazeTerrain.AsterRelay)]
    [TestCase(MazeTerrain.CrownSpire)]
    [TestCase(MazeTerrain.NovaOrbit)]
    [TestCase(MazeTerrain.CoralVault)]
    [TestCase(MazeTerrain.SakuraGrid)]
    [TestCase(MazeTerrain.HelioForge)]
    public void MiniMapShowsMazeWithoutOverheadScenery(MazeTerrain terrain)
    {
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/GameFunction/GameFunction.prefab");
        var map = prefab.GetComponentInChildren<bl_MiniMap>(true).miniMapCamera;
        var main = prefab.GetComponentsInChildren<Camera>(true).Single(c => c.CompareTag("MainCamera"));
        var catalog = StageCatalog.Load();
        bool relay = terrain == MazeTerrain.AsterRelay;
        for (int level = relay ? 2 : 1; level <= 8; level++)
        {
            var stage = Resources.Load<GameObject>(catalog.Resolve(terrain, level).resourcePath);
            var parts = stage.GetComponentsInChildren<MeshRenderer>(true);
            var scenery = relay ? new[] { "07 Horizon", "08 Orbital Sky" } : new[] { "Sky", "Landmark", "Horizon" };
            foreach (var name in scenery.Concat(new[] { "Deck", "Ramparts", "Pillars" }))
            {
                int layer = parts.Single(p => p.name == name).gameObject.layer;
                Assert.IsTrue((main.cullingMask & (1 << layer)) != 0, name);
                Assert.AreEqual(!scenery.Contains(name), (map.cullingMask & (1 << layer)) != 0, name);
            }
        }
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
