using UnityEngine;

public class ws2 : MonoBehaviour
{
   public enum ElementalPower
   {
       None,
       Fire,
       Water,
       Earth
       
   }
   
   [System.Serializable]
   public struct CharacterInformation
   {
       public string name;
       public ElementalPower elementalPower;
       public float speed;
       public int health;
       public float isAlive;
       public int damagePower;
   }

   public ElementalPower elementKraft;
   public CharacterInformation characterInformation;

   public int highScores;
   
   
   private void Start()
   {
       Debug.Log(elementKraft);
       
       Debug.Log(characterInformation.name);
        
       Debug.Log(highScores);

    
       
       if (elementKraft == ElementalPower.Fire)
       {
           Debug.Log("Burn Baby Burn!!");
       }


    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
