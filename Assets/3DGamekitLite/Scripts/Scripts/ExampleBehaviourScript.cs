using System;
using UnityEngine;
using System.Collections;

public class ExampleBehaviorScript : MonoBehaviour
{
    private void Update()
    
    //Input.GetKeyDown syftar på en tangent. GetComponent gör att vi kommer åt en särskild komponent i Unity (Renderer)
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
          GetComponent<Renderer> ().material.color = Color.red;  
        }

        if (Input.GetKeyDown(KeyCode.G))
        {
            GetComponent<Renderer>().material.color = Color.green;
        }

        if (Input.GetKeyDown(KeyCode.B))
        {
            GetComponent<Renderer>().material.color = Color.blue;
            
        }
      
    }
}