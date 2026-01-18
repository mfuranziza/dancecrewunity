using UnityEngine;

public class CharacterController : MonoBehaviour
{
    // Reference to animator
    private Animator animator;
    
    // Character's name (for UI display)
    public string characterName = "Dancer";
    
    // Names of dance moves (set in Inspector)
    public string dance1Name = "Move 1";
    public string dance2Name = "Move 2";
    public string dance3Name = "Move 3";
    
    // Audio
    private AudioSource audioSource;
    public AudioClip danceSound;
    
    void Start()
    {
        animator = GetComponent<Animator>();
        
        // Add audio source
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.clip = danceSound;
        audioSource.playOnAwake = false;
    }
    
    // Set to idle
    public void SetIdle()
    {
        animator.SetInteger("danceMove", 0);
        StopSound();
    }
    
    // Play specific dance move
    public void PlayDance(int danceNumber)
    {
        // danceNumber: 1, 2, or 3
        animator.SetInteger("danceMove", danceNumber);
        PlaySound();
    }
    
    // Audio methods
    void PlaySound()
    {
        if (audioSource != null && audioSource.clip != null)
        {
            audioSource.Play();
        }
    }
    
    void StopSound()
    {
        if (audioSource != null)
        {
            audioSource.Stop();
        }
    }
    
    // Get dance move names (for UI)
    public string GetDanceName(int danceNumber)
    {
        switch (danceNumber)
        {
            case 1: return dance1Name;
            case 2: return dance2Name;
            case 3: return dance3Name;
            default: return "Idle";
        }
    }
}