using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public bool gameOver;

    public int score;

    public Text scoreText;

    private void Awake()
    {
        if (instance == null)
            instance = this;
    }
    void Start()
    {
        gameOver = false;
        score = 0;
    }

    private void Update()
    {
        if(gameOver == true)
        {
            CancelInvoke("IncrementScore");
        }    
    }

    public void StartGame()
    {
        InvokeRepeating("IncrementScore", 0f, 0.5f);
    }
    void IncrementScore()
    {
        score++;
        scoreText.text = score.ToString();
    }

    public void PlayAgainButton()
    {
        SceneManager.LoadScene(0);
    }

    public void QuitButton()
    {
        Application.Quit();
    }
}
