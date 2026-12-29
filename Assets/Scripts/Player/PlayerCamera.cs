using UnityEngine;

public class PlayerCamera : MonoBehaviour
{
    [SerializeField] PlayerInput input;
    [SerializeField] PlayerValues values;

    [SerializeField] bool clampRotation = true;
    [SerializeField] [Range(0, 180)] float upperAngleLimit = 90;
    [SerializeField] [Range(0, 180)] float lowerAngleLimit = 90;

    void Start()
    {
        // Hide and lock cursor
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        // Get input
        Vector2 mouseInput = input.look;

        // Rotate player
        transform.parent.Rotate(new Vector3(0, mouseInput.x * values.mouseSensitivity, 0));

        // Rotate camera
        transform.Rotate(-mouseInput.y * values.mouseSensitivity, 0, 0);

        // Rotation clamping
        if (clampRotation)
        {
            Vector3 rot = transform.localRotation.eulerAngles;
            // Angle correction
            if (rot.x > 180) rot.x -= 360;
            else if (rot.x < -180) rot.x += 360;
            Debug.Log(transform.localRotation);

            if (rot.x < -upperAngleLimit)
                transform.rotation = Quaternion.Euler(-upperAngleLimit, rot.y, rot.z);
            else if (rot.x > lowerAngleLimit)
                transform.rotation = Quaternion.Euler(lowerAngleLimit, rot.y, rot.z);
        }
    }
}
