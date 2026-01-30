using UnityEngine;

public class BasicEnemies : MonoBehaviour
{
    public float moveSpeed = 2f;
    public float desiredDist = 10f;
    public float traveledDist = 0f;
    public bool moveRight = true;
    private float dir = 1f;

    private void Awake()
    {
        traveledDist = desiredDist;  
    }

    private void Update()
    {
        dir = moveRight ? 1f : -1f;

        transform.Translate(Vector3.right * dir * moveSpeed * Time.deltaTime);

        traveledDist -= moveSpeed * Time.deltaTime;

        if (traveledDist <= 0f)
        {
            moveRight = !moveRight;
            traveledDist = desiredDist;
        }
    }
}
