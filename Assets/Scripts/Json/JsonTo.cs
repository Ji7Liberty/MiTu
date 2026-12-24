using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[System.Serializable]
public class WordData
{
    public List<Word> Data;
}

[System.Serializable]
public class Word
{
    public int ID;
    public string Content;
}
public class JsonTo : MonoBehaviour
{
    public int wordNum;

    public GameObject wordPre;
    public GameObject parentPre;
    public Text wordContent;

    private TextAsset d;
    private WordData js;
    private string json;
    // Start is called before the first frame update
    void Start()
    {
        d = Resources.Load<TextAsset>("Json/innermost");
        json = d.text;
        js = JsonUtility.FromJson<WordData>(json);
        wordNum = js.Data.Count;
        for (int i = 0; i < wordNum; i++)
        {
            GameObject go = Instantiate(wordPre, parentPre.transform.position-new Vector3(0,i*100,0), Quaternion.identity);
            wordContent = go.GetComponent<Text>();
            wordContent.text = js.Data[i].Content;
            go.transform.parent = parentPre.transform;
            Destroy(go,45);
            Debug.Log(js.Data[i].Content);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void CreateInput(string content,GameObject pre)
    {
       // d = Resources.Load<TextAsset>("Json/innermost");
       // json = d.text;
       // js = JsonUtility.FromJson<WordData>(json);
       // wordNum = js.Data.Count;
        GameObject go = Instantiate(pre, parentPre.transform.position-new Vector3(0,0,0), Quaternion.identity);
        wordContent = go.GetComponent<Text>();
        //wordContent.text = js.Data[wordNum-1].Content;
        wordContent.text = content;
        go.transform.parent = parentPre.transform;
        Destroy(go,45);
    }
}
