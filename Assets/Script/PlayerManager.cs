using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerManager : MonoBehaviour
{

    [SerializeField]
    private Transform player;

    private static PlayerManager instance;


    private void Awake()
    {
        instance = this;
    }


    public static Vector2 Position
    {
        get { return instance.player.position; }
    }


}
