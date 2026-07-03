using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ShieldUI : MonoBehaviour
{
    [Header("Refs")]
    [SerializeField] PlayerShield playerShield;

    [Header("UI")]
    [SerializeField] GameObject root;      // ShieldUI全体（ON/OFF）
    [SerializeField] Image icon;           // 任意（色変更などしたい場合）
    [SerializeField] TMP_Text countText;   // 任意（x1表示したいなら）

    void OnEnable()
    {
        if (playerShield != null)
            playerShield.OnShieldChanged += Refresh;

        // 初回反映
        if (playerShield != null)
            Refresh(playerShield.Charges, playerShield.MaxCharges);
        else
            Refresh(0, 0);
    }

    void OnDisable()
    {
        if (playerShield != null)
            playerShield.OnShieldChanged -= Refresh;
    }

    void Refresh(int current, int max)
    {
        bool hasShield = current > 0;

        if (root != null)
            root.SetActive(hasShield);

        // カウントを表示したい場合
        if (countText != null)
        {
            if (hasShield)
                countText.text = "x" + current.ToString();
            else
                countText.text = "";
        }

        // アイコンを薄く/濃くするなど（任意）
        if (icon != null)
        {
            var c = icon.color;
            c.a = hasShield ? 1f : 0.25f;
            icon.color = c;
        }
    }
}
