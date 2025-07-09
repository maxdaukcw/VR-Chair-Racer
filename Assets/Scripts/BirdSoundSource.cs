using UnityEngine;

public class BirdSoundSource : MonoBehaviour
{

    public static BirdSoundSource BirdSoundSourceInstance;
    public AudioClip[] audioClips; // 0: default, 1: UIButton, 2: KeyboardKey, 3:ControllerButton, 4:Accelerator, 5:Respawn
    AudioSource audioSource;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (BirdSoundSourceInstance != null)
        {
            Destroy(this.gameObject);
        }
        else
        {
            BirdSoundSourceInstance = this;
            DontDestroyOnLoad(this.gameObject);

            audioSource = GetComponent<AudioSource>();
            AudioManager.SetAudioSource(audioSource, audioClips);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
