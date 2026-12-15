using UnityEngine;
using Gamekit3D;
using FMODUnity;
using FMOD.Studio;
using STOP_MODE = FMOD.Studio.STOP_MODE;


public class AudioTrigger : MonoBehaviour
{
    public EventInstance eventInstance;
    public EventReference eventReference;

    public int musicTheme = 0; 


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
        AudioManager.Instance.PlayMusic(musicTheme);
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

