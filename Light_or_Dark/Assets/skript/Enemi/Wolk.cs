using UnityEngine;
using System.Collections.Generic; // Добавляем пространство имен System.Collections.Generic

public class EnemyMovement : MonoBehaviour
{
public float moveSpeed = 2f;
    public float jumpForce = 5f;
    public float obstacleCheckDistance = 1f;
    public float maxObstacleHeight = 1f;
    public LayerMask obstacleLayer;
    public Transform[] waypoints;
    public float detectionRange = 5f;
    public float stopDistance = 2f;
    public float waypointReachThreshold = 0.1f; // Порог достижения точки маршрута

    private Transform player;
    private Rigidbody2D rb;
    private int waypointIndex = 0;
    private bool chasing = false;
    private SpriteRenderer spriteRenderer;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void FixedUpdate()
    {
        float distanceToPlayer = Vector2.Distance(transform.position, player.position);

        // Обновляем состояние преследования
        chasing = distanceToPlayer < detectionRange;

        if (chasing)
        {
            ChasePlayer();
        }
        else
        {
            MoveToWaypoint();
        }

        CheckForObstacle();
        UpdateSpriteFlip();
    }

    void ChasePlayer()
    {
        Vector2 direction = (player.position - transform.position).normalized;
        if (Vector2.Distance(transform.position, player.position) > stopDistance)
        {
            rb.linearVelocity = new Vector2(direction.x * moveSpeed, rb.linearVelocity.y); // Движение к игроку
        }
        else
        {
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y); // Останавливаемся возле игрока
        }
    }

    void MoveToWaypoint()
    {
        if (waypoints.Length == 0) return;

        Vector2 targetPosition = waypoints[waypointIndex].position;
        Vector2 moveDirection = (targetPosition - (Vector2)transform.position).normalized;
        rb.linearVelocity = new Vector2(moveDirection.x * moveSpeed, rb.linearVelocity.y); // Движение к waypoint

        if (Vector2.Distance(transform.position, targetPosition) < waypointReachThreshold)
        {
            waypointIndex = (waypointIndex + 1) % waypoints.Length; // Переходим к следующей точке
        }
    }

    void CheckForObstacle()
    {
        RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.right * transform.localScale.x, obstacleCheckDistance, obstacleLayer);
        if (hit.collider != null && hit.collider.bounds.size.y <= maxObstacleHeight)
        {
            Jump();
        }
                RaycastHit2D hit_1 = Physics2D.Raycast(transform.position, Vector2.left * transform.localScale.x, obstacleCheckDistance, obstacleLayer);
        if (hit_1.collider != null && hit_1.collider.bounds.size.y <= maxObstacleHeight)
        {
            Jump();
        }
    }

    void Jump()
    {
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
    }

    void UpdateSpriteFlip()
    {
        if (rb.linearVelocity.x > 0.01f)
        {
            spriteRenderer.flipX = false;
        }
        else if (rb.linearVelocity.x < -0.01f)
        {
            spriteRenderer.flipX = true;
        }
    }
}