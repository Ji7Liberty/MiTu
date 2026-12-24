using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class GuDingControl : MonoBehaviour
{
    public GameObject NPCUI;

    [SerializeField] private TextAsset boyFriend;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            if (Input.GetKeyDown(KeyCode.R))
            {
                switch (gameObject.name)
                {
                    case "2":
                        NPCUI.GetComponent<DailogSystem>().textFile = boyFriend;
                        NPCUI.gameObject.SetActive(true);
                        Debug.Log("触发场景2固定NPC");
                        break;
                    case "3":
                        NPCUI.GetComponent<DailogSystem>().textFile = boyFriend;
                        NPCUI.gameObject.SetActive(true);
                        Debug.Log("触发场景3固定NPC");
                        break;
                }
                
            }
        }
    }
}
