using UnityEngine;

public class AudioManagerSpawner : MonoBehaviour
{
    public GameObject audioManagerPrefab;

    void Start()
    {

        if (audioManagerPrefab == null)
        {
            GameObject audioManager = Instantiate(audioManagerPrefab);
            Destroy(this.gameObject);   
        }
             
    }
}
