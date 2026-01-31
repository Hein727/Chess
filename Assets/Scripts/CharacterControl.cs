using System.Buffers.Text;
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

    private Animator animator;

    private bool facingRight = true;
    private float baseY;

    private void Start()
    {
        control = true;
        animator = GetComponent<Animator>();
        baseY = transform.localEulerAngles.y;
    }

    void Update()
    {
        if (control)
        {
            if (onGround)
            {
                input = Input.GetKey(KeyCode.D) ? 1f : Input.GetKey(KeyCode.A) ? -1f : 0f;

                //Turning
                if (input > 0 && !facingRight)
                {
                    Flip(true);
                }
                else if (input < 0 && facingRight)
                {
                    Flip(false);
                }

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

                bool isMoving = Mathf.Abs(velocity.x) > 0.0f;
                animator.SetBool("Moving", isMoving);

               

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

            if (input > 0 && !facingRight)
{
    Flip(true);
}
else if (input < 0 && facingRight)
{
    Flip(false);
}

        }



        if (!vulnerable)
        {
            iFrameTimer -= Time.deltaTime;
            if (iFrameTimer <= 0f)
            {
                vulnerable = true;
            }
        }

        if (hp <= 0)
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

    void Flip(bool faceRight)
    {
        facingRight = faceRight;

        transform.localRotation = Quaternion.Euler(
        0f,
            baseY + (faceRight ? 0f : 180f),
            0f
        );
    }
}