using System.Collections;
using System.Collections.Generic;
using Timers;
using UnityEngine;
using UnityEngine.Events;

public class BulletMissile : MonoBehaviour
{

    [SerializeField]
    private BulletCreator creator;

    [SerializeField]
    private UnityEvent shotBullet;


    [SerializeField]
    private float CooldownTime = 1.0f;


    public float GetCooldownTime() {
        return CooldownTime;
    }
    public void SetCooldownTime(float _cooldownTime) {
        this.CooldownTime = _cooldownTime;
    }


    private void createBulletByAuto()
    {
        creator.createBullet();
        shotBullet.Invoke();
    }


    public void UpdteBulletCreate() {
        TimersManager.SetLoopableTimer(this, CooldownTime, createBulletByAuto);
    }


    private void Awake()
    {
        TimersManager.SetLoopableTimer(this, CooldownTime, createBulletByAuto);
    }
}
