using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StoryControl : MonoBehaviour
{
    public GameObject _canvas;
    public List<GameObject> storySection=new List<GameObject>();

    public int currentSectionId=0;
    private void Awake()
    {
        //_canvas = GameObject.Find("MainStory1/Canvas");
        _canvas = gameObject;
        Debug.Log(_canvas.transform.name);
        for (int i = 0; i <_canvas.transform.childCount ; i++)
        {
            storySection.Add(_canvas.transform.GetChild(i).gameObject);
        }
        Debug.Log(storySection.Count);
        storySection[0].SetActive(true);
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Next()
    {
        if (currentSectionId < storySection.Count-1)
        {
            //storySection[currentSectionId].SetActive(false);
            Destroy(storySection[currentSectionId]);
            currentSectionId++;
            storySection[currentSectionId].SetActive(true);
        }
    }
}
