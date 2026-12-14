using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class LoadingAnimPlayer : MonoBehaviour
{
    [SerializeField]
    private Image[] cubeList = default;

    private const float DURATION = 1f;

    void Start()
    {
        Image[] cubes = cubeList;
        for (var i = 0; i < cubes.Length; i++)
        {
            cubes[i].rectTransform.anchoredPosition = new Vector2((i - cubes.Length / 2) * 120f, 0);
            Sequence sequence = DOTween.Sequence()
                .SetLoops(-1, LoopType.Restart)
                .SetDelay((DURATION / 2) * ((float)i / cubes.Length))
                .Append(cubes[i].rectTransform.DOAnchorPosY(30f, DURATION / 4))
                .Append(cubes[i].rectTransform.DOAnchorPosY(0f, DURATION / 4))
                .AppendInterval((DURATION / 2) * ((float)(1 - i) / cubes.Length));
            sequence.Play();
        }
    }
}