using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Windows;
using Input = UnityEngine.Input;

public class CharacterControl : MonoBehaviour
{
    public float walkingAccel = 1.5f;
    public float acceleration = 1.5f;
    public float maxSpeed = 5f;
    public float jumpForce = 5f;
    public bool onGround = false;  
    public Vector3 velocity = Vector3.zero;
    public float deceleration = 2f;
    public float iFrameDuration = 3f;
    public int hp = 3;
    bool vulnerable = true;
    float iFrameTimer = 0f;
    public Vector3 checkpoint;
    public bool control;
    public int boneCount = 0;
    private float input;


    private void Start()
    {
        control = true;
    }

    void Update()
    {
        if (control)
        {
            if (onGround)
            {
                input = Input.GetKey(KeyCode.D) ? 1f : Input.GetKey(KeyCode.A) ? -1f : 0f;

                // Acceleration
                if (input != 0f)
                {
                    velocity.x = Mathf.MoveTowards(
                    velocity.x,
                    input * maxSpeed,
                    acceleration * Time.deltaTime
                    );
                }
                else
                {
                    // Deceleration (friction)
                    velocity.x = Mathf.MoveTowards(
                    velocity.x,
                    0f,
                    deceleration * Time.deltaTime
                    );
                }
                if (Input.GetKey(KeyCode.Space) && onGround)
                {
                    velocity.y = jumpForce;
                    onGround = false;
                }
                if (Input.GetKey(KeyCode.LeftShift))
                {
                    acceleration += acceleration * 0.5f;
                }
                else
                    acceleration = walkingAccel;
            }

            gameObject.transform.position += velocity * Time.deltaTime;
        }


        if (!vulnerable)
        {
            iFrameTimer -= Time.deltaTime;
            if (iFrameTimer <= 0f)
            {
                vulnerable = true;
            }
        }

        if(hp <= 0)
        {
            SceneManager.LoadScene("GameOver");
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


    public void RespawnFromCheckPoint()
    {
        transform.position = checkpoint;
        velocity = Vector3.zero;
    }
}