using UnityEngine;
using TMPro;

public class ScoreUI : MonoBehaviour
{
    [Header("Refs")]
    [SerializeField] ScoreManager scoreManager;

    [Header("UI")]
    [SerializeField] TMP_Text scoreText;
    [SerializeField] TMP_Text multiplierText;

    [Header("Format")]
    [SerializeField] string scorePrefix = "SCORE: ";
    [SerializeField] int scoreRoundDigits = 0; // 0‚È‚ç®”•\¦
    [SerializeField] int multiplierDigits = 1; // x1.0 ‚Ì¬”Œ…

    void Update()
    {
        if (!scoreManager) return;

        if (scoreText)
        {
            float s = scoreManager.score;
            if (scoreRoundDigits <= 0)
                scoreText.text = scorePrefix + Mathf.FloorToInt(s).ToString();
            else
                scoreText.text = scorePrefix + s.ToString($"F{scoreRoundDigits}");
        }

        if (multiplierText)
        {
            multiplierText.text = "x" + scoreManager.multiplier.ToString($"F{multiplierDigits}");
        }
    }
}
