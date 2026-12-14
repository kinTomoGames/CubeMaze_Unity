using UnityEditor;
using UnityEngine;

public class MazeObjectRotation : EditorWindow
{
    private GameObject updateObjectDirectory;

    [MenuItem("MazeTools/Rotation Maze Object")]
    private static void ShowWindow()
    {
        MazeObjectRotation window = GetWindow<MazeObjectRotation>();
    }

    private void OnGUI()
    {
        // ゲームオブジェクトを指定するUIの追加
        updateObjectDirectory = (GameObject)EditorGUILayout.ObjectField("Update Object Directory", updateObjectDirectory, typeof(GameObject), true);

        // ボタンをしたタイミングで置き換え実行
        if (GUILayout.Button("Update Rotation"))
        {
            UpdateRotation();
        }
    }

    private void UpdateRotation()
    {
        // 名前か置き換え先がnullならログに出して終了
        if (updateObjectDirectory == null)
        {
            Debug.LogWarning("オブジェクトディレクトリを入れて");
            return;
        }

        for (int i = 0; i < updateObjectDirectory.transform.childCount; i++)
        {
            var children = updateObjectDirectory.transform.GetChild(i); // GetChild()で子オブジェクトを取得

            if (children.rotation == Quaternion.Euler(0f, 90f, 0f))
            {
                children.rotation = Quaternion.Euler(0f, 0f, 0f);
            }
            else if (children.rotation == Quaternion.Euler(0f, 0f, 0f))
            {
                children.rotation = Quaternion.Euler(0f, 90f, 0f);
            }
        }
    }
}
