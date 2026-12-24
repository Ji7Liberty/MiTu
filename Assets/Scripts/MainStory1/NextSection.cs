using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class NextSection : MonoBehaviour
{
    private Button _button;
    private StoryControl storyCon;
    private void Start()
    {
        storyCon = GameObject.Find("MainStory1/Canvas").GetComponent<StoryControl>();
        _button = GetComponent<Button>();
        _button.onClick.AddListener(Next);
    }

    private void Next()
    {
        storyCon.Next();
    }
}
