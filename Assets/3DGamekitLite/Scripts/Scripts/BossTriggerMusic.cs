using UnityEngine;
using FMOD.Studio;
using FMOD.Studio;

public class BossTriggerMusic : MonoBehaviour
{
   
    public void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        {
            AudioManager.instance.PlayBoss();
        }
    }
        
    
}
