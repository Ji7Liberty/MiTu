using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMoveControl : MonoBehaviour
{
    public enum PlayerState
    {
        Happy,
        Distressed
    }
    public float speed;

    [SerializeField]
    private Animator animator1;
    private Vector2 move;
    private Vector2 lookDir = new Vector2(0, -1);

    private Rigidbody2D rb;
    public PlayerState playerState = PlayerState.Distressed;
    //public AnimatorController state1;
    //public AnimatorController state2;
    private MapController _map;
    private void Start()
    {
        animator1 = GetComponent<Animator>();
        rb=GetComponent<Rigidbody2D>();
        _map = GameObject.Find("MapControl").GetComponent<MapController>();
        //animator.runtimeAnimatorController = state2;
        DontDestroyOnLoad(gameObject);
    }


    private void Update()
    {
        AnimatorChange();
        //ChangeState();
        PlayerMove();
    }

    public void PlayerMove()
    {
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");
        move = new Vector2(horizontal, vertical);
        if (!Mathf.Approximately(move.x, 0.0f) || !Mathf.Approximately(move.y, 0.0f))
        {
            lookDir.Set(move.x,move.y);
            lookDir.Normalize();
        }
        animator1.SetFloat("LookX",lookDir.x);
        animator1.SetFloat("LookY",lookDir.y);
        animator1.SetFloat("Speed",move.magnitude);
        rb.velocity = move * speed;
    }

   
    public void AnimatorChange()
    {
        if (PlayerPrefs.GetInt("ChangeMap")==1)
        {
            //animator.runtimeAnimatorController = state1;
            animator1.SetInteger("map",1);
            Debug.Log("change"+animator1.GetInteger("map"));
        }

        if (PlayerPrefs.GetInt("ChangeMap")==0)
        {
            //animator.runtimeAnimatorController = state2;
            animator1.SetInteger("map",0);
            Debug.Log("change1"+animator1.GetInteger("map"));
        }
    }
}
