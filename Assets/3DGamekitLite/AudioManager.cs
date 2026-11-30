using FMOD.Studio;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
     public static AudioManager Instance;


     void Awake()
     { 
         if ((Instance != null) && (Instance == this))
         {
            Destroy(gameObject);
         }
         else if ((Instance == null) && (Instance != this))
         {
            Instance = this;
            DontDestroyOnLoad(gameObject);
         }
     }

private int myNumber = 7;
    
        
        // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        AddNumberToTotal(1000);
        Debug.Log(myNumber);
        
    }

    // Update is called once per frame
    void Update()
    {
        AddNumberToTotal(12);
        
    }

    private void AddNumberToTotal(int numberToAdd)
    {
        //myNumber = 12;
        myNumber += numberToAdd;
        Debug.Log(myNumber);
    }
    
    private PLAYBACK_STATE GetPlaybackState(EventInstance ourEvent)
    {
        ourEvent.getPlaybackState(out PLAYBACK_STATE state);
        return state;
    }
}
