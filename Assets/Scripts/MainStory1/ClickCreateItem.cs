using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ClickCreateItem : MonoBehaviour
{
    private Button _button;
    //拖拽的ui
    public GameObject dragIem;
    public bool isDrag;
    void Start()
    {
        _button = GetComponent<Button>();
        _button.onClick.AddListener(CreateItem);
    }
    private void Update()
    {
        if (isDrag && dragIem!=null)
        {
            dragIem.transform.position = Input.mousePosition;
            if (Input.GetMouseButtonDown(0))
            {
                dragIem.transform.parent = GameObject.Find("MainStory1/Canvas/LiwuGame/FuMask").transform;
                dragIem.GetComponent<Image>().SetNativeSize();
                isDrag = false;
                dragIem.transform.position = Input.mousePosition;
                dragIem.AddComponent<ItemMove>();
            }
        }
    }

    
    private void CreateItem()
    {
        dragIem= Instantiate(gameObject,transform);
        Destroy(dragIem.GetComponent<Button>());
        dragIem.transform.position = Input.mousePosition;
        isDrag = true;
        
    }
    
}
