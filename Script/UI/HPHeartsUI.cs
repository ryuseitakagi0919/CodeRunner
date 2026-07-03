using UnityEngine;
using UnityEngine.UI;

public class HPHeartsUI : MonoBehaviour
{
    [Header("Reference")]
    [SerializeField] PlayerHealth playerHealth;

    [Header("Hearts (left to right)")]
    [SerializeField] Image[] hearts;

    [Header("View")]
    [SerializeField, Range(0f, 1f)] float emptyAlpha = 0.25f; // 減ったハートの薄さ

    void OnEnable()
    {
        if (playerHealth != null)
            playerHealth.OnHPChanged += Refresh;

        // 初回反映
        if (playerHealth != null)
            Refresh(playerHealth.CurrentHP, playerHealth.MaxHP);
        else
            Refresh(0, hearts != null ? hearts.Length : 0);
    }

    void OnDisable()
    {
        if (playerHealth != null)
            playerHealth.OnHPChanged -= Refresh;
    }

    void Refresh(int current, int max)
    {
        if (hearts == null) return;

        for (int i = 0; i < hearts.Length; i++)
        {
            if (!hearts[i]) continue;

            bool filled = i < current;

            var c = hearts[i].color;
            c.a = filled ? 1f : emptyAlpha;
            hearts[i].color = c;

            // 最大HPより多く並べてる場合は非表示にする（保険）
            hearts[i].gameObject.SetActive(i < max);
        }
    }
}
