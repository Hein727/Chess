using UnityEngine;

public class Ouchies : MonoBehaviour
{
    private void OnCollisionStay(Collision collision)
    {
        if (!collision.gameObject.CompareTag("Player"))
            return;

        collision.collider.GetComponent<CharacterControl>().TakeDamage();
    }
}
