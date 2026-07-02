using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

[RequireComponent(typeof(AudioSource))]
public class MusicManager : MonoBehaviour
{
    public static MusicManager Instance { get; private set; }
    
    [Header("音频混合器")]
    public AudioMixer audioMixer;
    [Header("音乐列表")]
    public AudioClip[] bgmClips;
    private int currentMusicIndex = 0;
    
    private AudioSource audioSource;
    
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }
        
        audioSource = GetComponent<AudioSource>();
        audioSource.loop = true;
        audioSource.playOnAwake = false;
    }
    
    private void Start()
    {
        LoadVolumeSettings();
        PlayMusic(currentMusicIndex);
    }
    
    private void LoadVolumeSettings()
    {
        float volume = PlayerPrefs.GetFloat("MusicVolume", 0.8f);
        SetMusicVolume(volume);
    }
    
    public void PlayMusic(int index)
    {
        if (index < 0 || index >= bgmClips.Length) return;
        
        currentMusicIndex = index;
        
        if (audioSource.isPlaying)
        {
            audioSource.Stop();
        }
        
        audioSource.clip = bgmClips[index];
        audioSource.Play();
        
        Debug.Log($"🎵 开始播放音乐: {bgmClips[index].name}");
    }
    
    public void StopMusic()
    {
        if (audioSource.isPlaying)
        {
            audioSource.Stop();
        }
    }
    
    public void SetMusicVolume(float volume)
    {
        if (audioMixer != null)
        {
            float dbValue = volume == 0 ? -80f : Mathf.Log10(volume) * 20;
            audioMixer.SetFloat("MusicVolume", dbValue);
        }
        
        if (audioSource != null)
        {
            audioSource.volume = volume;
        }
        
        PlayerPrefs.SetFloat("MusicVolume", volume);
        PlayerPrefs.Save();
    }
    
    public void PauseMusic()
    {
        audioSource.Pause();
    }
    
    public void ResumeMusic()
    {
        audioSource.UnPause();
    }
}
