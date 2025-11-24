using UnityEngine;

public class Healfing : MonoBehaviour
{
    public static int Xp_Player = 10;
    public GameObject[] Xp_bar;
    
    private bool daed = false;

void Start()
    {
        

    }
    
    void Update()
    {

        
     

        if (Xp_Player > 10)
        {
            Xp_Player = 10;
        }
           if (Xp_Player < 0)
        {
            Xp_Player = 0;
        }


        for (int i = 0; i < Xp_Player; i++)
        {
            // i‑й элемент массива Xp_bar получает состояние из i‑го элемента массива Active
            Xp_bar[i].SetActive(true);
        }

                for (int i = 9; i >= Xp_Player; i--)
        {
            // i‑й элемент массива Xp_bar получает состояние из i‑го элемента массива Active
            Xp_bar[i].SetActive(false);
        }


    
             

        
       
       
    }
}
