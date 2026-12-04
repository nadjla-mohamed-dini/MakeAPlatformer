
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement4 : MonoBehaviour
{
    [Header("Mouvements")]
    [SerializeField] private float speed = 5f;
    [SerializeField] private float jumpForce = 8f;
    [SerializeField] private float fastFallSpeed = 16f;

    private Rigidbody2D rb;
    private float moveInput;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.freezeRotation = true;
    }

    private void Update()
    {
        moveInput = 0f;

        // Déplacement gauche Q
        if (Keyboard.current[Key.A].isPressed)
        {
            moveInput = -1f;
        }

        // Déplacement droite D
        if (Keyboard.current[Key.D].isPressed)
        {
            moveInput = 1f;
        }

        // Saut Z
        if (Keyboard.current[Key.W].wasPressedThisFrame)
        {
            rb.linearVelocity = new Vector2(
                rb.linearVelocity.x,
                jumpForce
            );
        }
    }

    private void FixedUpdate()
    {
        // Récupérationvitesse verticale
        float velocityY = rb.linearVelocity.y;

        // S accélère chute
        if (Keyboard.current[Key.S].isPressed && velocityY < 0f)
        {
            velocityY = -fastFallSpeed;
        }

        // Déplacements horizontaux et verticaux
        rb.linearVelocity = new Vector2(
            moveInput * speed,
            velocityY
        );
    }
}
