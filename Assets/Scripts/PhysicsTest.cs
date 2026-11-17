using UnityEngine;
using UnityEngine.InputSystem;

public class PhysicsTest : MonoBehaviour
{
    private Rigidbody2D rb;

    public bool freezeAll;
    public bool stationary;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        if (freezeAll)
        {
            rb.constraints = RigidbodyConstraints2D.FreezeAll;
        }
        if (stationary)
        {
            rb.bodyType = RigidbodyType2D.Static;
        }
        //rb.AddForceAtPosition(new Vector3(0, 1000, 0), transform.position + new Vector3(0, -1, 0));
    }

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current.bKey.wasPressedThisFrame)
        {
            //rb.AddForceAtPosition(new Vector3(0, 1000, 0), transform.position);
            rb.AddRelativeForce(new Vector3(0, 1000, 0));
        }
    }
}
