using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class QuizUIController : MonoBehaviour
{
    [Header("Shuffle Choices")]
    [SerializeField] bool shuffleChoices = true;

    int correctIndexShuffled; // シャッフル後の正解index（0=A,1=B,2=C）
    string[] shuffledChoices = new string[3];

    [Header("UI Roots (ON/OFF)")]
    [SerializeField] GameObject questionPanel;  // 下の問題パネル（親）
    [SerializeField] GameObject answersRoot;    // 上のABCボタン群の親（任意・無ければnullでOK）
    [SerializeField] GameObject resultPanel;    // 結果表示パネル（任意・無ければnullでOK）

    [Header("Question UI")]
    [SerializeField] TMP_Text questionText;
    [SerializeField] TMP_Text codeText;

    [Header("Result UI")]
    [SerializeField] TMP_Text feedbackText;    // 結果表示に使うText（resultPanelの中推奨）

    [Header("Answer Buttons (Top A/B/C)")]
    [SerializeField] Button buttonA;
    [SerializeField] Button buttonB;
    [SerializeField] Button buttonC;
    [SerializeField] TMP_Text textA;
    [SerializeField] TMP_Text textB;
    [SerializeField] TMP_Text textC;

    [Header("Game")]
    [SerializeField] ScoreManager scoreManager;

    [Header("Tuning")]
    [SerializeField] float slowTimeScale = 0.4f;
    [SerializeField] float resultShowSeconds = 0.9f; // 結果表示の時間（リアルタイム）
    [SerializeField] float correctMultiplierDelta = 0.2f;
    [SerializeField] float wrongMultiplierDelta = -0.2f;

    [SerializeField] JavaStatusEffectManager effectManager;

    [Header("CanvasGroup (optional but recommended)")]
    [SerializeField] CanvasGroup canvasGroup;

    [Header("Time Limit")]
    [SerializeField] bool useTimeLimit = true;
    [SerializeField] float timeLimitSeconds = 10f;
    [SerializeField] TMP_Text timerText;   // TIME表示用（無ければnullでもOK）
    [SerializeField] bool timeoutCountsAsWrong = true;

    float timer;
    bool isQuestionActive;

    QuizQuestion current;

    enum State { Hidden, Selecting, Result }
    State state = State.Hidden;

    float prevTimeScale;
    float prevFixedDelta;

    void Awake()
    {
        buttonA.onClick.AddListener(() => Choose(0));
        buttonB.onClick.AddListener(() => Choose(1));
        buttonC.onClick.AddListener(() => Choose(2));

        // 初期状態：UIは閉じておく
        SetState(State.Hidden);
        SetCanvasVisible(false);
    }

    void OnEnable()
    {
        GameEvents.OnGameOver += HandleGameOver;
        GameEvents.OnRestart += HandleRestart;
    }

    void OnDisable()
    {
        // 念のため時間を戻す
        if (state != State.Hidden) RestoreTime();

        GameEvents.OnGameOver -= HandleGameOver;
        GameEvents.OnRestart -= HandleRestart;
    }

    void HandleGameOver()
    {
        ForceClose();
    }

    void HandleRestart()
    {
        // タイトルへ戻る/リトライ時に復帰できるように
        ResetInternal();
        SetCanvasVisible(true);
        SetState(State.Hidden);
    }

    void Update()
    {
        if (state != State.Selecting) return;

        // キーボード回答（選択中だけ）
        if (Input.GetKeyDown(KeyCode.Alpha1)) Choose(0);
        if (Input.GetKeyDown(KeyCode.Alpha2)) Choose(1);
        if (Input.GetKeyDown(KeyCode.Alpha3)) Choose(2);

        // タイムリミット
        if (!useTimeLimit) return;
        if (!isQuestionActive) return;

        timer -= Time.unscaledDeltaTime; // TimeScaleを落としてもカウントダウンできる
        if (timerText) UpdateTimerUI();

        if (timer <= 0f)
        {
            timer = 0f;
            OnTimeout();
        }
    }

    void UpdateTimerUI()
    {
        if (!timerText) return;
        timerText.text = $"TIME: {timer:0.0}";
    }

    public bool IsBusy => state != State.Hidden;

    public void ShowQuestion(QuizQuestion q)
    {
        if (q == null) return;

        // すでに何か表示中なら無視（必要なら上書き仕様に変更可）
        if (state != State.Hidden) return;

        current = q;

        // Canvasを表示（GameOverで隠れていても復帰）
        SetCanvasVisible(true);

        // 表示
        if (questionText) questionText.text = q.questionText;
        if (codeText) codeText.text = q.codeText;

        ApplyShuffledChoices(q);

        // タイマー開始
        isQuestionActive = true;
        if (useTimeLimit)
        {
            timer = timeLimitSeconds;
            if (timerText)
            {
                timerText.gameObject.SetActive(true);
                UpdateTimerUI();
            }
        }
        else
        {
            if (timerText) timerText.gameObject.SetActive(false);
        }

        EnableButtons(true);

        ApplySlow();
        SetState(State.Selecting);
    }

    void Choose(int index)
    {
        if (state != State.Selecting || current == null) return;
        if (!isQuestionActive) return; // タイムアウト直後の入力防止

        isQuestionActive = false; // ★タイマー停止
        EnableButtons(false);

        bool correct = index == correctIndexShuffled;

        // 効果（デバフ/バフ）
        if (effectManager && current != null)
        {
            effectManager.ApplyEffect(correct ? current.onCorrectEffect : current.onWrongEffect);
        }

        if (correct) AudioManager.I?.QuizCorrect();
        else AudioManager.I?.QuizWrong();

        // 倍率反映
        if (scoreManager)
        {
            float capFactor = effectManager ? effectManager.MultiplierCapFactor : 1f;
            scoreManager.AddMultiplier(correct ? correctMultiplierDelta : wrongMultiplierDelta, capFactor);
        }

        // 結果表示（問題文と選択肢は消す）
        string explain = string.IsNullOrWhiteSpace(current.explanation) ? "" : "\n" + current.explanation;
        string mult = scoreManager ? $"x{scoreManager.multiplier:F1}" : "";
        string msg = correct ? $"Correct!  {mult}{explain}" : $"Wrong...  {mult}{explain}";

        if (feedbackText) feedbackText.text = msg;

        SetState(State.Result);
        StartCoroutine(CloseAfterDelay());
    }

    void OnTimeout()
    {
        if (state != State.Selecting || current == null) return;
        if (!isQuestionActive) return;

        isQuestionActive = false;
        EnableButtons(false);

        // TIME UPは不正解扱い
        if (timeoutCountsAsWrong)
        {
            if (effectManager && current != null)
                effectManager.ApplyEffect(current.onWrongEffect);

            if (scoreManager)
            {
                float capFactor = effectManager ? effectManager.MultiplierCapFactor : 1f;
                scoreManager.AddMultiplier(wrongMultiplierDelta, capFactor);
            }
        }

        AudioManager.I?.QuizWrong();

        string explain = string.IsNullOrWhiteSpace(current.explanation) ? "" : "\n" + current.explanation;
        string mult = scoreManager ? $"x{scoreManager.multiplier:F1}" : "";
        string msg = $"TIME UP!  {mult}{explain}";

        if (feedbackText) feedbackText.text = msg;

        SetState(State.Result);
        StartCoroutine(CloseAfterDelay());
    }

    IEnumerator CloseAfterDelay()
    {
        yield return new WaitForSecondsRealtime(resultShowSeconds);

        RestoreTime();
        ResetInternal();
        SetState(State.Hidden);

        // HiddenになったらCanvasも隠す（あなたのUI方針に合わせて）
        SetCanvasVisible(false);
    }

    void ResetInternal()
    {
        StopAllCoroutines();
        current = null;
        isQuestionActive = false;
        timer = 0f;

        if (timerText)
            timerText.text = "";
    }

    void SetState(State s)
    {
        state = s;

        bool showQuestion = (state == State.Selecting);
        bool showAnswers = (state == State.Selecting);
        bool showResult = (state == State.Result);

        if (questionPanel) questionPanel.SetActive(showQuestion);

        if (answersRoot) answersRoot.SetActive(showAnswers);
        else
        {
            if (textA) textA.gameObject.SetActive(showAnswers);
            if (textB) textB.gameObject.SetActive(showAnswers);
            if (textC) textC.gameObject.SetActive(showAnswers);
        }

        if (resultPanel) resultPanel.SetActive(showResult);
        else
        {
            if (feedbackText) feedbackText.gameObject.SetActive(showResult);
        }

        // タイマーはSelecting中だけ
        if (timerText)
            timerText.gameObject.SetActive(state == State.Selecting && useTimeLimit);

        if (state == State.Hidden && feedbackText)
            feedbackText.text = "";
    }

    void EnableButtons(bool on)
    {
        buttonA.interactable = on;
        buttonB.interactable = on;
        buttonC.interactable = on;
    }

    void ApplySlow()
    {
        prevTimeScale = Time.timeScale;
        prevFixedDelta = Time.fixedDeltaTime;

        Time.timeScale = slowTimeScale;
        Time.fixedDeltaTime = 0.02f * Time.timeScale;
    }

    void RestoreTime()
    {
        Time.timeScale = (prevTimeScale <= 0f) ? 1f : prevTimeScale;
        Time.fixedDeltaTime = (prevFixedDelta <= 0f) ? 0.02f : prevFixedDelta;
    }

    void SetCanvasVisible(bool visible)
    {
        if (!canvasGroup) return;

        canvasGroup.alpha = visible ? 1f : 0f;
        canvasGroup.interactable = visible;
        canvasGroup.blocksRaycasts = visible;
    }

    public void ForceClose()
    {
        // どの状態でも安全に閉じる
        StopAllCoroutines();

        RestoreTime();
        ResetInternal();
        SetState(State.Hidden);

        // UIを隠してクリックも無効化
        SetCanvasVisible(false);
    }

    void ApplyShuffledChoices(QuizQuestion q)
    {
        // 元の選択肢と正解index
        string[] choices = { q.choiceA, q.choiceB, q.choiceC };
        int[] map = { 0, 1, 2 }; // 表示index -> 元index の対応

        if (shuffleChoices)
        {
            // Fisher-Yates shuffle
            for (int i = map.Length - 1; i > 0; i--)
            {
                int j = Random.Range(0, i + 1);
                (map[i], map[j]) = (map[j], map[i]);
            }
        }

        // シャッフル後の選択肢を作る
        for (int i = 0; i < 3; i++)
            shuffledChoices[i] = choices[map[i]];

        // シャッフル後の正解indexを求める
        correctIndexShuffled = 0;
        for (int i = 0; i < 3; i++)
        {
            if (map[i] == q.correctIndex)
            {
                correctIndexShuffled = i;
                break;
            }
        }

        if (textA) textA.text = shuffledChoices[0];
        if (textB) textB.text = shuffledChoices[1];
        if (textC) textC.text = shuffledChoices[2];
    }

}
