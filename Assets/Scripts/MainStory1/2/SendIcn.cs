using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SendIcn : MonoBehaviour
{
    private Button _btn;

    [SerializeField] private GameObject chatbox;
    [SerializeField] private GameObject chatbox1;
    [SerializeField] private GameObject diag;
    // Start is called before the first frame update
    
    void Start()
    {
        _btn = GetComponent<Button>();
        _btn.onClick.AddListener(Send);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void Send()
    {
        for (int i = 0; i < chatbox1.transform.childCount; i++)
        {
            Destroy(chatbox1.transform.GetChild(i).gameObject);
        }
        for (int i = 0; i < chatbox.transform.childCount; i++)
        {
            Transform go = Instantiate(chatbox.transform.GetChild(i), chatbox.transform.position, Quaternion.identity);
            go.transform.parent = chatbox1.transform;
        }
        for (int i = 0; i < chatbox.transform.childCount; i++)
        {
            Destroy(chatbox.transform.GetChild(i).gameObject);
        }
        for (int i = diag.transform.childCount-1; i >= 0; i--)
        {
            Transform go = Instantiate(diag.transform.GetChild(i), chatbox.transform.position, Quaternion.identity);
            go.transform.parent = chatbox.transform;
        }
        
        for (int i = 0; i < diag.transform.childCount; i++)
        {
            Destroy(diag.transform.GetChild(i).gameObject);
        }
    }
}
