using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using DG.Tweening;

public class ItemMove : MonoBehaviour,IBeginDragHandler, IDragHandler, IEndDragHandler
{
    RectTransform dragObjRect = null;
    //拖拽的ui
    public RectTransform dragUI;
    //是否能拖拽
    public bool canDrag = false;
    void Start()
    {
        dragObjRect = transform as RectTransform;
    }
    
    public void OnBeginDrag(PointerEventData eventData)
    {
        //这里可以写一些过滤条件，比如只拖拽tag为item的物体
        if (eventData.pointerEnter.transform.parent.name == "FuMask")
        {
            canDrag = true;
            dragUI = eventData.pointerEnter.GetComponent<RectTransform>();
        }
        else
        {
            canDrag = false;
        }
    }
    //拖拽中
    public void OnDrag(PointerEventData eventData)
    {
        if (!canDrag)
            return;
        Vector3 globalMousePos;
        if (RectTransformUtility.ScreenPointToWorldPointInRectangle
                (dragObjRect, eventData.position, eventData.pressEventCamera, out globalMousePos))
        {

            dragUI.position = Input.mousePosition;
            dragUI.rotation = dragObjRect.rotation;
        }
    }
    //拖拽结束
    public void OnEndDrag(PointerEventData eventData)
    {
        canDrag = false;
        dragUI = null;
        if (Input.GetMouseButtonUp(0)&& eventData.pointerEnter.transform.parent.parent.name=="DestoryItem")
        {
            eventData.pointerEnter.GetComponent<Image>().DOFade(0, 1);
            Destroy(gameObject,1);
        }
    }
}
