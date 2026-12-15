using System.Collections;
using Data;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.Rendering;

public sealed class MazePlayBootstrap : MonoBehaviour
{
    public Transform stageRoot;
    public GameObject gameFunction;
    public InGameManager manager;
    public Goal goal;
    public Transform mapGoal;
    public Transform mapPlane;
    public bl_MiniMap miniMap;
    public GameObject loading;
    public Text status;
    public Button retry;
    public Button back;

#if UNITY_EDITOR
    [Header("Editor単体再生（記録送信なし）")]
    public MazeTerrain previewTerrain = MazeTerrain.AsterRelay;
    [Min(1)] public int previewLevel = 1;
#endif

    private MazeStage source;

    private IEnumerator Start()
    {
        retry.onClick.AddListener(Begin);
        back.onClick.AddListener(ReturnToSelection);
        source = StageLoader.Take();
        if (!source)
        {
#if UNITY_EDITOR
            InGameDataTransfer.isPreview = true;
            InGameDataTransfer.mazeTerrain = previewTerrain;
            InGameDataTransfer.mazeLevel = previewLevel;
            InGameDataTransfer.useCharacter = InternalData.GetUseCharacterName();
            InGameDataTransfer.mazeExp = 0;
            InGameDataTransfer.mazeRankingRewards = null;
            InGameDataTransfer.fullScreenMaxCount = 1;
            yield return StageLoader.Load(previewTerrain, previewLevel, stage => source = stage);
#else
            SceneManager.LoadSceneAsync(OutGameScenes.TitleScene.ToString());
            yield break;
#endif
        }
        Begin();
    }

    private void Begin()
    {
        try
        {
            if (!source || !source.IsValid) throw new System.InvalidOperationException("Invalid stage");
            var stage = Instantiate(source, stageRoot, false);
            ApplyStage(stage);
            loading.SetActive(false);
            gameFunction.SetActive(true);
            source = null;
        }
        catch (System.Exception ex)
        {
            Debug.LogException(ex);
            foreach (Transform item in stageRoot)
            {
                item.gameObject.SetActive(false);
                Destroy(item.gameObject);
            }
            loading.SetActive(true);
            status.text = "迷路を読み込めませんでした";
            retry.gameObject.SetActive(source && source.IsValid);
            back.gameObject.SetActive(true);
        }
    }

    public void ApplyStage(MazeStage stage)
    {
        RenderSettings.skybox = stage.skybox;
        RenderSettings.sun = stage.sun;

        // 動的生成した迷路ではシーンのベイク済み環境光に依存しない。
        RenderSettings.ambientMode = AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = new Color(0.67f, 0.76f, 0.91f);
        RenderSettings.ambientEquatorColor = new Color(0.48f, 0.55f, 0.68f);
        RenderSettings.ambientGroundColor = new Color(0.38f, 0.38f, 0.45f);
        if (stage.skybox && InGameDataTransfer.mazeTerrain == MazeTerrain.Sky)
            CaptureSky();

        Place(goal.transform, stage.goalAnchor);
        goal.GetComponent<Renderer>().enabled = stage.showGoalFloor;
        Place(mapGoal, stage.mapGoalAnchor);
        Place(mapPlane, stage.mapPlane);
        mapPlane.gameObject.SetActive(stage.showMapPlane);
        miniMap.DefaultHeight = stage.mapHeight;
        manager.Spawn = stage.spawn;
    }

    // 元シーンではゴールの親と子の双方に位置・スケールの上書きがある。
    private static void Place(Transform target, Transform marker)
    {
        target.SetPositionAndRotation(marker.position, marker.rotation);
        var scale = marker.lossyScale;
        var parent = target.parent.lossyScale;
        target.localScale = new Vector3(scale.x / parent.x, scale.y / parent.y, scale.z / parent.z);
    }

    private RenderTexture reflection;

    // スカイの床と壁には、迷路を除いた空だけを入場時に一度描画する。
    private void CaptureSky()
    {
        var cameraObject = new GameObject("Sky Reflection");
        var camera = cameraObject.AddComponent<Camera>();
        camera.enabled = false;
        camera.clearFlags = CameraClearFlags.Skybox;
        camera.cullingMask = 0;
        reflection = new RenderTexture(128, 128, 16, RenderTextureFormat.ARGB32)
        {
            dimension = TextureDimension.Cube,
            useMipMap = true,
            autoGenerateMips = false
        };
        try
        {
            if (!camera.RenderToCubemap(reflection)) return;
            reflection.GenerateMips();
            RenderSettings.defaultReflectionMode = DefaultReflectionMode.Custom;
            RenderSettings.customReflectionTexture = reflection;
        }
        catch (UnityException error)
        {
            // キューブマップ非対応の端末でも環境光でプレイを続行する。
            Debug.LogWarning(error.Message);
        }
        finally
        {
            Destroy(cameraObject);
        }
    }

    private void OnDestroy()
    {
        if (!reflection) return;
        if (RenderSettings.customReflectionTexture == reflection)
        {
            RenderSettings.customReflectionTexture = null;
            RenderSettings.defaultReflectionMode = DefaultReflectionMode.Skybox;
        }
        Destroy(reflection);
    }

    private void ReturnToSelection()
    {
        var scene = SceneLoader.Instance ? OutGameScenes.MazeSelectScene : OutGameScenes.TitleScene;
        SceneManager.LoadSceneAsync(scene.ToString());
    }
}
