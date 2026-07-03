using System.Text;
using UnityEngine;
using TMPro;

public class DebuffHUD : MonoBehaviour
{
    [Header("Refs")]
    [SerializeField] JavaStatusEffectManager effectManager;

    [Header("UI")]
    [SerializeField] TMP_Text text;

    [Header("Format")]
    [SerializeField] bool hideWhenNone = true;
    [SerializeField] int secondsDigits = 1;

    readonly StringBuilder sb = new StringBuilder(128);

    void Reset()
    {
        text = GetComponent<TMP_Text>();
    }

    void Update()
    {
        if (!effectManager || !text)
            return;

        sb.Clear();

        float npe = effectManager.NpeRemaining;
        float aio = effectManager.AioobeRemaining;
        float loop = effectManager.LoopRemaining;
        float cast = effectManager.CastRemaining;

        if (npe > 0f) AppendLine("NullPointerException", npe);
        if (aio > 0f) AppendLine("ArrayIndexOutOfBounds", aio);
        if (loop > 0f) AppendLine("InfiniteLoop", loop);
        if (cast > 0f) AppendLine("ClassCastException", cast);

        if (sb.Length == 0)
        {
            if (hideWhenNone) text.text = "";
            else text.text = "No Debuff";
            return;
        }

        text.text = sb.ToString();
    }

    void AppendLine(string name, float remain)
    {
        sb.Append(name);
        sb.Append("  ");
        sb.Append(remain.ToString($"F{secondsDigits}"));
        sb.Append("s");
        sb.AppendLine();
    }
}
