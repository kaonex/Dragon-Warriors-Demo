using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    [SerializeField]
    private BulletMissile BulletMissile;

    [SerializeField]
    private GameManager GameManager;

    private static LevelManager instance;

    private void Awake()
    {
        instance = this;
    }


    public static void checkIsLevelUp() {

        var Score = instance.GameManager.getScore();

        var cooldownTime = 1.0f - 0.1f * (Score / 10);

        if (cooldownTime <= 0.1f)
        {
            cooldownTime = 0.1f;
        }

        var orgcooldownTime = instance.BulletMissile.GetCooldownTime();

        if(orgcooldownTime != cooldownTime){
            instance.BulletMissile.SetCooldownTime(cooldownTime);
            instance.BulletMissile.UpdteBulletCreate();
        }



    }



}
