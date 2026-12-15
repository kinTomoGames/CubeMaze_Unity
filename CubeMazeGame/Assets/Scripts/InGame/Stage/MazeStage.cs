using UnityEngine;

[DisallowMultipleComponent]
public sealed class MazeStage : MonoBehaviour
{
    public Transform spawn;
    public Transform goalAnchor;
    public Transform mapGoalAnchor;
    public Transform mapPlane;
    public bool showGoalFloor = true;
    public bool showMapPlane;
    public float mapHeight;
    public Material skybox;
    public Light sun;

    public bool IsValid => spawn && goalAnchor && mapGoalAnchor && mapPlane && sun &&
                           mapHeight > 0 && goalAnchor.lossyScale.x > 0 && goalAnchor.lossyScale.z > 0 &&
                           GetComponentInChildren<Collider>(true);
}
