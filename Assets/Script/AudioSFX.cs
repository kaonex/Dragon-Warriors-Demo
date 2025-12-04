using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioSFX : MonoBehaviour
{

    [SerializeField]
    private AudioSource audioSource;

    [SerializeField]
    private AudioClip gameoverClip;

    [SerializeField]
    private AudioClip bulletClip;

    [SerializeField]
    private AudioClip getDamageClip;


    public void PlayerGameOver() {
        audioSource.PlayOneShot(gameoverClip);
    }

    public void PlayBullet() {
        audioSource.PlayOneShot(bulletClip);
    }

    public void PlayGetDamage()
    {
        audioSource.PlayOneShot(getDamageClip);
    }



}
