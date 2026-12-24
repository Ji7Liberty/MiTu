using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ClockItemIcn : MonoBehaviour
{

    public Button _btn;

    [SerializeField]
    private GameObject diagBox;
    void Start()
    {
        _btn = GetComponent<Button>();
        _btn.onClick.AddListener(AddDiag);
    }

    private void AddDiag()
    {
        GameObject go = Instantiate(gameObject, diagBox.transform.position, Quaternion.identity);
        go.transform.parent = diagBox.transform;
    }
}
