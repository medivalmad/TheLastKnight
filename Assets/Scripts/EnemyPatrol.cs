using UnityEngine;

public class EnemyPatrol : MonoBehaviour
{
    public float speed = 2f;
    public float patrolDistance = 2f;

    private Vector2 startPosition;
    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        startPosition = rb.position;
    }

    void FixedUpdate()
    {
        float x = startPosition.x +
            Mathf.PingPong(Time.time * speed,
            patrolDistance * 2) - patrolDistance;

        rb.MovePosition(new Vector2(x, startPosition.y));
    }
}