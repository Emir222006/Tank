using UnityEngine;

public class PlayerHealth2D : MonoBehaviour
{
    [SerializeField] private int maxHealth = 3;
    [SerializeField] private int maxShield = 1;
    [SerializeField] private float invulnerabilityTime = 0.8f;

    [Header("Estado Actual (Visible en Play)")]
    [SerializeField] private int currentHealth;
    [SerializeField] private int currentShield;

    private float invulnerableUntil;

    private void Awake()
    {
        currentHealth = maxHealth;
        currentShield = 0;
        Debug.Log($"Player listo | Vidas: {currentHealth} | Escudo: {currentShield}");
    }

    public void TakeDamage(int damage = 1)
    {
        if (damage <= 0 || Time.time < invulnerableUntil || currentHealth <= 0) return;

        invulnerableUntil = Time.time + invulnerabilityTime;

        int remainingDamage = damage;

        if (currentShield > 0)
        {
            int absorbed = Mathf.Min(currentShield, remainingDamage);
            currentShield -= absorbed;
            remainingDamage -= absorbed;
        }

        if (remainingDamage > 0)
        {
            currentHealth = Mathf.Max(0, currentHealth - remainingDamage);
        }

        Debug.Log($"Daño: {damage} | Escudo: {currentShield} | Vidas restantes: {currentHealth}");

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    public void Heal(int amount = 1)
    {
        if (amount <= 0 || currentHealth <= 0) return;
        currentHealth = Mathf.Min(maxHealth, currentHealth + amount);
    }

    public void AddShield(int amount = 1)
    {
        if (amount <= 0 || currentHealth <= 0) return;
        currentShield = Mathf.Min(maxShield, currentShield + amount);
        Debug.Log($"¡Escudo activado! Escudo actual: {currentShield}");
    }

    private void Die()
    {
        Debug.Log("¡El tanque perdió sus 3 vidas!");
        gameObject.SetActive(false);
    }
}