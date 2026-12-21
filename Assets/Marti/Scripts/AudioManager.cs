using System.Collections;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;
    private AudioSource musicSource;
    private AudioSource ambienceSource;
    private AudioSource heartBeatSource;
    [SerializeField] private GameObject sfxSource;
    public float fadeDuration = 2f;
    private Coroutine musicFadeRoutine;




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

        musicSource = gameObject.AddComponent<AudioSource>();
        ambienceSource = gameObject.AddComponent<AudioSource>();
        heartBeatSource = gameObject.AddComponent<AudioSource>();

        musicSource.loop = true;
        ambienceSource.loop = true;
        heartBeatSource.loop = true;
    }


    public void PlayMusic(AudioClip _music, float volume = 1)
    {
        if (musicFadeRoutine != null)
        { 
            StopCoroutine(musicFadeRoutine); 
        }

        musicSource.clip = _music;
        musicSource.volume = 0;
        musicSource.Play();

        musicFadeRoutine = StartCoroutine(FadeMusic(volume, fadeDuration, false));
    }

    public void PlayAmbience(AudioClip _ambience, float volume = 1)
    {
        if (!ambienceSource.isPlaying)
        {
            ambienceSource.clip = _ambience;
            ambienceSource.volume = volume;
            ambienceSource.Play();
        }
    }

    public void PlaySFX(AudioClip _sfx, Vector3 _position, float volume = 1)
    {
        GameObject sfxClone = Instantiate(sfxSource, _position, Quaternion.identity);
        sfxClone.GetComponent<AudioSource>().clip = _sfx;
        sfxClone.GetComponent<AudioSource>().volume = volume;
        sfxClone.GetComponent<AudioSource>().Play();
        Destroy(sfxClone, _sfx.length);
    }

    public void PlayHeartBeat(AudioClip _heartBeat, float volume = 1)
    {
        heartBeatSource.clip = _heartBeat;
        heartBeatSource.volume = volume;
        heartBeatSource.Play();
    }

    public void StopHeartBeat()
    {
        heartBeatSource.Stop();
    }

    public void StopMusic()
    {
        if (!musicSource.isPlaying) 
        {
            return; 
        }

        if (musicFadeRoutine != null)
        {
            StopCoroutine(musicFadeRoutine);
        }

        musicFadeRoutine = StartCoroutine(FadeMusic(0, fadeDuration, true));
    }

    public void StopAmbience()
    {
        if (ambienceSource.isPlaying)
        {
            ambienceSource.Stop();
        }
    }

    private IEnumerator FadeMusic(float targetVolume, float duration, bool stopWhenDone)
    {
        float startVolume = musicSource.volume;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            yield return null;
            elapsed += Mathf.Min(Time.unscaledDeltaTime, 0.05f);
            musicSource.volume = Mathf.Lerp(startVolume, targetVolume, elapsed / duration);
        }

        musicSource.volume = targetVolume;

        if (stopWhenDone)
            musicSource.Stop();

        musicFadeRoutine = null;
    }
}