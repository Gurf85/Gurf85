using UnityEngine;
using FMOD.Studio;
using FMODUnity;

public enum ChooseEvent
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

    public ChooseEvent eventChoice;
    public EventState eventState;
    public int parameterValue;
    [ParamRef] public string parameterName;
    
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
        if (other.tag == "Player")
        {
            if (eventState == EventState.SetParameter)
            {
                RuntimeManager.StudioSystem.setParameterByName(parameterName, parameterValue);
            }
            else if (eventState == EventState.Play)
            {
                if (eventChoice == ChooseEvent.Indoor)
                {
                    AudioManager.instance.Indoor();
                }
                else if (eventChoice == ChooseEvent.Outdoor)
                    {
                    AudioManager.instance.Outdoor();
                    }
                else if (eventChoice == ChooseEvent.Boss)
                {
                    AudioManager.instance.PlayBoss();
                }
            }
        }
            
        
    }
    



    
}
