using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameOver : MonoBehaviour
{
    private void OnCollisionStay2D(Collision2D collision)
    {
        if (PlayerPrefs.GetInt("ChangeMap") == 1)
        {
            PlayerPrefs.SetInt("IsGameOver",1);
        }
    }
}
