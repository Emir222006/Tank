using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement2D : MonoBehaviour
{
    [Header("Velocidad lateral")]
    [SerializeField] private float moveSpeed = 6f;

    [Header("Límites horizontales")]
    [SerializeField] private bool useBounds = true;
    [SerializeField] private float minX = -2.2f;
    [SerializeField] private float maxX = 2.2f;

    private float fixedY;

    private void Awake()
    {
        // Guarda la altura Y inicial del tanque para que nunca suba ni baje
        fixedY = transform.position.y;
    }

    private void Update()
    {
        if (Keyboard.current == null) return;

        float moveX = 0f;

        if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)
        {
            moveX -= 1f;
        }

        if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed)
        {
            moveX += 1f;
        }

        float newX = transform.position.x + (moveX * moveSpeed * Time.deltaTime);

        if (useBounds)
        {
            newX = Mathf.Clamp(newX, minX, maxX);
        }

        transform.position = new Vector3(newX, fixedY, transform.position.z);
    }
}