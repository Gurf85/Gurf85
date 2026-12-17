using System.Collections;
using FMODUnity;
using UnityEngine;
using FMOD.Studio;
using STOP_MODE = FMOD.Studio.STOP_MODE;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;
    private bool inCombat = false;
    public string soundName;
    public EventReference combatRef;
    private EventInstance combatInstance;
    private Coroutine combatCoroutine;
    public EventReference indoorRef;
    private EventInstance indoorInstance;
    public EventReference outdoorRef;   
    private EventInstance outdoorInstance;
    private EventInstance combatParameter;
    private EventInstance gameOverInstance;
    public EventReference gameOver;
    private EventInstance bossInstance;
    public EventReference bossRef;
    
    [Header("Boss")]
    public int bossStageValue = 0;
    public string bossParamName;
    
    

    void Awake() 
    {
        if ((instance != null) && (instance != this))
        {
            Destroy(gameObject);
        }    
         else
         {
             instance = this;
             DontDestroyOnLoad(gameObject);
         }
     } 
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created. Skapar en instans utan att referenser körs.
    void Start()
    {
      combatInstance = RuntimeManager.CreateInstance(combatRef); 
      indoorInstance = RuntimeManager.CreateInstance(indoorRef);
      outdoorInstance = RuntimeManager.CreateInstance(outdoorRef);
      gameOverInstance = RuntimeManager.CreateInstance(gameOver);
      bossInstance = RuntimeManager.CreateInstance(bossRef);
      //Indoor();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Combat()
    {
        if (inCombat == false)
        {
            inCombat = true;
            RuntimeManager.StudioSystem.setParameterByName("Combat", 1f);
            combatInstance.setParameterByName("Combat", 1f);
            combatCoroutine = StartCoroutine(CombatCoroutine());
        }
        else
        {
            {
                StopCoroutine(combatCoroutine);
                combatCoroutine = StartCoroutine(CombatCoroutine());
            }
        }
      
    }
    
    private IEnumerator CombatCoroutine()
    {
        yield return new WaitForSeconds(3f);
        //combatInstance.stop(STOP_MODE.ALLOWFADEOUT);
        RuntimeManager.StudioSystem.setParameterByName("Combat", 0f);
        combatInstance.setParameterByName("Combat", 0f);
        inCombat = false;
    }

    public void Indoor()
    {
        Debug.Log("Indoor");
        outdoorInstance.stop(STOP_MODE.ALLOWFADEOUT);
        
        indoorInstance.getPlaybackState(out PLAYBACK_STATE state);
        if (state == PLAYBACK_STATE.STOPPED)
        {
            indoorInstance.start();
        }
      
        //indoorInstance.stop(STOP_MODE.ALLOWFADEOUT);
    }

    public void Outdoor()
    {
        indoorInstance.stop(STOP_MODE.ALLOWFADEOUT);
        

        indoorInstance.getPlaybackState(out PLAYBACK_STATE state);
        if (state == PLAYBACK_STATE.STOPPED)
        {
            outdoorInstance.start();
        }
    }

    public void GameOver()
    {
        RuntimeManager.PlayOneShot(gameOver);

        GameObject boss = GameObject.Find("Grenadier");
        Debug.Log(boss);
    }

    public void PlayBoss()
    {
        //play boss 
        
        bossInstance.getPlaybackState(out PLAYBACK_STATE state);
        if (state == PLAYBACK_STATE.STOPPED)
        {
            bossInstance.start();
        }
    }
    public void IncrementBossStage()
    {
        Debug.Log(bossStageValue);
        bossStageValue++;
        Debug.Log(bossStageValue);
        bossInstance.getPlaybackState(out PLAYBACK_STATE state);
        Debug.Log(state);
        bossInstance.setParameterByName(bossParamName, bossStageValue);

    }
    
    
}
