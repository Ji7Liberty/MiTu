using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MainStoryControl : MonoBehaviour
{
    public List<GameObject> story=new List<GameObject>();
    private GameObject go;
    private void Awake()
    {
        StoryCreate();
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void StoryCreate()
    {
        Debug.Log(PlayerPrefs.GetInt("MainStoryId"));
        switch (PlayerPrefs.GetInt("MainStoryId"))
        {
            case 0:
                Debug.Log("触发主要场景1");
                go=Instantiate(story[0]);
                go.gameObject.name = "MainStory1";
                break;
            case 1:Debug.Log("触发主要场景2");
                go=Instantiate(story[1]);
                go.gameObject.name = "MainStory1";
                break;
            case 2:Debug.Log("触发主要场景3");
                go=Instantiate(story[2]);
                go.gameObject.name = "MainStory1";
                break;
            case 3:Debug.Log("触发主要场景4");
                go=Instantiate(story[3]);
                go.gameObject.name = "MainStory1";
                break;
            case 4:Debug.Log("触发主要场景4");
                go=Instantiate(story[4]);
                go.gameObject.name = "MainStory1";
                break;
            case 5:Debug.Log("触发主要场景4");
                go=Instantiate(story[5]);
                go.gameObject.name = "MainStory1";
                break;
            default:Debug.Log("wuwuwuuwu1");
                break;
        }
    }
}
