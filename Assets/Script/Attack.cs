using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Timers;
using UnityEngine.Events;

public class Attack : MonoBehaviour
{
    [SerializeField]
    private int damage = 1;

    [SerializeField]
    private string targetTag = "";

    private bool canAttack = true;

    private int canAttackTimeCold = 1;

    [SerializeField]
    private UnityEvent attack;


    private void OnTriggerEnter2D(Collider2D collision)
    {
        getDamage(collision);
    }


    private void OnTriggerStay2D(Collider2D collision)
    {
        getDamage(collision);
    }


    private void ReturnAttack() {
        canAttack = true;
    }


    private void getDamage(Collider2D collision) {
        if (!canAttack) return;
        if (collision.CompareTag(targetTag))
        {
            var damageable = collision.GetComponent<Damageable>();

            damageable.getDamage(damage);
            TimersManager.SetTimer(this, canAttackTimeCold, ReturnAttack);
            canAttack = false;
            attack.Invoke();
        }

    }

}
