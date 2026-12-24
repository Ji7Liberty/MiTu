using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Men : MonoBehaviour
{
    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.tag == "Player")
        {
            PlayerPrefs.SetInt("ChangeMap",0);
        }
    }
}
