using UnityEngine;


public enum SoundType
{
    Click, 
    Success,
    Failure,
    Fall,
    Error

}

// This class manages the audio in the game, allowing for different sound effects to be played based on player actions or game events.
// It uses an AudioSource component to play the sounds, and it has a method to play aclick sound when the player interacts with a button.
public class AudioManager : MonoBehaviour
{
    public AudioSource audioSource; 
    public AudioClip clickSound;
    public AudioClip tapeSound;
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    // Sound is played when the player clicks a button     
    public void PlayClick()
    {
        audioSource.PlayOneShot(clickSound);
    }
}
