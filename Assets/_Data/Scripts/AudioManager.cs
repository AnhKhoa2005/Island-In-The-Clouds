using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class AudioManager : SingleTon<AudioManager>
{
    [SerializeField] AudioSource music;
    public AudioSource Music => music;
    [SerializeField] AudioSource sfx;
    public AudioSource SFX => sfx;
    [SerializeField] List<AudioData> audioDataList = new List<AudioData>();


    protected override void LoadComponent()
    {
        base.LoadComponent();
        if (music == null)
            music = transform.Find("Music").GetComponent<AudioSource>();

        if (sfx == null)
            sfx = transform.Find("SFX").GetComponent<AudioSource>();

        audioDataList.Clear();
        audioDataList = Resources.LoadAll<AudioData>("ScriptableObject/AudioData").ToList();
    }

    protected override void Awake()
    {
        base.Awake();
        LoadVolume();
    }
    public void PlayMusic(SoundType soundType, bool loop = true)
    {
        AudioData audioData = audioDataList.Find(audio => audio.soundType == soundType);
        if (audioData != null)
        {
            music.loop = loop;
            music.clip = audioData.audioClip;
            music.Play();
        }
    }

    public void PlaySFX(SoundType soundType)
    {
        AudioData audioData = audioDataList.Find(audio => audio.soundType == soundType);
        if (audioData != null)
        {
            sfx.PlayOneShot(audioData.audioClip);
        }
    }

    public void SetMusicVolume(float volume)
    {
        music.volume = volume;
        SaveVolume(volume, sfx.volume);
    }

    public void SetSFXVolume(float volume)
    {
        sfx.volume = volume;
        SaveVolume(music.volume, volume);
    }

    private void SaveVolume(float musicVolume, float sfxVolume)
    {
        PlayerPrefs.SetFloat("MusicVolume", musicVolume);
        PlayerPrefs.SetFloat("SFXVolume", sfxVolume);
        PlayerPrefs.Save();
    }

    private void LoadVolume()
    {
        float musicVolume = PlayerPrefs.GetFloat("MusicVolume", 1f);
        float sfxVolume = PlayerPrefs.GetFloat("SFXVolume", 1f);
        music.volume = musicVolume;
        sfx.volume = sfxVolume;
    }
}