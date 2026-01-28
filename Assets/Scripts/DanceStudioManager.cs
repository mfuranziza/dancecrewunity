using UnityEngine;
using TMPro;

public class DanceStudioManager : MonoBehaviour
{
    // Singleton
    public static DanceStudioManager Instance;
    
    // Character references
    public DancerController character1;
    public DancerController character2;
    public DancerController character3;
    
    // Currently selected character
    private DancerController currentCharacter;
    
    // UI Text references (to show dance names)
    public TextMeshProUGUI dance1ButtonText;
    public TextMeshProUGUI dance2ButtonText;
    public TextMeshProUGUI dance3ButtonText;
    public TextMeshProUGUI characterNameText;
    
    // Background music
    public AudioSource backgroundMusic;
    
    void Awake()
    {
        // Singleton setup
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }
    
    void Start()
    {
        // Select first character by default
        SelectCharacter(character1);
        
        // Start background music
        if (backgroundMusic != null)
            backgroundMusic.Play();
    }
    
    // Select a character
    public void SelectCharacter(DancerController character)
    {
        // Stop current character's animation
        if (currentCharacter != null)
        {
            currentCharacter.SetIdle();
        }
        
        // Set new current character
        currentCharacter = character;
        
        // Update UI to show this character's dance names
        UpdateDanceButtonLabels();
        
        // Show character name
        if (characterNameText != null)
        {
            characterNameText.text = "Dancing: " + character.characterName;
        }
        
        Debug.Log("Selected: " + character.characterName);
    }
    
    // Update button labels to show current character's moves
    void UpdateDanceButtonLabels()
    {
        if (currentCharacter != null)
        {
            if (dance1ButtonText != null)
                dance1ButtonText.text = currentCharacter.GetDanceName(1);
            
            if (dance2ButtonText != null)
                dance2ButtonText.text = currentCharacter.GetDanceName(2);
            
            if (dance3ButtonText != null)
                dance3ButtonText.text = currentCharacter.GetDanceName(3);
        }
    }
    
    // Button functions - Select characters
    public void SelectChar1() { SelectCharacter(character1); }
    public void SelectChar2() { SelectCharacter(character2); }
    public void SelectChar3() { SelectCharacter(character3); }
    
    // Button functions - Trigger dances
    public void PlayIdle()
    {
        if (currentCharacter != null)
            currentCharacter.SetIdle();
    }
    
    public void PlayDance1()
    {
        Debug.Log("PlayDance1 called!");
        if (currentCharacter != null)
            currentCharacter.PlayDance(1);
    }
    
    public void PlayDance2()
    {
        Debug.Log("PlayDance2 called!");
        if (currentCharacter != null)
            currentCharacter.PlayDance(2);
    }
    
    public void PlayDance3()
    {
        Debug.Log("PlayDance3 called!");
        if (currentCharacter != null)
            currentCharacter.PlayDance(3);
    }
    
    // Keyboard controls
    void Update()
    {
        // Number keys 1-3: Select character
        if (Input.GetKeyDown(KeyCode.Alpha1))
            SelectChar1();
        if (Input.GetKeyDown(KeyCode.Alpha2))
            SelectChar2();
        if (Input.GetKeyDown(KeyCode.Alpha3))
            SelectChar3();
        
        // Q, W, E, R: Trigger moves
        if (Input.GetKeyDown(KeyCode.Q))
            PlayIdle();
        if (Input.GetKeyDown(KeyCode.W))
            PlayDance1();
        if (Input.GetKeyDown(KeyCode.E))
            PlayDance2();
        if (Input.GetKeyDown(KeyCode.R))
            PlayDance3();
    }
}