using UnityEngine;

public class cokol : MonoBehaviour
{
private SpriteRenderer spriteRenderer;

    public GameObject cokol_controller;
    public float swingForce = 10f;
    public float interactionDistance = 2f;
    public float gravityScaleWhileSwinging = 0.5f;
    public float gravityScaleGrounded = 3f; // Гравитация после приземления
    private GameObject rope;
    private GameObject spaunter;
    private HingeJoint2D joint;
    private bool isSwinging = false;
    private Rigidbody2D rb;
    private SpriteRenderer Sp;
    private bool isGrounded = false; // Флаг, показывающий, находится ли игрок на земле
    private Vector2 initialVelocity; 
    public GameObject collider;
    public static bool in_cokol = false;
    

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        Sp = GetComponent<SpriteRenderer>();
        joint = GetComponent<HingeJoint2D>();
        joint.enabled = false;
        spriteRenderer = GetComponent<SpriteRenderer>();
         if (spriteRenderer == null)
        {
            Debug.LogError("SpriteRenderer не найден на этом GameObject!");
            // Отключаем скрипт, чтобы избежать дальнейших ошибок
            enabled = false;
            
            cokol_controller.SetActive(false);
        }
    }

    void Update()
    {
        FindClosestRope();
        cokol_spaun();

        if (rope != null && Input.GetKeyDown(KeyCode.E))
        {
            ToggleSwing();
        }

        if (isSwinging)
        {
            float horizontalInput = Input.GetAxis("Horizontal");
            rb.AddForce(transform.right * horizontalInput * swingForce * Time.deltaTime);
        }
    }

    void ToggleSwing()
    {
        isSwinging = !isSwinging;

        if (isSwinging)
        {
            initialVelocity = rb.linearVelocity;
            joint.enabled = true;
            joint.connectedBody = rope.GetComponent<Rigidbody2D>();
            rb.gravityScale = gravityScaleWhileSwinging;
            collider.SetActive(false);
            cokol_controller.SetActive(true);
            spriteRenderer.enabled = false;
            transform.position = spaunter.transform.position;
            in_cokol = true;
           
           
            
            

        }
        else
        {
            rb.linearVelocity = initialVelocity;
            joint.enabled = false;
            rb.gravityScale = gravityScaleWhileSwinging;  // Ставим гравитацию, как на верёвке, чтобы не было резкого падения
           spriteRenderer.enabled = true;
            collider.SetActive(true);
            cokol_controller.SetActive(false);
            in_cokol = false;
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Ground") // Проверяем, столкнулись ли мы с землей
        {
            isGrounded = true;
            rb.gravityScale = gravityScaleGrounded; // Устанавливаем новую гравитацию
        }
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Ground")
        {
            isGrounded = false;
        }
    }

    //Проверяем дистанцию к верёвке.
    void FindClosestRope() {
        GameObject[] ropes = GameObject.FindGameObjectsWithTag("Rope");
        GameObject closest = null;
        float distance = Mathf.Infinity;
        Vector2 position = transform.position;

        foreach (GameObject potentialTarget in ropes)
        {
            Vector2 diff = (Vector2)potentialTarget.transform.position - position;
            float curDistance = diff.sqrMagnitude;
            if (curDistance < distance)
            {
                closest = potentialTarget;
                distance = curDistance;
            }
        }

        if (closest != null && distance <= interactionDistance * interactionDistance)
        {
            rope = closest;
         
        }
        else
        {
            rope = null;
          
        }
    }

    void cokol_spaun() {
        GameObject[] spaun = GameObject.FindGameObjectsWithTag("Spaun_Cokol");
        GameObject closest = null;
        float distance = Mathf.Infinity;
        Vector2 position = transform.position;

        foreach (GameObject potentialTarget in spaun)
        {
            Vector2 diff = (Vector2)potentialTarget.transform.position - position;
            float curDistance = diff.sqrMagnitude;
            if (curDistance < distance)
            {
                closest = potentialTarget;
                distance = curDistance;
            }
        }

        if (closest != null && distance <= interactionDistance * interactionDistance)
        {
            spaunter = closest;
         
        }
        else
        {
            spaunter = null;
          
        }
    }
}