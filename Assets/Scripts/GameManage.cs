using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManage : MonoBehaviour
{
    private static GameManage _instance;
    
    [Header("摄像机")]
    public GameObject cameraM;

    public Transform playerPos;
    [Header("玩家")]
    public GameObject playerPre;
    public GameObject player;
    [Header("音乐")]
    public AudioSource audio;
    public AudioClip secondClip;
    public AudioClip orginalClip;
    private float secondStartTime=0;
    private float orginalStartTime=0;
    
    public  static GameManage Instance
    {
        get { return _instance; }
    }
    protected void Awake()
    {
        if (_instance != null)
        {
            Destroy(this.gameObject);
            return;
        }
        else
        {
            _instance = this;
        }
        if (!GameObject.FindGameObjectWithTag("Player"))
        {
            player=Instantiate(playerPre, new Vector3(-5, -50, 0), Quaternion.identity);
        }

        if (!PlayerPrefs.HasKey("ChangeMap"))
        {
            PlayerPrefs.SetInt("ChangeMap",0);
        }
        PlayerPrefs.SetInt("NPCId",0);
        PlayerPrefs.SetInt("IsGameOver",0);
    }

    // Start is called before the first frame update
    void Start()
    {
        Debug.Log("123554");
        DontDestroyOnLoad(gameObject);
        playerPos = player.transform;
        if (audio == null)
        {
            audio = GetComponent<AudioSource>();
        }
    }

    // Update is called once per frame
    void Update()
    {
        MusicCon();
    }

    public void MusicCon()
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
    public void GameOver()
    {
        if (PlayerPrefs.GetInt("IsGameOver") == 1)
        {
            Debug.Log("游戏结束");
            SceneManager.LoadScene("Danmu");
        }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            GameOver();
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
