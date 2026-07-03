using UnityEngine;

public class SideScrollCameraFollow : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] Transform target;

    [Header("Offset (world)")]
    [SerializeField] Vector3 offset = new Vector3(3f, 2f, -10f);

    [Header("Smoothing")]
    [SerializeField] float smoothTimeX = 0.10f;
    [SerializeField] float smoothTimeY = 0.12f;

    [Header("Options")]
    [SerializeField] bool followY = true;              // ジャンプの上下に追従する
    [SerializeField] bool neverMoveLeft = true;        // カメラが左に戻らない（横スク定番）
    [SerializeField] bool clampY = false;              // Y範囲制限したい場合
    [SerializeField] float minY = -100f;
    [SerializeField] float maxY = 100f;

    Vector3 vel; // SmoothDamp用（x,yで使う）

    void Reset()
    {
        var go = GameObject.FindGameObjectWithTag("Player");
        if (go) target = go.transform;
    }

    void LateUpdate()
    {
        if (!target) return;

        // 目標位置（ワールド座標で target + offset）
        float desiredX = target.position.x + offset.x;
        float desiredY = target.position.y + offset.y;
        float desiredZ = target.position.z + offset.z;

        // 左に戻らない（右へスクロールし続ける）
        if (neverMoveLeft)
            desiredX = Mathf.Max(transform.position.x, desiredX);

        // Y追従しない場合は今のYを維持
        if (!followY)
            desiredY = transform.position.y;

        if (clampY)
            desiredY = Mathf.Clamp(desiredY, minY, maxY);

        // 軸ごとにスムーズ追従（酔いにくい）
        float x = Mathf.SmoothDamp(transform.position.x, desiredX, ref vel.x, smoothTimeX);
        float y = Mathf.SmoothDamp(transform.position.y, desiredY, ref vel.y, smoothTimeY);

        transform.position = new Vector3(x, y, desiredZ);
    }
}
