using UnityEngine;

public class DancerController : MonoBehaviour
{
    // Reference to animator
    private Animator animator;
    
    // Character's name (for UI display)
    public string characterName = "Dancer";
    
    // Names of dance moves (set in Inspector)
    public string dance1Name = "Dance1";
    public string dance2Name = "Dance2";
    public string dance3Name = "Dance3";
    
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
    Debug.Log(characterName + " SetIdle() called"); // ADD
    
    if (animator == null)
    {
        Debug.LogError(characterName + " - Animator is NULL!"); // ADD
        return;
    }
    
    animator.SetInteger("danceMove", 0);
    Debug.Log(characterName + " - Set danceMove to 0"); // ADD
    
    StopSound();
}
    
    // Play specific dance move
    public void PlayDance(int danceNumber)
{
    Debug.Log(characterName + " PlayDance() received: " + danceNumber); // ADD
    
    if (animator == null)
    {
        Debug.LogError(characterName + " - Animator is NULL!"); // ADD
        return;
    }
    
    Debug.Log(characterName + " - Setting danceMove to: " + danceNumber); // ADD
    animator.SetInteger("danceMove", danceNumber);
    
    // Check what value animator actually has
    int actualValue = animator.GetInteger("danceMove"); // ADD
    Debug.Log(characterName + " - Animator danceMove is now: " + actualValue); // ADD
    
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