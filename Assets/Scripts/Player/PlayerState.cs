using UnityEngine;

public class PlayerState : MonoBehaviour
{
    public bool grounded;
    public bool touchingWall;
    public bool jumping;
    public bool walljumping;
    public bool crouching;
    public bool attacking;
    public bool interacting;
    public bool dashing;

    SphereCollider groundCheck;

    void Start()
    {
        groundCheck = transform.parent.Find("GroundCheck").GetComponent<SphereCollider>();
    }

    void Update()
    {
        // GroundCheck
        grounded = Physics.SphereCast(groundCheck.transform.position, groundCheck.radius, Vector3.down, out _, 1, LayerMask.GetMask("Terrain"));
    }

    public Vector3 GetGroundNormal()
    {
        RaycastHit hit;
        Physics.SphereCast(groundCheck.transform.position, groundCheck.radius, Vector3.down, out hit, 1, LayerMask.GetMask("Terrain"));
        grounded = hit.normal != null;
        return hit.normal;
    }
}
