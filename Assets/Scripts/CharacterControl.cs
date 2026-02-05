using System.Buffers.Text;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Windows;
using static UnityEngine.LowLevelPhysics2D.PhysicsShape;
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

    private Animator animator;

    private bool facingRight = true;
    private float baseY;

    float playbackInput;
    bool playbackJump;
    bool usePlayback = false;
    bool playbackSprint;
    public bool isInTitle = false;

    public float volume = 1.0f;

    [SerializeField] private AudioClip jumpAudio;
    [SerializeField] Transform model;
    [SerializeField] float slopeLimit = 45f;
    [SerializeField] float groundCheckDistance = 1.2f;

    public void SetPlaybackInput(float h, bool jump, bool sprint)
    {
        playbackInput = h;
        playbackJump = jump;
        usePlayback = true;
        playbackSprint = sprint;
    }

    private void Start()
    {
        control = true;
        animator = GetComponent<Animator>();
        baseY = transform.localEulerAngles.y;
    }

    void Update()
    {
        float input = usePlayback ? playbackInput : Input.GetAxisRaw("Horizontal");
        bool jump = usePlayback ? playbackJump : Input.GetKeyDown(KeyCode.Space);
        bool sprint = usePlayback ? playbackSprint : Input.GetKey(KeyCode.LeftShift);

        if(isInTitle)
        {
            velocity.x = 5f;
            transform.position += velocity * Time.deltaTime;
        }

        else
        {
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



            if (jump && onGround)
            {
                velocity.y = jumpForce;
                onGround = false;
                SoundFXManager.instance.PlaySoundFXClip(jumpAudio, transform, volume);

            }
            if (sprint)
            {
                acceleration += acceleration * 0.5f;
            }
            else
                acceleration = walkingAccel;

            gameObject.transform.position += velocity * Time.deltaTime;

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

        CheckSlop();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (!collision.collider.CompareTag("Platform")) return;

        foreach (ContactPoint contact in collision.contacts)
        {
            // If the contact normal points UP, we landed on top
            if (contact.normal.y > 0.5f)
            {
                onGround = true;
                velocity.y = 0f;
                break;
            }
            if(contact.normal.x > 0.5f || contact.normal.x < -0.5f)
            {
                velocity.x = 0f;
            }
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

    void CheckSlop()
    {
        if (!onGround)
        {
            ResetModelRotation();
            return;
        }

        if (!Physics.Raycast(transform.position, Vector3.down, out RaycastHit hit, groundCheckDistance))
        {
            ResetModelRotation();
            return;
        }

        float slopeAngle = Vector3.Angle(hit.normal, Vector3.up);

        if (slopeAngle > slopeLimit)
        {
            ResetModelRotation();
            return;
        }

        // Build slope rotation (tilt only)
        Quaternion slopeRotation = Quaternion.FromToRotation(Vector3.up, hit.normal);

        // Preserve facing direction
        float yRotation = facingRight ? baseY : baseY + 180f;

        Quaternion finalRotation =
            slopeRotation * Quaternion.Euler(0f, yRotation, 0f);

        model.rotation = Quaternion.Slerp(
            model.rotation,
            finalRotation,
            Time.deltaTime * 10f
        );
    }

    void ResetModelRotation()
    {
        float yRotation = facingRight ? baseY : baseY + 180f;

        Quaternion target = Quaternion.Euler(0f, yRotation, 0f);

        model.rotation = Quaternion.Slerp(
            model.rotation,
            target,
            Time.deltaTime * 10f
        );
    }
}