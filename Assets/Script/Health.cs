using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class Health : MonoBehaviour
{

    [SerializeField]
    private int health;

    [SerializeField]
    private UnityEvent<int> healthChanged;
         

    public int Value {
        get { return health; }
    }


    public void HurtObject(int damage) {
        health -= damage;

        healthChanged.Invoke(health);

    }


}
