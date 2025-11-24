using UnityEngine;

public class Light_cokol : MonoBehaviour
{

public GameObject Light;
   void OnTriggerExit2D(Collider2D collider)
    {
        
        
             Light.SetActive(false);
        
    }
 
    
   void OnTriggerEnter2D(Collider2D collider)
    {
        
        
             Light.SetActive(true);
        
    }
}
