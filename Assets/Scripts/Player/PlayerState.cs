using Unity.VisualScripting;
using UnityEngine;

public class PlayerState : MonoBehaviour
{
    [SerializeField] PlayerValues values;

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
        if (Physics.OverlapSphere(groundCheck.transform.position, groundCheck.radius, LayerMask.GetMask("Terrain")).Length > 0)
        {
            grounded = true;
            jumping = false;
        }
        else
        {
            grounded = false;
        }
    }

    public Vector3 GetGroundNormal()
    {
        RaycastHit hit;
        Physics.SphereCast(groundCheck.transform.position, groundCheck.radius, Vector3.down, out hit, 1, LayerMask.GetMask("Terrain"));
        grounded = hit.normal != null;
        return hit.normal;
    }
}
