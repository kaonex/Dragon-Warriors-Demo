using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAnimationController : MonoBehaviour
{

    [SerializeField]
    private Animator animator;

    [SerializeField]
    private SpriteRenderer spriteRenderer;

    [SerializeField]
    private string walkSatue;

    [SerializeField]
    private string idleSate;

    [SerializeField]
    private string attackState;


    public void Move(InputAction.CallbackContext context) {
        var SysInput = context.ReadValue<Vector2>();
        if (SysInput == Vector2.zero)
        {
            animator.Play(idleSate);
        }
        else {
            animator.Play(walkSatue);
        }


        if (SysInput.x > 0)
        {
            spriteRenderer.flipX = false;
        }
        if (SysInput.x < 0)
        {
            spriteRenderer.flipX = true;
        }

    }


    public void Attack()
    {
        animator.Play(attackState); 
    }


}
