using System.Diagnostics.Tracing;
using UnityEngine;
using Gamekit3D;
using FMODUnity;
using FMOD.Studio;
using STOP_MODE = FMOD.Studio.STOP_MODE;


public class AudioTrigger : MonoBehaviour
{
    public int musicTheme = 0;
    public int Progressionvalue;
    //public string Progression; 


// Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //eventInstance = RuntimeManager.CreateInstance(eventReference);
        //AudioManager.Instance.MusicTheme1Instance.start();
        //AudioManager.Instance.MusicTheme2Instance.start();
    }

    // Update is called once per frame
    void Update()
    {
        //.setParameterByName("Parameter 1", 1);
    }
    
    private void OnTriggerEnter(Collider other)
    {
        //AudioManager.Instance.PlayMusic(musicTheme);
        if (musicTheme == 0)
        {
            AudioManager.Instance.MusicTheme1Instance.getPlaybackState(out PLAYBACK_STATE state);
            if (state != PLAYBACK_STATE.PLAYING)
            {
                AudioManager.Instance.MusicTheme1Instance.start();
            }
            AudioManager.Instance.MusicTheme1Instance.setParameterByName("Progression", Progressionvalue);
            
            //AudioManager.Instance.MusicTheme1Instance.start();
            //AudioManager.Instance.MusicTheme1Instance.setParameterByName("Progression", 1);
            AudioManager.Instance.MusicTheme2Instance.stop(STOP_MODE.ALLOWFADEOUT);
        }
        else if (musicTheme == 1)
        {
            AudioManager.Instance.MusicTheme2Instance.getPlaybackState(out PLAYBACK_STATE state);
            if (state != PLAYBACK_STATE.PLAYING)
            {
                AudioManager.Instance.MusicTheme2Instance.start();
            }
            //AudioManager.Instance.MusicTheme2Instance.start();
            AudioManager.Instance.MusicTheme1Instance.stop(STOP_MODE.ALLOWFADEOUT);
        }
            
    }
        
        //AudioManager.Instance.MusicTheme1Instance.setParameterByName("Progression", 1);
        //AudioManager.Instance.MusicTheme2Instance.start();

        //Debug.Log("AudioTrigger OnTriggerEnter");
        //eventInstance.start();


        /*if (number == 0)
        {
            eventInstance.stop(STOP_MODE.ALLOWFADEOUT);
            Debug.Log("Stop OnTriggerEnter");
        }
        if (number == 1)
        {
            eventInstance.start();
            Debug.Log("start OnTriggerEnter");
        }*/

    }

