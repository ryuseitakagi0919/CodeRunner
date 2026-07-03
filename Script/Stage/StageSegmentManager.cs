using System.Collections.Generic;
using UnityEngine;

public class StageSegmentManager : MonoBehaviour
{
    [Header("Reference (Player or Camera)")]
    [SerializeField] Transform reference;

    [Header("Segment Prefabs")]
    [SerializeField] StageSegment[] segmentPrefabs;

    [Header("Spawn Settings")]
    [SerializeField] int initialSegments = 5;
    [SerializeField] float spawnAheadDistance = 30f;     // 参照点より右にこれだけ先まで用意
    [SerializeField] float despawnBehindDistance = 40f;  // 参照点より左にこれだけ離れたら削除

    [Header("Spawn Base Position (Y/Z)")]
    [SerializeField] float baseY = 0f;
    [SerializeField] float baseZ = 0f;

    readonly Queue<StageSegment> active = new Queue<StageSegment>();
    float nextSpawnX;

    void Start()
    {
        if (!reference) Debug.LogError("StageSegmentManager: reference が未設定です。");
        if (segmentPrefabs == null || segmentPrefabs.Length == 0) Debug.LogError("StageSegmentManager: segmentPrefabs が空です。");

        // 最初の生成位置（必要ならここを0以外に）
        nextSpawnX = 0f;

        for (int i = 0; i < initialSegments; i++)
            SpawnOne();
    }

    void Update()
    {
        if (!reference) return;

        // 右側を先読みして足りない分生成
        while (reference.position.x + spawnAheadDistance > nextSpawnX)
        {
            SpawnOne();
        }

        // 左側を掃除
        while (active.Count > 0)
        {
            StageSegment oldest = active.Peek();
            if (oldest.WorldEndX < reference.position.x - despawnBehindDistance)
            {
                active.Dequeue();
                Destroy(oldest.gameObject);
            }
            else break;
        }
    }

    void SpawnOne()
    {
        StageSegment prefab = segmentPrefabs[Random.Range(0, segmentPrefabs.Length)];
        StageSegment seg = Instantiate(prefab);

        // 「このセグメントのStartが nextSpawnX に来る」ように配置する
        float x = nextSpawnX - seg.StartLocalX;
        seg.transform.position = new Vector3(x, baseY, baseZ);

        active.Enqueue(seg);

        // 次の生成開始位置を更新
        float len = seg.Length;
        if (len <= 0.01f)
        {
            Debug.LogWarning($"StageSegment '{seg.name}' の Length が小さすぎます。Start/End のXを確認してください。");
            len = 10f; // 応急
        }
        nextSpawnX += len;
    }
}
