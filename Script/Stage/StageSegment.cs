using UnityEngine;

public class StageSegment : MonoBehaviour
{
    [Header("Markers (children of this segment)")]
    [SerializeField] Transform start; // —áFx=0
    [SerializeField] Transform end;   // —áFx=20

    public float StartLocalX => start != null ? start.localPosition.x : 0f;
    public float EndLocalX => end != null ? end.localPosition.x : 0f;

    public float Length => EndLocalX - StartLocalX;

    public float WorldEndX => transform.position.x + EndLocalX;
}
