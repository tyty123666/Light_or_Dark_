using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class Charester_Controller : MonoBehaviour
{
    Rigidbody2D rb;
    Animator an;
    public float speed;
           
    Animator anim;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        an = GetComponent<Animator>();
    }
    void Update()
    {
        Flip();
    
        rb.linearVelocity = new Vector2(Input.GetAxis("Horizontal") * speed, rb.linearVelocity.y);

        an.SetFloat("VectorX", rb.linearVelocity.x);
        an.SetFloat("jampY", rb.linearVelocity.y);

    }
    void Flip()
    {
        if (Input.GetAxis("Horizontal") > 0)
        transform.localRotation = Quaternion.Euler(0, 0, 0);
        if (Input.GetAxis("Horizontal") < 0)
        transform.localRotation = Quaternion.Euler(0, 180, 0);
    }
  
}
    