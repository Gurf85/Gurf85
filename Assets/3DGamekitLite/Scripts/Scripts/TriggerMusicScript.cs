using UnityEngine;
using FMOD.Studio;
using FMODUnity;

public enum ChoosEvent
{
    Indoor,
    Outdoor,
    Boss,
}

public enum EventState
{
    Play,
    Stop,
    SetParameter,
}
public class TriggerMusicScript : MonoBehaviour
{
// EventRefence syftar på ett event i Fmod
    

    public ChoosEvent eventChoice;
    public EventState eventState;
    public int parameterValue;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
        
    {
        /*eventInstance = RuntimeManager.CreateInstance(eventRef);
        //eventInstance.start();
        
        eventInstance.getPlaybackState(out PLAYBACK_STATE state);

        if (state == PLAYBACK_STATE.PLAYING)
        {
            eventInstance.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
        }*/
    }

    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player" && eventChoice == ChoosEvent.Indoor)
        { 
           
            AudioManager.instance.Indoor();
        }
        else if (other.tag == "Player" && eventChoice == ChoosEvent.Outdoor)
        {
            AudioManager.instance.Outdoor();
        }
    }
    



    
}
