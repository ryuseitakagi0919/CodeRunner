using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager I { get; private set; }

    [Header("Audio Sources")]
    [SerializeField] AudioSource bgmSource;
    [SerializeField] AudioSource sfxSource;

    [Header("BGM")]
    [SerializeField] AudioClip bgm;
    [SerializeField, Range(0f, 1f)] float bgmVolume = 0.6f;

    [Header("SFX Clips")]
    [SerializeField] AudioClip sfxJump;
    [SerializeField] AudioClip sfxLand;
    [SerializeField] AudioClip sfxSlide;
    [SerializeField] AudioClip sfxHit;
    [SerializeField] AudioClip sfxShield;
    [SerializeField] AudioClip sfxQuizCorrect;
    [SerializeField] AudioClip sfxQuizWrong;
    [SerializeField] AudioClip sfxGameOver;

    [Header("SFX Volume")]
    [SerializeField, Range(0f, 1f)] float sfxVolume = 0.9f;

    void Awake()
    {
        if (I != null && I != this)
        {
            Destroy(gameObject);
            return;
        }
        I = this;
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        PlayBGM();
    }

    public void PlayBGM()
    {
        if (!bgmSource || !bgm) return;

        bgmSource.clip = bgm;
        bgmSource.loop = true;
        bgmSource.volume = bgmVolume;

        if (!bgmSource.isPlaying)
            bgmSource.Play();
    }

    public void StopBGM()
    {
        if (bgmSource) bgmSource.Stop();
    }

    public void PlayOneShot(AudioClip clip, float volumeScale = 1f)
    {
        if (!sfxSource || !clip) return;
        sfxSource.PlayOneShot(clip, sfxVolume * Mathf.Clamp01(volumeScale));
    }

    // •Ö—˜ƒƒ\ƒbƒh
    public void Jump() => PlayOneShot(sfxJump);
    public void Land() => PlayOneShot(sfxLand);
    public void Slide() => PlayOneShot(sfxSlide);
    public void Hit() => PlayOneShot(sfxHit);
    public void Shield() => PlayOneShot(sfxShield);
    public void QuizCorrect() => PlayOneShot(sfxQuizCorrect);
    public void QuizWrong() => PlayOneShot(sfxQuizWrong);
    public void GameOver() => PlayOneShot(sfxGameOver);
}