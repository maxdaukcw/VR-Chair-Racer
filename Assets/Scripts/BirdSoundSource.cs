using UnityEngine;

public class BirdSoundSource : MonoBehaviour
{

    public static BirdSoundSource BirdSoundSourceInstance;
    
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
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
