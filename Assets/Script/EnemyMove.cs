using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class EnemyMove : MonoBehaviour
{

    [SerializeField]
    private Rigidbody2D Enemyrd;


    [SerializeField]
    [Tooltip("敌人移动速度")]
    private float speed_enemy = 1.0f;


    [SerializeField]
    private UnityEvent<Vector2> moveEvent;


    private void FixedUpdate()
    {
        var player_position = PlayerManager.Position;
        var enemy_position = (Vector2)transform.position;

        if (enemy_position == player_position) return;

        var direction = player_position - enemy_position;

        direction.Normalize();

        var movePositon = enemy_position + direction;

        Enemyrd.DOMove(movePositon, speed_enemy).SetSpeedBased();

        moveEvent.Invoke(direction);

    }

}
