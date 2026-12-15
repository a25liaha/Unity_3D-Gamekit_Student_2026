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
     
     public EventInstance MusicTheme1Instance;
     public EventReference MusicTheme1Reference;
     public EventInstance MusicTheme2Instance;
     public EventReference MusicTheme2Reference;
     
     private bool inCombat = false;
     //public EventReference combatRef;
     //private static EventInstance combatInstance;
     [ParamRef] public string combatParam;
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
         
         MusicTheme1Instance = RuntimeManager.CreateInstance(MusicTheme1Reference);
         MusicTheme2Instance = RuntimeManager.CreateInstance(MusicTheme2Reference);
     }
     
        // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
        //MusicTheme1Instance.start();
        //combatInstance = RuntimeManager.CreateInstance(combatRef);
        BossMusicInstance = RuntimeManager.CreateInstance(bossMusic);
    }

    
        
    

    // Update is called once per frame
    void Update()
    {

    }

    public void PlayMusic(int musicTheme)
    {
        Debug.Log(musicTheme);
        
        //MusicTheme2Instance.start();
        /*if (inCombat = true)
        {
            MusicTheme1Instance.stop(STOP_MODE.ALLOWFADEOUT);
        }*/
    }

    public void Combat()
    {
        if (inCombat == false)
        {
           inCombat = true;
           //EventInstance combatEvent = RuntimeManager.CreateInstance(combatParam);
           RuntimeManager.StudioSystem.setParameterByName(combatParam, 1);
           //combatInstance.start();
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
        //combatInstance.stop(STOP_MODE.ALLOWFADEOUT);
        inCombat = false;
        RuntimeManager.StudioSystem.setParameterByName(combatParam, 0);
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
