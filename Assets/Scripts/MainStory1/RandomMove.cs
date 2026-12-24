using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RandomMove : MonoBehaviour
{
    public float speed;

    public int randomXY;

    public int randomDic;
    // Start is called before the first frame update
    void Start()
    {
        randomXY = Random.Range(0, 2);
        randomDic = Random.Range(0, 2);
        
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (randomXY == 0)
        {
            if (randomDic == 0)
            {
                transform.Translate(new Vector3(1,1,0)*speed);
            }
            else
            {
                transform.Translate(new Vector3(-1,1,0)*speed);
            }
            
        }
        else if(randomXY==1)
        {
            if (randomDic == 1)
            {
                transform.Translate(new Vector3(0,1,0)*speed);
            }
            else
            {
                transform.Translate(new Vector3(0,-1,0)*speed);
            }
        }
        
    }
}
