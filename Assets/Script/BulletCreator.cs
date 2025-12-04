using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Timers;

public class BulletCreator : MonoBehaviour
{

    [SerializeField]
    private GameObject bulletPrefab;

    [SerializeField]
    private Transform player;

    public void createBullet() {
        Instantiate(bulletPrefab , player.position , Quaternion.identity);
    
    }



}
