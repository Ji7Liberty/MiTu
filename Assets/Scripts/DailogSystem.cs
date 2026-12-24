using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DailogSystem : MonoBehaviour
{
    [Header("UI组件")]
    public Text textLabel;
    public Image faceImage;

    [Header("文本文件")] 
    public TextAsset textFile;
    public int index;

    private List<string> textList = new List<string>();//存储文本的列表

    private float textSpeed=0.1f;

    private bool textFinish=true;
    private bool cancelTyping=false;

    [Header("人物像")] 
    public Sprite face1, face2;
    // Start is called before the first frame update
    void Awake()
    {
        
    }

    private void Start()
    {
        GetTextFormFile(textFile);
    }

    private void OnEnable()
    {
        //textLabel.text = textList[index];
        //index++;
        
        //StartCoroutine(SetTextUI());
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R)&&index==textList.Count)
        {
            gameObject.SetActive(false);
            PlayerPrefs.SetInt("ChangeMap",1);
            index = 0;
            return;
        }

        //if (Input.GetKeyDown(KeyCode.R)&&textFinish)
        //{
        //    //textLabel.text = textList[index];
        //    //index++;
        //    textFinish = true;
        //    StartCoroutine(SetTextUI());
        //}

        if (Input.GetKeyDown(KeyCode.R))
        {
            if (textFinish && !cancelTyping)
            {
                StartCoroutine(SetTextUI());
               
            }else if (!textFinish && !cancelTyping)
            {
                cancelTyping = true;
            }
        }
        
        if (cancelTyping == true)
        {
            textLabel.text = textList[index];
        }
    }

    void GetTextFormFile(TextAsset file)
    {
        textList.Clear();
        index = 0;

        var lineDate = file.text.Split('\n');//按换行方式切割文本
        foreach (var line in lineDate)
        {
            textList.Add(line);
        }
    }

    private IEnumerator SetTextUI()
    {
        textLabel.text = "";//清空文本
        Debug.Log(textList[index]);
        switch (textList[index])
        {
            case "我：": faceImage.sprite = face1;
                Debug.Log("tupiao1");
                index++;
                break;
            case "父亲：": faceImage.sprite = face2;
                Debug.Log("tupiao2");
                index++;
                break;
        }
        textFinish = false;
        //for (int i = 0; i < textList[index].Length; i++)//一个一个的输出
        //{
        //    textLabel.text += textList[index][i];
        //    yield return new WaitForSeconds(textSpeed);
        //}

        int letter = 0;
        while (!cancelTyping && letter < textList[index].Length - 1)
        {
            textLabel.text += textList[index][letter];
            letter++;
            yield return new WaitForSeconds(textSpeed);
        }
        cancelTyping = false;
        textFinish = true;
        index++;//行数的增加
        
    }
}