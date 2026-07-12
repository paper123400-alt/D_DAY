using System.Collections;
using UnityEngine;

public class BGMManager : MonoBehaviour
{
    public AudioSource bgmSource;
    public AudioSource sfxSource;

    public AudioClip introBGM;
    public AudioClip streetBGM;
    public AudioClip YNBGM;
    public AudioClip endingBGM;

    public void PlayBGM(AudioClip clip)
    {
        if (bgmSource.clip == clip)
            return;

        bgmSource.clip = clip;
        bgmSource.Play();
    }

    public void PlaySFX(AudioClip clip)
    {
        sfxSource.PlayOneShot(clip);
    }

    public void FadeOut()
    {
        StartCoroutine(FadeOutBGM());
    }

    IEnumerator FadeOutBGM()
    {
        float startVolume = bgmSource.volume;

        while (bgmSource.volume > 0)
        {
            bgmSource.volume -= startVolume * Time.deltaTime;
            yield return null;
        }

        bgmSource.Stop();
        bgmSource.volume = startVolume;
    }
}