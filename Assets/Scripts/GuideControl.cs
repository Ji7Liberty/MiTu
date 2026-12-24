using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(BoxCollider2D))]
public class GuideControl : MonoBehaviour
{
    [Header("UI")] 
    [SerializeField] private Image map;
    [SerializeField] private Image guide1;
    [SerializeField] private Image guide2;
    [SerializeField] private Image guide3;
    [SerializeField] private Sprite mapPeople1;
    [SerializeField] private Sprite mapPeople2;
    [SerializeField] private Button close;

    private void Awake()
    {
        map.gameObject.SetActive(false);
        close = map.GetComponentInChildren<Button>();
        close.onClick.AddListener(CloseUI);
    }

    private void OnCollisionStay2D(Collision2D col)
    {
        if (col.gameObject.tag == "Player")
        {
            if (Input.GetKeyDown(KeyCode.E))
            {
                map.gameObject.SetActive(true);
                switch (gameObject.name)
                {
                    case "GuidePeople1":
                        guide1.sprite = mapPeople1;
                        guide2.sprite = mapPeople2;
                        guide3.sprite = mapPeople2;
                        break;
                    case "GuidePeople2":
                        guide1.sprite = mapPeople2;
                        guide2.sprite = mapPeople1;
                        guide3.sprite = mapPeople2;
                        break;
                    case "GuidePeople3":
                        guide1.sprite = mapPeople2;
                        guide2.sprite = mapPeople2;
                        guide3.sprite = mapPeople1;
                        break;
                }
                Debug.Log("查看地图");
            }
            
        }
    }

    public void CloseUI()
    {
        map.gameObject.SetActive(false);
    }
}
