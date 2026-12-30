
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;

    [Header("BGM")]
    public AudioSource bgmSource;
    public AudioClip bgm;

    [Header("SFX")]
    public AudioSource sfxSource;
    public AudioClip waveComplete;
    public AudioClip upgradeSelected;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        PlayBGM();
    }

    public void PlayBGM()
    {
        if (bgm == null || bgmSource == null) return;

        if (bgmSource.isPlaying) return;

        bgmSource.clip = bgm;
        bgmSource.loop = true;
        bgmSource.Play();
    }

    public void PlaySFX(AudioClip clip)
    {
        if (clip == null || sfxSource == null) return;

        sfxSource.PlayOneShot(clip);
    }

   public void PlayWaveComplete()
    {
        Debug.Log("SFX Wave Complete dipanggil");
        PlaySFX(waveComplete);
    }

    public void PlayUpgradeSelected()
    {
        PlaySFX(upgradeSelected);
    }
}
