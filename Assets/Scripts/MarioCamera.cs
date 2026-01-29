using UnityEngine;

public class MarioCamera : MonoBehaviour
{
    public Transform target;

    [Header("Position")]
    public Vector3 offset = new Vector3(0, 3f, -6f);
    public float followSmooth = 5f;

    [Header("Rotation")]
    public float rotateSpeed = 120f;
    public float minX = -30f;
    public float maxX = 60f;

    float yaw;

    void LateUpdate()
    {
        if (!target) return;

        // Mouse / stick input
        yaw += Input.GetAxis("Mouse X") * rotateSpeed * Time.deltaTime;
        yaw = Mathf.Clamp(yaw, minX, maxX);

        Quaternion rotation = Quaternion.Euler(0, yaw, 0);
        Vector3 desiredPos = target.position + rotation * offset;

        // Smooth follow
        transform.position = Vector3.Lerp(
            transform.position,
            desiredPos,
            followSmooth * Time.deltaTime
        );

        transform.LookAt(target.position + Vector3.up * 1.5f);
    }
}