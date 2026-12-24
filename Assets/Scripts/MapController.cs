using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Input = UnityEngine.Windows.Input;

public class MapController : MonoBehaviour
{
    public enum MapState
    {
        Sunny,
        Deserted
    }
    public GameObject sunny;
    public GameObject deserted;
    [SerializeField] private float timer;
    public MapState mapState = MapState.Deserted;
    public bool isChangeMapsSate=false;
    private void Awake()
    {
        sunny = GameObject.Find("Environment/Qing");
        deserted = GameObject.Find("Environment/Yin");
        if (PlayerPrefs.GetInt("ChangeMap") == 1)
        {
            sunny.gameObject.SetActive(true);
            deserted.gameObject.SetActive(false);
        }
        if (PlayerPrefs.GetInt("ChangeMap") == 0)
        {
            sunny.gameObject.SetActive(false);
            deserted.gameObject.SetActive(true);
        }
    }

    void Start()
    {
        Debug.Log(sunny.transform.name);
        Debug.Log(deserted.transform.name);
    }

    // Update is called once per frame
    void Update()
    {
        if (PlayerPrefs.GetInt("ChangeMap") == 1)
        {
            mapState = MapState.Sunny;
            MapCon();
        }

        if (PlayerPrefs.GetInt("ChangeMap") == 0)
        {
            mapState = MapState.Deserted;
            MapCon();
        }
        //if (isChangeMapsSate)
       // {
           
        //}
    }
    
    public void MapCon()
    {
        if (mapState == MapState.Sunny)
        {
            sunny.gameObject.SetActive(true);
            deserted.gameObject.SetActive(false);
        }

        if (mapState == MapState.Deserted)
        {
            sunny.gameObject.SetActive(false);
            deserted.gameObject.SetActive(true);
        }
    }
}
