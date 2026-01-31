using UnityEngine;

public class MarioCamera : MonoBehaviour
{
    public Transform target;

    [Header("Position")]
    public Vector3 offset = new Vector3(0, 3f, -4f);
    public float followSmooth = 3f;

    float yaw;

    void LateUpdate()
    {
        if (!target) return;

        Vector3 desiredPos = target.position + offset;

        // Smooth follow
        transform.position = Vector3.Lerp(
            transform.position,
            desiredPos,
            followSmooth * Time.deltaTime
        );

        transform.LookAt(target.position + Vector3.up * 1.5f);
    }
}