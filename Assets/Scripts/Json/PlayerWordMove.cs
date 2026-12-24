using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;
public class PlayerWordMove : MonoBehaviour
{
    private float wordSpeed = 1;
    private Text me;

    private int colorNum;
    // Start is called before the first frame update
    void Start()
    {
        me = GetComponent<Text>();
        me.fontSize = Random.Range(40, 50);
        colorNum = Random.Range(0, 4);
        switch (colorNum)
        {
            case 0:
                me.color = Color.red;
                break;
            case 1:
                me.color = Color.yellow;
                break;
            case 2:
                me.color = Color.cyan;
                break;
            case 3:
                me.color = Color.white;
                break;

        }

        wordSpeed = Random.Range(5, 9) * 0.1f;
    }

    // Update is called once per frame
    void Update()
    {
        transform.DOScale(0.8f, 1).SetLoops(-1, LoopType.Yoyo);
        transform.Translate(Vector3.left*wordSpeed);
    }
}
