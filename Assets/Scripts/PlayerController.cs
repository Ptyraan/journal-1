using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    private Rigidbody2D rb;
    public float acceleration;
    public float apexHeight;
    public float apexTime;
    private float apex;
    public float jumpForce;
    public float groundY;
    public Vector2 tVelocity;
    public float coyoteTime;
    private float coyote;
    private float lastVelocity;
    public enum FacingDirection
    {
        left, right, neutral
    }

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        rb.gravityScale = 1;
        lastVelocity = 0;
    }

    void Update()
    {

        Vector2 playerInput = new Vector2(0, 0);
        if (Keyboard.current.aKey.isPressed) {
            if (rb.linearVelocity.y < 0.0001f && rb.linearVelocity.y > -0.0001f)
            {
                playerInput.x -= acceleration;
            }
            else
            {
                playerInput.x -= acceleration / 5;
            }
        }
        if (Keyboard.current.dKey.isPressed) {
            if (rb.linearVelocity.y < 0.0001f && rb.linearVelocity.y > -0.0001f)
            {
                playerInput.x += acceleration;
            }
            else
            {
                playerInput.x += acceleration / 5;
            }
        }
        if ((rb.linearVelocity.y < 0.0001f && rb.linearVelocity.y > -0.0001f) || coyote > 0)
        {
            if (Keyboard.current.wKey.wasPressedThisFrame || Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                apex = -1;
                rb.gravityScale = 0;
                Vector2 v = rb.linearVelocity;
                v.y = 0;
                rb.linearVelocity = v;
                rb.AddForceAtPosition(new Vector2(0, jumpForce), transform.position);
            }
        }
        if ((rb.linearVelocity.y < 0.0001f && rb.linearVelocity.y > -0.0001f) && apex > apexTime)
        {
            groundY = transform.position.y;

        }

        if (transform.position.y > groundY + apexHeight && rb.linearVelocity.y > 0)
        {
            apex = 0;
            Vector2 v = rb.linearVelocity;
            v.y = 0;
            rb.linearVelocity = v;
        }

        if (apex < apexTime && apex != -1)
        {
            apex += Time.deltaTime;
        }
        else if (apex != -1)
        {
            rb.gravityScale = 1;
        }
        else if (apex == -1 && rb.linearVelocity.y < 0.0001f && rb.linearVelocity.y > -0.0001f)
        {
            apex = 0;
        }

        if (coyote > 0)
        {
            coyote -= Time.deltaTime;
        }
        else
        {
            coyote = 0;
        }

        if (lastVelocity < 0.0001f && lastVelocity > -0.0001f && rb.linearVelocity.y < -0.0001f && transform.position.y < groundY)
        {
            coyote = coyoteTime;
        }
        lastVelocity = rb.linearVelocity.y;


        // The input from the player needs to be determined and
        // then passed in the to the MovementUpdate which should
        // manage the actual movement of the character.

        MovementUpdate(playerInput);

        if (rb.linearVelocity.y < -tVelocity.y)
        {
            Vector2 v = rb.linearVelocity;
            v.y = -tVelocity.y;
            rb.linearVelocity = v;
        }
        if (rb.linearVelocity.x < -tVelocity.x)
        {
            Vector2 v = rb.linearVelocity;
            v.x = -tVelocity.x;
            rb.linearVelocity = v;
        }
        if (rb.linearVelocity.x > tVelocity.x)
        {
            Vector2 v = rb.linearVelocity;
            v.x = tVelocity.x;
            rb.linearVelocity = v;
        }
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
        return (rb.linearVelocity.y < 0.0001f && rb.linearVelocity.y > -0.0001f && apex > apexTime);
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
