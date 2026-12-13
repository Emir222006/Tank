using UnityEngine;

public class Enemy2D : MonoBehaviour
{
    [SerializeField] private float speed = 4f;
    [SerializeField] private int health = 2;
    [SerializeField] private int contactDamage = 20;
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
        if (other.CompareTag("Bullet"))
        {
            Destroy(other.gameObject); // Destruye la bala
            health--;

            if (health <= 0)
            {
                Destroy(gameObject); // Destruye el enemigo
            }
        }
        else if (other.CompareTag("Player"))
        {
            PlayerHealth2D playerHealth = other.GetComponent<PlayerHealth2D>();
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(contactDamage);
            }

            Destroy(gameObject); // Destruye el enemigo al chocar con el jugador
        }
    }
}