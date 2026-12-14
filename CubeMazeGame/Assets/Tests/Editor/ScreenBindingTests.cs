using System.Collections.Generic;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public class ScreenBindingTests
{
    [TestCase("Title")]
    [TestCase("Home")]
    [TestCase("Result")]
    [TestCase("MazeSelect")]
    [TestCase("Menu")]
    [TestCase("ChangeCharacter")]
    [TestCase("Ranking")]
    public void SceneReferences(string screen)
    {
        var path = $"Assets/Scenes/UI/{screen}Scene.unity";
        var scene = UnityEngine.SceneManagement.SceneManager.GetSceneByPath(path);
        bool openedHere = !scene.isLoaded;
        if (openedHere) scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Additive);
        try
        {
            var missing = new List<string>();
            bool found = false;
            foreach (var root in scene.GetRootGameObjects())
            foreach (var component in root.GetComponentsInChildren<MonoBehaviour>(true))
            {
                if (!component) { missing.Add("Missing script"); continue; }
                string type = component.GetType().Name;
                if (type == screen + "Presenter") found = true;
                if (!(component is ScreenView || component is Header.HeaderView || type.EndsWith("Presenter"))) continue;
                using (var serialized = new SerializedObject(component))
                {
                    var field = serialized.GetIterator();
                    while (field.NextVisible(true))
                    {
                        if (field.propertyType != SerializedPropertyType.ObjectReference || field.objectReferenceValue) continue;
                        // Additive ranking restores the banner from its parent scene on close.
                        if (type == "HeaderView" && field.name == "banner" && screen == "Ranking") continue;
                        missing.Add(type + "." + field.propertyPath);
                    }
                }
            }
            Assert.IsTrue(found);
            CollectionAssert.IsEmpty(missing);
        }
        finally
        {
            if (openedHere) EditorSceneManager.CloseScene(scene, true);
        }
    }
}
