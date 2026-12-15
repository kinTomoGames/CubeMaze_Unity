using System.Collections.Generic;
using System.Linq;
using Data;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;

public class StageCatalogTests
{
    [Test]
    public void AllCourseMeshesHaveMaterialsAndShaders()
    {
        foreach (var entry in StageCatalog.Load().entries)
        {
            var prefab = Resources.Load<GameObject>(entry.resourcePath);
            foreach (var renderer in prefab.GetComponentsInChildren<MeshRenderer>(true))
            {
                var materials = renderer.sharedMaterials;
                var context = $"{entry.resourcePath} / {renderer.name}";
                Assert.IsNotEmpty(materials, context);
                foreach (var material in materials)
                {
                    Assert.IsTrue(material && material.shader, context);
                    Assert.AreNotEqual("Hidden/InternalErrorShader", material.shader.name, context);
                }
            }
        }
    }

    [Test]
    public void EveryCourseCanBeLoadedIndependently()
    {
        var catalog = StageCatalog.Load();
        Assert.IsNotNull(catalog);
        var paths = new HashSet<string>();
        foreach (var entry in catalog.entries)
        {
            Assert.AreSame(entry, catalog.Resolve(entry.terrain, entry.level, entry.legacyScene));
            Assert.IsTrue(paths.Add(entry.resourcePath), entry.resourcePath);
            var prefab = Resources.Load<GameObject>(entry.resourcePath);
            Assert.IsNotNull(prefab, entry.resourcePath);
            var stage = prefab.GetComponent<MazeStage>();
            Assert.IsTrue(stage && stage.IsValid && prefab.activeSelf, entry.resourcePath);
            Assert.IsNull(prefab.GetComponentInChildren<InGameManager>(true));
            Assert.IsNull(prefab.GetComponentInChildren<EventSystem>(true));
            Assert.IsNull(prefab.GetComponentInChildren<Player>(true));
            Assert.IsTrue(prefab.GetComponentsInChildren<Collider>(true).Any(), entry.resourcePath);
            Assert.IsTrue(prefab.GetComponentsInChildren<MonoBehaviour>(true).All(c => c), entry.resourcePath);
        }
        Assert.GreaterOrEqual(paths.Count, 34);
        Assert.IsFalse(EditorBuildSettings.scenes.Any(s => s.enabled && s.path.Contains("_Stage_")));
    }

    [Test]
    public void SelectionUsesPublishedLevelInsteadOfListPosition()
    {
        var model = new MazeSelect.MazeSelectModel();
        var second = new MazeData("sky2", 2, "Sky_Stage_2", MazeTerrain.Sky, 23, 4, true, "", null);
        model.Stages.Add(second);
        model.Stages.Add(new MazeData("sky1", 1, "Sky_Stage_1", MazeTerrain.Sky, 10, 1, true, "", null));
        var selected = model.Stages.Stage(0, 0);
        var catalog = StageCatalog.Load();
        var entry = catalog.Resolve(selected.terrain, selected.levelNumber, selected.sceneName);
        Assert.AreEqual("MazeStages/Sky/02", entry.resourcePath);
    }

    [Test]
    public void UnknownDuplicateAndMismatchedCoursesAreRejected()
    {
        var catalog = ScriptableObject.CreateInstance<StageCatalog>();
        try
        {
            var sky = new StageCatalog.Entry { terrain = MazeTerrain.Sky, level = 2,
                resourcePath = "MazeStages/Sky/02", legacyScene = "Sky_Stage_2" };
            catalog.entries.Add(sky);
            Assert.AreSame(sky, catalog.Resolve(MazeTerrain.Sky, 2));
            Assert.IsNull(catalog.Resolve(MazeTerrain.Sky, 1));
            Assert.IsNull(catalog.Resolve(MazeTerrain.Sky, 2, "Sky_Stage_1"));
            catalog.entries.Add(sky);
            Assert.IsNull(catalog.Resolve(MazeTerrain.Sky, 2));
        }
        finally { Object.DestroyImmediate(catalog); }
    }
}
