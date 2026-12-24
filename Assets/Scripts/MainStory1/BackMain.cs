using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public class BackMain : MonoBehaviour
{
    private Button back;
    // Start is called before the first frame update
    void Start()
    {
        back = GetComponent<Button>();
        back.onClick.AddListener(Back);
    }

    private void Back()
    {
        
        SceneManager.LoadScene("Main");
    }
}
