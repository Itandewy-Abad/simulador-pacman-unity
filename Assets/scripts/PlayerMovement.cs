using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 5f;

    private Rigidbody2D rb;
    private Vector2 movement;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        // Para que no gire por las colisiones
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
    }

    void Update()
    {
        movement = Vector2.zero;

        if (Keyboard.current.upArrowKey.isPressed)
            movement.y = 1;
        if (Keyboard.current.downArrowKey.isPressed)
            movement.y = -1;
        if (Keyboard.current.leftArrowKey.isPressed)
            movement.x = -1;
        if (Keyboard.current.rightArrowKey.isPressed)
            movement.x = 1;
    }

    void FixedUpdate()
    {
        rb.linearVelocity = movement.normalized * speed;
    }
}