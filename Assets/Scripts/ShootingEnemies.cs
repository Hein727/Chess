using Unity.VisualScripting;
using UnityEngine;

public class ShootingEnemies : MonoBehaviour
{
    [SerializeField] private GameObject projectilePrefab;
    private Transform player;
    private bool playerInRange;
    public float shootInterval = 2f;
    private float shootTimer;

    private void Update()
    {
        if(player == null) return;
        transform.LookAt(player);
        shootTimer += Time.deltaTime;

        if (playerInRange && shootTimer >= shootInterval)
        {
            Shoot();
            shootTimer = 0f;
        }
    }   

    void Shoot()
    {
        GameObject bullet = Instantiate(projectilePrefab, transform.position + transform.forward * 1.0f, Quaternion.identity);
        Rigidbody rb = bullet.GetComponent<Rigidbody>();
        rb.linearVelocity = transform.forward * 15f;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        {
            player = other.transform;
            playerInRange = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.tag == "Player")
            playerInRange = false;
    }
}
