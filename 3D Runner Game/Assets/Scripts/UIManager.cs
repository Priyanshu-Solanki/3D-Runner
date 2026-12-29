using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public GameObject gameOverScreen;
    public GameObject gameOverAd;

    public GameObject gameScreen;
    public GameObject gameScreenAd;

    public Text scoreText;
    void Update()
    {
        if(GameManager.instance.gameOver == true)
        {
            gameScreen.SetActive(false);
            gameOverScreen.SetActive(true);
            gameOverAd.SetActive(true);
            gameScreenAd.SetActive(true);
            scoreText.text = GameManager.instance.score.ToString();
        }
    }
}
