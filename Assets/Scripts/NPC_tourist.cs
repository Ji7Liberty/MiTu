using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class NPC_tourist : MonoBehaviour
{
    [Header("NPC移动")]
    [SerializeField]
    private float speed;
    private float m_speed;
    public Transform wanderNPC;
    [SerializeField]
    private float npcMoveTimer;
    [SerializeField] private int moveDic=1;
    [SerializeField]
    private int turnNum=1;
    
    [SerializeField]
    private GameObject NPCUI1;
    [SerializeField]
    private TextAsset father;

    //[SerializeField] private TextAsset friend;
    private void Awake()
    {
        speed = 0.01f;
        npcMoveTimer = 0;
        turnNum = 1;
        wanderNPC = GetComponent<Transform>();
        m_speed = speed;
    }

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        NPCMove();
        //if (PlayerPrefs.GetInt("ChangeMap") == 1)
        //{
        //    Destroy(gameObject,3);
        //}
    }

    private void NPCMove()
    {
        
        npcMoveTimer = npcMoveTimer + Time.deltaTime;
        
        if (npcMoveTimer >= 7)
        {
            turnNum++;
            if (turnNum-1 == 4)
            {
                turnNum = 1;
            }
            
            switch (turnNum)
            {
                case 1:
                    moveDic = 1;
                    break;
                case 2: moveDic = 1;break;
                case 3: moveDic = -1;break;
                case 4: moveDic = -1;
                    break;
            }
           // moveDic = -moveDic;
            npcMoveTimer = 0;
           
        }

        if (turnNum%2==0)
        {
            wanderNPC.Translate(Vector3.up*speed*moveDic);
        }
        else
        {
            wanderNPC.Translate(Vector3.right*speed*moveDic);
        }

        
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (other.gameObject.tag=="Player")
        {
            speed = 0f;
            if (Input.GetKeyDown(KeyCode.R))
            {
                switch (gameObject.name)
                {
                    case "WanderNPC1":
                        NPCUI1.GetComponent<DailogSystem>().textFile = father;
                        NPCUI1.gameObject.SetActive(true);
                        Debug.Log("亲情游戏NPC剧情触发");
                        break;
                    case "WanderNPC2":
                        NPCUI1.GetComponent<DailogSystem>().textFile = father;
                        NPCUI1.gameObject.SetActive(true);
                        Debug.Log("友情游戏NPC剧情触发");
                        break;
                }
                
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.gameObject.tag=="Player")
        {
            speed = m_speed;
            Debug.Log("亲情游戏NPC剧情结束");
        }
    }
}
