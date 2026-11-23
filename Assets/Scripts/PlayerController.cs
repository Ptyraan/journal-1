using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    private Rigidbody2D rb;
    public float acceleration;
    public enum FacingDirection
    {
        left, right, neutral
    }

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
    }

    void Update()
    {

        Vector2 playerInput = new Vector2(0, 0);
        if (Keyboard.current.aKey.isPressed) {
            playerInput.x -= acceleration;
        }
        if (Keyboard.current.dKey.isPressed) {
            playerInput.x += acceleration;
        }

        // The input from the player needs to be determined and
        // then passed in the to the MovementUpdate which should
        // manage the actual movement of the character.

        MovementUpdate(playerInput);
    }

    private void MovementUpdate(Vector2 playerInput)
    {
        rb.AddForceAtPosition(playerInput, transform.position);
    }

    public bool IsWalking()
    {
        if (Keyboard.current.aKey.isPressed || Keyboard.current.dKey.isPressed)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
    public bool IsGrounded()
    {
        return false;
    }

    public FacingDirection GetFacingDirection()
    {
        if (Keyboard.current.aKey.wasPressedThisFrame)
        {
            return FacingDirection.left;
        }
        if (Keyboard.current.dKey.wasPressedThisFrame)
        {
            return FacingDirection.right;
        }
        return FacingDirection.neutral;
    }
}
