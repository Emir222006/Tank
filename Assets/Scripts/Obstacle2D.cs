using UnityEngine;

public class Obstacle2D : MonoBehaviour
{
    [SerializeField] private float speed = 4f;
    [SerializeField] private int damage = 1;
    [SerializeField] private bool destroyOnPlayerHit = true;
    [SerializeField] private bool canBeShot = false;
    [SerializeField] private int health = 2;
    [SerializeField] private float destroyY = -10f;

    private void Update()
    {
        transform.Translate(Vector3.down * speed * Time.deltaTime, Space.World);

        if (transform.position.y <= destroyY)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerHealth2D playerHealth = other.GetComponent<PlayerHealth2D>();
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(damage);
            }

            if (destroyOnPlayerHit)
            {
                Destroy(gameObject);
            }
        }
        else if (canBeShot && other.CompareTag("Bullet"))
        {
            Destroy(other.gameObject);
            health--;

            if (health <= 0)
            {
                Destroy(gameObject);
            }
        }
    }
}