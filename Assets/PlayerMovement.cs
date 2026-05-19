using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    private Rigidbody2D rb;
    private Vector2 moveInput;
    public float speed = 5f;
    public float jumpForce = 10f;
    private CheckGround groundCheck; // Referencia al script de suelo

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        groundCheck = GetComponentInChildren<CheckGround>();
    }

    // Se llama desde el componente Player Input (si usas Send Messages)
    public void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }

    public void OnJump(InputValue value)
    {
        Debug.Log("Input recibido. isPressed: " + value.isPressed);

        if (value.isPressed)
        {
            Debug.Log("Estado de suelo (isGrounded): " + groundCheck.isGrounded);

            if (groundCheck.isGrounded)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
                Debug.Log("Fuerza física aplicada: " + jumpForce);
            }
        }
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(moveInput.x * speed, rb.linearVelocity.y);
    }
}
