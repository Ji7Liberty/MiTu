using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerUIMove : MonoBehaviour
{
    public float speed;

    private Animator animator;

    private Vector2 move;
    private Vector2 lookDir = new Vector2(0, -1);
    private void Start()
    {
        animator = GetComponent<Animator>();
        DontDestroyOnLoad(gameObject);
    }


    private void Update()
    {
        PlayerMove();
    }

    public void PlayerMove()
    {
        float horizontal = Input.GetAxisRaw("Horizontal");
        move = new Vector2(horizontal, 0);
        if (!Mathf.Approximately(move.x, 0.0f) || !Mathf.Approximately(move.y, 0.0f))
        {
            lookDir.Set(move.x,move.y);
            lookDir.Normalize();
        }
        animator.SetFloat("LookX",lookDir.x);
        animator.SetFloat("LookY",lookDir.y);
        animator.SetFloat("Speed",move.magnitude);
       transform.Translate(move*speed);
    }
}
