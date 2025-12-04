using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class BulletMove : MonoBehaviour
{

    [SerializeField]
    private Rigidbody2D bulletRd;

    [SerializeField]
    private float speed = 5;

    private Vector2 bulletDirection;

    [SerializeField] 
    private float destroyTime = 3.0f;


    private GameObject checkEnemy() {

        var results = new Collider2D[5];

        Physics2D.OverlapCircleNonAlloc(transform.position, 10, results);

        foreach (var result in results) {

            if (result!= null && result.CompareTag("Enemy")) {
                return result.gameObject;
            }
        
        }


        return null;

    }


    private void Awake()
    {
        var enemy = checkEnemy();

        if (enemy == null)
            bulletDirection = MoveDirection(null);
        else
            bulletDirection = MoveDirection(enemy.transform);

        transform.rotation = Quaternion.LookRotation(Vector3.forward, bulletDirection);

    }


    private Vector2 MoveDirection(Transform target) {

        var direction = new Vector2(1, 0);

        if (target != null) {

            direction = target.position - transform.position;
            direction.Normalize();
        }


        return direction;
    }

    private void FixedUpdate()
    {
        var targetPostion = (Vector2) transform.position + bulletDirection;

        bulletRd.DOMove(targetPostion, speed).SetSpeedBased();
    }


    private void OnEnable()
    {
        // 在指定时间后销毁游戏对象
        Destroy(gameObject, destroyTime);
    }

}
