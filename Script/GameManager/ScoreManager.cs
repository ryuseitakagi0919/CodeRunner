using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    [Header("Score")]
    public float score;
    public float multiplier = 1.0f;
    public float multiplierMin = 1.0f;
    public float multiplierMax = 2.0f;

    [Header("Distance Scoring")]
    [SerializeField] Transform runner;      // ƒvƒŒƒCƒ„[
    [SerializeField] float scorePerMeter = 10f;

    float lastX;

    void Start()
    {
        if (runner) lastX = runner.position.x;
    }

    void Update()
    {
        if (!runner) return;

        float dx = runner.position.x - lastX;
        if (dx > 0f)
        {
            score += dx * scorePerMeter * multiplier;
            lastX = runner.position.x;
        }
        else
        {
            lastX = runner.position.x;
        }
    }

    public void AddMultiplier(float delta, float capFactor = 1f)
    {
        float cap = multiplierMax * Mathf.Clamp01(capFactor);
        multiplier = Mathf.Clamp(multiplier + delta, multiplierMin, cap);
    }

}
