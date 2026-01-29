using UnityEngine;

public class Elevator : MonoBehaviour
{
    public float speed = 2f;
    public float moveDistance = 5f;
    public float waitDuration = 0.5f;
    public bool moveUp = true;

    Vector3 startPosition;
    bool isMoving = false;
    bool hasMoved = false;
    float waitTimer = 0f;

    Transform player;

    void Awake()
    {
        startPosition = transform.position;
    }

    void OnCollisionEnter(Collision collision)
    {
        if (hasMoved) return;

        if (collision.gameObject.CompareTag("Player"))
        {
            player = collision.transform;
            player.SetParent(transform);   // Ride elevator
            isMoving = true;
        }
    }

    void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            collision.transform.SetParent(null);
        }
    }

    void Update()
    {
        if (!isMoving) return;

        if (waitTimer < waitDuration)
        {
            waitTimer += Time.deltaTime;
            return;
        }

        float dir = moveUp ? 1f : -1f;
        transform.position += Vector3.up * dir * speed * Time.deltaTime;

        float traveled = Mathf.Abs(transform.position.y - startPosition.y);

        if (traveled >= moveDistance)
        {
            isMoving = false;
            hasMoved = true;

            if (player != null)
                player.SetParent(null);
        }
    }
}