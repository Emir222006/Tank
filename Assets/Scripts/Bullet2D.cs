using UnityEngine;

public class Bullet2D : MonoBehaviour
{
    [SerializeField] private float speed = 14f;
    [SerializeField] private float maxY = 12f;

    private void Update()
    {
        transform.Translate(Vector3.up * speed * Time.deltaTime, Space.World);

        if (transform.position.y >= maxY)
        {
            Destroy(gameObject);
        }
    }
}