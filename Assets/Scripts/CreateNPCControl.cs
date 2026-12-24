using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CreateNPCControl : MonoBehaviour
{
    [SerializeField] private List<GameObject> _npc;
    
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void CreateNPC()
    {
        switch (PlayerPrefs.GetInt("NPCId"))
        {
            case 0:
                Instantiate(_npc[0], new Vector3(-40,-16,0), Quaternion.identity);
                break;
            case 1:
                Instantiate(_npc[1], new Vector3(7,28,0), Quaternion.identity);
                break;
            case 2:
                Instantiate(_npc[2], new Vector3(-40,-16,0), Quaternion.identity);
                break;
        }
    }
}
