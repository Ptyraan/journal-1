using UnityEngine;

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
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
