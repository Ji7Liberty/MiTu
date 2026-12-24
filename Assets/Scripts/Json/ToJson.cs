using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System.IO;
using Random = UnityEngine.Random;

public class ToJson : MonoBehaviour
{
    public Text playerInput;

    public Button sendWord;

    public JsonTo _jsonTo;

    private string filePath;

    public GameObject wordPre;
    private Vector3 aviable;
    [SerializeField]
    private GameObject parentPre;
    // Start is called before the first frame update
    void Start()
    {
        aviable = parentPre.transform.position;
        string fileData = "Resources/Json/innermost";
        sendWord.onClick.AddListener(SendWord);
        if (!File.Exists("Resources/Json/innermost"))
        {
            System.IO.Directory.CreateDirectory( "Resources/Json/innermost");
            Debug.Log("12345678");
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SendWord1()
    {
        Word data = new Word();
        data.ID = _jsonTo.wordNum++;
        data.Content = playerInput.text;
        string content = JsonUtility.ToJson(data);
        Debug.Log(content);
       // File.WriteAllText(filePath,content);
        _jsonTo.CreateInput(playerInput.text,wordPre);
        
    }

    public void SendWord()
    {
        GameObject go = Instantiate(wordPre, aviable, Quaternion.identity);
        //wordContent.text = js.Data[wordNum-1].Content;
        go.GetComponent<Text>().text = playerInput.text;
        go.transform.parent = parentPre.transform;
        aviable -= new Vector3(10, 50, 0);
        Destroy(go,40);
    }
}
