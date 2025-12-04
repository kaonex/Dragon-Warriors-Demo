using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Scoreable : MonoBehaviour
{

    [SerializeField]
    private int mScore = 1;

    public void getScore() {
        GameManager.UpdateScore(mScore);
        LevelManager.checkIsLevelUp ();
    }

}
