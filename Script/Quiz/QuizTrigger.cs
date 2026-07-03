using UnityEngine;

[RequireComponent(typeof(Collider))]
public class QuizTrigger : MonoBehaviour
{
    [Header("Refs")]
    [SerializeField] QuizUIController quizUI;      // 未設定ならFindで探す
    [SerializeField] QuizQuestion[] questions;     // このトリガーで出す候補（空なら出さない）

    [Header("Trigger Settings")]
    [SerializeField] string playerTag = "Player";
    [SerializeField] bool triggerOnce = true;      // 1回だけ出す
    [SerializeField] bool disableAfterTriggered = true; // trueなら当たったら無効化

    bool used;

    void Reset()
    {
        // 付けた時に勝手にTriggerにする（事故防止）
        var col = GetComponent<Collider>();
        col.isTrigger = true;
    }

    void Awake()
    {
        var col = GetComponent<Collider>();
        if (!col.isTrigger)
        {
            Debug.LogWarning($"{name}: QuizTriggerのColliderがTriggerではありません。isTrigger=trueにしてください。");
        }
    }

    void Start()
    {
        if (!quizUI)
            quizUI = FindFirstObjectByType<QuizUIController>();
    }

    void OnTriggerEnter(Collider other)
    {
        if (triggerOnce && used) return;
        if (!other.CompareTag(playerTag)) return;

        if (!quizUI)
        {
            Debug.LogWarning($"{name}: QuizUIControllerが見つかりません。");
            return;
        }

        // 出題中は新規出題しない
        if (quizUI.IsBusy) return;

        if (questions == null || questions.Length == 0)
        {
            Debug.LogWarning($"{name}: questions が空です。");
            return;
        }

        used = true;

        var q = questions[Random.Range(0, questions.Length)];
        quizUI.ShowQuestion(q);

        if (disableAfterTriggered)
            gameObject.SetActive(false);
    }
}
