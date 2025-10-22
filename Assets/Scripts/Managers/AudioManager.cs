using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;

    public AudioSource bgmSource;
    public AudioClip peacefulMusic;
    public AudioClip combatMusic;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        PlayPeacefulMusic();
    }

    public void PlayPeacefulMusic()
    {
        if (bgmSource.clip != peacefulMusic)
        {
            Debug.Log("Switching to Peaceful Music");
            bgmSource.clip = peacefulMusic;
            bgmSource.Play();
        }
    }

    public void PlayCombatMusic()
    {
        if (bgmSource.clip != combatMusic)
        {
            Debug.Log("Switching to Combat Music");
            bgmSource.clip = combatMusic;
            bgmSource.Play();
        }
    }
}
