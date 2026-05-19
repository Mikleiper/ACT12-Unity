using UnityEngine;

public class CheckGround : MonoBehaviour
{
    public bool isGrounded = false;
    [SerializeField] private LayerMask whatIsGround; // Selecciona la capa de tu Tilemap

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if ((1 << collision.gameObject.layer & whatIsGround) != 0)
            isGrounded = true;
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if ((1 << collision.gameObject.layer & whatIsGround) != 0)
            isGrounded = false;
    }
}