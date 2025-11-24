//Bullet.cs
using UnityEngine;

public class Bullet : MonoBehaviour
{
        public float timeDestroy = 0.5f;
    public float speed = 3f;
    public Rigidbody2D rb;
    public float i;


    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        Vector3 diference = Camera.main.ScreenToWorldPoint(Input.mousePosition) - transform.position;
        float rotateZ = Mathf.Atan2(diference.y, diference.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, rotateZ -= 90);

        rb.linearVelocity = transform.up * speed;
        Destroy(this.gameObject, timeDestroy);
        Destroy(gameObject, 40f);
    }
    
  void OnTriggerEnter2D(Collider2D collider)
    {
        if(collider.gameObject.name != "collider_player")
        {
            Destroy(gameObject);
        }
    }


}
