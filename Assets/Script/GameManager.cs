using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    [SerializeField]
    private GameObject StopUI;

    [SerializeField]
    private AudioSource AudioSource;

    [SerializeField]
    private Text ScoreText;

    private static int SumScore = 0;
    private static GameManager instance;


    private static bool GameIsPaused = false;


    public void Restart() {

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        Time.timeScale = 1;
        GameIsPaused = false;
    }

    public void Stop() { 
        Time.timeScale = 0;
        GameIsPaused = true;
        AudioSource.Pause();
    }


    public void Exit() { 
        Application.Quit(); 
    }

    public void GameStart()
    {
      SceneManager.LoadScene(1);
        Time.timeScale = 1;
        GameIsPaused = false;
    }


    public void ReturnTitle() {
        SceneManager.LoadScene(0);
        Time.timeScale = 1;
    }


    public void BackToGame() {
        Time.timeScale = 1;
        GameIsPaused = false;
        AudioSource.UnPause();
    }


    public void Pause() {
        if (GameIsPaused) {
            BackToGame();

            StopUI.SetActive(false); 

        }else{ 
            Stop();
            StopUI.SetActive(true);
        }
    }



    public static void UpdateScore(int Score) {
        SumScore += Score;
        instance.ScoreText.text = "Score:" + SumScore;
    }


    private void Awake()
    {
        instance = this;
        SumScore = 0;
        instance.ScoreText.text = "Score:" + SumScore;
    }


    public int getScore() { 
        return SumScore;
    }


}
