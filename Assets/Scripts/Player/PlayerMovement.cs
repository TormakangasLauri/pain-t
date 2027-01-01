using System.Collections;
using System.Xml;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] PlayerValues values;
    PlayerInput input;
    Rigidbody rb;
    PlayerState state;

    float jumpInputBufferTimer = 0;

    void Start()
    {
        input = GetComponent<PlayerInput>();
        rb = transform.parent.GetComponent<Rigidbody>();
        state = GetComponent<PlayerState>();
    }

    void FixedUpdate()
    {
        if (state.grounded) Move();
        CheckToJump();

        // Jump input buffer
        if (jumpInputBufferTimer > 0) jumpInputBufferTimer -= Time.deltaTime;
        else jumpInputBufferTimer = 0;
    }

    void Move()
    {
        Transform player = transform.parent;

        float speed = new Vector3(rb.linearVelocity.x, 0, rb.linearVelocity.z).magnitude;

        // Movement input from 2D to 3D
        Vector3 movementInput = player.forward * input.move.y + player.right * input.move.x;
        
        if (movementInput != Vector3.zero){ // Input
            // Increase speed
            values.currentSpeed += Time.fixedDeltaTime * values.acceleration;

            // Set current movement direction if not set
            if (values.currentMoveDirection == Vector3.zero) values.currentMoveDirection = movementInput;
            // Change movement direction
            values.currentMoveDirection = Vector3.Lerp(values.currentMoveDirection, movementInput, Time.fixedDeltaTime * values.turnSpeed);
        }
        else { // No input
            // Decrease speed
            values.currentSpeed -= Time.fixedDeltaTime * values.deceleration;
            
            // Reset movement direction
            if (values.currentSpeed < 0.01) values.currentMoveDirection = Vector3.zero;
        }

        // Clamp speed
        values.currentSpeed = Mathf.Clamp(values.currentSpeed, 0, values.maxSpeed);

        // Apply the movement to the rigidbody
        rb.linearVelocity = values.currentMoveDirection * values.currentSpeed;
    }

    public void JumpInput() // Message sent from PlayerInput
    {
        // Reset buffer time on input
        jumpInputBufferTimer = values.jumpInputBuffer;
    }

    void CheckToJump()
    {
        if (state.grounded && jumpInputBufferTimer > 0)
        {
            jumpInputBufferTimer = 0;
            StartCoroutine(Jump());  
        }

        IEnumerator Jump()
        {
            Vector3 force = Vector3.up * values.jumpForce + Vector3.ProjectOnPlane(rb.linearVelocity, Vector3.up) * values.jumpForwardForce;
            rb.AddForce(force, ForceMode.VelocityChange);
                
            // Wait until the player has left the ground
            yield return new WaitUntil(()=>{ return !state.grounded; });
            state.jumping = true;
        }
    }
}
