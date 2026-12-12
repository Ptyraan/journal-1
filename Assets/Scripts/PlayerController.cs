using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    private Rigidbody2D rb;
    public float acceleration;
    public float apexHeight;
    public float apexTime;
    public float apex;
    public float jumpForce;
    public float groundY;
    public Vector2 tVelocity;
    public float coyoteTime;
    private float coyote;
    private float lastVelocity;
    public int doubleJump;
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
            if (IsGrounded())
            {
                playerInput.x -= acceleration;
            }
            else
            {
                playerInput.x -= acceleration / 5;
            }
        }
        if (Keyboard.current.dKey.isPressed) {
            if (IsGrounded())
            {
                playerInput.x += acceleration;
            }
            else
            {
                playerInput.x += acceleration / 5;
            }
        }
        if (IsGrounded() || // on the ground
            coyote > 0 || // has coyote time
            doubleJump > 0) // has at least one double jump left
        {
            if (Keyboard.current.wKey.wasPressedThisFrame || Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                if (!IsGrounded() && coyote <= 0) // detect if double jump charge need to be used
                {
                    doubleJump--; // consume one charge of double jump
                    groundY = transform.position.y; // set new ground value to get a new apex height
                }
                // activate jump
                apex = -1;
                rb.gravityScale = 0;
                Vector2 v = rb.linearVelocity;
                v.y = 0;
                rb.linearVelocity = v;
                rb.AddForceAtPosition(new Vector2(0, jumpForce), transform.position);
            }
        }

            // Case 1: Reached apex of the jump                                       
        if (transform.position.y > groundY + apexHeight && rb.linearVelocity.y > 0 ||
            // Case 2: Hit your head against a roof
            (rb.linearVelocity.y == 0 && transform.position.y > groundY && apex == -1))
        {
            apex = 0; // apex count up and when apex == apexTime gravity will be renabled
            Vector2 v = rb.linearVelocity;
            v.y = 0;
            rb.linearVelocity = v;
        }

        if (rb.linearVelocity.y == 0 && transform.position.y > groundY && apex == -1)
        {
            //apex = 0;
        }
        if (IsGrounded() && rb.gravityScale != 0)
        {
            groundY = transform.position.y;
            doubleJump = 1;

        }

        if (apex < apexTime && apex != -1)
        {
            apex += Time.deltaTime;
        }
        else if (apex >= apexTime)
        {
            rb.gravityScale = 1;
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
        return (rb.linearVelocity.y < 0.0001f && rb.linearVelocity.y > -0.0001f && rb.IsTouchingLayers());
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
