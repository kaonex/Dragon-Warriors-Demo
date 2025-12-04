using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class Damageable : MonoBehaviour
{
    [SerializeField]
    private Health health;

    [SerializeField]
    private SpriteRenderer spriteRenderer;

    [SerializeField]
    private UnityEvent getDamageEvent;


    [SerializeField]
    private Color defaultColor;

    public void getDamage(int damage) { 
        health.HurtObject(damage);

        spriteRenderer.DOColor(Color.red, 0.2f)
            .SetLoops(2, LoopType.Yoyo)
            .ChangeStartValue(defaultColor);

        getDamageEvent.Invoke();
    }


    private void Awake()
    {
        defaultColor = spriteRenderer.color;
    }

}
