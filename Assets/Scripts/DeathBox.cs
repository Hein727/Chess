using UnityEngine;

public class DeathBox : MonoBehaviour
{
    private void OnCollisionEnter(Collision collision)
    {
        if(collision.collider.CompareTag("Player"))
        {
            collision.collider.GetComponent<CharacterControl>().TakeDamage();
            collision.collider.GetComponent<CharacterControl>().RespawnFromLastPosition();
        }
        else
        {
            Destroy(collision.collider.gameObject);
        }
    }
}
