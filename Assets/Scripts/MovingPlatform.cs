using UnityEngine;
using UnityEngine.WSA;

public class MovingPlatform : MonoBehaviour
{
    public float speed = 2.0f;
    public bool activate = false;
    public float desiredDist = 10f;
    private float movedDist = 0.0f;
    private float dir = 1.0f;

    private void Update()
    {
        if(!activate) return;
        transform.Translate(dir * speed * Time.deltaTime, 0, 0);
        movedDist += speed * Time.deltaTime;
        
        if (movedDist >= desiredDist)
        {
            dir *= -1.0f;
            movedDist = 0.0f;
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.tag == "Player")
        {
           collision.collider.transform.parent = transform;
            activate = true;
        }
    }
}
