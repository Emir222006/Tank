using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShooter2D : MonoBehaviour
{
    [Header("Disparo")]
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float bulletSpeed = 12f;
    [SerializeField] private float fireCooldown = 0.35f;

    [Header("Boost de Velocidad de Disparo")]
    [SerializeField] private float fireRateMultiplier = 1f;

    private float nextFireTime;
    private Coroutine rapidFireRoutine;

    private void Update()
    {
        bool shootPressed = false;

        if (Keyboard.current != null && Keyboard.current.spaceKey.isPressed)
        {
            shootPressed = true;
        }

        if (Mouse.current != null && Mouse.current.leftButton.isPressed)
        {
            shootPressed = true;
        }

        if (shootPressed && Time.time >= nextFireTime)
        {
            float currentCooldown = fireCooldown / Mathf.Max(0.1f, fireRateMultiplier);
            nextFireTime = Time.time + currentCooldown;
            Shoot();
        }
    }

    private void Shoot()
    {
        if (bulletPrefab == null) return;

        Vector3 spawnPos = firePoint != null ? firePoint.position : transform.position;
        Quaternion spawnRot = firePoint != null ? firePoint.rotation : Quaternion.identity;

        GameObject bullet = Instantiate(bulletPrefab, spawnPos, spawnRot);
        Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();

        if (rb != null)
        {
            rb.linearVelocity = Vector2.up * bulletSpeed;
        }
        else
        {
            bullet.transform.Translate(Vector3.up * bulletSpeed * Time.deltaTime);
        }
    }

    public void ActivateFireRateBoost(float multiplier, float duration)
    {
        if (rapidFireRoutine != null)
        {
            StopCoroutine(rapidFireRoutine);
        }

        rapidFireRoutine = StartCoroutine(FireRateBoostCoroutine(multiplier, duration));
    }

    private IEnumerator FireRateBoostCoroutine(float multiplier, float duration)
    {
        fireRateMultiplier = Mathf.Max(1f, multiplier);
        Debug.Log($"Velocidad de disparo aumentada x{fireRateMultiplier} durante {duration}s");

        yield return new WaitForSeconds(duration);

        fireRateMultiplier = 1f;
        rapidFireRoutine = null;
    }
}