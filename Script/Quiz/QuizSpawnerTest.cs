using UnityEngine;

public class QuizSpawnerTest : MonoBehaviour
{
    [SerializeField] QuizUIController quizUI;
    [SerializeField] QuizQuestion[] questions;
    [SerializeField] float intervalSeconds = 20f;

    float t;

    void Update()
    {
        if (!quizUI || questions == null || questions.Length == 0) return;

        t += Time.deltaTime;
        if (t >= intervalSeconds)
        {
            t = 0f;
            var q = questions[Random.Range(0, questions.Length)];
            quizUI.ShowQuestion(q);
        }
    }
}
