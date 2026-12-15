using UnityEngine;

/// <summary>カウントダウン中だけ、コースの外景から通常の視点へ移る。</summary>
[DisallowMultipleComponent]
public sealed class StageVista : MonoBehaviour
{
    [SerializeField] private Vector3 startPosition = new Vector3(2f, 6f, -5f);
    [SerializeField] private Vector3 startRotation = new Vector3(-7f, 2f, 0f);
    [SerializeField, Min(0.1f)] private float duration = 2.8f;

    private float startedAt;
    private Camera current;

    private void OnEnable()
    {
        startedAt = Time.time;
        Camera.onPreCull += ShowVista;
        Camera.onPostRender += Restore;
    }

    private void OnDisable()
    {
        Camera.onPreCull -= ShowVista;
        Camera.onPostRender -= Restore;
        if (current) Restore(current);
    }

    private void ShowVista(Camera cam)
    {
        if (!cam.CompareTag("MainCamera") || cam.cameraType != CameraType.Game) return;

        float t = Mathf.Clamp01((Time.time - startedAt) / duration);
        if (t >= 1f)
        {
            enabled = false;
            return;
        }

        // 外周の壁を越えてから降下する。Cinemachineの追従座標は変更しない。
        var target = cam.transform;
        var start = transform.TransformPoint(startPosition);
        var position = Vector3.Lerp(start, target.position, Mathf.SmoothStep(0f, 1f, t * 1.85f));
        position.y = Mathf.Lerp(start.y, target.position.y, Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.35f, 1f, t)));
        var rotation = Quaternion.Slerp(transform.rotation * Quaternion.Euler(startRotation),
            target.rotation, Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.25f, 1f, t)));

        current = cam;
        cam.worldToCameraMatrix = Matrix4x4.Scale(new Vector3(1f, 1f, -1f)) *
            Matrix4x4.TRS(position, rotation, Vector3.one).inverse;
    }

    private void Restore(Camera cam)
    {
        if (cam != current) return;
        cam.ResetWorldToCameraMatrix();
        current = null;
    }
}
