using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
public class AlphaControl : MonoBehaviour
{
    [SerializeField] private Image itemMask;

    private ItemMove _itemMove;
    // Start is called before the first frame update
    void Start()
    {
        itemMask = gameObject.transform.GetChild(0).GetComponent<Image>();
        Debug.Log(itemMask);
        _itemMove = gameObject.GetComponent<ItemMove>();
    }

    // Update is called once per frame
    void Update()
    {
        if (_itemMove.canDrag)
        {
            itemMask.DOFade(0, 20);
        }
    }
    
    
}
