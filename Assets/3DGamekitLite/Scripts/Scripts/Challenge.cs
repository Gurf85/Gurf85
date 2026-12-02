using UnityEngine;

public class Challenge : MonoBehaviour
//Private int=variabeltyp, age=variabel
{
    private int age = 10;
    float playerHealth = 100f;

    private string playerName = "Gustav";
    public bool playerIsDead = false;
    private float playerSpeed = 10f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
       AddNumberToTotal(3);
    }
    
    private void AddNumberToTotal(int number)
    {
        playerHealth += number;
        Debug.Log(playerHealth);
    }

    private void TransferValuesToPlayer()
    {
        playerSpeed = playerHealth; 
    }
}



