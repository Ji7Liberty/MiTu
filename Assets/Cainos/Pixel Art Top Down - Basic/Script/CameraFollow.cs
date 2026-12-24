using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


    //let camera follow target
    public class CameraFollow : MonoBehaviour
    {
        public GameManage gameMange;
        public Transform target;
        public float lerpSpeed = 1.0f;

        private Vector3 offset;

        private Vector3 targetPos;

        private void Awake()
        {
            
        }

        private void Start()
        {
            
            gameMange = GameObject.Find("GameManage").GetComponent<GameManage>();
            transform.position = gameMange.player.transform.position + new Vector3(0, 0, -24);
            target = gameMange.player.transform;
            if (target == null) return;
            
            offset = transform.position - target.position;
        }

        private void Update()
        {
            if (target == null) return;
            
            targetPos = target.position + offset;
            transform.position = Vector3.Lerp(transform.position, targetPos, lerpSpeed * Time.deltaTime);
        }

    }

