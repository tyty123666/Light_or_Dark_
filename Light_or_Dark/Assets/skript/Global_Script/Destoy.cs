using UnityEngine;

public class Destoy : MonoBehaviour
{
public float time_destoy;

    // Update is called once per frame
    void Update()
    {
         Destroy(gameObject, time_destoy);
    }
}
