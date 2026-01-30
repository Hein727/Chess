using UnityEngine;

public class HurtBox : MonoBehaviour
{
   private void OnTriggerEnter(Collider other)
   {
        if (other.CompareTag("Player"))
        {
              other.GetComponent<CharacterControl>().TakeDamage();
        }
   }
}
