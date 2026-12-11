using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class UIScript : MonoBehaviour
{
    public PlayerScript player;

    public Sprite life;
    

    int lives;
    int currentLives;

    public GameObject lifePos1, lifePos2,lifePos3;
    public GameObject readyScreen;
    public GameObject gameOver;

    [HideInInspector] public int oneUpScore;
    [HideInInspector] public int highScore;
    [HideInInspector] public int score;

    public TMPro.TMP_Text lifeScore;
    public TMPro.TMP_Text highScoreText;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        oneUpScore = 0;
        score = 0;

        currentLives = 3;

        ReadyScreen(0);
        gameOver.gameObject.SetActive(false);

        highScore = PlayerPrefs.GetInt("HighScore", 0);

        AudioManager.instance.StopMusic();
        AudioManager.instance.musicSource.loop = true;
        AudioManager.instance.PlayMusic(1);
        
    }

    // Update is called once per frame
    void Update()
    {
      
        
        lives = player.lives;
        DisplayLives(lives);
        
        

        if(score > highScore)
        {
            highScore = score;
        }

        if(oneUpScore >= 5000)
        {
            oneUpScore -= 5000;
            player.lives += 1;
        }

        
        lifeScore.text = $"{oneUpScore}";
        highScoreText.text = $"{highScore}";
    }

    void DisplayLives(int _lives)
    {
        if(_lives > currentLives && life != null)
        {
            
            if (currentLives == 0)
            {
                lifePos1.SetActive(true);
               
                currentLives += 1;
            }
            if (currentLives == 1)
            {
                lifePos2.SetActive(true);
                
                currentLives += 1;
            }
            if (currentLives == 2)
            {
                lifePos3.SetActive(true);
                
                currentLives += 1;
            }
            AudioManager.instance.PlaySFX(4);
        }

        if(_lives < currentLives)
        {
           
            if(currentLives == 3)
            {
                lifePos3.SetActive(false);
            }
            if (currentLives == 2)
            {
                lifePos2.SetActive(false);
            }
            if (currentLives == 1)
            {
                lifePos1.SetActive(false);
            }
            currentLives -= 1;
        }
    }

    public void ReadyScreen(int num)
    {
        if(num == 0)
        {
            readyScreen.gameObject.SetActive(false);
        }
        if (num == 1 && lives > 0)
        {
            readyScreen.gameObject.SetActive(true);
        }

        if(lives == 0)
        {
            gameOver.gameObject.SetActive(true);
            if(score > PlayerPrefs.GetInt("HighScore", 0))
            {
                PlayerPrefs.SetInt("HighScore", score);
            }
            
        }
    }

    

    public void Menu()
    {
        SceneManager.LoadScene("Main Menu");
    }
}
