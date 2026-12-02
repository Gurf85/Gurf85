using UnityEngine;
using FMOD.Studio;
using FMODUnity;

public class ParameterTrigger : MonoBehaviour
{
    private EventInstance parameterInstance;

    public EventReference ParameterRef;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        {
            RuntimeManager.StudioSystem.setParameterByName("Combat", 1f);
            parameterInstance.setParameterByName("Combat", 1f);
        }
    }

}
 
   
