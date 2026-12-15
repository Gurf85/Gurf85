using UnityEngine;
using FMOD.Studio;
using FMODUnity;



public class TriggerMusicOutdoor : MonoBehaviour
{
// EventRefence syftar på ett event i Fmod
    public EventReference eventRef;
    private EventInstance eventInstance;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
        
    {
       /* eventInstance = RuntimeManager.CreateInstance(eventRef);
        eventInstance.start();
        
        eventInstance.getPlaybackState(out PLAYBACK_STATE state);

        if (state == PLAYBACK_STATE.PLAYING)
        {
            eventInstance.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
            
        } */
    }

    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        { 
           
            AudioManager.instance.Outdoor();
        }
    }
    



    
}

