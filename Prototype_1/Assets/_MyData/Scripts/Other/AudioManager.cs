using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    public AudioSource bgmSource;
    public AudioSource sfxSource;
    public float bgmVolume = 1f;
    public float sfxVolume = 1f;

    [Header("Clips")]
    public AudioClip btnClickSfx;
    public AudioClip matchedPairSfx, misMatchedPairSfx;
    public AudioClip cardClikSfx, gameCompleteSfx;
    void Awake()
    {
        if (Instance == null) Instance = this;
        else { Destroy(gameObject); return; }
        DontDestroyOnLoad(gameObject);
        bgmSource.volume = bgmVolume;
        sfxSource.volume = sfxVolume;
    }

    public void PlaySFX(AudioClip clip)
    {
        if (clip == null) return;
        sfxSource.PlayOneShot(clip, sfxVolume);
    }
    public void PlayBtnClick()
    {
        PlaySFX(btnClickSfx);
    }
}
