using System.Collections;
using UnityEngine;
using TMPro;

public class GameStartSequence : MonoBehaviour
{
    [Header("Refs")]
    [SerializeField] SideRunnerRigidbodyMovement player; // あなたの移動スクリプト
    [SerializeField] TMP_Text startText;                 // StartCountdownText

    [Header("Settings")]
    [SerializeField] bool freezeWorldDuringIntro = true; // 開始演出中はゲーム停止
    [SerializeField] float showControlsSeconds = 3f;     // 操作説明を出す秒数
    [SerializeField] int countFrom = 3;                  // 3,2,1
    [SerializeField] float goDisplaySeconds = 0.4f;      // GO!表示時間

    [Header("Text")]
    [TextArea] [SerializeField] string controlsText = "SPACE : Jump\nCTRL : Slide";

    void Awake()
    {
        if (!startText) startText = GetComponentInChildren<TMP_Text>(true);
    }

    void Start()
    {
        StartCoroutine(Sequence());
    }

    IEnumerator Sequence()
    {
        // 念のため
        if (player) player.SetRunning(false);

        // 演出中に世界を止めたい場合（障害物や物理が動かない）
        float prevTimeScale = Time.timeScale;
        if (freezeWorldDuringIntro) Time.timeScale = 0f;

        if (startText)
        {
            startText.gameObject.SetActive(true);
            startText.text = controlsText;
        }

        // 操作説明（TimeScale 0でも進む）
        yield return new WaitForSecondsRealtime(showControlsSeconds);

        // カウントダウン
        for (int i = countFrom; i >= 1; i--)
        {
            if (startText) startText.text = i.ToString();
            yield return new WaitForSecondsRealtime(1f);
        }

        // GO!
        if (startText) startText.text = "GO!";
        yield return new WaitForSecondsRealtime(goDisplaySeconds);

        if (startText) startText.gameObject.SetActive(false);

        // 時間を戻す
        if (freezeWorldDuringIntro) Time.timeScale = prevTimeScale;

        // 走り出す
        if (player) player.SetRunning(true);
    }
}
