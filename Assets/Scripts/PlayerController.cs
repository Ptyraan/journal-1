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
    public Vector2 dashRange;
    public bool dash;
    public float dashPower;
    public Vector2 dashForce;
    public Vector2 destination;
    public Vector2 lastPosition;
    public GameObject preview;
    public int dashCount;

    public GameObject hook;
    private Rigidbody2D grapple;
    public bool canGrapple;
    public float launchForce;
    public float pullForce;
    public float armingDistance;
    
    public Vector2 mousePos;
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
        grapple = hook.GetComponent<Rigidbody2D>();
        grapple.constraints = RigidbodyConstraints2D.FreezeAll;
    }

    void Update()
    {

        Vector2 playerInput = new Vector2(0, 0);
        if (Keyboard.current.aKey.isPressed) {
            if (IsGrounded())
            {
                playerInput.x -= acceleration * Time.deltaTime;
            }
            else
            {
                playerInput.x -= acceleration * Time.deltaTime / 5;
            }
        }
        if (Keyboard.current.dKey.isPressed) {
            if (IsGrounded())
            {
                playerInput.x += acceleration * Time.deltaTime;
            }
            else
            {
                playerInput.x += acceleration * Time.deltaTime / 5;
            }
        }
        if (IsGrounded() || // on the ground
            coyote > 0 || // has coyote time
            doubleJump > 0) // has at least one double jump left
        {
            if ((Keyboard.current.wKey.wasPressedThisFrame || Keyboard.current.spaceKey.wasPressedThisFrame) && !Mouse.current.rightButton.isPressed && Vector2.Distance(transform.position, grapple.transform.position) < armingDistance)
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
            else if ((Keyboard.current.wKey.wasPressedThisFrame || Keyboard.current.spaceKey.wasPressedThisFrame) && Vector2.Distance(transform.position, grapple.transform.position) > armingDistance) 
            {
                // recall hook
                grapple.transform.position = transform.position;
                canGrapple = true;
                grapple.constraints = RigidbodyConstraints2D.FreezeAll;
                rb.gravityScale = 1;
            }
        }

            // Case 1: Reached apex of the jump                                       
        if ((transform.position.y > groundY + apexHeight && rb.linearVelocity.y > 0 && !dash && !(canGrapple && Vector2.Distance(transform.position, grapple.transform.position) > armingDistance)) ||
            // Case 2: Hit your head against a roof
            (rb.linearVelocity.y == 0 && transform.position.y > groundY && apex == -1 && !dash))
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
            dashCount = 1;
        }

        if (apex < apexTime && apex != -1)
        {
            apex += Time.deltaTime;
        }
        else if (apex > apexTime)
        {
            rb.gravityScale = 1;
            apex = apexTime;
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

        // Dash
        mousePos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());

        if (dash) // if mid-dash
        {
            if (rb.IsTouchingLayers()) // hit a wall
            {
                lastPosition = new Vector2(-1000, -1000); // used as null
                rb.linearVelocity = new Vector2(0, 0);
                rb.gravityScale = 1;
                dash = false;

            }
            if (lastPosition != new Vector2(-1000, -1000))
            {
                if (Vector2.Distance(transform.position, destination) >
                    Vector2.Distance(lastPosition, destination)) // reached destination
                {
                    lastPosition = new Vector2(-1000, -1000);
                    rb.linearVelocity = new Vector2(0, 0);
                    rb.gravityScale = 1;
                    dash = false;

                }
            }
            if (dash)
            {
                lastPosition = transform.position; // last update's position
            }
        }
        else if (Mouse.current.rightButton.isPressed && dashCount > 0 && !IsGrounded()) // aiming dash
        {
            rb.linearVelocity = new Vector2(0, 0);
            preview.SetActive(true);
            rb.gravityScale = 0;
            dashForce = new Vector2(mousePos.x - transform.position.x, mousePos.y - transform.position.y);
            dashForce.Normalize();
            destination = new Vector2(dashForce.x * dashRange.x, dashForce.y * dashRange.y);
            destination /= Mathf.Sqrt(Mathf.Pow(destination.x / dashRange.x, 2) + Mathf.Pow(destination.y / dashRange.y, 2));
            destination.x += transform.position.x;
            destination.y += transform.position.y;
            dashForce = new Vector2(destination.x - transform.position.x, destination.y - transform.position.y);
            dashForce.Normalize();
            dashForce = dashForce * dashPower;
            preview.transform.position = destination;
        }
        else if (Mouse.current.rightButton.wasReleasedThisFrame && dashCount > 0 && !IsGrounded()) // dash released
        {
            dash = true;
            preview.SetActive(false);
            rb.AddForceAtPosition(dashForce, transform.position);
            rb.gravityScale = 0;
            dashCount--;

        }
        else if (!dash)
        {
            MovementUpdate(playerInput);
        }

        //grapple
        if (!Mouse.current.rightButton.isPressed && Mouse.current.leftButton.wasPressedThisFrame && canGrapple && Vector2.Distance(transform.position, grapple.transform.position) < armingDistance)
        {
            // launching grapple
            canGrapple = false;
            grapple.constraints = RigidbodyConstraints2D.None;
            grapple.linearVelocity = rb.linearVelocity;
            grapple.AddForceAtPosition(new Vector2(mousePos.x - transform.position.x, mousePos.y - transform.position.y).normalized * launchForce, transform.position);
        }
        else 
        {
            // grapple hitting anything
            Physics2D.IgnoreCollision(hook.GetComponent<Collider2D>(), GetComponent<Collider2D>());
            if (Vector2.Distance(transform.position, grapple.transform.position) > armingDistance && hook.GetComponent<Collider2D>().IsTouchingLayers())
            {
                canGrapple = true;
                grapple.constraints = RigidbodyConstraints2D.FreezeAll;
            }
        }
        if (canGrapple && Vector2.Distance(transform.position, grapple.transform.position) < armingDistance)
        {
            // holding onto grapple
            grapple.transform.position = transform.position;
        }
        else if (canGrapple)
        {
            // grapple pulling player
            if (Vector2.Distance(transform.position, grapple.transform.position) > armingDistance) {
                rb.gravityScale = 0;
            }
            rb.AddForceAtPosition(new Vector2(grapple.transform.position.x - transform.position.x, grapple.transform.position.y - transform.position.y).normalized * pullForce * Time.deltaTime, transform.position);
        }

        if (rb.linearVelocity.y < -tVelocity.y && !dash && Vector2.Distance(transform.position, grapple.transform.position) > armingDistance)
        {
            Vector2 v = rb.linearVelocity;
            v.y = -tVelocity.y;
            rb.linearVelocity = v;
        }
        if (rb.linearVelocity.x < -tVelocity.x && IsGrounded())
        {
            Vector2 v = rb.linearVelocity;
            v.x = -tVelocity.x;
            rb.linearVelocity = v;
        }
        if (rb.linearVelocity.x > tVelocity.x && IsGrounded())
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
        Collider2D hitbox = GetComponent<Collider2D>();
        return (rb.linearVelocity.y < 0.0001f && rb.linearVelocity.y > -0.0001f && hitbox.IsTouchingLayers());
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
