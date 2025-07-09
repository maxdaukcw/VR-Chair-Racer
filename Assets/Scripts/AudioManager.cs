using UnityEngine;

public static class AudioManager
{
    // Audio Logic
    static AudioClip[] audioClips; // 0: default, 1: UIButton, 2: KeyboardKey, 3:ControllerButton, 4:Accelerator, 5:Respawn
    static AudioSource audioSource;
    static bool isAudioSourceSet = false;

    static void SelectAndPlayAudioClip(int index)
    {
        if (isAudioSourceSet)
        {
            if ((index < audioClips.Length) && (audioClips[index] != null))
            {
                audioSource.clip = audioClips[index];
            }
            else
            {
                audioSource.clip = audioClips[0];
            }
            audioSource.Play();
        }
    }

    public static void SetAudioSource(AudioSource source, AudioClip[] clips)
    {
        audioSource = source;
        audioClips = clips;
        isAudioSourceSet = true;
    }

    public static void PlayButtonClickSound()
    {
        SelectAndPlayAudioClip(1);
    }

    public static void PlayKeyboardClickSound()
    {
        SelectAndPlayAudioClip(2);
    }

    public static void PlayControllerButtonPressedSound()
    {
        SelectAndPlayAudioClip(3);
    }

    public static void PlayAcceleratorSound()
    {
        SelectAndPlayAudioClip(4);
    }

    public static void PlayRespawnSound()
    {
        SelectAndPlayAudioClip(5);
    }
}
