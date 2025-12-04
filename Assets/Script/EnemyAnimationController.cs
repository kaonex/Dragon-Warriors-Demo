using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyAnimationController : MonoBehaviour
{
    [SerializeField]
    private Animator animator;

    [SerializeField]
    private string moveState;

    [SerializeField]
    private string dieState;

    public void Move(Vector2 vector) {

        if (vector.x > 0) {
            transform.rotation = Quaternion.Euler(0, 0, 0);
        }

        if (vector.x < 0) {

            transform.rotation = Quaternion.Euler(0, 180, 0);
        }

        animator.Play(moveState);
    }


    public void Die() {
        animator.Play(dieState);
    }


}
