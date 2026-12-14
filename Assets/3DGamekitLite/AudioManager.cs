using FMOD.Studio;
using FMODUnity;
using NUnit.Framework;
using UnityEngine;
using System.Collections;
using STOP_MODE = FMOD.Studio.STOP_MODE;

public class AudioManager : MonoBehaviour
{
     public static AudioManager Instance;
     
     private bool inCombat = false;
     public EventReference combatRef;
     private static EventInstance combatInstance;
     
     private Coroutine combatCoroutine;
     public EventReference gameOverStinger;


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
        //Debug.Log(myNumber);
        combatInstance = RuntimeManager.CreateInstance(combatRef);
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
        //Debug.Log(myNumber);
    }

    public void Combat()
    {
        if (inCombat == false)
        {
           inCombat = true;
           combatInstance.start();
           combatCoroutine = StartCoroutine(CombatCoroutine());
        }
        else
        {
            StopCoroutine(combatCoroutine);
            combatCoroutine = StartCoroutine(CombatCoroutine());
        }
        
    }

    private IEnumerator CombatCoroutine()
    {
        yield return new WaitForSeconds(3f);
        combatInstance.stop(STOP_MODE.ALLOWFADEOUT);
        inCombat = false;
    }

    public void PlayGameOverStinger()
    {
        RuntimeManager.PlayOneShot(gameOverStinger);
    }
    
    private PLAYBACK_STATE GetPlaybackState(EventInstance ourEvent)
    {
        ourEvent.getPlaybackState(out PLAYBACK_STATE state);
        return state;
    }
    
    public void PrintDebugMessage(string message)
    {
        Debug.Log(message + "from" + gameObject.name);
    }

    public void PlaySound(string soundName)
    {
        Debug.Log(soundName);
    }
}
