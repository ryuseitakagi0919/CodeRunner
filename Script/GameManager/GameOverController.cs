using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameOverController : MonoBehaviour
{
    [Header("Refs")]
    [SerializeField] PlayerHealth playerHealth;
    [SerializeField] MonoBehaviour[] disableOnGameOver; // 移動/クイズ等を止めたいスクリプトを入れる
    [SerializeField] string titleSceneName = "Title";

    [Header("UI")]
    [SerializeField] GameObject gameOverPanel;  // Canvas内のパネル
    [SerializeField] TMP_Text scoreText;        // 最終スコア表示（任意）
    [SerializeField] ScoreManager scoreManager; // 既に作ったやつ

    bool isGameOver;

    void Awake()
    {
        if (gameOverPanel) gameOverPanel.SetActive(false);
    }

    void OnEnable()
    {
        if (playerHealth != null)
            playerHealth.OnDied += HandleGameOver;
    }

    void OnDisable()
    {
        if (playerHealth != null)
            playerHealth.OnDied -= HandleGameOver;
    }

    void HandleGameOver()
    {
        if (isGameOver) return;
        isGameOver = true;

        GameEvents.OnGameOver?.Invoke();

        AudioManager.I?.GameOver();

        // UI
        if (scoreText && scoreManager)
            scoreText.text = $"SCORE: {Mathf.FloorToInt(scoreManager.score)}";

        if (gameOverPanel) gameOverPanel.SetActive(true);

        // 動きを止めたいスクリプトをOFF（TimeScale=0でも入力等が残る場合の保険）
        if (disableOnGameOver != null)
        {
            foreach (var b in disableOnGameOver)
                if (b) b.enabled = false;
        }

        // 完全停止
        Time.timeScale = 0f;
    }

    // UIボタンから呼ぶ
    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }


    public void BackToTitle()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;
        GameEvents.OnRestart?.Invoke();
        SceneManager.LoadScene(titleSceneName);
    }

    // UIボタンから呼ぶ（必要なら）
    public void QuitPlay()
    {
        Time.timeScale = 1f;
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
