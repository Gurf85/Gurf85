using System;
using FMOD.Studio;
using FMODUnity;
using Mono.Cecil;
using UnityEngine;

public class TriggerMusicScript : MonoBehaviour
{

    //public EventReference eventRef;
    private EventInstance eventInstance;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
        
    {
        eventInstance = RuntimeManager.CreateInstance(path: "eventRef");
        eventInstance.start();

    }
    
    

    private void OnTriggerEnter(Collider other)
    {
        
        //Paus the current event
        eventInstance.setPaused(true);
    }

    
}
