using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Tilemaps;

public class Follow2D : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [field: Header("Target"), SerializeField]
    public Transform Target { get; private set; }
    [SerializeField] private bool useCurrentOffset = false;
    [field: SerializeField] public Vector2 FollowOffset { get; private set; }

    [Header("Movement")]
    [SerializeField] private float smoothTime = 0.2f;
    [SerializeField] private bool unbounded = true;

    public float UpBound;
    public float LeftBound;
    public float DownBound;
    public float RightBound;

    private Vector3 currentVelocity;
    void Start()
    {
        if (useCurrentOffset && Target != null) 
        { 
            FollowOffset = transform.position - Target.position;
        }
    }

    // Update is called once per frame
    void LateUpdate()
    {
        if (Target == null) return;

        Vector3 desiredPosition = new(
            Target.position.x + FollowOffset.x,
            Target.position.y + FollowOffset.y,
            transform.position.z
            );

        Vector3 nextPosition = Vector3.SmoothDamp(
            transform.position,
            desiredPosition,
            ref currentVelocity,
            smoothTime
            );

        transform.position = ConstrainPosition(nextPosition);
    }

    private Vector3 ConstrainPosition(Vector3 position)
    { 
        if (unbounded) return position;

        position.x = Mathf.Clamp(position.x, LeftBound, RightBound);
        position.y = Mathf.Clamp(position.y, DownBound, UpBound);

        return position;
    }
}
