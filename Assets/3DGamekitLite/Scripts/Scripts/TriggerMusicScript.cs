using UnityEngine;
using FMOD.Studio;
using FMODUnity;



public class TriggerMusicScript : MonoBehaviour
{
// EventRefence syftar på ett event i Fmod
    public EventReference eventRef;
    private EventInstance eventInstance;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
        
    {
        eventInstance = RuntimeManager.CreateInstance(path: "eventRef");
        eventInstance.start();
    }

    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        { 
            RuntimeManager.PlayOneShotAttached(eventRef, gameObject);
        }
    }
    



    
}
