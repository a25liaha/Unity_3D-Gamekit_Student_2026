using FMOD.Studio;
using FMODUnity;
using NUnit.Framework;
using UnityEngine;
using System.Collections;
using Gamekit3D;
using STOP_MODE = FMOD.Studio.STOP_MODE;

public class AudioManager : MonoBehaviour
{
     public static AudioManager Instance;
     
     private bool inCombat = false;
     public EventReference combatRef;
     private static EventInstance combatInstance;
     private Coroutine combatCoroutine;
     
     
     
     public EventReference gameOverStinger;

     public int bossStageValue;
     public string bossParamByName;
     public EventReference bossMusic;
     public EventInstance BossMusicInstance;
     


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
     
        // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        combatInstance = RuntimeManager.CreateInstance(combatRef);
        BossMusicInstance = RuntimeManager.CreateInstance(bossMusic);
    }

    
        
    

    // Update is called once per frame
    void Update()
    {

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

    public void PlayBoss()
    {
        BossMusicInstance.start();
        //play boss music variable
    }

    public void IncrementBossStage()
    {
        bossStageValue++;
        BossMusicInstance.setParameterByName(bossParamByName, bossStageValue);
    }
    
    //public void ResetBossStageValue
    
    
    
    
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
