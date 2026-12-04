using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;
    public float musicVol;
    public float sfxVol;

    public AudioClip[] musicClips,sfxClips;
    public AudioSource musicSource, sfxSource; //reference to the audio source component on the game object

    void Awake()
    {
        // if instance is null, store a reference to this instance
        if (instance == null)
        {
            // a reference does not exist, so store it
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            // Another instance of this gameobject has been made so destroy it
            // as we already have one
            Destroy(gameObject);
        }
    }

    public void PlayMusic(int clipNumber)
    {   
        musicSource.clip = musicClips[clipNumber];
        musicSource.Play(); // start clip
    }

    public void StopMusic()
    {
       
        musicSource.Stop(); //stop currently playing clip
    }

    public void PlaySFX(int clipNumber)
    {
        sfxSource.PlayOneShot(sfxClips[clipNumber], 0.7f); // start clip
    }

    public void StopSFX()
    {

        sfxSource.Stop(); //stop currently playing clip
    }



}


