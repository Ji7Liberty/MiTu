using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MusicControl : MonoBehaviour
{
    public AudioSource audio;
    public AudioClip secondClip;
    public AudioClip orginalClip;
    private float secondStartTime=0;
    private float orginalStartTime=0;

    public void Awake()
    {
        //DontDestroyOnLoad(gameObject);
    }
    void Start()
    {
        if (audio == null)
        {
            audio = GetComponent<AudioSource>();
        }
        
        //PlayMusic(audio.clip);
        //orginalClip = audio.clip;
    }

    void Update()
    {
        if (PlayerPrefs.GetInt("ChangeMap")==1)
        {
            orginalStartTime = audio.time;
            //audio.Stop();
            if (audio.clip != secondClip)
            {
                PlayMusic(secondClip,secondStartTime);
            }
            
        }
        else if(audio.clip!=orginalClip)
        {
            secondStartTime = audio.time;
            // audio.Stop();
            PlayMusic(orginalClip,orginalStartTime);
        }
        
    }

    public void PlayMusic(AudioClip clip,float startTime)
    {
        if (audio.isPlaying)
        {
            audio.Stop();
        }
        audio.clip = clip;
        audio.time = startTime;
        audio.Play();
    }

    public void PauseMusic()
    {
        if (audio.isPlaying)
        {
            audio.Pause();
        }
    }

    public void ResumeMusic()
    {
        if (!audio.isPlaying)
        {
            audio.UnPause();
        }
    }
}
