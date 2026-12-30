using System;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerCamera : MonoBehaviour
{
    [SerializeField] PlayerInput input;
    [SerializeField] PlayerValues values;

    [SerializeField] bool clampRotation = true;
    // [SerializeField] [Range(0, 180)] float upperAngleLimit = 90;
    // [SerializeField] [Range(0, 180)] float lowerAngleLimit = 90;
    [Tooltip("1: Upper angle, 2: Lower angle")]
    [SerializeField] [MinMaxRangeSlider(-180, 180)] Vector2 LookClampAngle;
    
    float targetPitch;
    float targetYaw;

    void Start()
    {
        // Hide and lock cursor
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        // Get input
        Vector3 targetLookEulers = TargetLookRotation();

        // Rotate player
        transform.parent.localRotation = Quaternion.Euler(0, targetLookEulers.y, 0);

        // Rotate camera
        transform.localRotation = Quaternion.Euler(targetLookEulers.x, 0, 0);
    }

    Vector3 TargetLookRotation()
    {
        // Get input
        Vector2 mouseInput = input.look;

        targetPitch -= mouseInput.y * values.mouseSensitivity;
        targetYaw += mouseInput.x * values.mouseSensitivity;

        // Clamp
        // if (clampRotation) targetPitch = Mathf.Clamp(targetPitch, -upperAngleLimit, lowerAngleLimit);
        if (clampRotation) targetPitch = Mathf.Clamp(targetPitch, LookClampAngle.x, LookClampAngle.y);

        // Angle correction
        if (targetPitch > 180) targetPitch -= 360;
        else if (targetPitch < -180) targetPitch += 360;
        
        return new(targetPitch, targetYaw, 0);
    }
}
