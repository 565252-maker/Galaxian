using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuScript : MonoBehaviour
{

    public TMPro.TMP_Text highScoreText;

    [HideInInspector] public int highScore;

    

    private void Start()
    {
        highScore = PlayerPrefs.GetInt("HighScore", 0);
       
        AudioManager.instance.StopMusic();
        StartCoroutine(PlayMusic());
    }

    private void Update()
    {
        

        

        highScoreText.text = $"{highScore}";
    }

    public void PlayGame()
    {
        SceneManager.LoadScene("Game");
        
    }

    private IEnumerator PlayMusic()
    {
        AudioManager.instance.musicSource.loop = false;
        AudioManager.instance.PlayMusic(2);

        while (AudioManager.instance.musicSource.isPlaying)
        {
            yield return null;
        }

        AudioManager.instance.musicSource.loop = true;
        AudioManager.instance.PlayMusic(0);
    }
}
