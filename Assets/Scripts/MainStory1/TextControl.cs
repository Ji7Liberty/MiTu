using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TextControl : MonoBehaviour
{
    [SerializeField] private List<string> dialogContent;

    [SerializeField] private Text upText;

    [SerializeField] private Text downText;

    [SerializeField] private Slider jindu;

    [SerializeField] private Button upBut;
    [SerializeField] private Button downBut;
    private float jinduSlider;
    private int textId=0;
    private StoryControl storyCon;
    
    private void Awake()
    {
        upText = gameObject.transform.GetChild(0).GetChild(0).GetComponent<Text>();
        downText=gameObject.transform.GetChild(1).GetChild(0).GetComponent<Text>();
        upBut = gameObject.transform.GetChild(0).GetComponent<Button>();
        downBut = gameObject.transform.GetChild(1).GetComponent<Button>();
        jindu = gameObject.transform.parent.GetChild(3).GetComponent<Slider>();
        jinduSlider = 1.0f / (dialogContent.Count/2);
        storyCon = gameObject.transform.parent.parent.GetComponent<StoryControl>();
    }
    
    void Start()
    {
        upText.text = dialogContent[0];
        downText.text = dialogContent[1];
        upBut.onClick.AddListener(NextText);
        downBut.onClick.AddListener(NextText);
        jindu.value = jinduSlider;
        textId = 2;
    }
    
    void Update()
    {
        
    }

    public void NextText()
    {
        if (textId < dialogContent.Count)
        {
            upText.text = dialogContent[textId];
            downText.text = dialogContent[textId+1];
            textId += 2;
            jindu.value += jinduSlider;
            
        }
        else
        {
            storyCon.Next();
        }
    }
}
