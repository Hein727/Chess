using Unity.VisualScripting;
using UnityEngine;

public class CharacterControl : MonoBehaviour
{
    public float acceleration = 1.5f;
    public float maxSpeed = 5f;
    public float jumpForce = 5f;
    public bool onGround = false;  
    public Vector3 velocity = Vector3.zero;
    public float decceleration = 2f;
    public float iFrameDuration = 3f;
    public int hp = 3;
    bool vulnerable = true;
    float iFrameTimer = 0f;
    [Serialize] private Vector3 checkpoint;
    [Serialize] private Vector3 lastPosition;
    public bool control;
    public int boneCount = 0;

    private void Start()
    {
        control = true;
    }

    void Update()
    {
        if (control)
        {
            if (Input.GetKey(KeyCode.A))
            {
                velocity.x = Mathf.Max(velocity.x - acceleration * Time.deltaTime, -maxSpeed);
            }
            if (Input.GetKey(KeyCode.D))
            {
                velocity.x = Mathf.Min(velocity.x + acceleration * Time.deltaTime, maxSpeed);
            }
            if (Input.GetKey(KeyCode.Space) && onGround)
            {
                velocity.y = jumpForce;
                onGround = false;
            }
            if (!onGround)
            {
                SetLastPosition();
            }

            gameObject.transform.position += velocity * Time.deltaTime;

            velocity.x = Mathf.MoveTowards(velocity.x, 0, decceleration * Time.deltaTime);
            velocity.z = Mathf.MoveTowards(velocity.z, 0, decceleration * Time.deltaTime);
        }


        if (!vulnerable)
        {
            iFrameTimer -= Time.deltaTime;
            if (iFrameTimer <= 0f)
            {
                vulnerable = true;
            }
        }

    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.CompareTag("Platform"))
        {
            onGround = true;
            velocity.y = 0;
        }
    }


    public void TakeDamage()
    {
        if (!vulnerable) return;
        hp--;
        vulnerable = false;
        iFrameTimer = iFrameDuration;
    }

    public void SetCheckPoint(Vector3 point)
    {
        checkpoint = point;
    }

    public void SetLastPosition()
    {
        lastPosition = gameObject.transform.position;
        if (velocity.x >= 0)
        {
            lastPosition.x -= 5f;
        }
        else
        {
            lastPosition.x += 5f;
        }
    }


    public void RespawnFromCheckPoint()
    {
        transform.position = checkpoint;
        velocity = Vector3.zero;
    }

    public void RespawnFromLastPosition()
    {
        transform.position = lastPosition;
        velocity = Vector3.zero;
    }
}