using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DestoryNPC : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (PlayerPrefs.GetInt("ChangeMap") == 1)
        {
            Destroy(gameObject,3);
        }
    }
}
