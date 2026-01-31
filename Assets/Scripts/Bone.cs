using UnityEngine;

public class Bone : MonoBehaviour
{
    private void Update()
    {
        transform.Rotate(new Vector3(0, 360, 0) * Time.deltaTime);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.tag == "Player")
        {
            collision.collider.GetComponent<CharacterControl>().boneCount += 1;
            Destroy(gameObject);
        }
    }
}
