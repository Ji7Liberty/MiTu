using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Test : MonoBehaviour
{
    public ScrollRect mainStory;
    public Button one;

    private void Awake()
    {
        one = GetComponent<Button>();
    }

    void Start()
    {
        mainStory.vertical = false;
        one.onClick.AddListener(E);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void E()
    {
        mainStory.horizontal = false;
    }
}
