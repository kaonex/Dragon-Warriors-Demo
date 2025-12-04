using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMove : MonoBehaviour
{
    [SerializeField]
    private Rigidbody2D Playerrd;

    private Vector2 SysInput;

    [SerializeField]
    [Tooltip("移动速度")]
    private float speed = 1.0f;


    public void Move(InputAction.CallbackContext context) {
        SysInput =  context.ReadValue<Vector2>();
    
    }


    private void FixedUpdate()
    {
        var position = (Vector2) transform.position;
        var movePosition = position + SysInput;

        if (position == movePosition) return;

        Playerrd.DOMove(movePosition , speed).SetSpeedBased();
    }

}
