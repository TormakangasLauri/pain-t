using UnityEngine;

public abstract class CameraEffect : MonoBehaviour
{
    public Vector3 PositionOffset { get; protected set; }
    public Vector3 RotationOffset { get; protected set; } // degrees

    protected Vector3 headPos;
    protected Transform player;
    Rigidbody rb;
    protected PlayerInput input;

    protected Vector3 velocity;

    void Awake()
    {
        // Get necessary components
        player = transform.parent.parent;
        rb = player.GetComponent<Rigidbody>();
        input = player.GetChild(0).GetComponent<PlayerInput>();
    }

    void Update()
    {
        headPos = transform.parent.position;

        velocity = rb.linearVelocity;
    }

    public abstract void Tick(float deltaTime);

    protected void CameraShake(float strength, float fadeIn = 0.5f, float fadeOut = 0.5f)
    {
        
    }
}
