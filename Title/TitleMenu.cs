using UnityEngine;
using UnityEngine.SceneManagement;

public class TitleMenu : MonoBehaviour
{
    [SerializeField] string gameSceneName = "Game";

    void Start()
    {
        // タイトルに戻ってきた時に止まってる事故を防ぐ
        Time.timeScale = 1f;
        AudioListener.pause = false;
    }

    void Update()
    {
        // キーボードでも開始できるように（ベータで便利）
        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space))
        {
            StartGame();
        }
    }

    // ButtonのOnClickに設定する
    public void StartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(gameSceneName);
    }

    // 任意：終了ボタン用（ビルド時のみ）
    public void QuitGame()
    {
        Application.Quit();
    }
}
