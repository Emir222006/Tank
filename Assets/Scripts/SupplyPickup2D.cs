using UnityEngine;

public class SupplyPickup2D : MonoBehaviour
{
    public enum SupplyType
    {
        Shield,
        FireRateBoost
    }

    [SerializeField] private SupplyType supplyType = SupplyType.Shield;
    [SerializeField] private float fallSpeed = 3.5f;
    [SerializeField] private float destroyY = -10f;

    [Header("Escudo")]
    [SerializeField] private int shieldAmount = 1;

    [Header("Velocidad de Disparo")]
    [SerializeField] private float fireRateMultiplier = 1.75f;
    [SerializeField] private float boostDuration = 5f;

    private void Update()
    {
        transform.Translate(Vector3.down * fallSpeed * Time.deltaTime, Space.World);

        if (transform.position.y <= destroyY)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        if (supplyType == SupplyType.Shield)
        {
            PlayerHealth2D health = other.GetComponent<PlayerHealth2D>();
            if (health != null)
            {
                health.AddShield(shieldAmount);
            }
        }
        else if (supplyType == SupplyType.FireRateBoost)
        {
            // Cambia PlayerShooter2D si tu script de disparo tiene otro nombre
            PlayerShooter2D shooter = other.GetComponent<PlayerShooter2D>();
            if (shooter != null)
            {
                shooter.ActivateFireRateBoost(fireRateMultiplier, boostDuration);
            }
        }

        Destroy(gameObject);
    }
}