using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerEvent :MonoBehaviour
{
    private PlayerMoveControl playerPosControl;
    // Start is called before the first frame updated
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    { 
        
    }

    private void MainStory()
    {
        
    }

    private void OnCollisionStay2D(Collision2D col)
    {
        if (col.gameObject.tag == "MainStory")
        {
            if (Input.GetKeyDown(KeyCode.E))
            {
                switch (col.gameObject.name)
                {
                    case "mainevent1":
                        PlayerPrefs.SetInt("MainStoryId", 0);
                        
                        break;
                    case "mainevent2":
                        PlayerPrefs.SetInt("MainStoryId", 1);
                        break;
                    case "mainevent3":
                        PlayerPrefs.SetInt("MainStoryId", 2);
                        break;
                    default:Debug.Log("wuwuwuuwu1");
                        break;
                }

                SceneManager.LoadScene("MainStory");
            }
        }
    }
}
