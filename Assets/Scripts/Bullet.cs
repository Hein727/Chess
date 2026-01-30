using UnityEngine;

public class Bullet : MonoBehaviour
{
   private void OnCollisionEnter(Collision collision)
   {
        if (collision.collider.CompareTag("Player"))
        {
            collision.collider.GetComponent<CharacterControl>().TakeDamage();
        }
        Destroy(gameObject);
    }   
}
