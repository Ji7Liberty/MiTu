using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class TiaozhuanScene : MonoBehaviour
{
    [SerializeField]
    public List<Sprite> _sprite=new List<Sprite>();

    private SpriteRenderer _image;
    // Start is called before the first frame update
    void Start()
    {
        _image = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        ChangeImage();
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            if (Input.GetKeyDown(KeyCode.E))
            {
                Debug.Log(gameObject.name);
                switch (gameObject.name)
                {
                    
                    case "mainevent1":
                        if (PlayerPrefs.GetInt("ChangeMap") == 0)
                        {
                            PlayerPrefs.SetInt("MainStoryId", 0);
                        }
                        if (PlayerPrefs.GetInt("ChangeMap") == 1)
                        {
                            PlayerPrefs.SetInt("MainStoryId", 1);
                        }
                        break;
                    case "mainevent2":
                        if (PlayerPrefs.GetInt("ChangeMap") == 0)
                        {
                            PlayerPrefs.SetInt("MainStoryId", 2);
                        }
                        if (PlayerPrefs.GetInt("ChangeMap") == 1)
                        {
                            PlayerPrefs.SetInt("MainStoryId", 3);
                        }
                        break;
                    case "mainevent3":
                        if (PlayerPrefs.GetInt("ChangeMap") == 0)
                        {
                            PlayerPrefs.SetInt("MainStoryId", 4);
                        }
                        if (PlayerPrefs.GetInt("ChangeMap") == 1)
                        {
                            PlayerPrefs.SetInt("MainStoryId", 5);
                        }
                        break;
                    default:Debug.Log("wuwuwuuwu1");
                        break;
                }
                SceneManager.LoadScene("MainStory");
            }
        }
    }

    private void ChangeImage()
    {
        switch (gameObject.name)
        {
            case "mainevent1":
                if (PlayerPrefs.GetInt("ChangeMap") == 0)
                {
                    _image.sprite = _sprite[0];
                }
                if (PlayerPrefs.GetInt("ChangeMap") == 1)
                {
                    _image.sprite = _sprite[1];
                }
                break;
            case "mainevent2":
                if (PlayerPrefs.GetInt("ChangeMap") == 0)
                {
                    _image.sprite = _sprite[0];
                }
                if (PlayerPrefs.GetInt("ChangeMap") == 1)
                {
                    _image.sprite = _sprite[1];
                }
                break;
            case "mainevent3":
                
                break;
        }
    }
}
