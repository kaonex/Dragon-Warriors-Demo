using System.Collections;
using System.Collections.Generic;
using Timers;
using UnityEngine;

public class EnemyCretor : MonoBehaviour
{

    [SerializeField]
    private GameObject EnemyPrefab;

    [SerializeField]
    private Transform playerTransform;

    [SerializeField]
    private Collider2D Ground;

    [SerializeField]
    private float interval = 3;

    private Bounds groundBounds;

    public float minDistanceFromPlayer = 3.0f; 
    public float maxDistanceFromPlayer = 5.0f;

    private List<GameObject> Enemys = new List<GameObject>();

    void Start() {
        groundBounds = Ground.bounds;
        //CreateEnemy();
    }


    private void Awake()
    {
        TimersManager.SetLoopableTimer(this, interval, CreateEnemy);
    }




    private void CreateEnemy() { 
    
        //生成随机整数
        int randomNumber = Random.Range(1, 5);
        for (int i = 0; i < randomNumber; i++) {
            SpawnEnemy();
        }

        Enemys.Clear();
    
    }


    void SpawnEnemy()
    {
        Vector3 spawnPosition = GetValidPosition();
        if (spawnPosition != Vector3.zero)
        {
            Quaternion spawnRotation = Quaternion.Euler(0, 0, 90);
            // 实例化Coin
            GameObject newCoin = Instantiate(EnemyPrefab, spawnPosition, spawnRotation);


            Enemys.Add(newCoin);
        }
    }

    Vector2 GetValidPosition()
    {
        int maxAttempts = 50; // 最大尝试次数

        for (int i = 0; i < maxAttempts; i++)
        {
            // 在地板范围内随机生成位置
            Vector3 randomPosition = new Vector3(
                Random.Range(groundBounds.min.x, groundBounds.max.x),
                Random.Range(groundBounds.min.y, groundBounds.max.y),
                0f
            );

            // 检查是否与玩家距离足够远
            if (playerTransform != null)
            {
                float distanceToPlayer = Vector3.Distance(randomPosition, playerTransform.position);
                if (distanceToPlayer < minDistanceFromPlayer)
                {
                    Debug.Log("距离太近，重新生成");
                    continue; // 距离太近，重新生成
                }
                else if (distanceToPlayer > maxDistanceFromPlayer)
                {
                    Debug.Log("距离太远，重新生成");
                    continue; // 距离太远，重新生成
                }
            }

            // 检查是否与其他Coin重叠（可选）
            if (IsPositionValid(randomPosition))
            {
                return randomPosition;
            }
        }

        // 如果多次尝试都失败，返回默认位置
        Debug.LogWarning("无法找到合适的生成位置");
        return GetFallbackPosition();
    }


    bool IsPositionValid(Vector3 position)
    {
        // 检查与现有Coin的距离
        foreach (GameObject coin in Enemys)
        {
            if (coin != null)
            {
                float distance = Vector3.Distance(position, coin.transform.position);
                if (distance < 1f) // Coin之间至少间隔1个单位
                {
                    return false;
                }
            }
        }
        return true;
    }



    Vector3 GetFallbackPosition()
    {
        if (playerTransform != null)
        {
            // 在玩家周围找一个位置
            Vector3 offset = new Vector3(Random.Range(-5f, 5f),  Random.Range(-5f, 5f) , 0);
            Vector3 fallbackPosition = playerTransform.position + offset;
            //fallbackPosition.y = groundBounds.max.y + spawnHeightOffset;
            fallbackPosition.z = 0;  

            // 确保在地板范围内
            fallbackPosition.x = Mathf.Clamp(fallbackPosition.x, groundBounds.min.x, groundBounds.max.x);
            fallbackPosition.y = Mathf.Clamp(fallbackPosition.y, groundBounds.min.y, groundBounds.max.y);

            return fallbackPosition;
        }

        return Vector3.zero;
    }

}
